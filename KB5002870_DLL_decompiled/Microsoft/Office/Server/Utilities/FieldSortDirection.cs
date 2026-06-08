using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Utilities;

internal class FieldSortDirection
{
	private string name;

	private SortDirection direction;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public SortDirection Direction
	{
		get
		{
			return direction;
		}
		set
		{
			direction = value;
		}
	}

	public FieldSortDirection(string name, SortDirection direction)
	{
		this.name = name;
		this.direction = direction;
	}
}
