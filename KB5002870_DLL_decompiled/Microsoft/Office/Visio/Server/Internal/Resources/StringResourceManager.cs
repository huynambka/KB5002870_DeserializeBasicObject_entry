using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Visio.Server.Internal.Resources;

internal class StringResourceManager
{
	private static SPResourceManager resourceManager;

	private static CultureInfo defaultCulture;

	[FileIOPermission(SecurityAction.Assert, AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery))]
	static StringResourceManager()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Visio.Server.intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		Assembly assembly = Assembly.Load(assemblyName);
		resourceManager = new SPResourceManager("Microsoft.Office.Visio.Server.Strings", assembly);
		defaultCulture = SPGlobalAdmin.ServerCulture;
	}

	private StringResourceManager()
	{
	}

	internal static string GetString(StringIds resourceId)
	{
		return GetString(resourceId.ToString());
	}

	internal static string GetString(string resourceName)
	{
		if (HttpContext.Current != null)
		{
			return ((ResourceManager)(object)resourceManager).GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
		}
		return GetStringUsingInstalledLanguage(resourceName);
	}

	internal static string GetStringWithCultureInfo(string resourceName, CultureInfo cultureInfo)
	{
		return ((ResourceManager)(object)resourceManager).GetString(resourceName, cultureInfo);
	}

	internal static string GetStringUsingInstalledLanguage(string resourceName)
	{
		return ((ResourceManager)(object)resourceManager).GetString(resourceName, defaultCulture);
	}
}
