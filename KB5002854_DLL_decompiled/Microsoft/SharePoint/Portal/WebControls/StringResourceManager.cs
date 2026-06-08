using System;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security;
using System.Web;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class StringResourceManager
{
	private static SPResourceManager s_rmLocStrings;

	private static CultureInfo defaultCulture;

	static StringResourceManager()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		AssemblyName assemblyName = null;
		CASUtil.AllLocalFilesPathDiscoveryFileIOPermission.Assert();
		try
		{
			assemblyName = executingAssembly.GetName();
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		AssemblyName assemblyName2 = new AssemblyName();
		assemblyName2.Name = "Microsoft.SharePoint.Portal.intl";
		assemblyName2.Version = assemblyName.Version;
		assemblyName2.SetPublicKey(assemblyName.GetPublicKey());
		assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
		Assembly assembly = Assembly.Load(assemblyName2);
		s_rmLocStrings = new SPResourceManager("Microsoft.SharePoint.Portal.WebControls", assembly);
		defaultCulture = SPGlobalAdmin.ServerCulture;
	}

	private StringResourceManager()
	{
	}

	public static string GetString(LocStringId lsid)
	{
		return GetStringWithCultureInfo(lsid, null);
	}

	public static string GetStringWithCultureInfo(LocStringId lsid, CultureInfo ci)
	{
		return GetStringByStringId(ConvertLocStringIdToStringFast(lsid), ci);
	}

	public static string GetStringByStringId(string strId)
	{
		return GetStringByStringId(strId, null);
	}

	public static string GetStringByStringId(string strId, CultureInfo ci)
	{
		string text = null;
		if (ci != null)
		{
			return ((ResourceManager)(object)s_rmLocStrings).GetString(strId, ci);
		}
		if (HttpContext.Current != null)
		{
			return ((ResourceManager)(object)s_rmLocStrings).GetString(strId);
		}
		return ((ResourceManager)(object)s_rmLocStrings).GetString(strId, defaultCulture);
	}

	private static string ConvertLocStringIdToStringFast(LocStringId lsid)
	{
		if ((int)lsid < LocStringIdLookupTable.Values.GetLowerBound(0) || (int)lsid > LocStringIdLookupTable.Values.GetUpperBound(0))
		{
			throw new InvalidOperationException("The specified value for the LocStringId parameter is outside the bounds of this enum.");
		}
		return LocStringIdLookupTable.Values[(int)lsid];
	}
}
