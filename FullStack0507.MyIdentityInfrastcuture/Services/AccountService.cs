using FullStack0507.MyIdentityInfrastcuture.Contexts;
using FullStack0507.MySharedDomain.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FullStack0507.MyIdentityInfrastcuture.Services;

public class AccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtSetting _jwtSettings;
    private readonly IdentityContext _appDbContext;

    public AccountService(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptionsMonitor<JwtSetting> jwtSettings,
        SignInManager<ApplicationUser> signInManager,
        IdentityContext appDbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtSettings = jwtSettings.CurrentValue;
        _signInManager = signInManager;
        _appDbContext = appDbContext;
    }

    public async Task<Result<object>> AuthenticateAsync(LoginCommand request, string ipAddress)
    {
        var user = await _userManager.FindByNameAsync(request.Username);
        if (user is null)
            return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");

        var result = await _signInManager.PasswordSignInAsync(user.UserName, request.Password, false, lockoutOnFailure: false);
        if (!result.Succeeded)
            return new Wrappers.Response<object>("نام کاربری یا رمزعبور صحیح نمیباشد.لطفا مجددا با اطلاعات صحیح اقدام به ورود نمایید.");

        var userRoles = await _userManager.GetRolesAsync(user);
        if (userRoles is null)
            throw new Exception();

        var roles = _roleManager.Roles.Where(r => userRoles.Any(x => x == r.Name)).Select(x => x.Id).ToList();

        var menus = _appDbContext
            .Set<RoleMenu>()
                .Include(x => x.Menu)
            .Where(x => roles.Contains(x.RoleId))
            .Select(x => x.Menu)
            .Distinct()
            .ToList();

        JwtSecurityToken jwtSecurityToken = await GenerateJWToken(user);
        AuthenticationResponse response = new AuthenticationResponse();
        response.Id = user.Id;
        response.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        response.Email = user.Email;
        response.UserName = user.UserName;
        var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
        response.Roles = rolesList.ToList();
        response.Menus = menus;
        response.IsVerified = user.EmailConfirmed;
        var refreshToken = GenerateRefreshToken(ipAddress);
        response.RefreshToken = refreshToken.Token;
        return new Wrappers.Response<object>(response);
    }

    public async Task<Wrappers.Response<object>> RegisterAsync(RegisterCommand request, string origin)
    {
        var userWithSameUserName = await _userManager.FindByNameAsync(request.Username);
        if (userWithSameUserName is not null)
            return new Wrappers.Response<object>(message: "شما با این نام کاربری قبلا ثبت نام کرده اید. لطفا به حساب کاربری خود وارد شوید.");

        var user = new ApplicationUser
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            UserName = request.Username,
            PhoneNumber = request.Username,
            PhoneNumberConfirmed = false
        };
        var userFromDb = await _userManager.Users.Where(x => x.UserName == request.Username).FirstOrDefaultAsync();
        if (userFromDb is null)
        {
            var result = await _userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, UserRoles.USER.ToString());
                //user.CreateOtp();
                await _userManager.UpdateAsync(user);

                //var smsRequest = new SendSmsRequest(
                //    Attributes: null,
                //    Message: $"کد تایید: {user.VerifyCode} \n آزمون",
                //    Receiver: user.PhoneNumber,
                //    Subject: "کد تایید ثبت نام");

                //await _notificationProducer.SendSms(smsRequest);
                SendSms();

                var roles = _roleManager.Roles.Where(r => r.Name == UserRoles.USER.ToString()).Select(x => x.Id).ToList();

                var menus = _appDbContext
                    .Set<RoleMenu>()
                    .Include(x => x.Menu)
                    .Where(x => roles.Contains(x.RoleId))
                 .Select(x => x.Menu)
                 .Distinct()
                 .ToList();

                JwtSecurityToken jwtSecurityToken = await GenerateJWToken(user);
                AuthenticationResponse response = new AuthenticationResponse();
                response.Id = user.Id;
                response.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
                response.Email = user.Email;
                response.UserName = user.UserName;
                var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
                response.Roles = rolesList.ToList();
                response.Menus = menus;
                response.IsVerified = user.EmailConfirmed;
                var refreshToken = GenerateRefreshToken("::1");
                response.RefreshToken = refreshToken.Token;
                return new Wrappers.Response<object> { Success = true, Data = response };
            }
            else
            {
                return new Wrappers.Response<object>(false);
                //return Response.Success<bool>(false);
            }
        }
        else
        {
            return new Wrappers.Response<object>(false);
        }
    }

    private async Task<JwtSecurityToken> GenerateJWToken(ApplicationUser user)
    {
        var userClaims = await _userManager.GetClaimsAsync(user);
        var roles = await _userManager.GetRolesAsync(user);

        var roleClaims = new List<Claim>();

        for (int i = 0; i < roles.Count; i++)
        {
            roleClaims.Add(new Claim("roles", roles[i]));
        }

        string ipAddress = IpHelper.GetIpAddress();

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("uid", user.Id),
            new Claim("ip", ipAddress)
        }
        .Union(userClaims)
        .Union(roleClaims);

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _jwtSettings.ValidIssuer,
            audience: _jwtSettings.ValidAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMonths(12),
            signingCredentials: signingCredentials);
        return jwtSecurityToken;
    }

    private string RandomTokenString()
    {
        return new Guid().ToString();
    }

    private async Task<string> SendVerificationEmail(ApplicationUser user, string origin)
    {
        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var route = "api/account/confirm-email/";
        var _enpointUri = new Uri(string.Concat($"{origin}/", route));
        var verificationUri = QueryHelpers.AddQueryString(_enpointUri.ToString(), "userId", user.Id);
        verificationUri = QueryHelpers.AddQueryString(verificationUri, "code", code);
        //Email Service Call Here
        return verificationUri;
    }

    public async Task<Wrappers.Response<object>> ConfirmEmailAsync(string userId, string code)
    {
        var user = await _userManager.FindByIdAsync(userId);
        code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
        var result = await _userManager.ConfirmEmailAsync(user, code);
        if (result.Succeeded)
        {
            return new Wrappers.Response<object>(user.Id);
        }
        else
        {
            //throw new ApiException($"An error occured while confirming {user.Email}.");
            return new Wrappers.Response<object>(false);
        }
    }

    private RefreshToken GenerateRefreshToken(string ipAddress)
    {
        return new RefreshToken
        {
            Token = RandomTokenString(),
            Expires = DateTime.UtcNow.AddDays(7),
            Created = DateTime.UtcNow,
            CreatedByIp = ipAddress
        };
    }

    public async Task ForgotPassword(ForgotPasswordRequest model, string origin)
    {
        var account = await _userManager.FindByEmailAsync(model.Email);

        // always return ok response to prevent email enumeration
        if (account == null) return;

        var code = await _userManager.GeneratePasswordResetTokenAsync(account);
        var route = "api/account/reset-password/";
        var _enpointUri = new Uri(string.Concat($"{origin}/", route));
        //var emailRequest = new EmailRequest()
        //{
        //    Body = $"You reset token is - {code}",
        //    To = model.Email,
        //    Subject = "Reset Password",
        //};
        //await _emailService.SendAsync(emailRequest);
    }

    public async Task<Wrappers.Response<object>> ResetPassword(ResetPasswordRequest model)
    {
        var account = await _userManager.FindByEmailAsync(model.Email);
        //if (account == null) throw new ApiException($"No Accounts Registered with {model.Email}.");
        var result = await _userManager.ResetPasswordAsync(account, model.Token, model.Password);
        if (result.Succeeded)
        {
            return new Wrappers.Response<object>(model.Email);
            //return new Response<string>(model.Email, message: $"Password Resetted.");
        }
        else
        {
            return new Wrappers.Response<object>(model.Email);
            //throw new ApiException($"Error occured while reseting the password.");
        }
    }
    public async Task<Wrappers.Response<object>> GetUsersByIds(List<string> ids)
    {
        var users = await _userManager.Users
            .Where(x => ids.Contains(x.Id))
            .Include(x => x.SocialInfo)
            .Select(m => new
            {
                m.Id,
                m.SocialInfo,
                m.FirstName,
                m.LastName,
                m.Email,
                m.PhoneNumber
            })
            .ToListAsync();
        return new Wrappers.Response<object>(users);
    }

    public async Task<Wrappers.Response<object>> GetUsersByRole(UserRoles UserRoleId)
    {
        var users = await _userManager.GetUsersInRoleAsync(UserRoleId.ToString().ToUpper());
        var items = users.Select(x => new
        {
            x.UserName,
            x.FirstName,
            x.LastName,
            x.Id
        });
        return new Wrappers.Response<object>(items);
    }

    public async Task<Wrappers.Response<object>> ConfirmMobileNumberAsync(string phoneNumber, int code)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
        if (user is null)
            return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");
        if (user.VerifyCode != code)
            return new Wrappers.Response<object>("کد وارد شده صحیح نمیباشد لطفا مجدد درخواست کد اعتبارسنجی نمایید.");

        if (user.VerifyCodeExpirationDate <= DateTime.Now)
            return new Wrappers.Response<object>("کد وارد شده منقضی شده است لطفا مجدد درخواست کد اعتبارسنجی نمایید.");

        user.PhoneNumberConfirmed = true;
        await _userManager.UpdateAsync(user);

        return new Wrappers.Response<object>(true);
    }

    public async Task<Wrappers.Response<object>> SendOtp(string mobileNumber)
    {
        try
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == mobileNumber);

            if (user is null)
                return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");

            user.CreateOtp();

            await _userManager.UpdateAsync(user);

            var smsRequest = new SendSmsByTemplateRequest(
                Data: user.VerifyCode.ToString(),
                Template: $"Otp",
                Receiver: user.PhoneNumber,
                Subject: "کد تایید");

            await _notificationProducer.SendSmsByTemplate(smsRequest);

            return new Wrappers.Response<object> { Success = true };
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    public async Task<Wrappers.Response<object>> VerifyOtp(string mobileNumber, int code)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.PhoneNumber == mobileNumber);
        if (user is null)
            return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");

        if (user.VerifyCode != code)
            return new Wrappers.Response<object>("کد وارد شده صحیح نمیباشد لطفا مجدد درخواست کد اعتبارسنجی نمایید.");

        if (user.VerifyCodeExpirationDate <= DateTime.Now)
            return new Wrappers.Response<object>("کد وارد شده منقضی شده است لطفا مجدد درخواست کد اعتبارسنجی نمایید.");

        var userRoles = await _userManager.GetRolesAsync(user);
        if (userRoles is null)
            throw new Exception();

        if (!user.PhoneNumberConfirmed)
        {
            user.PhoneNumberConfirmed = true;
            _appDbContext.Set<ApplicationUser>().Update(user);
            await _appDbContext.SaveChangesAsync();
        }

        var roles = _roleManager.Roles.Where(r => userRoles.Any(x => x == r.Name)).Select(x => x.Id).ToList();

        var menus = _appDbContext
            .Set<RoleMenu>()
            .Include(x => x.Menu)
            .Where(x => roles.Contains(x.RoleId))
         .Select(x => x.Menu)
         .Distinct()
         .ToList();

        JwtSecurityToken jwtSecurityToken = await GenerateJWToken(user);
        AuthenticationResponse response = new AuthenticationResponse();
        response.Id = user.Id;
        response.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        response.Email = user.Email;
        response.UserName = user.UserName;
        var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);
        response.Roles = rolesList.ToList();
        response.Menus = menus;
        response.IsVerified = user.EmailConfirmed;
        var refreshToken = GenerateRefreshToken("::1");
        response.RefreshToken = refreshToken.Token;
        return new Wrappers.Response<object> { Success = true, Data = response };
    }

    public async Task<Wrappers.Response<object>> UpdateUser(string id, string firstName, string lastName, string email)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user is null)
            return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");

        user.FirstName = firstName;
        user.LastName = lastName;
        user.Email = email;
        await _userManager.UpdateAsync(user);

        return new Wrappers.Response<object>(true);
    }

    public async Task<Wrappers.Response<object>> UpdateSocial(
        Guid userId,
        string? Description,
        string? WebSite,
        string? LinkedinProfile,
        string? YoutubeProfile,
        string? InstgaramProfile,
        string? XProfile,
        string? AparatProfile,
        string? Information,
        string? ProfileImagePath)
    {
        var socialUser = await _appDbContext
                .Set<SocialInfo>()
                .Where(x => x.UserId == userId)
                .FirstOrDefaultAsync();

        if (socialUser is null)
            throw new Exception("");

        socialUser.Description = Description;
        socialUser.WebSite = WebSite;
        socialUser.LinkedinProfile = LinkedinProfile;
        socialUser.YoutubeProfile = YoutubeProfile;
        socialUser.InstgaramProfile = InstgaramProfile;
        socialUser.XProfile = XProfile;
        socialUser.AparatProfile = AparatProfile;
        socialUser.Information = Information;
        socialUser.ProfileImagePath = ProfileImagePath;
        _appDbContext.Set<SocialInfo>().Update(socialUser);
        await _appDbContext.SaveChangesAsync();

        return new Wrappers.Response<object>(true);
    }

    public async Task<Wrappers.Response<object>> GetProfile(string id)
    {
        var user = await _appDbContext
            .Set<ApplicationUser>()
            .Include(x => x.SocialInfo)
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();

        if (user is null)
            return new Wrappers.Response<object>("کاربری با این مشخصات ثبت نشده است.لطفا ابتدا ثبت نام نمایید.");

        var data = new
        {
            user.UserName,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.PhoneNumberConfirmed,
            user.FirstName,
            user.LastName,
            user.Email,
            user?.SocialInfo?.ProfileImagePath,
            user?.SocialInfo?.LinkedinProfile,
            user?.SocialInfo?.YoutubeProfile,
            user?.SocialInfo?.AparatProfile,
            user?.SocialInfo?.InstgaramProfile,
            user?.SocialInfo?.Description,
            user?.SocialInfo?.Information,
            user?.SocialInfo?.WebSite,
            user?.SocialInfo?.XProfile
        };
        return new Wrappers.Response<object>(data);
    }


    private void SendSms()
    {

    }
}
