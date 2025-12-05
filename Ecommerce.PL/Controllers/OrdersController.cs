using AutoMapper;
using Ecommerce.BLL.Interfaces;
using Ecommerce.PL.ViewModels.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.Interfaces;

[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IProductServices _productServices;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IProductServices productServices, UserManager<AppUser> userManager, IUnitOfWork unitOfWork , IMapper mapper)
    {
        _orderService = orderService;
        _productServices = productServices;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    // ------------------------------------------------------------
    // ADMIN: SHOW ALL ORDERS
    // ------------------------------------------------------------
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetOrdersForUserAsync(null);
        // If null: get all orders (spec handles it)
        return View(orders);
    }

    // ------------------------------------------------------------
    // USER: ORDER DETAILS
    // ------------------------------------------------------------
    public async Task<IActionResult> Details(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        var order = await _orderService.GetOrderByIdForUserAsync(user.Id, id);

        if (order == null)
            return NotFound(); // Prevents user seeing others' orders

        return View(order);
    }

    // GET: /Orders/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var products = await _unitOfWork.Repository<Product>().GetAllAsync();

        var viewModel = new OrderCreateViewModel
        {
            Products = products.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} - ${p.Price:F2}"
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: /Orders/Create (build SelectedItems and show Confirm)
    [HttpPost]
    public async Task<IActionResult> Create(List<int> productIds, List<int> quantities)
    {
        if (productIds == null || quantities == null || !productIds.Any())
            return RedirectToAction("Create");

        var products = await _unitOfWork.Repository<Product>().GetAllAsync();

        var selectedItems = productIds.Select((id, index) =>
        {
            var product = products.First(p => p.Id == id);
            return new OrderItemViewModel
            {
                ProductId = id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantities[index]
            };
        }).ToList();

        var viewModel = new OrderCreateViewModel
        {
            SelectedItems = selectedItems
        };

        return View( viewModel);
    }

    // POST: /Orders/Confirm (final save)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(OrderCreateViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        if (model.SelectedItems == null || !model.SelectedItems.Any())
            return RedirectToAction("Create");

        var orderItems = model.SelectedItems.Select(i => new OrderItem
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice
        }).ToList();

        await _orderService.CreateOrderAsync(user.Id, orderItems);

        TempData["Success"] = "Order created successfully!";
        return RedirectToAction("MyOrders");
    }

    // GET: /Orders/MyOrders
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var user = await _userManager.GetUserAsync(User);
        var orders = await _orderService.GetOrdersForUserAsync(user.Id);
        return View(orders);
    }
}
