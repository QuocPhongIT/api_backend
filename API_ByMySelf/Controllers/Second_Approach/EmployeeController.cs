using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class EmployeeController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<Employee> _EmployeeRepository;
        private readonly IMapper _mapper;
        public EmployeeController(IGenericRepository<Employee> EmployeeRepository, IMapper mapper)
        {
            _EmployeeRepository = EmployeeRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<EmployeeDTO>> Get(int id)
        {
            var entity = await _EmployeeRepository.GetAsync(id);
            if (entity != null)
            {
                var dto = new EmployeeDTO();
                _mapper.Map(entity, dto);
                return Ok(dto);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<Employee>> GetFull(int id)
        {
            return await _EmployeeRepository.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetList()
        {
            var entityList = await _EmployeeRepository.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<EmployeeDTO>();                
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> Search(string txtSearch)
        {
            Expression<Func<Employee, bool>> filter;
            filter = a => a.Status != -1 && (a.FirstName!.Contains(txtSearch) || a.Phone!.Contains(txtSearch) || a.LastName!.Contains(txtSearch));
            var entityList = await _EmployeeRepository.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<EmployeeDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            else
                return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {            
            var entity = _EmployeeRepository.GetAsync(id);
            if (entity != null)
            {
                var result = _EmployeeRepository.Delete(entity.Result);
                if (result > 0 )
                    return Ok("Record is deleted");
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDTO>> Create(EmployeeDTO model)
        {            
            Expression<Func<Employee, int>> filter = (x => x.Id);            
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _EmployeeRepository.MaxIdAsync(filter) + 1;

            //Mapp data model --> newModel
            var newModel = new Employee();
            //newModel.CreatedAt = DateTime.Now;
            _mapper.Map(model, newModel);

            if ( await _EmployeeRepository.CreateAsync(newModel) != null)            
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<EmployeeDTO>> Update(EmployeeDTO model)
        {
            var entity = await _EmployeeRepository.GetAsync(model.Id);       
            if (entity != null)
            {
                _mapper.Map(model, entity);
                if (await _EmployeeRepository.UpdateAsync(entity) != null)
                    return Ok(model);
            }                        
            return NotFound();
        }
    }

}
