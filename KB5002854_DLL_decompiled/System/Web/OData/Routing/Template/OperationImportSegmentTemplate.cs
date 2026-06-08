using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Routing.Conventions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class OperationImportSegmentTemplate : ODataPathSegmentTemplate
{
	public OperationImportSegment Segment { get; private set; }

	public IDictionary<string, string> ParameterMappings { get; private set; }

	public OperationImportSegmentTemplate(OperationImportSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
		IEdmOperationImport val = Segment.OperationImports.First();
		if (ExtensionMethods.IsFunctionImport(val))
		{
			ParameterMappings = RoutingConventionHelpers.BuildParameterMappings(segment.Parameters, ((IEdmNamedElement)val).Name);
		}
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		OperationImportSegment val = (OperationImportSegment)(object)((pathSegment is OperationImportSegment) ? pathSegment : null);
		if (val == null)
		{
			return false;
		}
		IEdmOperationImport val2 = Segment.OperationImports.First();
		IEdmOperationImport val3 = val.OperationImports.First();
		if (ExtensionMethods.IsActionImport(val2) && ExtensionMethods.IsActionImport(val3))
		{
			return val2 == val3;
		}
		if (ExtensionMethods.IsFunctionImport(val2) && ExtensionMethods.IsFunctionImport(val3))
		{
			if (((IEdmNamedElement)val2).Name != ((IEdmNamedElement)val3).Name)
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
					RoutingConventionHelpers.AddFunctionParameters((IEdmFunction)val3.Operation, name, paramValue, values, values, ParameterMappings);
				}
				return true;
			}
		}
		return false;
	}
}
