namespace Microsoft.SharePoint.WebControls;

public interface IDeferredRenderWithControlledFlush : IDeferredRender
{
	bool SkipFlush();
}
