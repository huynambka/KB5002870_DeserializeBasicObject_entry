using System.Collections.Generic;
using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Conventions;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class PathTemplateSegmentTemplate : ODataPathSegmentTemplate
{
	public string PropertyName { get; private set; }

	public string SegmentName { get; private set; }

	private bool TreatPropertyNameAsParameterName { get; set; }

	public PathTemplateSegment TemplateSegment { get; private set; }

	public PathTemplateSegmentTemplate(PathTemplateSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		TemplateSegment = segment;
		SegmentName = segment.TranslatePathTemplateSegment(out var value);
		PropertyName = value;
		TreatPropertyNameAsParameterName = false;
		if (RoutingConventionHelpers.IsRouteParameter(PropertyName))
		{
			PropertyName = PropertyName.Substring(1, PropertyName.Length - 2);
			TreatPropertyNameAsParameterName = true;
			if (string.IsNullOrEmpty(PropertyName))
			{
				Error.Format(SRResources.EmptyParameterAlias, PropertyName, segment.LiteralText);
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
