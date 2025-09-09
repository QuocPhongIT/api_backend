using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

//First approach (way 1) about Repository Patten in Powerpoint file

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class DistrictController : ControllerBase
    {
        //First approach (way 1) about Repository Patten in Powerpoint file
        private readonly IRepository<District> _DistrictService;
        private readonly IMapper _mapper;
        public DistrictController(IRepository<District> DistrictService, IMapper mapper)
        {
            _DistrictService = DistrictService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DistrictDTO>> Get(int id)
        {
            var entity = await _DistrictService.GetAsync(id);
            if (entity != null)
            {
                var model = new DistrictDTO();
                _mapper.Map(entity, model);
                return Ok(model);
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<ActionResult<District>> GetFull(int id)
        {
            // Returns the District Entity with full information such as: Country, Province, District, Ward...
            return await _DistrictService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistrictDTO>>> GetList()
        {
            var entityList = await _DistrictService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<DistrictDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistrictDTO>>> Search(string txtSearch)
        {
            Expression<Func<District, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _DistrictService.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<DistrictDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<District>>> SearchFull(string txtSearch)
        {
            Expression<Func<District, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _DistrictService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _DistrictService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<DistrictDTO>> Create(DistrictDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _DistrictService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new District();
            _mapper.Map(model, newModel);
            newModel.CreatedAt = DateTime.Now;
            if (await _DistrictService.CreateAsync(newModel) != null)
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<DistrictDTO>> Update(DistrictDTO model)
        {
            if (_DistrictService.CheckExists(model.Id))
            {
                var entity = new District();
                _mapper.Map(model, entity);
                if (await _DistrictService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }
    }
}
