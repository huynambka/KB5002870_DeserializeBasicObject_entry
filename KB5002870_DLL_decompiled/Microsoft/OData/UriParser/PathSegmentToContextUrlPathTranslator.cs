using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class PathSegmentToContextUrlPathTranslator : PathSegmentTranslator<string>
{
	internal static readonly PathSegmentToContextUrlPathTranslator DefaultInstance = new PathSegmentToContextUrlPathTranslator(keyAsSegment: false);

	internal static readonly PathSegmentToContextUrlPathTranslator KeyAsSegmentInstance = new PathSegmentToContextUrlPathTranslator(keyAsSegment: true);

	private KeySerializer KeySerializer;

	private PathSegmentToContextUrlPathTranslator(bool keyAsSegment)
	{
		KeySerializer = KeySerializer.Create(keyAsSegment);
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
		return "/" + segment.Operations.OperationGroupFullName();
	}

	public override string Translate(OperationImportSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(DynamicPathSegment segment)
	{
		return "/" + segment.Identifier;
	}

	public override string Translate(CountSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(NavigationPropertyLinkSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(ValueSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(BatchSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(BatchReferenceSegment segment)
	{
		return string.Empty;
	}

	public override string Translate(MetadataSegment segment)
	{
		return string.Empty;
	}
}
