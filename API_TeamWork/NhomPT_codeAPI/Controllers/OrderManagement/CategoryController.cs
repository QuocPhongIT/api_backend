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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _CategoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService CategoryService, IMapper mapper)
        {
            _CategoryService = CategoryService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<Category>> Get(int id)
        {
            return await _CategoryService.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<Category>> GetFull(int id)
        {
            return await _CategoryService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetList()
        {
            var entityList = await _CategoryService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<CategoryDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> Search(string txtSearch)
        {
            Expression<Func<Category, bool>> filter;
            filter = a => a.Status != -1 && a.Categoryname!.Contains(txtSearch);
            var entityList = await _CategoryService.SearchAsync(filter, true);
            if (entityList != null)
            {
                var dtoList = new List<CategoryDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> SearchFull(string txtSearch)
        {
            Expression<Func<Category, bool>> filter;
            filter = a => a.Status != -1 && a.Categoryname!.Contains(txtSearch);
            var entityList = await _CategoryService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(CategoryDTO model)
        {
            if (_CategoryService.CheckExists(model.Id))
            {
                var entity = new Category();
                _mapper.Map(model, entity);
                if (await _CategoryService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> Create(CategoryDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _CategoryService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Category();
            _mapper.Map(model, newModel);
            if (await _CategoryService.CreateAsync(newModel) != null)
                return Ok(model);

            return NoContent();
        }
        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetProductsByCategoryId(int id)
        {
            var products = await _CategoryService.GetProductsByCategoryIdAsync(id);
            return Ok(products);
        }
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _CategoryService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }


    }
}
