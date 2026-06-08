using System.Collections.Generic;
using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData;

[NonValidatingParameterBinding]
public class ODataUntypedActionParameters : Dictionary<string, object>
{
	public IEdmAction Action { get; private set; }

	public ODataUntypedActionParameters(IEdmAction action)
	{
		if (action == null)
		{
			throw Error.ArgumentNull("action");
		}
		Action = action;
	}
}
