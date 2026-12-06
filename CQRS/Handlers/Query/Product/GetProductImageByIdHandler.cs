using System;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.CQRS.Queries.ProductRequests;
using p48_lessons_asp.Data;
using p48_lessons_asp.DTO.Product;

namespace p48_lessons_asp.CQRS.Handlers.Query.Product;

public class GetProductImageByIdHandler : IRequestHandler<GetProductImageByIdRequest, ProductImageDto?>
{
    private readonly DataContext _dataContext;
    private readonly IMapper _mapper;
    public GetProductImageByIdHandler(DataContext dataContext, IMapper mapper)
    {
        _dataContext = dataContext;
        _mapper = mapper;
    }
    public async Task<ProductImageDto?> Handle(GetProductImageByIdRequest request, CancellationToken cancellationToken)
    {
        var productImage = await _dataContext.ProductImages.FirstOrDefaultAsync(pi => pi.Id == Guid.Parse(request.ProductImageId));
        if (productImage is null) return null;
        return _mapper.Map<ProductImageDto>(productImage);
    }
}

