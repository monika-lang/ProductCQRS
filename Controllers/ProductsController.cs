using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using p48_lessons_asp.CQRS.Commands.Product;
using p48_lessons_asp.CQRS.Queries.ProductRequests;
using p48_lessons_asp.Data;
using p48_lessons_asp.Data.Entity;
using p48_lessons_asp.DTO.Product;
using p48_lessons_asp.Extensions;
using p48_lessons_asp.Models;
using p48_lessons_asp.Models.ProductRequestModels;
using p48_lessons_asp.Services.Slug;
using p48_lessons_asp.Services.StorageService;

namespace p48_lessons_asp.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly DataContext _dataContext;
        private readonly IValidator<CreateProductRequest> _productValidator;
        private readonly IValidator<CreateProductImageRequest> _imageValidator;
        private readonly IValidator<GetProductByIdRequest> _productIdValidator;
        private readonly IValidator<GetProductImageByIdRequest> _productImageIdValidator;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public ProductsController(DataContext dataContext, IValidator<CreateProductRequest> productValidator, IMapper mapper, IValidator<CreateProductImageRequest> imageValidator, IMediator mediator, IValidator<GetProductByIdRequest> productIdValidator, IValidator<GetProductImageByIdRequest> productImageIdValidator)
        {
            _dataContext = dataContext;
            _productValidator = productValidator;
            _mapper = mapper;
            _imageValidator = imageValidator;
            _mediator = mediator;
            _productIdValidator = productIdValidator;
            _productImageIdValidator = productImageIdValidator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _dataContext.Products.ToListAsync();
                if(products == null || products.Count == 0)
                {
                    return new ObjectResult(
                        new ResponseModel<object>
                        {
                            StatusCode = 404,
                            Message = "Products not found",
                        }
                    )
                    {
                        StatusCode = 404
                    };
                }
                return new ObjectResult(
                    new ResponseModel<List<Data.Entity.Product>>
                    {
                        StatusCode = 200,
                        Message = "Ok",
                        Data = products
                    }
                ){StatusCode = 200};
            }
            catch (OperationCanceledException ex)
            {
                // TODO: Logger
                Console.ForegroundColor = ConsoleColor.DarkRed;
                System.Console.WriteLine($"[ERROR] Cannot create new product with reason: {ex.Message} | ${DateTime.Now} | ProductsController/CreateProduct");
                Console.ResetColor();
                

                return new ObjectResult(
                   new ResponseModel<object>
                   {
                       StatusCode = StatusCodes.Status500InternalServerError,
                       Message = "Cannot create product. See server logs",
                   })
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
            }
        }

        [HttpPost]
        [Route("product-image")]
        public async Task<IActionResult> CreateProductImage([FromForm]CreateProductImageRequest request)
        {
            var validationResult = _imageValidator.GetErrors(request);
            if (validationResult != null)
            {
                return new ObjectResult(validationResult) { StatusCode = 400 };
            }
            var productImage = await _mediator.Send(request);
            if (productImage is null)
            {
                return new ObjectResult(new
                {
                    StatusCode=404,
                    Message="Not found."
                }){StatusCode=404};
            }
            return new ObjectResult(new
            {
                StatusCode = 201,
                Message = "Created",
                Data = productImage
            }){StatusCode = 201};
        }
        [HttpGet]
        [Route("product-image")]
        public async Task<IActionResult> GetProductImageByID([FromQuery] GetProductImageByIdRequest request)
        {
            var errors = await _productImageIdValidator.GetErrorsAsync(request);
            if (errors is not null)
            {
                return new ObjectResult(new
                {
                    StatusCode=400,
                    Message = "Bad Request",
                    errors
                }){StatusCode=400};
            }
            var productImage = await _mediator.Send(request);
            if (productImage is null) return new ObjectResult(new
            {
                StatusCode=404,
                Message="Not found"
            })
            {StatusCode=404};
            return new ObjectResult(new
            {
                StatusCode=201,
                Message="Product image found.",
                Data = productImage
            }){StatusCode=201};
        }

        [HttpGet]
        [Route("one")]
        public async Task<IActionResult> GetProductByID([FromQuery] GetProductByIdRequest request)
        {
            var errors = await _productIdValidator.GetErrorsAsync(request);
            if (errors is not null)
            {
                return new ObjectResult(new
                {
                    StatusCode=400,
                    Message = "Bad Request",
                    errors
                }){StatusCode=400};
            }
            var product = await _mediator.Send(request);
            if (product is null) return new ObjectResult(new
            {
                StatusCode=404,
                Message="Not found"
            })
            {StatusCode=404};
            return new ObjectResult(new
            {
                StatusCode=201,
                Message="Product found.",
                Data = product
            }){StatusCode=201};
        }

        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        {
            var errors = await _productValidator.GetErrorsAsync(request);
            if (errors is not null)
            {
                return new ObjectResult(new
                {
                    StatusCode = 400,
                    Message = "Bad request",
                    errors
                }){StatusCode=400};
            }
            
            var product = await _mediator.Send(request);
            if (product is null)return new ObjectResult(new
            {
                StatusCode = 404,
                Message = "Not Found",
            })
            { StatusCode = 404 };

            return new ObjectResult(new
            {
                StatusCode=201,
                Message = "Product created.",
                Data = product
            }){StatusCode=201};

        #region Old_example_without_db 
        /*
        private readonly IGenerator<Product> _generator;
        private readonly List<Product> products;
        public ProductsController(IGenerator<Product> generator)
        {
            _generator = generator;
            products = _generator.Generate(100);

        }

        [HttpGet]
        public IActionResult Products([FromQuery] GetProductQueryModel? model)
        {
            System.Console.WriteLine(model);
            return Ok(new
            {
                Status = 200,
                Message = "Ok",
                Products = products
            });
        }
        [HttpGet]
        [Route("query")]
        public IActionResult GetProductsIn([FromQuery] int? startFrom, [FromQuery] int? endsWith)
        {
            if (startFrom.HasValue)
            {
                if (startFrom.Value < 0 || startFrom.Value > products.Count - 1)
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        Message = $"Start from must be in 0-{products.Count}"
                    });
                }
                return Ok(products.Slice(startFrom.Value, (products.Count - 1) - startFrom.Value));
            }
            if (endsWith.HasValue)
            {
                if (endsWith < products.Count || endsWith > products.Count - 1)
                {
                    return BadRequest(new
                    {
                        Status = 400,
                        Message = $"endsWith must be in 0-{products.Count - 1}"
                    });
                }
            }
            return NotFound();
        }

        //Реалізація рут параметру
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            if (id > (products.Count - 1)) return NotFound(new
            {
                Status = 404,
                Message = $"Product with id-{id} not found",
                Data = (object)null!
            });
            // return Ok(products[id]);
            return Ok(new
            {
                Status = 200,
                Message = "Ok",
                Data = products[id]
            });
        }
        // POST: api/products/

        // [FromBody] Only Json body
        // [FromForm] Використовується для форм з html, + надає можливість отримувати файли від користувача
        
        // public IActionResult CreateProducts([FromBody] CreateProductModel? model)
        [HttpPost]
        public async Task<IActionResult> CreateProducts([FromForm] CreateProductModel? model)
        {
            if (model is null)
            {
                // return BadRequest();
                return new ObjectResult(new { message = "Product body is required" }) { StatusCode = StatusCodes.Status400BadRequest };
            }
            if (model.productImage != null)
            {
                var file = model.productImage;
                System.Console.WriteLine("File name: {0}", file.FileName);
                // System.Console.WriteLine("Content: {0}", file.ToString());
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                using(var stream = file.OpenReadStream())
                using(var reader = new StreamReader(stream))
                {
                    string content = reader.ReadToEnd();
                    System.Console.WriteLine(content);
                }
                Console.ResetColor();
            }
            System.Console.WriteLine(model.Product);
            return new ObjectResult(new { status = 201, message = "Created", data = model.Product }) { StatusCode = StatusCodes.Status201Created };
        }

        */
        #endregion
    }

    }
}
