using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class RoleUserController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<RoleUser> _RoleUserRepository;
        private readonly IMapper _mapper;
        public RoleUserController(IGenericRepository<RoleUser> RoleUserRepository, IMapper mapper)
        {
            _RoleUserRepository = RoleUserRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<RoleUserDTO>> Get(int id)
        {
            var entity = await _RoleUserRepository.GetAsync(id);
            if (entity != null)
            {
                var dto = new RoleUserDTO();
                _mapper.Map(entity, dto);
                return Ok(dto);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<RoleUser>> GetFull(int id)
        {
            return await _RoleUserRepository.GetAsync(id);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleUserDTO>>> GetList()
        {
            var entityList = await _RoleUserRepository.GetListAsync();
            if (entityList != null)
            {
                var dtoList = new List<RoleUserDTO>();                
                _mapper.Map(entityList, dtoList);
                return Ok(dtoList);
            }                
            else
                return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoleUserDTO>>> Search(string txtSearch)
        {
            // Tạo biểu thức tìm kiếm phù hợp với các thuộc tính hiện tại của RoleUser
            Expression<Func<RoleUser, bool>> filter;

            // Tìm kiếm theo Id, CreatedBy, UpdatedBy, hoặc Status nếu txtSearch không rỗng
            filter = a => a.Status != -1 &&
                          (a.Id.ToString().Contains(txtSearch) ||
                           a.CreatedBy.ToString().Contains(txtSearch) ||
                           a.UpdatedBy.ToString().Contains(txtSearch) ||
                           a.Status.ToString().Contains(txtSearch));

            // Thực hiện tìm kiếm trong repository
            var entityList = await _RoleUserRepository.SearchAsync(filter);

            if (entityList != null && entityList.Any())
            {
                // Ánh xạ entityList sang danh sách DTO
                var dtoList = new List<RoleUserDTO>();
                _mapper.Map(entityList, dtoList);

                return Ok(dtoList);
            }
            else
            {
                return NoContent();
            }
        }


        [HttpDelete]
        public ActionResult Delete(int id)
        {            
            var entity = _RoleUserRepository.GetAsync(id);
            if (entity != null)
            {
                var result = _RoleUserRepository.Delete(entity.Result);
                if (result > 0 )
                    return Ok("Record is deleted");
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<RoleUserDTO>> Create(RoleUserDTO model)
        {            
            Expression<Func<RoleUser, int>> filter = (x => x.Id);            
            // Get Max Id in table of Database --> set for model + 1
            model.Id = await _RoleUserRepository.MaxIdAsync(filter) + 1;

            //Mapp data model --> newModel
            var newModel = new RoleUser();
            //newModel. = DateTime.Now;
            _mapper.Map(model, newModel);

            if ( await _RoleUserRepository.CreateAsync(newModel) != null)            
                return Ok(model);
            else
                return NoContent();
        }

        [HttpPut]
        public async Task<ActionResult<RoleUserDTO>> Update(RoleUserDTO model)
        {
            var entity = await _RoleUserRepository.GetAsync(model.Id);       
            if (entity != null)
            {
                _mapper.Map(model, entity);
                if (await _RoleUserRepository.UpdateAsync(entity) != null)
                    return Ok(model);
            }                        
            return NotFound();
        }
    }

}
