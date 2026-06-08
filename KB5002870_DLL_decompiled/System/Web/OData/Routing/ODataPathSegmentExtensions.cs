using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

internal static class ODataPathSegmentExtensions
{
	public static string TranslatePathTemplateSegment(this PathTemplateSegment pathTemplatesegment, out string value)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (pathTemplatesegment == null)
		{
			throw Error.ArgumentNull("pathTemplatesegment");
		}
		string literalText = pathTemplatesegment.LiteralText;
		if (literalText == null)
		{
			throw new ODataException(Error.Format(SRResources.InvalidAttributeRoutingTemplateSegment, string.Empty));
		}
		if (literalText.StartsWith("{", StringComparison.Ordinal) && literalText.EndsWith("}", StringComparison.Ordinal))
		{
			string[] array = literalText.Substring(1, literalText.Length - 2).Split(':');
			if (array.Length != 2)
			{
				throw new ODataException(Error.Format(SRResources.InvalidAttributeRoutingTemplateSegment, literalText));
			}
			value = "{" + array[0] + "}";
			return array[1];
		}
		value = string.Empty;
		return string.Empty;
	}

	public static string ToUriLiteral(this MetadataSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return "$metadata";
	}

	public static string ToUriLiteral(this ValueSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return "$value";
	}

	public static string ToUriLiteral(this BatchSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return "$batch";
	}

	public static string ToUriLiteral(this CountSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return "$count";
	}

	public static string ToUriLiteral(this TypeSegment segment)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		IEdmType val = ((ODataPathSegment)segment).EdmType;
		if ((int)((ODataPathSegment)segment).EdmType.TypeKind == 4)
		{
			val = ((IEdmCollectionType)((ODataPathSegment)segment).EdmType).ElementType.Definition;
		}
		return ExtensionMethods.FullTypeName(val);
	}

	public static string ToUriLiteral(this SingletonSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((IEdmNamedElement)segment.Singleton).Name;
	}

	public static string ToUriLiteral(this PropertySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((IEdmNamedElement)segment.Property).Name;
	}

	public static string ToUriLiteral(this PathTemplateSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return segment.LiteralText;
	}

	public static string ToUriLiteral(this DynamicPathSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((ODataPathSegment)segment).Identifier;
	}

	public static string ToUriLiteral(this NavigationPropertySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((IEdmNamedElement)segment.NavigationProperty).Name;
	}

	public static string ToUriLiteral(this NavigationPropertyLinkSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((IEdmNamedElement)segment.NavigationProperty).Name + "/$ref";
	}

	public static string ToUriLiteral(this KeySegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ConvertKeysToUriLiteral(segment.Keys, ((ODataPathSegment)segment).EdmType);
	}

	public static string ToUriLiteral(this EntitySetSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return ((IEdmNamedElement)segment.EntitySet).Name;
	}

	public static string ToUriLiteral(this OperationSegment segment)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		IEdmOperation obj = segment.Operations.Single();
		IEdmAction val = (IEdmAction)(object)((obj is IEdmAction) ? obj : null);
		if (val != null)
		{
			return ExtensionMethods.FullName((IEdmSchemaElement)(object)val);
		}
		Dictionary<string, string> source = segment.Parameters.ToDictionary((OperationSegmentParameter parameterValue) => parameterValue.Name, (OperationSegmentParameter parameterValue) => TranslateNode(parameterValue.Value));
		IEdmFunction val2 = (IEdmFunction)segment.Operations.Single();
		IEnumerable<string> values = source.Select((KeyValuePair<string, string> v) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { v.Key, v.Value }));
		return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			ExtensionMethods.FullName((IEdmSchemaElement)(object)val2),
			string.Join(",", values)
		});
	}

	public static string ToUriLiteral(this OperationImportSegment segment)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		IEdmOperationImport obj = segment.OperationImports.Single();
		IEdmActionImport val = (IEdmActionImport)(object)((obj is IEdmActionImport) ? obj : null);
		if (val != null)
		{
			return ((IEdmNamedElement)val).Name;
		}
		Dictionary<string, string> source = segment.Parameters.ToDictionary((OperationSegmentParameter parameterValue) => parameterValue.Name, (OperationSegmentParameter parameterValue) => TranslateNode(parameterValue.Value));
		IEdmFunctionImport val2 = (IEdmFunctionImport)segment.OperationImports.Single();
		IEnumerable<string> values = source.Select((KeyValuePair<string, string> v) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { v.Key, v.Value }));
		return string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			((IEdmNamedElement)val2).Name,
			string.Join(",", values)
		});
	}

	public static string ToUriLiteral(this UnresolvedPathSegment segment)
	{
		if (segment == null)
		{
			throw Error.ArgumentNull("segment");
		}
		return segment.SegmentValue;
	}

	private static string ConvertKeysToUriLiteral(IEnumerable<KeyValuePair<string, object>> keys, IEdmType edmType)
	{
		IEdmEntityType val = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		if (keys.Count() < 2)
		{
			KeyValuePair<string, object> keyValue = keys.First();
			if (ExtensionMethods.Key(val).Any((IEdmStructuralProperty k) => ((IEdmNamedElement)k).Name == keyValue.Key))
			{
				return string.Join(",", keys.Select((KeyValuePair<string, object> keyValuePair) => TranslateKeySegmentValue(keyValuePair.Value)).ToArray());
			}
		}
		return string.Join(",", keys.Select((KeyValuePair<string, object> keyValuePair) => keyValuePair.Key + "=" + TranslateKeySegmentValue(keyValuePair.Value)).ToArray());
	}

	private static string TranslateKeySegmentValue(object value)
	{
		if (value == null)
		{
			throw Error.ArgumentNull("value");
		}
		UriTemplateExpression val = (UriTemplateExpression)((value is UriTemplateExpression) ? value : null);
		if (val != null)
		{
			return val.LiteralText;
		}
		ConstantNode val2 = (ConstantNode)((value is ConstantNode) ? value : null);
		if (val2 != null)
		{
			object value2 = val2.Value;
			ODataEnumValue val3 = (ODataEnumValue)((value2 is ODataEnumValue) ? value2 : null);
			if (val3 != null)
			{
				return ODataUriUtils.ConvertToUriLiteral((object)val3, (ODataVersion)0);
			}
		}
		return ODataUriUtils.ConvertToUriLiteral(value, (ODataVersion)0);
	}

	private static string TranslateNode(object node)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		ConstantNode val = (ConstantNode)((node is ConstantNode) ? node : null);
		if (val != null)
		{
			object value = val.Value;
			UriTemplateExpression val2 = (UriTemplateExpression)((value is UriTemplateExpression) ? value : null);
			if (val2 != null)
			{
				return val2.LiteralText;
			}
			object value2 = val.Value;
			ODataEnumValue val3 = (ODataEnumValue)((value2 is ODataEnumValue) ? value2 : null);
			if (val3 != null)
			{
				return ODataUriUtils.ConvertToUriLiteral((object)val3, (ODataVersion)0);
			}
			return val.LiteralText;
		}
		ConvertNode val4 = (ConvertNode)((node is ConvertNode) ? node : null);
		if (val4 != null)
		{
			return TranslateNode(val4.Source);
		}
		throw Error.NotSupported(SRResources.CannotRecognizeNodeType, typeof(ODataPathSegmentTranslator), node.GetType().FullName);
	}
}
