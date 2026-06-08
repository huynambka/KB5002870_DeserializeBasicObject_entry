using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPDependencyInformation
{
	public bool Exists;

	public List<string> DependentItems;

	public PDPDependencyInformation()
	{
		DependentItems = new List<string>();
	}

	public void AddDependency(string itemName)
	{
		Exists = true;
		DependentItems.Add(itemName);
	}
}
