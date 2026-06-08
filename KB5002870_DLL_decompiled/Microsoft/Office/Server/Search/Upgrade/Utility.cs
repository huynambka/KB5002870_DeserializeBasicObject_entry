using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Upgrade;

internal static class Utility
{
	private static string s_TemplatePath;

	private static string s_ResourcesPath;

	private static string s_SqlScriptPath;

	private static SPLog Log => SPLog.GetInstance(typeof(Utility));

	internal static string TemplatePath
	{
		get
		{
			if (s_TemplatePath == null)
			{
				s_TemplatePath = SPUtility.GetVersionedGenericSetupPath("Template", SPUtility.ContextCompatibilityLevel);
			}
			return s_TemplatePath;
		}
	}

	internal static string ResourcesPath
	{
		get
		{
			if (s_ResourcesPath == null)
			{
				s_ResourcesPath = SPUtility.GetCurrentGenericSetupPath("Resources");
			}
			return s_ResourcesPath;
		}
	}

	internal static string SqlScriptPath
	{
		get
		{
			if (s_SqlScriptPath == null)
			{
				s_SqlScriptPath = Path.Combine(TemplatePath, "SQL");
				s_SqlScriptPath = Path.Combine(s_SqlScriptPath, "SPS");
			}
			return s_SqlScriptPath;
		}
	}

	internal static Assembly GetAssemblyByName(string assemblyName)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		Assembly assembly = null;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			AssemblyName name = executingAssembly.GetName();
			AssemblyName assemblyName2 = new AssemblyName();
			assemblyName2.Name = assemblyName;
			assemblyName2.Version = name.Version;
			assemblyName2.SetPublicKey(name.GetPublicKey());
			assemblyName2.CultureInfo = CultureInfo.InvariantCulture;
			return Assembly.Load(assemblyName2);
		}
		catch (Exception)
		{
			Log.DebugTag(2474508u, "Failed to retrieve assembly [" + assemblyName + "].");
			return null;
		}
	}

	internal static string GetString(LocStringId locStringId)
	{
		return StringResourceManager.GetString(locStringId);
	}

	internal static string GetConfigurationDatabaseConnectionString()
	{
		RegistryKey registryKey = null;
		try
		{
			registryKey = Registry.LocalMachine.OpenSubKey(Constant.ConfigDBKey, RegistryKeyPermissionCheck.ReadSubTree);
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(registryKey.GetValue("dsn") as string);
			return sqlConnectionStringBuilder.ToString();
		}
		finally
		{
			registryKey?.Close();
		}
	}
}
