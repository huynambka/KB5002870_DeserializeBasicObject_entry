using System.Collections.Generic;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Conventions;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class DynamicSegmentTemplate : ODataPathSegmentTemplate
{
	public DynamicPathSegment Segment { get; private set; }

	private string PropertyName { get; set; }

	private bool TreatPropertyNameAsParameterName { get; set; }

	public DynamicSegmentTemplate(DynamicPathSegment segment)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
		PropertyName = ((ODataPathSegment)segment).Identifier;
		TreatPropertyNameAsParameterName = false;
		if (RoutingConventionHelpers.IsRouteParameter(PropertyName))
		{
			PropertyName = PropertyName.Substring(1, PropertyName.Length - 2);
			TreatPropertyNameAsParameterName = true;
			if (string.IsNullOrEmpty(PropertyName))
			{
				throw new ODataException(Error.Format(SRResources.EmptyParameterAlias, PropertyName, ((ODataPathSegment)segment).Identifier));
			}
		}
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		DynamicPathSegment val = (DynamicPathSegment)(object)((pathSegment is DynamicPathSegment) ? pathSegment : null);
		if (val == null)
		{
			return false;
		}
		if (TreatPropertyNameAsParameterName)
		{
			values[PropertyName] = ((ODataPathSegment)val).Identifier;
			values["DF908045-6922-46A0-82F2-2F6E7F43D1B1_" + PropertyName] = new ODataParameterValue(((ODataPathSegment)val).Identifier, (IEdmTypeReference)(object)EdmLibHelpers.GetEdmPrimitiveTypeReferenceOrNull(typeof(string)));
			return true;
		}
		if (PropertyName == ((ODataPathSegment)val).Identifier)
		{
			return true;
		}
		return false;
	}
}
