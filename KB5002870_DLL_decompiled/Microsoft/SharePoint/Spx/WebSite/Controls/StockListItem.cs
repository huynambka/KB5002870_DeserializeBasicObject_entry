using System.ComponentModel;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Symbol")]
public class StockListItem
{
	private string symbol;

	public string Symbol
	{
		get
		{
			if (symbol != null)
			{
				return symbol;
			}
			return string.Empty;
		}
		set
		{
			symbol = value;
		}
	}

	public StockListItem()
		: this(null)
	{
	}

	public StockListItem(string symbol)
	{
		this.symbol = symbol;
	}

	public override string ToString()
	{
		return Symbol;
	}
}
