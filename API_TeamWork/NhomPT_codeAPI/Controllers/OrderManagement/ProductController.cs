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
using Microsoft.AspNetCore.Authorization;
using NhomPT_codeAPI.Repositories.OrderManagement;

namespace NhomPT_codeAPI.Controllers.OrderManagement
{

    [Route("[controller]/[action]"), ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        // Chỉ cho phép Admin truy cập
        public async Task<ActionResult<Product>> Get(int id)
        {
            return await _productService.GetAsync(id);
        }

        //[HttpGet]
        //public async Task<ActionResult<Product>> GetFull(int id)
        //{
        //    return await _productService.GetAsync(id,false);
        //}
        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetList()
        {
            var entityList = await _productService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<ProductDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> Search(string txtSearch)
        {
            Expression<Func<Product, bool>> filter;
            filter = a => a.Status != -1 && a.Productname!.Contains(txtSearch);
            var entityList = await _productService.SearchAsync(filter, true);
            if (entityList != null)
            {
                var dtoList = new List<ProductDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> SearchFull(string txtSearch)
        {
            Expression<Func<Product, bool>> filter;
            filter = a => a.Status != -1 && a.Productname!.Contains(txtSearch);
            var entityList = await _productService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(ProductDTO model)
        {
            if (_productService.CheckExists(model.Id))
            {
                var entity = new Product();
                _mapper.Map(model, entity);
                if (await _productService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }


        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Create(ProductDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _productService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Product();
            _mapper.Map(model, newModel);
            if (await _productService.CreateAsync(newModel) != null)
                return Ok(model);

            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _productService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }


    }
}
