using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class RoleController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<Role> _RoleRepository;
        private readonly IMapper _mapper;
        public RoleController(IGenericRepository<Role> RoleRepository, IMapper mapper)
        {
            _RoleRepository = RoleRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<RoleDTO>> Get(int id)
        {
            var entity = await _RoleRepository.GetAsync(id);
            if (entity != null)
            {
                var dto = new RoleDTO();
                _mapper.Map(entity, dto);
                return Ok(dto);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<Role>> GetFull(int id)
        {
            return await _RoleRepository.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> GetList()
        {
            var entityList = await _RoleRepository.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<RoleDTO>();                
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleDTO>>> Search(string txtSearch)
        {
            Expression<Func<Role, bool>> filter;
            filter = a => a.Status != -1 && (a.Name!.Contains(txtSearch) || a.Notes!.Contains(txtSearch));
            var entityList = await _RoleRepository.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<RoleDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            else
                return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {            
            var entity = _RoleRepository.GetAsync(id);
            if (entity != null)
            {
                var result = _RoleRepository.Delete(entity.Result);
                if (result > 0 )
                    return Ok("Record is deleted");
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<RoleDTO>> Create(RoleDTO model)
        {            
            Expression<Func<Role, int>> filter = (x => x.Id);            
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _RoleRepository.MaxIdAsync(filter) + 1;

            //Mapp data model --> newModel
            var newModel = new Role();
            //newModel. = DateTime.Now;
            _mapper.Map(model, newModel);

            if ( await _RoleRepository.CreateAsync(newModel) != null)            
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<RoleDTO>> Update(RoleDTO model)
        {
            var entity = await _RoleRepository.GetAsync(model.Id);       
            if (entity != null)
            {
                _mapper.Map(model, entity);
                if (await _RoleRepository.UpdateAsync(entity) != null)
                    return Ok(model);
            }                        
            return NotFound();
        }
    }

}
