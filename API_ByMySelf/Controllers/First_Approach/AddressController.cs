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
    public class AddressController : ControllerBase
    {
        //First approach (way 1) about Repository Patten in Powerpoint file
        private readonly IRepository<Address> _addressService;
        private readonly IMapper _mapper;
        public AddressController(IRepository<Address> addressService, IMapper mapper)
        {
            _addressService = addressService;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AddressDTO>> Get(int id)
        {
            var entity = await _addressService.GetAsync(id);
            if (entity != null)
            {
                var model = new AddressDTO();
                _mapper.Map(entity, model);
                return Ok(model);
            }
            return NotFound();
        }

        [HttpGet]
        public async Task<ActionResult<Address>> GetFull(int id)
        {
            // Returns the Address Entity with full information such as: Country, Province, District, Ward...
            return await _addressService.GetAsync(id, false);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AddressDTO>>> GetList()
        {
            var entityList = await _addressService.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<AddressDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AddressDTO>>> Search(string txtSearch)
        {
            Expression<Func<Address, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.AddressText!.Contains(txtSearch);
            var entityList = await _addressService.SearchAsync(filter);
            if (entityList != null)
            {
                var dtoList = new List<AddressDTO>();
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Address>>> SearchFull(string txtSearch)
        {
            Expression<Func<Address, bool>> filter;
            // Create condition for Filter
            filter = a => a.Status != -1 && a.AddressText!.Contains(txtSearch);
            var entityList = await _addressService.SearchAsync(filter, false);
            if (entityList != null)
            {
                return Ok(entityList);
            }
            return NoContent();
        }

        [HttpDelete]
        public ActionResult Delete(int id)
        {
            var result = _addressService.Delete(id);
            if (result == 1)
            {
                return Ok(new { success = true, message = "Record is deleted." });
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<AddressDTO>> Create(AddressDTO model)
        {
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _addressService.MaxIdAsync(model.Id) + 1;

            //Mapp data model --> newModel
            var newModel = new Address();
            _mapper.Map(model, newModel);
            newModel.CreatedAt = DateTime.Now;
            if (await _addressService.CreateAsync(newModel) != null)
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<AddressDTO>> Update(AddressDTO model)
        {
            if (_addressService.CheckExists(model.Id))
            {
                var entity = new Address();
                _mapper.Map(model, entity);
                if (await _addressService.UpdateAsync(entity) != null)
                    return Ok(model);
            }
            return NotFound();
        }
    }
}
