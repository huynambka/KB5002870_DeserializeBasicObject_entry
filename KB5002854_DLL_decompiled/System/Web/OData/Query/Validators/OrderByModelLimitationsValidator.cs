using System.Web.Http;
using System.Web.OData.Formatter;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Validators;

internal class OrderByModelLimitationsValidator : QueryNodeVisitor<SingleValueNode>
{
	private readonly IEdmModel _model;

	private readonly bool _enableOrderBy;

	private IEdmProperty _property;

	private IEdmStructuredType _structuredType;

	public OrderByModelLimitationsValidator(ODataQueryContext context, bool enableOrderBy)
	{
		_model = context.Model;
		_enableOrderBy = enableOrderBy;
		if (context.Path != null)
		{
			_property = context.TargetProperty;
			_structuredType = context.TargetStructuredType;
		}
	}

	public bool TryValidate(IEdmProperty property, IEdmStructuredType structuredType, OrderByClause orderByClause, bool explicitPropertiesDefined)
	{
		_property = property;
		_structuredType = structuredType;
		return TryValidate(orderByClause, explicitPropertiesDefined);
	}

	public bool TryValidate(OrderByClause orderByClause, bool explicitPropertiesDefined)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SingleValueNode val = ((QueryNode)orderByClause.Expression).Accept<SingleValueNode>((QueryNodeVisitor<SingleValueNode>)this);
		if (val != null && !explicitPropertiesDefined)
		{
			throw new ODataException(Error.Format(SRResources.NotSortablePropertyUsedInOrderBy, GetPropertyName(val)));
		}
		return val == null;
	}

	public override SingleValueNode Visit(SingleValuePropertyAccessNode nodeIn)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		if (nodeIn.Source != null)
		{
			if ((int)((QueryNode)nodeIn.Source).Kind == 11)
			{
				SingleValueNode source = nodeIn.Source;
				SingleNavigationNode val = (SingleNavigationNode)(object)((source is SingleNavigationNode) ? source : null);
				if (EdmLibHelpers.IsNotSortable(nodeIn.Property, (IEdmProperty)(object)val.NavigationProperty, (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val.NavigationProperty), _model, _enableOrderBy))
				{
					return (SingleValueNode)(object)nodeIn;
				}
			}
			else if ((int)((QueryNode)nodeIn.Source).Kind == 27)
			{
				SingleValueNode source2 = nodeIn.Source;
				SingleComplexNode val2 = (SingleComplexNode)(object)((source2 is SingleComplexNode) ? source2 : null);
				if (EdmLibHelpers.IsNotSortable(nodeIn.Property, val2.Property, nodeIn.Property.DeclaringType, _model, _enableOrderBy))
				{
					return (SingleValueNode)(object)nodeIn;
				}
			}
			else if (EdmLibHelpers.IsNotSortable(nodeIn.Property, _property, _structuredType, _model, _enableOrderBy))
			{
				return (SingleValueNode)(object)nodeIn;
			}
		}
		if (nodeIn.Source != null)
		{
			return ((QueryNode)nodeIn.Source).Accept<SingleValueNode>((QueryNodeVisitor<SingleValueNode>)this);
		}
		return null;
	}

	public override SingleValueNode Visit(SingleComplexNode nodeIn)
	{
		if (EdmLibHelpers.IsNotSortable(nodeIn.Property, _property, _structuredType, _model, _enableOrderBy))
		{
			return (SingleValueNode)(object)nodeIn;
		}
		if (nodeIn.Source != null)
		{
			return ((QueryNode)nodeIn.Source).Accept<SingleValueNode>((QueryNodeVisitor<SingleValueNode>)this);
		}
		return null;
	}

	public override SingleValueNode Visit(SingleNavigationNode nodeIn)
	{
		if (EdmLibHelpers.IsNotSortable((IEdmProperty)(object)nodeIn.NavigationProperty, _property, _structuredType, _model, _enableOrderBy))
		{
			return (SingleValueNode)(object)nodeIn;
		}
		if (nodeIn.Source != null)
		{
			return ((QueryNode)nodeIn.Source).Accept<SingleValueNode>((QueryNodeVisitor<SingleValueNode>)this);
		}
		return null;
	}

	public override SingleValueNode Visit(ResourceRangeVariableReferenceNode nodeIn)
	{
		return null;
	}

	public override SingleValueNode Visit(NonResourceRangeVariableReferenceNode nodeIn)
	{
		return null;
	}

	private static string GetPropertyName(SingleValueNode node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((QueryNode)node).Kind == 11)
		{
			return ((IEdmNamedElement)((SingleNavigationNode)node).NavigationProperty).Name;
		}
		if ((int)((QueryNode)node).Kind == 6)
		{
			return ((IEdmNamedElement)((SingleValuePropertyAccessNode)node).Property).Name;
		}
		if ((int)((QueryNode)node).Kind == 27)
		{
			return ((IEdmNamedElement)((SingleComplexNode)node).Property).Name;
		}
		return null;
	}
}
