using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class Binding
{
	private string bindingID;

	private string row;

	private List<string> primaryKeys;

	public string BindingID
	{
		get
		{
			return bindingID;
		}
		set
		{
			bindingID = value;
		}
	}

	public string Row
	{
		get
		{
			return row;
		}
		set
		{
			row = value;
		}
	}

	public List<string> PrimaryKeys => primaryKeys;

	public Binding()
	{
		primaryKeys = new List<string>();
	}
}
