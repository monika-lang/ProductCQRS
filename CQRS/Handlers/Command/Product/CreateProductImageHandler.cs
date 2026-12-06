using System;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.CQRS.Commands.Product;
using p48_lessons_asp.Data;
using p48_lessons_asp.DTO.Product;
using p48_lessons_asp.Services.StorageService;

namespace p48_lessons_asp.CQRS.Handlers.Command.Product;

public class CreateProductImageHandler : IRequestHandler<CreateProductImageRequest, ProductImageDto?>
{
    private readonly DataContext _db;
    private readonly IMapper _mapper;
    private readonly IStorageService _storageService;
    private readonly ILogger<CreateProductImageHandler> _logger;
    public CreateProductImageHandler(DataContext db, IMapper mapper, IStorageService storageService, ILogger<CreateProductImageHandler> logger)
    {
        _db = db;
        _mapper = mapper;
        _storageService = storageService;
        _logger = logger;
    }
    public async Task<ProductImageDto?> Handle(CreateProductImageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken);
            if (product is null)
            {
                _logger.LogError("Product not found.");
                return null;   
            }
            var url = await _storageService.SaveFileAsync(nameof(Data.Entity.Product), product.Name, request.Image);
            if (string.IsNullOrEmpty(url))
            {
                _logger.LogError("ImageUrl unable to be created.");
                return null;
            }

            Data.Entity.ProductImage productImage = new()
            {
                ProductId = product.Id,
                Order = 0,
                Url = url
            };
            _db.ProductImages.Add(productImage);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Succesfully create new product image: {id}", productImage.Id);
            return _mapper.Map<ProductImageDto>(productImage);
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogError(ex, "Failed to create new product image");
            return null;
        }

        

    }
}
