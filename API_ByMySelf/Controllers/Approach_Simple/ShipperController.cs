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
    public class ShipperController : ControllerBase
    {
        private readonly IShipperService _ShipperService;
        private readonly IMapper _mapper;

        public ShipperController(IShipperService ShipperService, IMapper mapper)
        {
            _ShipperService = ShipperService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<Shipper>> Get(int id)
        {
            return await _ShipperService.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<Shipper>> GetFull(int id)
        {
            return await _ShipperService.GetAsync(id,false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipperDTO>>> GetList()
        {
            var entityList = await _ShipperService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<ShipperDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShipperDTO>>> Search(string txtSearch)
        {
            Expression<Func<Shipper, bool>> filter;
            filter = a => a.Status != -1 && a.CompanyName!.Contains(txtSearch);
            var entityList = await _ShipperService.SearchAsync(filter,true);            
            if (entityList != null)
            {
                var dtoList = new List<ShipperDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }            
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Shipper>>> SearchFull(string txtSearch)
        {
            Expression<Func<Shipper, bool>> filter;
            filter = a => a.Status != -1 && a.CompanyName!.Contains(txtSearch);
            var entityList = await _ShipperService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> Update(ShipperDTO model)
        {            
            if (_ShipperService.CheckExists(model.Id))
            {
                var entity = new Shipper();
                _mapper.Map(model, entity);
                if (await _ShipperService.UpdateAsync(entity) != null)
                    return Ok(model);
            }            
            return NotFound();
        }
        
        [HttpPost]
        public async Task<ActionResult<ShipperDTO>> Create(ShipperDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _ShipperService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Shipper();
            _mapper.Map(model, newModel);
            if (await _ShipperService.CreateAsync(newModel) != null)
                return Ok(model); 
            
            return NoContent();
        }
        
        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _ShipperService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        
    }
}
