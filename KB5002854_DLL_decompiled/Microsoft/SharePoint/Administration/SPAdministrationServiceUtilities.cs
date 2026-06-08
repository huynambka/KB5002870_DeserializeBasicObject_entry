using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Management;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[SubsetCallableType]
internal static class SPAdministrationServiceUtilities
{
	private class StreamReaderHelper : IDisposable
	{
		private StreamReader m_sr;

		internal StreamReaderHelper(StreamReader sr)
		{
			m_sr = sr;
		}

		internal void Read()
		{
			m_sr.ReadToEnd();
		}

		public void Dispose()
		{
			if (m_sr != null)
			{
				m_sr.Dispose();
				m_sr = null;
				GC.SuppressFinalize(this);
			}
		}
	}

	internal const string VKEY_HKLM = "HKEY_LOCAL_MACHINE\\";

	internal const int V3BuildVersion = 12;

	internal const int MajorBuildVersion = 16;

	internal const string VKEY_FPSE = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

	internal const string VKEY_ROOT = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

	internal const string c_strDWHeadlessKey = "SOFTWARE\\Microsoft\\PCHealth\\ErrorReporting\\DW";

	internal const string c_strDWHeadlessValue = "DWAllQueuesHeadless";

	internal static readonly string VKEY_FPSEVer = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + 16 + ".0";

	private static string m_wwwRootPath = "";

	private static CultureInfo s_ServerCulture;

	[SubsetCallableIncludeInternalMember]
	internal static CultureInfo ServerCulture
	{
		[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			if (s_ServerCulture == null)
			{
				s_ServerCulture = ServerCultureFromVersion(16, useFallback: true);
			}
			return s_ServerCulture;
		}
	}

	internal static string WWWRootPath
	{
		get
		{
			string text = m_wwwRootPath;
			if (string.IsNullOrEmpty(text))
			{
				text = GetLocalMachineRegistryValue("SOFTWARE\\Microsoft\\INetStp", "PathWWWRoot");
				if (string.IsNullOrEmpty(text))
				{
					text = Environment.ExpandEnvironmentVariables("%SystemDrive%") + "\\Inetpub\\wwwroot";
				}
				m_wwwRootPath = text;
			}
			return text;
		}
	}

	internal static string LocalSettingsPath => WWWRootPath + "\\wss\\";

	internal static string ConfigurationDirectoryPath => Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\') + "\\Microsoft\\SharePoint\\";

	internal static string ConfigurationCacheDirectoryPath => ConfigurationDirectoryPath + "Config\\";

	internal static string VdirPath => LocalSettingsPath + "VirtualDirectories\\";

