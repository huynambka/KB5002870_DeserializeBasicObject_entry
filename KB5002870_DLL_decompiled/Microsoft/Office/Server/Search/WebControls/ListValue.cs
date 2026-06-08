using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

internal class ListValue : LineValue
{
	public List<ListAttribute> Attributes { get; private set; }

	public List<LineItem> Items { get; private set; }

	public ListValue()
	{
		Attributes = new List<ListAttribute>();
		Items = new List<LineItem>();
	}
}
