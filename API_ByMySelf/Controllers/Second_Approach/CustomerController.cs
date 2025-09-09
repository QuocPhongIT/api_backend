using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class CustomerController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<Customer> _CustomerRepository;
        private readonly IMapper _mapper;
        public CustomerController(IGenericRepository<Customer> CustomerRepository, IMapper mapper)
        {
            _CustomerRepository = CustomerRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerDTO>> Get(int id)
        {
            var entity = await _CustomerRepository.GetAsync(id);
            if (entity != null)
            {
                var dto = new CustomerDTO();
                _mapper.Map(entity, dto);
                return Ok(dto);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<Customer>> GetFull(int id)
        {
            return await _CustomerRepository.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetList()
        {
            var entityList = await _CustomerRepository.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<CustomerDTO>();                
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> Search(string txtSearch)
        {
            Expression<Func<Customer, bool>> filter;
            filter = a => a.Status != -1 && (a.Code!.Contains(txtSearch) || a.ContactName!.Contains(txtSearch) || a.ContactTitle!.Contains(txtSearch) || a.Phone!.Contains(txtSearch) || a.CompanyName!.Contains(txtSearch));
            var entityList = await _CustomerRepository.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<CustomerDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            else
                return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {            
            var entity = _CustomerRepository.GetAsync(id);
            if (entity != null)
            {
                var result = _CustomerRepository.Delete(entity.Result);
                if (result > 0 )
                    return Ok("Record is deleted");
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create(CustomerDTO model)
        {            
            Expression<Func<Customer, int>> filter = (x => x.Id);            
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _CustomerRepository.MaxIdAsync(filter) + 1;

            //Mapp data model --> newModel
            var newModel = new Customer();
            //newModel. = DateTime.Now;
            _mapper.Map(model, newModel);

            if ( await _CustomerRepository.CreateAsync(newModel) != null)            
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<CustomerDTO>> Update(CustomerDTO model)
        {
            var entity = await _CustomerRepository.GetAsync(model.Id);       
            if (entity != null)
            {
                _mapper.Map(model, entity);
                if (await _CustomerRepository.UpdateAsync(entity) != null)
                    return Ok(model);
            }                        
            return NotFound();
        }
    }

}
