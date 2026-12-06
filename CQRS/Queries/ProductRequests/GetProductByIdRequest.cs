using System;
using FluentValidation;
using MediatR;
using p48_lessons_asp.DTO.Product;

namespace p48_lessons_asp.CQRS.Queries.ProductRequests;

public class GetProductByIdRequest: IRequest<ProductDto?>
{
    public string ProductId{get;set;} = string.Empty;
}
public class GetProductByIdValidator: AbstractValidator<GetProductByIdRequest>
{
    public GetProductByIdValidator()
    {
        RuleFor(r=>r.ProductId).NotEmpty().WithMessage("ProductId is required");
        RuleFor(r=>r.ProductId)
        .Must(x=> Guid.TryParse(x, out var _) == true)
        .WithMessage("Incorrect {PropertyName} format")
        .When(x => !string.IsNullOrEmpty(x.ProductId));
    }
}