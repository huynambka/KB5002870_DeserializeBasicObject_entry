using System.IO;
using System.ServiceModel;
using System.Text;
using Microsoft.Office.ServiceInfrastructure;

namespace Microsoft.Office.Web.Common.RequestPipe;

public static class AppManagerUtil
{
	public static string BuildLocalStoreDirectory(string envLocalCacheStoreDirectory, string userName, string userDomain)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(userDomain);
		stringBuilder.Append("_");
		stringBuilder.Append(userName);
		stringBuilder.Append("\\");
		return Path.Combine(envLocalCacheStoreDirectory, stringBuilder.ToString());
	}

	public static void ThrowIfAppManagerNotEnabled()
	{
		if (!PlatformSettings.Instance.ApplicationManagerIsEnabled.CurrentValue)
		{
			Log.TraceTag(1667788081u, (LogCategory)684, Log.Level.Warning, "Application manager disabled via configuration.");
			throw new FaultException("Application manager is disabled.");
		}
	}
}
