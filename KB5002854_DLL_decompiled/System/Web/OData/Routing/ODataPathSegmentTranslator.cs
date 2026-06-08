using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public class ODataPathSegmentTranslator : PathSegmentTranslator<ODataPathSegment>
{
	private readonly IDictionary<string, SingleValueNode> _parameterAliasNodes;

	private readonly IEdmModel _model;

	public static IEnumerable<ODataPathSegment> Translate(IEdmModel model, ODataPath path, IDictionary<string, SingleValueNode> parameterAliasNodes)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		if (path == null)
		{
			throw Error.ArgumentNull("path");
		}
		ODataPathSegmentTranslator oDataPathSegmentTranslator = new ODataPathSegmentTranslator(model, parameterAliasNodes);
		return path.WalkWith<ODataPathSegment>((PathSegmentTranslator<ODataPathSegment>)oDataPathSegmentTranslator);
	}

	public ODataPathSegmentTranslator(IEdmModel model, IDictionary<string, SingleValueNode> parameterAliasNodes)
	{
		if (model == null)
		{
			throw Error.ArgumentNull("model");
		}
		_model = model;
		_parameterAliasNodes = parameterAliasNodes ?? new Dictionary<string, SingleValueNode>();
	}

	public override ODataPathSegment Translate(TypeSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(EntitySetSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(SingletonSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(PropertySegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(DynamicPathSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(CountSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(NavigationPropertySegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(NavigationPropertyLinkSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(ValueSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(BatchSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(MetadataSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(PathTemplateSegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(KeySegment segment)
	{
		return (ODataPathSegment)(object)segment;
	}

	public override ODataPathSegment Translate(OperationImportSegment segment)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		IEdmOperationImport obj = segment.OperationImports.Single();
		IEdmActionImport val = (IEdmActionImport)(object)((obj is IEdmActionImport) ? obj : null);
		if (val != null)
		{
			return (ODataPathSegment)(object)segment;
		}
		OperationImportSegment result = segment;
		if (segment.Parameters.Any((OperationSegmentParameter p) => p.Value is ParameterAliasNode || p.Value is ConvertNode))
		{
			IEnumerable<OperationSegmentParameter> enumerable = segment.Parameters.Select((Func<OperationSegmentParameter, OperationSegmentParameter>)((OperationSegmentParameter e) => new OperationSegmentParameter(e.Name, TranslateNode(e.Value))));
			result = new OperationImportSegment(segment.OperationImports, segment.EntitySet, enumerable);
		}
		return (ODataPathSegment)(object)result;
	}

	public override ODataPathSegment Translate(OperationSegment segment)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		IEdmOperation obj = segment.Operations.Single();
		IEdmFunction val = (IEdmFunction)(object)((obj is IEdmFunction) ? obj : null);
		if (val != null)
		{
			OperationSegment val2 = segment;
			if (segment.Parameters.Any((OperationSegmentParameter p) => p.Value is ParameterAliasNode || p.Value is ConvertNode))
			{
				IEnumerable<OperationSegmentParameter> enumerable = segment.Parameters.Select((Func<OperationSegmentParameter, OperationSegmentParameter>)((OperationSegmentParameter e) => new OperationSegmentParameter(e.Name, TranslateNode(e.Value))));
				val2 = new OperationSegment(segment.Operations, enumerable, segment.EntitySet);
			}
			segment = val2;
		}
		ReturnedEntitySetAnnotation annotationValue = ExtensionMethods.GetAnnotationValue<ReturnedEntitySetAnnotation>(_model, (IEdmElement)(object)segment.Operations.Single());
		IEdmEntitySet val3 = null;
		if (annotationValue != null)
		{
			val3 = _model.EntityContainer.FindEntitySet(annotationValue.EntitySetName);
		}
		if (val3 != null)
		{
			segment = new OperationSegment(segment.Operations, segment.Parameters, (IEdmEntitySetBase)(object)val3);
		}
		return (ODataPathSegment)(object)segment;
	}

	private object TranslateNode(object node)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		ConstantNode val = (ConstantNode)((node is ConstantNode) ? node : null);
		if (val != null)
		{
			return val;
		}
		ConvertNode val2 = (ConvertNode)((node is ConvertNode) ? node : null);
		if (val2 != null)
		{
			object node2 = TranslateNode(val2.Source);
			return ConvertNode(node2, ((SingleValueNode)val2).TypeReference);
		}
		ParameterAliasNode val3 = (ParameterAliasNode)((node is ParameterAliasNode) ? node : null);
		if (val3 != null)
		{
			if (_parameterAliasNodes.TryGetValue(val3.Alias, out var value) && value != null)
			{
				return TranslateNode(value);
			}
			return null;
		}
		throw Error.NotSupported(SRResources.CannotRecognizeNodeType, typeof(ODataPathSegmentTranslator), node.GetType().FullName);
	}

	private object ConvertNode(object node, IEdmTypeReference typeReference)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (node == null)
		{
			return null;
		}
		ConstantNode val = (ConstantNode)((node is ConstantNode) ? node : null);
		if (val == null)
		{
			return node;
		}
		if (val.Value is UriTemplateExpression)
		{
			return node;
		}
		if (val.Value is ODataEnumValue)
		{
			return node;
		}
		string literalText = val.LiteralText;
		object obj = ODataUriUtils.ConvertFromUriLiteral(literalText, (ODataVersion)0, _model, typeReference);
		return (object)new ConstantNode(obj, literalText, typeReference);
	}

	internal static SingleValueNode TranslateParameterAlias(SingleValueNode node, IDictionary<string, SingleValueNode> parameterAliasNodes)
	{
		if (node == null)
		{
			throw Error.ArgumentNull("node");
		}
		if (parameterAliasNodes == null)
		{
			throw Error.ArgumentNull("parameterAliasNodes");
		}
		ParameterAliasNode val = (ParameterAliasNode)(object)((node is ParameterAliasNode) ? node : null);
		if (val == null)
		{
			return node;
		}
		if (parameterAliasNodes.TryGetValue(val.Alias, out var value) && value != null)
		{
			if (value is ParameterAliasNode)
			{
				return TranslateParameterAlias(value, parameterAliasNodes);
			}
			return value;
		}
		return null;
	}
}
