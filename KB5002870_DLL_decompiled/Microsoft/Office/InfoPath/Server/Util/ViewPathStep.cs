namespace Microsoft.Office.InfoPath.Server.Util;

internal class ViewPathStep
{
	internal ViewPathAxis ViewPathAxis;

	internal int SnippetId;

	internal ViewPathStep(ViewPathAxis viewPathAxis, int snippetId)
	{
		ViewPathAxis = viewPathAxis;
		SnippetId = snippetId;
	}
}
