using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class PathSegmentToResourcePathTranslator : PathSegmentTranslator<string>
{
	private KeySerializer KeySerializer;

	public PathSegmentToResourcePathTranslator(ODataUrlKeyDelimiter odataUrlKeyDelimiter)
	{
		KeySerializer = KeySerializer.Create(odataUrlKeyDelimiter.EnableKeyAsSegment);
	}

	public override string Translate(TypeSegment segment)
	{
		IEdmType val = segment.EdmType;
		IEdmCollectionType val2 = (IEdmCollectionType)(object)((val is IEdmCollectionType) ? val : null);
		if (val2 != null)
		{
			val = val2.ElementType.Definition;
		}
		return "/" + ExtensionMethods.FullTypeName(val);
	}

	public override string Translate(NavigationPropertySegment segment)
	{
		return "/" + ((IEdmNamedElement)segment.NavigationProperty).Name;
	}

	public override string Translate(EntitySetSegment segment)
	{
		return "/" + ((IEdmNamedElement)segment.EntitySet).Name;
	}

	public override string Translate(SingletonSegment segment)
	{
		return "/" + ((IEdmNamedElement)segment.Singleton).Name;
	}

	public override string Translate(KeySegment segment)
	{
		List<KeyValuePair<string, object>> list = segment.Keys.ToList();
		StringBuilder stringBuilder = new StringBuilder();
		KeySerializer.AppendKeyExpression(stringBuilder, new Collection<KeyValuePair<string, object>>(list), (KeyValuePair<string, object> p) => p.Key, (KeyValuePair<string, object> p) => p.Value);
		return stringBuilder.ToString();
	}

	public override string Translate(PropertySegment segment)
	{
		return "/" + ((IEdmNamedElement)segment.Property).Name;
	}

	public override string Translate(OperationSegment segment)
	{
		string text = null;
		NodeToStringBuilder nodeToStringBuilder = new NodeToStringBuilder();
		foreach (OperationSegmentParameter parameter in segment.Parameters)
		{
			string text2 = nodeToStringBuilder.TranslateNode((QueryNode)parameter.Value);
			text = text + (string.IsNullOrEmpty(text) ? null : ",") + parameter.Name + "=" + text2;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return "/" + segment.Operations.OperationGroupFullName() + "(" + text + ")";
		}
		return "/" + segment.Operations.OperationGroupFullName();
	}

	public override string Translate(OperationImportSegment segment)
	{
		NodeToStringBuilder nodeToStringBuilder = new NodeToStringBuilder();
		string text = null;
		foreach (OperationSegmentParameter parameter in segment.Parameters)
		{
			string text2 = nodeToStringBuilder.TranslateNode((QueryNode)parameter.Value);
			text = text + (string.IsNullOrEmpty(text) ? null : ",") + parameter.Name + "=" + text2;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return "/" + segment.Identifier + "(" + text + ")";
		}
		return "/" + segment.Identifier;
	}

	public override string Translate(DynamicPathSegment segment)
	{
		return "/" + segment.Identifier;
	}

	public override string Translate(CountSegment segment)
	{
		return "/" + segment.Identifier;
	}

	public override string Translate(NavigationPropertyLinkSegment segment)
	{
		return "/" + ((IEdmNamedElement)segment.NavigationProperty).Name + "/" + "$ref";
	}

	public override string Translate(ValueSegment segment)
	{
		return "/" + segment.Identifier;
	}

	public override string Translate(BatchSegment segment)
	{
		return "/" + segment.Identifier;
	}

	public override string Translate(BatchReferenceSegment segment)
	{
		return "/" + segment.ContentId;
	}

	public override string Translate(MetadataSegment segment)
	{
		return "/" + segment.Identifier;
	}
}
