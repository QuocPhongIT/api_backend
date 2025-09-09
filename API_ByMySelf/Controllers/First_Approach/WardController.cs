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
    public class WardController : ControllerBase
    {
        //First approach (way 1) about Repository Patten in Powerpoint file
        private readonly IRepository<Ward> _WardService;
        private readonly IMapper _mapper;
        public WardController(IRepository<Ward> WardService, IMapper mapper)
        {
            _WardService = WardService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WardDTO>> Get(int id)
        {
            var entity = await _WardService.GetAsync(id);
            if (entity != null)
            {
                var model = new WardDTO();
                _mapper.Map(entity, model);
                return Ok(model);
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<ActionResult<Ward>> GetFull(int id)
        {
            // Returns the Ward Entity with full information such as: Country, Province, District, Ward...
            return await _WardService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WardDTO>>> GetList()
        {
            var entityList = await _WardService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<WardDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WardDTO>>> Search(string txtSearch)
        {
            Expression<Func<Ward, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _WardService.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<WardDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ward>>> SearchFull(string txtSearch)
        {
            Expression<Func<Ward, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _WardService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _WardService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<WardDTO>> Create(WardDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _WardService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Ward();
            _mapper.Map(model, newModel);
            newModel.CreatedAt = DateTime.Now;
            if (await _WardService.CreateAsync(newModel) != null)
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<WardDTO>> Update(WardDTO model)
        {
            if (_WardService.CheckExists(model.Id))
            {
                var entity = new Ward();
                _mapper.Map(model, entity);
                if (await _WardService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }
    }
}
