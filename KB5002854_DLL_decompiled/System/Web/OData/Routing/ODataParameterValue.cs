using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Routing;

internal class ODataParameterValue
{
	public const string ParameterValuePrefix = "DF908045-6922-46A0-82F2-2F6E7F43D1B1_";

	public IEdmTypeReference EdmType { get; private set; }

	public object Value { get; private set; }

	public ODataParameterValue(object paramValue, IEdmTypeReference paramType)
	{
		if (paramType == null)
		{
			throw Error.ArgumentNull("paramType");
		}
		Value = paramValue;
		EdmType = paramType;
	}
}
