using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Linq;

internal class Resources
{
	private static SPResourceManager resourceManager = GetResourceManager();

	private static SPResourceManager GetResourceManager()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
		fileIOPermission.AllLocalFiles = FileIOPermissionAccess.Read;
		SPResourceManager val = null;
		try
		{
			fileIOPermission.Assert();
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = "Microsoft.SharePoint.Linq.Intl";
			assemblyName.Version = name.Version;
			assemblyName.SetPublicKey(name.GetPublicKey());
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			Assembly assembly = Assembly.Load(assemblyName);
			return new SPResourceManager("Microsoft.SharePoint.Linq", assembly);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}

	private Resources()
	{
	}

	internal static string GetString(string resourceId, params object[] args)
	{
		if (resourceId == null || resourceId.Length == 0)
		{
			throw new ArgumentNullException("resourceId");
		}
		string text = ((ResourceManager)(object)resourceManager).GetString(resourceId, Thread.CurrentThread.CurrentUICulture);
		if (text == null || text.Length == 0)
		{
			throw new ArgumentNullException("resourceId");
		}
		if (args != null)
		{
			return string.Format(Thread.CurrentThread.CurrentUICulture, text, args);
		}
		return text;
	}
}
