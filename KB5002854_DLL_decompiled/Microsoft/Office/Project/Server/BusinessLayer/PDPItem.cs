using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

public class PDPItem
{
	public Guid Id { get; set; }

	public string Url { get; set; }

	public string Name { get; set; }

	public bool IsWorkflowStatusPdp { get; set; }

	public int Index { get; set; }

	public PDPItem()
	{
	}

	public PDPItem(Guid id, string url, string name, int index, bool isWorkflowStatusPdp)
	{
		Id = id;
		Url = url;
		Name = name;
		Index = index;
		IsWorkflowStatusPdp = isWorkflowStatusPdp;
	}
}
