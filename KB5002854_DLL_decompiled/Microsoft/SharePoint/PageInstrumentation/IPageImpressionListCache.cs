namespace Microsoft.SharePoint.PageInstrumentation;

internal interface IPageImpressionListCache
{
	bool NeedLogging(byte[] listHash);
}
