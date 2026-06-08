using System.Collections.Generic;
using System.Globalization;
using System.Web.Http;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query;

public abstract class OrderByNode
{
	public OrderByDirection Direction { get; internal set; }

	internal string PropertyPath { get; set; }

	protected OrderByNode(OrderByDirection direction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Direction = direction;
		PropertyPath = string.Empty;
	}

	protected OrderByNode(OrderByClause orderByClause)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (orderByClause == null)
		{
			throw Error.ArgumentNull("orderByClause");
		}
		Direction = orderByClause.Direction;
		PropertyPath = RestorePropertyPath(orderByClause.Expression);
	}

	internal OrderByNode()
	{
	}

	public static IList<OrderByNode> CreateCollection(OrderByClause orderByClause)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		List<OrderByNode> list = new List<OrderByNode>();
		for (OrderByClause val = orderByClause; val != null; val = val.ThenBy)
		{
			if (val.Expression is NonResourceRangeVariableReferenceNode || val.Expression is ResourceRangeVariableReferenceNode)
			{
				list.Add(new OrderByItNode(val.Direction));
			}
			else if (val.Expression is SingleValueOpenPropertyAccessNode)
			{
				list.Add(new OrderByOpenPropertyNode(val));
			}
			else
			{
				list.Add(new OrderByPropertyNode(val));
			}
		}
		return list;
	}

	internal static string RestorePropertyPath(SingleValueNode expression)
	{
		if (expression == null)
		{
			return string.Empty;
		}
		string text = string.Empty;
		SingleValueNode expression2 = null;
		SingleValuePropertyAccessNode val = (SingleValuePropertyAccessNode)(object)((expression is SingleValuePropertyAccessNode) ? expression : null);
		if (val != null)
		{
			text = ((IEdmNamedElement)val.Property).Name;
			expression2 = val.Source;
		}
		else
		{
			SingleComplexNode val2 = (SingleComplexNode)(object)((expression is SingleComplexNode) ? expression : null);
			if (val2 != null)
			{
				text = ((IEdmNamedElement)val2.Property).Name;
				expression2 = (SingleValueNode)(object)val2.Source;
			}
		}
		string text2 = RestorePropertyPath(expression2);
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		return string.Format(CultureInfo.CurrentCulture, "{0}/{1}", new object[2] { text2, text });
	}
}
