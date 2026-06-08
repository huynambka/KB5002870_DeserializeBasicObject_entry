using System;
using System.Collections.Generic;
using Microsoft.Azure.CosmosDB.Table;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public class AzureTableAccessInfo<T> where T : ITableEntity, new()
{
	public Exception ExceptionObj { get; set; }

	public List<T> EntityList { get; set; }
}
