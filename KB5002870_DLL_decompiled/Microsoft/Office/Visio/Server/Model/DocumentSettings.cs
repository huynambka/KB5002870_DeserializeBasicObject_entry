namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DocumentSettings
{
	private int activePage;

	private string hyperlinkBase;

	private bool protectShapes;

	public int ActivePage
	{
		get
		{
			return activePage;
		}
		set
		{
			activePage = value;
		}
	}

	public string HyperlinkBase
	{
		get
		{
			return hyperlinkBase;
		}
		internal set
		{
			hyperlinkBase = value;
		}
	}

	public bool ProtectShapes
	{
		get
		{
			return protectShapes;
		}
		set
		{
			protectShapes = value;
		}
	}
}
