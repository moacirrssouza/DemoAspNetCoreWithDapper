using DemoUXCOMEX.Domain.Entities;
using DemoUXCOMEX.Domain.Interfaces;
using DemoUXCOMEX.WebUX.Models;
using Microsoft.AspNetCore.Mvc;

namespace DemoUXCOMEX.WebUX.Controllers;

public class OrdersController : Controller
{
    private readonly ICustomerRepository _customerRepo;
    private readonly IProductRepository _productRepo;
    private readonly IOrderRepository _orderRepo;

    public OrdersController(ICustomerRepository customerRepo, IProductRepository productRepo, IOrderRepository orderRepo)
    {
        _customerRepo = customerRepo;
        _productRepo = productRepo;
        _orderRepo = orderRepo;
    }

    public async Task<IActionResult> Index(string search)
    {
        var orders = await _orderRepo.GetAllAsync();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            orders = orders
                .Where(c =>
                    (!string.IsNullOrEmpty(c.Customer_Id.ToString()) && c.Customer_Id.ToString().Contains(search)) ||
                    (!string.IsNullOrEmpty(c.Status) && c.Status.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(c.Customer.Name) && c.Customer.Name.ToLower().Contains(search))) 
                .ToList();
        }

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new OrderCreateViewModel
        {
            Customers = (await _customerRepo.GetAllAsync()).ToList(),
            Products = (await _productRepo.GetAllAsync()).ToList()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderCreateViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var order = new Order
        {
            Customer_Id = vm.CustomerId,
            OrderDate = DateTime.UtcNow,
            Status = "Novo",
            OrderItems = vm.Items
                .Where(i => i.Quantity > 0) 
                .Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                })
                .ToList()
        };
       
        order.Total = order.OrderItems.Sum(i => i.Quantity * i.UnitPrice);
        await _orderRepo.AddAsync(order);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _orderRepo.GetByIdAsync(id);
        if (c == null) return NotFound();
        return View(c);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Status,Total")] Order order)
    {
        if (!ModelState.IsValid)
            return View(order);

        var existingOrder = await _orderRepo.GetByIdAsync(id);
        if (existingOrder == null) return NotFound();

        existingOrder.Status = order.Status;
        existingOrder.Total = order.Total;

        await _orderRepo.UpdateAsync(existingOrder);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderRepo.GetOrderWithItemsAsync(id);
        if (order == null)
            return NotFound();

        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _orderRepo.DeleteAsync(id);
        return Ok();
    }
}