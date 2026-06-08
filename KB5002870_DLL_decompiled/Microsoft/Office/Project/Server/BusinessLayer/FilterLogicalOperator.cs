using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class FilterLogicalOperator : FilterOperator
{
	public FilterLogicalOperatorType operatorType { get; internal set; }

	public ICollection<FilterOperator> operands { get; internal set; }
}
