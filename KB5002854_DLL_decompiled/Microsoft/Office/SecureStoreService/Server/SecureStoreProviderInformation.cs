using System;
using System.Diagnostics;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SecureStoreProviderInformation : ISecureStoreProviderInformation
{
	private string assemblyName;

	private string version;

	private string vendor;

	private static Version s_CurrentBuildFileVersion;

	public string AssemblyName => assemblyName;

	public string Version => version;

	public string Vendor => vendor;

	internal static Version CurrentBuildFileVersion
	{
		get
		{
			if (s_CurrentBuildFileVersion == null)
			{
				s_CurrentBuildFileVersion = new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);
			}
			return s_CurrentBuildFileVersion;
		}
	}

	public SecureStoreProviderInformation()
	{
		assemblyName = Assembly.GetExecutingAssembly().FullName;
		version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
		vendor = GetCompanyNameFromAssembly();
	}

	private string GetCompanyNameFromAssembly()
	{
		if (!(Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), inherit: false) is AssemblyCompanyAttribute[] array) || array.Length == 0)
		{
			return string.Empty;
		}
		if (array[0].Company != null)
		{
			return array[0].Company;
		}
		return string.Empty;
	}
}
