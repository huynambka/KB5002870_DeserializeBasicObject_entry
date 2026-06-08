namespace Microsoft.Office.InfoPath.Server.Converter;

internal class ProcessPostSnippetInitializations : AspxDepthFirstWalkingVisitor
{
	internal ProcessPostSnippetInitializations()
	{
	}

	internal override void VisitInfoPathControl(AspxInfoPathControl control)
	{
		control.Control.ProcessPostSnippetInitializations();
		base.VisitInfoPathControl(control);
	}
}
