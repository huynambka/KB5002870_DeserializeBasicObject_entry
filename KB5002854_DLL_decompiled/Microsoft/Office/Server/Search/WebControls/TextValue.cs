using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

internal class TextValue : LineValue
{
	public List<LineAttribute> Attributes { get; set; }

	public string Text { get; set; }

	public TextValue()
	{
		Attributes = new List<LineAttribute>();
	}
}
