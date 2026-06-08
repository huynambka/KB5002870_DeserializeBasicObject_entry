using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SummaryInfo
{
	private List<Guid> nodes;

	public List<Guid> Nodes => nodes;

	public SummaryInfo(List<Guid> nodes)
	{
		this.nodes = nodes;
	}
}
