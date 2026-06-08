using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class OrderByPropertyNode : OrderByNode
{
	public OrderByClause OrderByClause { get; private set; }

	public IEdmProperty Property { get; private set; }

	public OrderByPropertyNode(OrderByClause orderByClause)
		: base(orderByClause)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (orderByClause == null)
		{
			throw Error.ArgumentNull("orderByClause");
		}
		OrderByClause = orderByClause;
		base.Direction = orderByClause.Direction;
		SingleValueNode expression = orderByClause.Expression;
		SingleValuePropertyAccessNode val = (SingleValuePropertyAccessNode)(object)((expression is SingleValuePropertyAccessNode) ? expression : null);
		if (val == null)
		{
			throw new ODataException(SRResources.OrderByClauseNotSupported);
		}
		Property = val.Property;
	}

	public OrderByPropertyNode(IEdmProperty property, OrderByDirection direction)
		: base(direction)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (property == null)
		{
			throw Error.ArgumentNull("property");
		}
		Property = property;
	}
}
