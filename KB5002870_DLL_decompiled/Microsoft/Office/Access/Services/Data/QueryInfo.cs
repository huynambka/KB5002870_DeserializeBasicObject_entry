using System.Collections.Generic;
using System.Linq.Expressions;

namespace Microsoft.Office.Access.Services.Data;

internal class QueryInfo
{
	public IExternalDataLink ExternalLink { get; set; }

	public IEnumerable<ProjectedColumnInfo> ProjectedColumns { get; set; }

	public Expression Where { get; set; }

	public IEnumerable<OrderByExpressionInfo> OrderBys { get; set; }

	public QueryInfo()
	{
		OrderBys = new OrderByExpressionInfo[0];
	}
}
