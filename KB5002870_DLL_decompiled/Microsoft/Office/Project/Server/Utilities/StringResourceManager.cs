using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Utilities;

internal class StringResourceManager
{
	private static ResourceManager resourceManager;

	private static CultureInfo defaultCulture;

	private StringResourceManager()
	{
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery))]
	static StringResourceManager()
	{
		AssemblyName name = Assembly.GetExecutingAssembly().GetName();
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "Microsoft.Office.Server.intl";
		assemblyName.Version = name.Version;
		assemblyName.SetPublicKey(name.GetPublicKey());
		assemblyName.CultureInfo = CultureInfo.InvariantCulture;
		Assembly assembly = Assembly.Load(assemblyName);
		resourceManager = new ResourceManager("Microsoft.Office.Server.Strings", assembly);
		defaultCulture = SPGlobalAdmin.ServerCulture;
	}

	internal static string GetString(string resourceName)
	{
		if (HttpContext.Current != null)
		{
			return resourceManager.GetString(resourceName, Thread.CurrentThread.CurrentUICulture);
		}
		return resourceManager.GetString(resourceName, defaultCulture);
	}
}
