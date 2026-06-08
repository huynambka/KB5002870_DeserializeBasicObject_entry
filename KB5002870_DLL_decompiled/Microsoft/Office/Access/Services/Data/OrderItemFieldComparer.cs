using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Data;

internal class OrderItemFieldComparer : IEqualityComparer<OrderItem>
{
	private static OrderItemFieldComparer instance = new OrderItemFieldComparer();

	public static OrderItemFieldComparer Instance => instance;

	public bool Equals(OrderItem x, OrderItem y)
	{
		return StringComparer.InvariantCultureIgnoreCase.Equals(x.OrderItemSql(string.Empty), y.OrderItemSql(string.Empty));
	}

	public int GetHashCode(OrderItem obj)
	{
		return StringComparer.InvariantCultureIgnoreCase.GetHashCode(obj.OrderItemSql(string.Empty));
	}
}
