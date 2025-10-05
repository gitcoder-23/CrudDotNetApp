using System;
using CrudDotNetApp.CommonLayer.Model;

namespace CrudDotNetApp.RepositoryLayer
{
	public interface ICrudOperationRL
	{
        public Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request);

    }
}

