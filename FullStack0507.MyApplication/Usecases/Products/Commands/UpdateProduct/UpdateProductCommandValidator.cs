using FluentValidation;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.UpdateProduct;

/// <summary>
/// Same shape rules as <c>AddProductCommandValidator</c> plus the identity of the aggregate.
/// </summary>
public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("شناسه محصول معتبر نیست.");

        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("لطفا نام محصول را وارد نمایید.")
            .MinimumLength(3).WithMessage("نام محصول باید حداقل ۳ کاراکتر باشد.")
            .MaximumLength(200).WithMessage("نام محصول نباید بیشتر از ۲۰۰ کاراکتر باشد.");

        RuleFor(command => command.Description)
            .NotEmpty().WithMessage("لطفا توضیحات محصول را وارد نمایید.")
            .MinimumLength(3).WithMessage("توضیحات محصول باید حداقل ۳ کاراکتر باشد.")
            .MaximumLength(1000).WithMessage("توضیحات محصول نباید بیشتر از ۱۰۰۰ کاراکتر باشد.");

        RuleFor(command => command.Price)
            .GreaterThan(0).WithMessage("لطفا قیمت را به صورت صحیح وارد نمایید.");

        RuleFor(command => command.Barcode)
            .NotEmpty().WithMessage("لطفا بارکد را وارد نمایید.")
            .Must(barcode => barcode.StartsWith("TRE", StringComparison.OrdinalIgnoreCase))
            .WithMessage("بارکد محصول باید با TRE شروع شود.");
    }
}