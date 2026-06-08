using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public class OrderByOpenPropertyNode : OrderByNode
{
	public OrderByClause OrderByClause { get; private set; }

	public string PropertyName { get; private set; }

	public OrderByOpenPropertyNode(OrderByClause orderByClause)
		: base(orderByClause)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (orderByClause == null)
		{
			throw Error.ArgumentNull("orderByClause");
		}
		OrderByClause = orderByClause;
		SingleValueNode expression = orderByClause.Expression;
		SingleValueOpenPropertyAccessNode val = (SingleValueOpenPropertyAccessNode)(object)((expression is SingleValueOpenPropertyAccessNode) ? expression : null);
		if (val == null)
		{
			throw new ODataException(SRResources.OrderByClauseNotSupported);
		}
		PropertyName = val.Name;
	}
}
