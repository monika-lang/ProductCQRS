using System;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.CQRS.Queries.ProductRequests;
using p48_lessons_asp.Data;
using p48_lessons_asp.DTO.Product;

namespace p48_lessons_asp.CQRS.Handlers.Query.Product;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdRequest, ProductDto?>
{
    private readonly DataContext _dataContext;
    private readonly IMapper _mapper;
    public GetProductByIdHandler(DataContext dataContext, IMapper mapper)
    {
        _dataContext = dataContext;
        _mapper = mapper;
    }
    public async Task<ProductDto?> Handle(GetProductByIdRequest request, CancellationToken cancellationToken)
    {
        var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.Id == Guid.Parse(request.ProductId), cancellationToken);
        if (product is null) return null;
        return _mapper.Map<ProductDto>(product);
    }
}
