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
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _SupplierService;
        private readonly IMapper _mapper;

        public SupplierController(ISupplierService SupplierService, IMapper mapper)
        {
            _SupplierService = SupplierService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            return await _SupplierService.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<Supplier>> GetFull(int id)
        {
            return await _SupplierService.GetAsync(id,false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDTO>>> GetList()
        {
            var entityList = await _SupplierService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<SupplierDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplierDTO>>> Search(string txtSearch)
        {
            Expression<Func<Supplier, bool>> filter;
            filter = a => a.Status != -1 && a.CompanyName!.Contains(txtSearch);
            var entityList = await _SupplierService.SearchAsync(filter,true);            
            if (entityList != null)
            {
                var dtoList = new List<SupplierDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> SearchFull(string txtSearch)
        {
            Expression<Func<Supplier, bool>> filter;
            filter = a => a.Status != -1 && a.CompanyName!.Contains(txtSearch);
            var entityList = await _SupplierService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(SupplierDTO model)
        {            
            if (_SupplierService.CheckExists(model.Id))
            {
                var entity = new Supplier();
                _mapper.Map(model, entity);
                if (await _SupplierService.UpdateAsync(entity) != null)
                    return Ok(model);
            }            
            return NotFound();
        }
        
        [HttpPost]
        public async Task<ActionResult<SupplierDTO>> Create(SupplierDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _SupplierService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Supplier();
            _mapper.Map(model, newModel);
            if (await _SupplierService.CreateAsync(newModel) != null)
                return Ok(model); 
            
            return NoContent();
        }
        
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _SupplierService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        
    }
}
