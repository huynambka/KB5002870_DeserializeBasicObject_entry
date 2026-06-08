namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

public static class ClipboardServiceProvider
{
	public static IClipboardServiceClient CreateClipboardServiceClient()
	{
		return new AzureClipboardServiceClient();
	}
}
