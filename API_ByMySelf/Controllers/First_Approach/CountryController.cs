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
    public class CountryController : ControllerBase
    {
        //First approach (way 1) about Repository Patten in Powerpoint file
        private readonly IRepository<Country> _CountryService;
        private readonly IMapper _mapper;
        public CountryController(IRepository<Country> CountryService, IMapper mapper)
        {
            _CountryService = CountryService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CountryDTO>> Get(int id)
        {
            var entity = await _CountryService.GetAsync(id);
            if (entity != null)
            {
                var model = new CountryDTO();
                _mapper.Map(entity, model);
                return Ok(model);
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<ActionResult<Country>> GetFull(int id)
        {
            // Returns the Country Entity with full information such as: Country, Province, District, Ward...
            return await _CountryService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDTO>>> GetList()
        {
            var entityList = await _CountryService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<CountryDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryDTO>>> Search(string txtSearch)
        {
            Expression<Func<Country, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _CountryService.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<CountryDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> SearchFull(string txtSearch)
        {
            Expression<Func<Country, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _CountryService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _CountryService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<CountryDTO>> Create(CountryDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _CountryService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Country();
            _mapper.Map(model, newModel);
            newModel.CreatedAt = DateTime.Now;
            if (await _CountryService.CreateAsync(newModel) != null)
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<CountryDTO>> Update(CountryDTO model)
        {
            if (_CountryService.CheckExists(model.Id))
            {
                var entity = new Country();
                _mapper.Map(model, entity);
                if (await _CountryService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }
    }
}
