using System;
using CrudDotNetApp.CommonLayer.Model;

namespace CrudDotNetApp.ServiceLayer
{
	public interface ICrudOperationSL
	{
		public Task<CreateRecordResponse> CreateRecord(CreateRecordRequest request);
	}
}

