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
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailService _OrderDetailService;
        private readonly IMapper _mapper;

        public OrderDetailController(IOrderDetailService OrderDetailService, IMapper mapper)
        {
            _OrderDetailService = OrderDetailService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<OrderDetail>> Get(int orderId, int productId)
        {
            return await _OrderDetailService.GetAsync(orderId, productId);
        }

        [HttpGet]
        public async Task<ActionResult<OrderDetail>> GetFull(int orderId, int productId)
        {
            return await _OrderDetailService.GetAsync(orderId, productId, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetailDTO>>> GetList()
        {
            var entityList = await _OrderDetailService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<OrderDetailDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetailDTO>>> Search(string txtSearch)
        {
            Expression<Func<OrderDetail, bool>> filter;
            filter = a => a.Status != -1 && a.ProductId.ToString()!.Contains(txtSearch);
            var entityList = await _OrderDetailService.SearchAsync(filter,true);            
            if (entityList != null)
            {
                var dtoList = new List<OrderDetailDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetail>>> SearchFull(string txtSearch)
        {
            Expression<Func<OrderDetail, bool>> filter;
            filter = a => a.Status != -1 && a.ProductId.ToString()!.Contains(txtSearch);
            var entityList = await _OrderDetailService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(OrderDetailDTO model)
        {            
            if (_OrderDetailService.CheckExists(model.Id.Value))
            {
                var entity = new OrderDetail();
                _mapper.Map(model, entity);
                if (await _OrderDetailService.UpdateAsync(entity) != null)
                    return Ok(model);
            }            
            return NotFound();
        }
        
        [HttpPost]
        public async Task<ActionResult<OrderDetailDTO>> Create(OrderDetailDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _OrderDetailService.MaxIdAsync(model.Id.Value) + 1;

            //Mapp data model --> newModel
            var newModel = new OrderDetail();
            _mapper.Map(model, newModel);
            if (await _OrderDetailService.CreateAsync(newModel) != null)
                return Ok(model); 
            
            return NoContent();
        }
        
        [HttpDelete]
        public ActionResult Delete(int orderId, int productId)
        {
            var result = _OrderDetailService.Delete(orderId, productId);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        
    }
}
