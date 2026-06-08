using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public class ODataPathSegmentHandler : PathSegmentHandler
{
	private readonly IList<string> _pathTemplate;

	private readonly IList<string> _pathUriLiteral;

	private IEdmNavigationSource _navigationSource;

	public IEdmNavigationSource NavigationSource => _navigationSource;

	public string PathTemplate => string.Join("/", _pathTemplate);

	public string PathLiteral => string.Join("/", _pathUriLiteral);

	public ODataPathSegmentHandler()
	{
		_navigationSource = null;
		_pathTemplate = new List<string> { "~" };
		_pathUriLiteral = new List<string>();
	}

	public override void Handle(EntitySetSegment segment)
	{
		_navigationSource = (IEdmNavigationSource)(object)segment.EntitySet;
		_pathTemplate.Add("entityset");
		_pathUriLiteral.Add(((IEdmNamedElement)segment.EntitySet).Name);
	}

	public override void Handle(KeySegment segment)
	{
		_navigationSource = segment.NavigationSource;
		if (_pathTemplate.Last() == "$ref")
		{
			_pathTemplate.Insert(_pathTemplate.Count - 1, "key");
		}
		else
		{
			_pathTemplate.Add("key");
		}
		string text = ConvertKeysToString(segment.Keys, ((ODataPathSegment)segment).EdmType);
		if (!_pathUriLiteral.Any())
		{
			_pathUriLiteral.Add("(" + text + ")");
		}
		else if (_pathUriLiteral.Last() == "$ref")
		{
			_pathUriLiteral[_pathUriLiteral.Count - 2] = _pathUriLiteral[_pathUriLiteral.Count - 2] + "(" + text + ")";
		}
		else
		{
			_pathUriLiteral[_pathUriLiteral.Count - 1] = _pathUriLiteral[_pathUriLiteral.Count - 1] + "(" + text + ")";
		}
	}

	public override void Handle(NavigationPropertyLinkSegment segment)
	{
		_navigationSource = segment.NavigationSource;
		_pathTemplate.Add("navigation");
		_pathTemplate.Add("$ref");
		_pathUriLiteral.Add(((IEdmNamedElement)segment.NavigationProperty).Name);
		_pathUriLiteral.Add("$ref");
	}

	public override void Handle(NavigationPropertySegment segment)
	{
		_navigationSource = segment.NavigationSource;
		_pathTemplate.Add("navigation");
		_pathUriLiteral.Add(((IEdmNamedElement)segment.NavigationProperty).Name);
	}

	public override void Handle(DynamicPathSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("dynamicproperty");
		_pathUriLiteral.Add(((ODataPathSegment)segment).Identifier);
	}

	public override void Handle(OperationImportSegment segment)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		_navigationSource = (IEdmNavigationSource)(object)segment.EntitySet;
		IEdmOperationImport obj = segment.OperationImports.Single();
		IEdmActionImport val = (IEdmActionImport)(object)((obj is IEdmActionImport) ? obj : null);
		if (val != null)
		{
			_pathTemplate.Add("unboundaction");
			_pathUriLiteral.Add(((IEdmNamedElement)val).Name);
			return;
		}
		_pathTemplate.Add("unboundfunction");
		Dictionary<string, string> source = segment.Parameters.ToDictionary((OperationSegmentParameter parameterValue) => parameterValue.Name, (OperationSegmentParameter parameterValue) => TranslateNode(parameterValue.Value));
		IEdmFunctionImport val2 = (IEdmFunctionImport)segment.OperationImports.Single();
		IEnumerable<string> values = source.Select((KeyValuePair<string, string> v) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { v.Key, v.Value }));
		string item = string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			((IEdmNamedElement)val2).Name,
			string.Join(",", values)
		});
		_pathUriLiteral.Add(item);
	}

	public override void Handle(OperationSegment segment)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		_navigationSource = (IEdmNavigationSource)(object)segment.EntitySet;
		IEdmOperation obj = segment.Operations.Single();
		IEdmAction val = (IEdmAction)(object)((obj is IEdmAction) ? obj : null);
		if (val != null)
		{
			_pathTemplate.Add("action");
			_pathUriLiteral.Add(ExtensionMethods.FullName((IEdmSchemaElement)(object)val));
			return;
		}
		_pathTemplate.Add("function");
		Dictionary<string, string> source = segment.Parameters.ToDictionary((OperationSegmentParameter parameterValue) => parameterValue.Name, (OperationSegmentParameter parameterValue) => TranslateNode(parameterValue.Value));
		IEdmFunction val2 = (IEdmFunction)segment.Operations.Single();
		IEnumerable<string> values = source.Select((KeyValuePair<string, string> v) => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { v.Key, v.Value }));
		string item = string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[2]
		{
			ExtensionMethods.FullName((IEdmSchemaElement)(object)val2),
			string.Join(",", values)
		});
		_pathUriLiteral.Add(item);
	}

	public override void Handle(PathTemplateSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("property");
		_pathUriLiteral.Add(segment.LiteralText);
	}

	public override void Handle(PropertySegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("property");
		_pathUriLiteral.Add(((IEdmNamedElement)segment.Property).Name);
	}

	public override void Handle(SingletonSegment segment)
	{
		_navigationSource = (IEdmNavigationSource)(object)segment.Singleton;
		_pathTemplate.Add("singleton");
		_pathUriLiteral.Add(((IEdmNamedElement)segment.Singleton).Name);
	}

	public override void Handle(TypeSegment segment)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		_navigationSource = segment.NavigationSource;
		_pathTemplate.Add("cast");
		IEdmType val = ((ODataPathSegment)segment).EdmType;
		if ((int)((ODataPathSegment)segment).EdmType.TypeKind == 4)
		{
			val = ((IEdmCollectionType)((ODataPathSegment)segment).EdmType).ElementType.Definition;
		}
		_pathUriLiteral.Add(ExtensionMethods.FullTypeName(val));
	}

	public override void Handle(ValueSegment segment)
	{
		_pathTemplate.Add("$value");
		_pathUriLiteral.Add("$value");
	}

	public override void Handle(CountSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("$count");
		_pathUriLiteral.Add("$count");
	}

	public override void Handle(BatchSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("$batch");
		_pathUriLiteral.Add("$batch");
	}

	public override void Handle(MetadataSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("$metadata");
		_pathUriLiteral.Add("$metadata");
	}

	public override void Handle(ODataPathSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add(((object)segment).ToString());
		_pathUriLiteral.Add(((object)segment).ToString());
	}

	public virtual void Handle(UnresolvedPathSegment segment)
	{
		_navigationSource = null;
		_pathTemplate.Add("unresolved");
		_pathUriLiteral.Add(segment.SegmentValue);
	}

	private static string ConvertKeysToString(IEnumerable<KeyValuePair<string, object>> keys, IEdmType edmType)
	{
		IEdmEntityType val = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		IList<KeyValuePair<string, object>> list = (keys as IList<KeyValuePair<string, object>>) ?? keys.ToList();
		if (list.Count < 1)
		{
			return string.Empty;
		}
		if (list.Count < 2)
		{
			KeyValuePair<string, object> keyValue = list.First();
			if (ExtensionMethods.Key(val).Any((IEdmStructuralProperty k) => ((IEdmNamedElement)k).Name == keyValue.Key))
			{
				return string.Join(",", list.Select((KeyValuePair<string, object> keyValuePair) => TranslateKeySegmentValue(keyValuePair.Value)).ToArray());
			}
		}
		return string.Join(",", list.Select((KeyValuePair<string, object> keyValuePair) => keyValuePair.Key + "=" + TranslateKeySegmentValue(keyValuePair.Value)).ToArray());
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
		ParameterAliasNode val5 = (ParameterAliasNode)((node is ParameterAliasNode) ? node : null);
		if (val5 != null)
		{
			return val5.Alias;
		}
		throw Error.NotSupported(SRResources.CannotRecognizeNodeType, typeof(ODataPathSegmentHandler), node.GetType().FullName);
	}
}
