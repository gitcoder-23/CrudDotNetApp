using System;
namespace CrudDotNetApp.CommonLayer.Model
{
    public class CreateRecordRequest
    {
        public required string UserName { get; set; }
        public int Age { get; set; }

        //public CreateRecordRequest()
        //{
        //}
    }
    public class CreateRecordResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }


        //public CreateRecordResponse()
        //{
        //}
    }
}

