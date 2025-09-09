using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using System.Linq.Expressions;
using _1721031008_BT1_4.Repositories;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.DTO;

namespace APIGenericRepository.Controllers
{
    [Route("[controller]/[action]"), ApiController]    
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _OrderService;
        private readonly IMapper _mapper;

        public OrderController(IOrderService OrderService, IMapper mapper)
        {
            _OrderService = OrderService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<Order>> Get(int id)
        {
            return await _OrderService.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<Order>> GetFull(int id)
        {
            return await _OrderService.GetAsync(id,false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetList()
        {
            var entityList = await _OrderService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<OrderDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> Search(string txtSearch)
        {
            Expression<Func<Order, bool>> filter;
            filter = a => a.Status != -1 && a.CustomerId.ToString()!.Contains(txtSearch);
            var entityList = await _OrderService.SearchAsync(filter,true);            
            if (entityList != null)
            {
                var dtoList = new List<OrderDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> SearchFull(string txtSearch)
        {
            Expression<Func<Order, bool>> filter;
            filter = a => a.Status != -1 && a.CustomerId.ToString()!.Contains(txtSearch);
            var entityList = await _OrderService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(OrderDTO model)
        {            
            if (_OrderService.CheckExists(model.Id))
            {
                var entity = new Order();
                _mapper.Map(model, entity);
                if (await _OrderService.UpdateAsync(entity) != null)
                    return Ok(model);
            }            
            return NotFound();
        }
        
        [HttpPost]
        public async Task<ActionResult<OrderDTO>> Create(OrderDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _OrderService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Order();
            _mapper.Map(model, newModel);
            if (await _OrderService.CreateAsync(newModel) != null)
                return Ok(model); 
            
            return NoContent();
        }
        
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _OrderService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        
    }
}
