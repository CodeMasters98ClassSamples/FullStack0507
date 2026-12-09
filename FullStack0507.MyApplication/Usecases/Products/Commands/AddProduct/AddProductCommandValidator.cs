using FluentValidation;

namespace FullStack0507.MyApplication.Usecases.Products.Commands.AddProduct;

/// <summary>
/// Shape validation (cheap, no database): ensures the request is well formed before
/// it reaches the handler. Business rules that need persistence stay in the handler.
/// </summary>
public sealed class AddProductCommandValidator : AbstractValidator<AddProductCommand>
{
    public AddProductCommandValidator()
    {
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
