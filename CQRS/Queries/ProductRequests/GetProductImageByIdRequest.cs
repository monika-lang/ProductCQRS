using System;
using FluentValidation;
using MediatR;
using p48_lessons_asp.DTO.Product;

namespace p48_lessons_asp.CQRS.Queries.ProductRequests;

public class GetProductImageByIdRequest: IRequest<ProductImageDto?>
{
    public string ProductImageId{get;set;} = string.Empty;
}
public class GetProductImageByIdValidator: AbstractValidator<GetProductImageByIdRequest>
{
    public GetProductImageByIdValidator()
    {
        RuleFor(r=>r.ProductImageId).NotEmpty().WithMessage("ProductImageId is required");
        RuleFor(r=>r.ProductImageId)
        .Must(x=> Guid.TryParse(x, out var _) == true)
        .WithMessage("Incorrect {PropertyName} format")
        .When(x => !string.IsNullOrEmpty(x.ProductImageId));
    }
}

