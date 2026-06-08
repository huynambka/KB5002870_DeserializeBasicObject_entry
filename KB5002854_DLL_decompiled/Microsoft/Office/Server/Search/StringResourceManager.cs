using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Security;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search;

internal class StringResourceManager
{
	private static SPResourceManager s_rmLocStrings;

	static StringResourceManager()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		Assembly.GetExecutingAssembly();
		AssemblyName assemblyName = null;
		CASUtil.AllLocalFilesPathDiscoveryFileIOPermission.Assert();
		try
		{
			assemblyName = Assembly.GetExecutingAssembly().GetName();
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
		assemblyName.Name = "Microsoft.Office.Server.Search";
		AssemblyName assemblyName2 = new AssemblyName();
		assemblyName2.Name = assemblyName.Name + ".Intl";
		assemblyName2.Version = assemblyName.Version;
		assemblyName2.SetPublicKey(assemblyName.GetPublicKey());
		assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
		Assembly assembly = Assembly.Load(assemblyName2);
		s_rmLocStrings = new SPResourceManager(assemblyName.Name, assembly);
	}

	private StringResourceManager()
	{
	}

	public static string GetString(LocStringId lsid)
	{
		return GetStringWithCultureInfo(lsid, null);
	}

	public static string GetInvariantCultureString(LocStringId lsid)
	{
		return GetStringWithCultureInfo(lsid, CultureInfo.InvariantCulture);
	}

	public static string GetStringWithCultureInfo(LocStringId lsid, CultureInfo ci)
	{
		return GetStringByStringIdWithCultureInfo(ConvertLocStringIdToStringFast(lsid), ci);
	}

	public static string GetStringByStringId(string strId)
	{
		return GetStringByStringIdWithCultureInfo(strId, null);
	}

	internal static string GetStringByStringIdWithCultureInfo(string strId, CultureInfo ci)
	{
		string text = null;
		if (ci != null)
		{
			return ((ResourceManager)(object)s_rmLocStrings).GetString(strId, ci);
		}
		return ((ResourceManager)(object)s_rmLocStrings).GetString(strId);
	}

	private static string ConvertLocStringIdToStringFast(LocStringId lsid)
	{
		if ((int)lsid < LocStringIdLookupTable.Values.GetLowerBound(0) || (int)lsid > LocStringIdLookupTable.Values.GetUpperBound(0))
		{
			throw new InvalidEnumArgumentException("lsid", (int)lsid, typeof(LocStringId));
		}
		return LocStringIdLookupTable.Values[(int)lsid];
	}
}
