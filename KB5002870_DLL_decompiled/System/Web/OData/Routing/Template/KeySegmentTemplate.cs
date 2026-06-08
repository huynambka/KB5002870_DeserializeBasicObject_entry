using System.Collections.Generic;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Conventions;
using Microsoft.OData;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Template;

public class KeySegmentTemplate : ODataPathSegmentTemplate
{
	public KeySegment Segment { get; set; }

	public IDictionary<string, string> ParameterMappings { get; private set; }

	public KeySegmentTemplate(KeySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		Segment = segment;
		ParameterMappings = BuildKeyMappings(segment.Keys);
	}

	public override bool TryMatch(ODataPathSegment pathSegment, IDictionary<string, object> values)
	{
		return ((KeySegment)(object)((pathSegment is KeySegment) ? pathSegment : null))?.TryMatch(ParameterMappings, values) ?? false;
	}

	internal static IDictionary<string, string> BuildKeyMappings(IEnumerable<KeyValuePair<string, object>> keys)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (KeyValuePair<string, object> key in keys)
		{
			object value = key.Value;
			UriTemplateExpression val = (UriTemplateExpression)((value is UriTemplateExpression) ? value : null);
			string text = ((val == null) ? (key.Value as string) : val.LiteralText.Trim());
			if (text == null || !RoutingConventionHelpers.IsRouteParameter(text))
			{
				throw new ODataException(Error.Format(SRResources.KeyTemplateMustBeInCurlyBraces, key.Value, key.Key));
			}
			text = text.Substring(1, text.Length - 2);
			if (string.IsNullOrEmpty(text))
			{
				throw new ODataException(Error.Format(SRResources.EmptyKeyTemplate, key.Value, key.Key));
			}
			dictionary[key.Key] = text;
		}
		return dictionary;
	}
}
