using System;
using System.ServiceModel;
using Microsoft.Ceres.SearchCore.Services.Schema;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

[ServiceContract]
public interface ISchemaService
{
	[OperationContract]
	PropertyInformation GetPropertyInformation(string PropertyName, Guid SearchServiceApplicationId);

	[OperationContract]
	ISchemaCatalogLookup GetSchemaLookup();
}
