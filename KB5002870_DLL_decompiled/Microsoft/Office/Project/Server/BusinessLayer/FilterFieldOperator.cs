using System.Collections.Generic;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class FilterFieldOperator : FilterOperator
{
	public FilterFieldOperatorType operatorType { get; internal set; }

	public FilterMatchType matchType { get; internal set; }

	public uint PID { get; internal set; }

	public ICollection<string> operands { get; internal set; }
}
