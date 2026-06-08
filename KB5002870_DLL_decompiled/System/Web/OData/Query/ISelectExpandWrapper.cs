using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace System.Web.OData.Query;

public interface ISelectExpandWrapper
{
	IDictionary<string, object> ToDictionary();

	IDictionary<string, object> ToDictionary(Func<IEdmModel, IEdmStructuredType, IPropertyMapper> propertyMapperProvider);
}
