using System;
using FluentValidation;
using MediatR;
using p48_lessons_asp.DTO.Product;

namespace p48_lessons_asp.CQRS.Commands.Product;

public class CreateProductImageRequest : IRequest<ProductImageDto?>
{
    public Guid ProductId {get;set;}
    public IFormFile Image{get;set;}
}

public class CreateProductImageValidator : AbstractValidator<CreateProductImageRequest>
{
    public CreateProductImageValidator()
    {
        RuleFor(img => img.ProductId).NotEmpty().WithMessage("ProductId is required");
        RuleFor(img=> img.Image.Length).LessThanOrEqualTo(5*1024*1024).WithMessage("File size must be less then or equal 5MB");
    }
}