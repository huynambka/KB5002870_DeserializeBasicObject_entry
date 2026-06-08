using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class ProjectCategorySetPreEventArgs : PreEventArgs
{
	private SecurityProjectCategoriesDataSet _ds;

	public SecurityProjectCategoriesDataSet CategoryInfo => _ds;

	protected ProjectCategorySetPreEventArgs()
	{
	}

	public ProjectCategorySetPreEventArgs(SecurityProjectCategoriesDataSet ds)
	{
		_ds = ds;
	}
}
