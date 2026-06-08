using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategoryCreatePreEventArgs : PreEventArgs
{
	private SecurityProjectCategoriesDataSet _ds;

	public SecurityProjectCategoriesDataSet CategoryInfo => _ds;

	protected ProjectCategoryCreatePreEventArgs()
	{
	}

	public ProjectCategoryCreatePreEventArgs(SecurityProjectCategoriesDataSet ds)
	{
		_ds = ds;
	}
}
