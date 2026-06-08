namespace Microsoft.SharePoint.Deployment;

internal sealed class AppSerializerProvider
{
	public static IAppSerializer GetAppSerializer()
	{
		return new AppSerializer();
	}
}
