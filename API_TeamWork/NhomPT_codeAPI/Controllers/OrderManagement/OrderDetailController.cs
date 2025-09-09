using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.Models;
using AutoMapper;
using NhomPT_codeAPI.DTO;
using System.Linq.Expressions;
using NhomPT_codeAPI.Repositories.OrderManagement;

namespace NhomPT_codeAPI.Controllers.OrderManagement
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
            // Define the filter expression based on the provided search text
            Expression<Func<OrderDetail, bool>> filter = a =>
                a.ProductId.ToString().Contains(txtSearch);

            // Call the service method to retrieve filtered OrderDetail entities
            var entityList = await _OrderDetailService.SearchAsync(filter, true);

            // Check if any entities were returned and map them to DTOs
            if (entityList.Any())
            {
                var dtoList = _mapper.Map<IEnumerable<OrderDetailDTO>>(entityList);
                return Ok(dtoList);
            }

            // Return NoContent if no entities match the search criteria
            return NoContent();
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDetail>>> SearchFull(string txtSearch)
        {
            // Define the filter expression based on the provided search text
            Expression<Func<OrderDetail, bool>> filter = a =>
                a.ProductId.ToString().Contains(txtSearch);

            // Call the service method to retrieve the full OrderDetail entities without mapping to DTOs
            var entityList = await _OrderDetailService.SearchAsync(filter, false);

            // Return the list of OrderDetail entities if any match the filter, otherwise return NoContent
            if (entityList.Any())
            {
                return Ok(entityList);
            }
            return NoContent();
        }


        [HttpPut]
        public async Task<IActionResult> Update(OrderDetailDTO model)
        {
            if (_OrderDetailService.CheckExists(model.ProductId))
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
            model.ProductId = await _OrderDetailService.MaxIdAsync(model.ProductId) + 1;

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
