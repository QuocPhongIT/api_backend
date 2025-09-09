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
    public class ProvinceController : ControllerBase
    {
        //First approach (way 1) about Repository Patten in Powerpoint file
        private readonly IRepository<Province> _ProvinceService;
        private readonly IMapper _mapper;
        public ProvinceController(IRepository<Province> ProvinceService, IMapper mapper)
        {
            _ProvinceService = ProvinceService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProvinceDTO>> Get(int id)
        {
            var entity = await _ProvinceService.GetAsync(id);
            if (entity != null)
            {
                var model = new ProvinceDTO();
                _mapper.Map(entity, model);
                return Ok(model);
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<ActionResult<Province>> GetFull(int id)
        {
            // Returns the Province Entity with full information such as: Country, Province, Province, Ward...
            return await _ProvinceService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProvinceDTO>>> GetList()
        {
            var entityList = await _ProvinceService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<ProvinceDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProvinceDTO>>> Search(string txtSearch)
        {
            Expression<Func<Province, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _ProvinceService.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<ProvinceDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Province>>> SearchFull(string txtSearch)
        {
            Expression<Func<Province, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.Name!.Contains(txtSearch);
            var entityList = await _ProvinceService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _ProvinceService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<ProvinceDTO>> Create(ProvinceDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _ProvinceService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Province();
            _mapper.Map(model, newModel);
            newModel.CreatedAt = DateTime.Now;
            if (await _ProvinceService.CreateAsync(newModel) != null)
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<ProvinceDTO>> Update(ProvinceDTO model)
        {
            if (_ProvinceService.CheckExists(model.Id))
            {
                var entity = new Province();
                _mapper.Map(model, entity);
                if (await _ProvinceService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }
    }
}
