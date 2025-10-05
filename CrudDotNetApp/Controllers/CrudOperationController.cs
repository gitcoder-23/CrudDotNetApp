using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CrudDotNetApp.CommonLayer.Model;
using CrudDotNetApp.ServiceLayer;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CrudOeration.Controllers
{
    [Route("api/[controller]")]
    public class CrudOperationController : ControllerBase
    {
        public readonly ICrudOperationSL _crudOperationSL;

        public CrudOperationController(ICrudOperationSL crudOperationSL)
        {
            _crudOperationSL = crudOperationSL;
        }



        // POST
        [HttpPost]
        public async Task<IActionResult> CreateRecord(CreateRecordRequest request)
        {
            CreateRecordResponse createRecordResponse = null;
            try
            {

                createRecordResponse = await _crudOperationSL.CreateRecord(request);


            }
            catch (Exception ex)
            {
                createRecordResponse.IsSuccess = false;
                createRecordResponse.Message = ex.Message;
            }
            return Ok(createRecordResponse);

        }
        //// GET: api/values
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET api/values/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/values
        //[HttpPost]
        //public void Post([FromBody]string value)
        //{
        //}

        //// PUT api/values/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody]string value)
        //{
        //}

        //// DELETE api/values/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}

