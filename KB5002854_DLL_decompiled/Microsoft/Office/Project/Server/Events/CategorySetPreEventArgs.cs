using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
public class CategorySetPreEventArgs : PreEventArgs
{
	private SecurityCategoriesDataSet _ds;

	public SecurityCategoriesDataSet CategoryInfo => _ds;

	protected CategorySetPreEventArgs()
	{
	}

	public CategorySetPreEventArgs(SecurityCategoriesDataSet catInfo)
	{
		_ds = catInfo;
	}
}
