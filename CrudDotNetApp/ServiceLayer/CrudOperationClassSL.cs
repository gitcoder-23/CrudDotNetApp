using System;
using CrudDotNetApp.CommonLayer.Model;
using CrudDotNetApp.RepositoryLayer;

namespace CrudDotNetApp.ServiceLayer
{
	public class CrudOperationClassSL: ICrudOperationSL
	{
		//public CrudOperationClassSL()
		//{
		//}
        // Dependency Injection
        public readonly ICrudOperationRL _crudOperationRL;

        // Constructure Dependancy Injuction

        public CrudOperationClassSL(ICrudOperationRL crudOperationRL)
        {
            _crudOperationRL = crudOperationRL;
        }

        public async Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request)
        {
            return await _crudOperationRL.CreateRecord(request);
            //throw new NotImplementedException();
        }
    }
}