	internal static CultureInfo ServerCultureFromVersion(int version, bool useFallback)
	{
		CultureInfo retval = null;
		SecurityContext.RunAsProcess(delegate
		{
			try
			{
				int culture = CultureInfo.InstalledUICulture.LCID;
				string name = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + version + ".0\\ServerLanguage";
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name, writable: false);
				string[] valueNames = registryKey.GetValueNames();
				if (valueNames != null && valueNames.Length > 0)
				{
					culture = int.Parse(valueNames[0], NumberStyles.Number);
				}
				retval = new CultureInfo(culture, useUserOverride: false);
			}
			catch (Exception)
			{
			}
		});
		if (retval == null && useFallback)
		{
			retval = CultureInfo.InstalledUICulture;
		}
		return retval;
	}

	internal static List<int> LanguagePackInstalled(int version)
	{
		List<int> list = new List<int>();
		SecurityContext.RunAsProcess(delegate
		{
			try
			{
				string name = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + version + ".0\\InstalledLanguages";
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name, writable: false);
				string[] valueNames = registryKey.GetValueNames();
				if (valueNames != null && valueNames.Length > 0)
				{
					string[] array = valueNames;
					foreach (string s in array)
					{
						int item = int.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
						list.Add(item);
					}
				}
			}
			catch (Exception)
			{
			}
		});
		return list;
	}

	internal static string GetWindowsDirectory()
	{
		string text = Environment.ExpandEnvironmentVariables("%windir%");
		if (string.IsNullOrEmpty(text))
		{
			using ManagementClass managementClass = new ManagementClass("Win32_OperatingSystem");
			foreach (ManagementObject instance in managementClass.GetInstances())
			{
				using (instance)
				{
					if (text == null)
					{
						text = instance["WindowsDirectory"].ToString();
					}
				}
			}
		}
		return text;
	}

	internal static string GetWindowsTempDirectory()
	{
		return GetWindowsDirectory() + "\\Temp";
	}

	public static bool IsCurrentUserMachineAdmin()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		WindowsPrincipal windowsPrincipal = new WindowsPrincipal(ntIdentity);
		return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
	}

	public static string GetRootSetupPath(string strSubdir)
	{
		string localMachineRegistryValue = GetLocalMachineRegistryValue(VKEY_FPSEVer, "Location");
		FileInfo fileInfo = null;
		fileInfo = ((localMachineRegistryValue[localMachineRegistryValue.Length - 1] != '\\') ? new FileInfo(localMachineRegistryValue + "\\") : new FileInfo(localMachineRegistryValue));
		return fileInfo.Directory.Parent.FullName + "\\" + strSubdir;
	}

	public static string GetLocalMachineRegistryValue(string path, string keyName)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(path);
		if (registryKey == null)
		{
			return null;
		}
		string text = null;
		try
		{
			return (string)registryKey.GetValue(keyName);
		}
		catch (InvalidCastException)
		{
			return null;
		}
	}

	public static int RunCommand(string strCommand, string strArguments, TimeSpan tsMaxWait)
	{
		if (strCommand == null)
		{
			throw new ArgumentNullException();
		}
		int num = -1;
		using Process process = new Process();
		process.StartInfo.FileName = strCommand;
		process.StartInfo.Arguments = strArguments;
		process.StartInfo.UseShellExecute = false;
		process.StartInfo.RedirectStandardOutput = true;
		process.StartInfo.RedirectStandardError = true;
		process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		process.StartInfo.CreateNoWindow = true;
		process.Start();
		using StreamReaderHelper streamReaderHelper = new StreamReaderHelper(process.StandardOutput);
		using StreamReaderHelper streamReaderHelper2 = new StreamReaderHelper(process.StandardError);
		Thread thread = new Thread(streamReaderHelper.Read);
		Thread thread2 = new Thread(streamReaderHelper2.Read);
		thread.Start();
		thread2.Start();
		try
		{
			if (!process.WaitForExit((int)tsMaxWait.TotalMilliseconds))
			{
				try
				{
					process.Kill();
				}
				finally
				{
					throw new System.TimeoutException();
				}
			}
		}
		finally
		{
			thread.Join();
			thread2.Join();
		}
		return process.ExitCode;
	}

	public static bool TryToRestartIis()
	{
		bool flag = true;
		try
		{
			ULS.SendTraceTag(1768454519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Attempting to restart IIS.");
			int num = RunCommand("iisreset.exe", "/restart /noforce", new TimeSpan(0, 0, 300));
			if (num == 0)
			{
				ServiceController serviceController = new ServiceController("W3SVC");
				if (serviceController.Status == ServiceControllerStatus.Running)
				{
					flag = false;
					ULS.SendTraceTag(1768454520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IIS restarted successfully.");
				}
				else
				{
					ULS.SendTraceTag(1768454521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IISReset returned successfully, but w3svc is not started.  Starting w3svc now.");
					serviceController.Start();
					serviceController.Refresh();
					if (serviceController.Status == ServiceControllerStatus.Running)
					{
						flag = false;
						ULS.SendTraceTag(1768454522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "w3svc was started successfully.");
					}
					else
					{
						ULS.SendTraceTag(1768454753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "w3svc was not started successfully.");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1768454754u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IIS Reset returned with the error code {0}", num.ToString(NumberFormatInfo.InvariantInfo));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1768454755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following exception was thrown while trying to restart iis: {0}", ex.Message);
		}
		if (flag)
		{
			ULS.SendTraceTag(1768454756u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An error occurred while restarting IIS.  Run iisreset manually.");
		}
		return !flag;
	}

	public static bool SetWatsonHeadless(bool enable)
	{
		using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("Software\\Microsoft\\Windows\\Windows Error Reporting\\Consent"))
		{
			if (registryKey == null)
			{
				return false;
			}
			if (enable)
			{
				registryKey.SetValue("ULSException14", 4);
				registryKey.SetValue("ULSShipAssert12", 4);
				registryKey.SetValue("ULSClientScriptException14", 4);
			}
			else
			{
				registryKey.DeleteValue("ULSException14", throwOnMissingValue: false);
				registryKey.DeleteValue("ULSShipAssert12", throwOnMissingValue: false);
				registryKey.DeleteValue("ULSClientScriptException14", throwOnMissingValue: false);
			}
		}
		return true;
	}

	public static void AddBindingInIIS(string serverComment, int port, bool isSSL)
	{
		ULS.SendTraceTag(2885664u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to add binding to IIS site: {0} at port {1} SSL = {2}", serverComment, port, isSSL);
		if (SPIisWebSite.LookupByServerComment(serverComment, out var instanceId))
		{
			using (SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId))
			{
				if (isSSL)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					string[] secureBindings = sPIisWebSite.SecureBindings;
					string[] array = secureBindings;
					foreach (string key in array)
					{
						dictionary[key] = null;
					}
					dictionary[string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[1] { port })] = null;
					string[] array2 = new string[dictionary.Count];
					dictionary.Keys.CopyTo(array2, 0);
					sPIisWebSite.SecureBindings = array2;
				}
				else
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					string[] serverBindings = sPIisWebSite.ServerBindings;
					string[] array3 = serverBindings;
					foreach (string key2 in array3)
					{
						dictionary2[key2] = null;
					}
					dictionary2[string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[1] { port })] = null;
					string[] array4 = new string[dictionary2.Count];
					dictionary2.Keys.CopyTo(array4, 0);
					sPIisWebSite.ServerBindings = array4;
				}
				sPIisWebSite.Update();
				ULS.SendTraceTag(2885665u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succeeded in adding binding to IIS site: {0} at port {1} SSL = {2}", serverComment, port, isSSL);
				return;
			}
		}
		ULS.SendTraceTag(2885666u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed while adding binding to IIS site: {0} at port {1} SSL = {2}. LookupByServerComment failed.", serverComment, port, isSSL);
	}

	public static void RemoveBindingFromIIS(string serverComment, int port, bool isSSL)
	{
		ULS.SendTraceTag(2885667u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to remove binding for IIS site: {0} at port {1} SSL = {2}", serverComment, port, isSSL);
		if (SPIisWebSite.LookupByServerComment(serverComment, out var instanceId))
		{
			using (SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId))
			{
				string strB = string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[1] { port });
				if (isSSL)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					string[] secureBindings = sPIisWebSite.SecureBindings;
					string[] array = secureBindings;
					foreach (string text in array)
					{
						if (string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) != 0)
						{
							dictionary[text] = null;
						}
					}
					string[] array2 = new string[dictionary.Count];
					dictionary.Keys.CopyTo(array2, 0);
					sPIisWebSite.SecureBindings = array2;
				}
				else
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					string[] serverBindings = sPIisWebSite.ServerBindings;
					string[] array3 = serverBindings;
					foreach (string text2 in array3)
					{
						if (string.Compare(text2, strB, StringComparison.OrdinalIgnoreCase) != 0)
						{
							dictionary2[text2] = null;
						}
					}
					string[] array4 = new string[dictionary2.Count];
					dictionary2.Keys.CopyTo(array4, 0);
					sPIisWebSite.ServerBindings = array4;
				}
				sPIisWebSite.Update();
				ULS.SendTraceTag(2885696u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succeeded in removing binding from IIS site: {0} at port {1} SSL = {2}", serverComment, port, isSSL);
				return;
			}
		}
		ULS.SendTraceTag(2885697u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed while removing binding from IIS site: {0} at port {1} SSL = {2}. LookupByServerComment failed.", serverComment, port, isSSL);
	}
}
