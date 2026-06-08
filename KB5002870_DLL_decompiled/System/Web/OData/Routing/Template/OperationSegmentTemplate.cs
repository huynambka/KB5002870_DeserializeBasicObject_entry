using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Routing.Conventions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class OperationSegmentTemplate : ODataPathSegmentTemplate
{
	public OperationSegment Segment { get; private set; }

	public IDictionary<string, string> ParameterMappings { get; private set; }

	public OperationSegmentTemplate(OperationSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
		IEdmOperation val = Segment.Operations.First();
		if (ExtensionMethods.IsFunction(val))
		{
			ParameterMappings = RoutingConventionHelpers.BuildParameterMappings(segment.Parameters, ExtensionMethods.FullName((IEdmSchemaElement)(object)val));
		}
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		OperationSegment val = (OperationSegment)(object)((pathSegment is OperationSegment) ? pathSegment : null);
		if (val == null)
		{
			return false;
		}
		IEdmOperation val2 = Segment.Operations.First();
		IEdmOperation val3 = val.Operations.First();
		if (ExtensionMethods.IsAction(val2) && ExtensionMethods.IsAction(val3))
		{
			return val2 == val3;
		}
		if (ExtensionMethods.IsFunction(val2) && ExtensionMethods.IsFunction(val3))
		{
			if (ExtensionMethods.FullName((IEdmSchemaElement)(object)val2) != ExtensionMethods.FullName((IEdmSchemaElement)(object)val3))
			{
				return false;
			}
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (OperationSegmentParameter parameter in val.Parameters)
			{
				object parameterValue = val.GetParameterValue(parameter.Name);
				dictionary[parameter.Name] = parameterValue;
			}
			if (RoutingConventionHelpers.TryMatch(ParameterMappings, dictionary, values))
			{
				foreach (OperationSegmentParameter parameter2 in val.Parameters)
				{
					string name = parameter2.Name;
					object paramValue = dictionary[name];
					RoutingConventionHelpers.AddFunctionParameters((IEdmFunction)val3, name, paramValue, values, values, ParameterMappings);
				}
				return true;
			}
		}
		return false;
	}
}
