using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

internal class LineItem
{
	public string Text { get; set; }

	public string Value { get; set; }

	public List<ItemAttribute> Attributes { get; private set; }

	public LineItem()
	{
		Attributes = new List<ItemAttribute>();
	}
}
