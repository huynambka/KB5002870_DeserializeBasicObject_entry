using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ShapeText
{
	private string name;

	private SortedDictionary<string, TextRun> textRuns = new SortedDictionary<string, TextRun>();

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

	public SortedDictionary<string, TextRun> TextRuns
	{
		get
		{
			return textRuns;
		}
		set
		{
			textRuns = value;
		}
	}
}
