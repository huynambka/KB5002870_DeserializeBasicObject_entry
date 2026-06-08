using System.Reflection;

namespace Microsoft.SharePoint.Client;

internal static class Resources
{
	private const string ResourceFileId = "Microsoft.SharePoint.Client.ServerRuntime";

	private static SPResourceManager s_resourceManager = new SPResourceManager("Microsoft.SharePoint.Client.ServerRuntime", Assembly.GetExecutingAssembly());

	public static string GetString(string resourceId)
	{
		return s_resourceManager.GetString(resourceId);
	}

	public static string GetString(string resourceId, params object[] args)
	{
		string format = s_resourceManager.GetString(resourceId);
		return string.Format(format, args);
	}
}
