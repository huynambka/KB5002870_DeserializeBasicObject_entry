using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategoryCreatePreEventArgs : PreEventArgs
{
	private SecurityCategoriesDataSet _ds;

	public SecurityCategoriesDataSet CategoryInfo => _ds;

	protected CategoryCreatePreEventArgs()
	{
	}

	public CategoryCreatePreEventArgs(SecurityCategoriesDataSet catInfo)
	{
		_ds = catInfo;
	}
}
