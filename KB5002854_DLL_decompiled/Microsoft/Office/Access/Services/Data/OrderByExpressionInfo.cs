using System;
using System.Linq.Expressions;

namespace Microsoft.Office.Access.Services.Data;

internal class OrderByExpressionInfo
{
	public Expression Expression { get; set; }

	public Type Type { get; set; }

	public bool Descending { get; set; }
}
