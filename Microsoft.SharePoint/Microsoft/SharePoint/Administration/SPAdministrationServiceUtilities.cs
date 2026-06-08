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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C58 RID: 3160
	[SubsetCallableType]
	internal static class SPAdministrationServiceUtilities
	{
		// Token: 0x170028BD RID: 10429
		// (get) Token: 0x06008831 RID: 34865 RVA: 0x003C2E88 File Offset: 0x003C1088
		[SubsetCallableIncludeInternalMember]
		internal static CultureInfo ServerCulture
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				if (SPAdministrationServiceUtilities.s_ServerCulture == null)
				{
					SPAdministrationServiceUtilities.s_ServerCulture = SPAdministrationServiceUtilities.ServerCultureFromVersion(16, true);
				}
				return SPAdministrationServiceUtilities.s_ServerCulture;
			}
		}

		// Token: 0x06008832 RID: 34866 RVA: 0x003C2F2C File Offset: 0x003C112C
		internal static CultureInfo ServerCultureFromVersion(int version, bool useFallback)
		{
			CultureInfo retval = null;
			SecurityContext.RunAsProcess(delegate
			{
				try
				{
					int num = CultureInfo.InstalledUICulture.LCID;
					string text = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + version + ".0\\ServerLanguage";
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text, false);
					string[] valueNames = registryKey.GetValueNames();
					if (valueNames != null && valueNames.Length > 0)
					{
						num = int.Parse(valueNames[0], NumberStyles.Number);
					}
					retval = new CultureInfo(num, false);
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

		// Token: 0x06008833 RID: 34867 RVA: 0x003C3018 File Offset: 0x003C1218
		internal static List<int> LanguagePackInstalled(int version)
		{
			List<int> list = new List<int>();
			SecurityContext.RunAsProcess(delegate
			{
				try
				{
					string text = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + version + ".0\\InstalledLanguages";
					RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text, false);
					string[] valueNames = registryKey.GetValueNames();
					if (valueNames != null && valueNames.Length > 0)
					{
						foreach (string text2 in valueNames)
						{
							int num = int.Parse(text2, NumberStyles.Number, CultureInfo.InvariantCulture);
							list.Add(num);
						}
					}
				}
				catch (Exception)
				{
				}
			});
			return list;
		}

		// Token: 0x06008834 RID: 34868 RVA: 0x003C3054 File Offset: 0x003C1254
		internal static string GetWindowsDirectory()
		{
			string text = Environment.ExpandEnvironmentVariables("%windir%");
			if (string.IsNullOrEmpty(text))
			{
				using (ManagementClass managementClass = new ManagementClass("Win32_OperatingSystem"))
				{
					foreach (ManagementBaseObject managementBaseObject in managementClass.GetInstances())
					{
						ManagementObject managementObject = (ManagementObject)managementBaseObject;
						using (managementObject)
						{
							if (text == null)
							{
								text = managementObject["WindowsDirectory"].ToString();
							}
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06008835 RID: 34869 RVA: 0x003C3108 File Offset: 0x003C1308
		internal static string GetWindowsTempDirectory()
		{
			return SPAdministrationServiceUtilities.GetWindowsDirectory() + "\\Temp";
		}

		// Token: 0x170028BE RID: 10430
		// (get) Token: 0x06008836 RID: 34870 RVA: 0x003C311C File Offset: 0x003C131C
		internal static string WWWRootPath
		{
			get
			{
				string text = SPAdministrationServiceUtilities.m_wwwRootPath;
				if (string.IsNullOrEmpty(text))
				{
					text = SPAdministrationServiceUtilities.GetLocalMachineRegistryValue("SOFTWARE\\Microsoft\\INetStp", "PathWWWRoot");
					if (string.IsNullOrEmpty(text))
					{
						text = Environment.ExpandEnvironmentVariables("%SystemDrive%") + "\\Inetpub\\wwwroot";
					}
					SPAdministrationServiceUtilities.m_wwwRootPath = text;
				}
				return text;
			}
		}

		// Token: 0x170028BF RID: 10431
		// (get) Token: 0x06008837 RID: 34871 RVA: 0x003C316B File Offset: 0x003C136B
		internal static string LocalSettingsPath
		{
			get
			{
				return SPAdministrationServiceUtilities.WWWRootPath + "\\wss\\";
			}
		}

		// Token: 0x170028C0 RID: 10432
		// (get) Token: 0x06008838 RID: 34872 RVA: 0x003C317C File Offset: 0x003C137C
		internal static string ConfigurationDirectoryPath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd(new char[] { '\\' }) + "\\Microsoft\\SharePoint\\";
			}
		}

		// Token: 0x170028C1 RID: 10433
		// (get) Token: 0x06008839 RID: 34873 RVA: 0x003C31AC File Offset: 0x003C13AC
		internal static string ConfigurationCacheDirectoryPath
		{
			get
			{
				return SPAdministrationServiceUtilities.ConfigurationDirectoryPath + "Config\\";
			}
		}

		// Token: 0x170028C2 RID: 10434
		// (get) Token: 0x0600883A RID: 34874 RVA: 0x003C31BD File Offset: 0x003C13BD
		internal static string VdirPath
		{
			get
			{
				return SPAdministrationServiceUtilities.LocalSettingsPath + "VirtualDirectories\\";
			}
		}

		// Token: 0x0600883B RID: 34875 RVA: 0x003C31D0 File Offset: 0x003C13D0
		public static bool IsCurrentUserMachineAdmin()
		{
			bool flag;
			using (WindowsIdentity current = WindowsIdentity.GetCurrent())
			{
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
				flag = windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
			}
			return flag;
		}

		// Token: 0x0600883C RID: 34876 RVA: 0x003C3214 File Offset: 0x003C1414
		public static string GetRootSetupPath(string strSubdir)
		{
			string localMachineRegistryValue = SPAdministrationServiceUtilities.GetLocalMachineRegistryValue(SPAdministrationServiceUtilities.VKEY_FPSEVer, "Location");
			FileInfo fileInfo;
			if (localMachineRegistryValue[localMachineRegistryValue.Length - 1] == '\\')
			{
				fileInfo = new FileInfo(localMachineRegistryValue);
			}
			else
			{
				fileInfo = new FileInfo(localMachineRegistryValue + "\\");
			}
			return fileInfo.Directory.Parent.FullName + "\\" + strSubdir;
		}

		// Token: 0x0600883D RID: 34877 RVA: 0x003C327C File Offset: 0x003C147C
		public static string GetLocalMachineRegistryValue(string path, string keyName)
		{
			string text;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(path))
			{
				if (registryKey == null)
				{
					text = null;
				}
				else
				{
					try
					{
						string text2 = (string)registryKey.GetValue(keyName);
						text = text2;
					}
					catch (InvalidCastException)
					{
						text = null;
					}
				}
			}
			return text;
		}

		// Token: 0x0600883E RID: 34878 RVA: 0x003C32DC File Offset: 0x003C14DC
		public static int RunCommand(string strCommand, string strArguments, TimeSpan tsMaxWait)
		{
			if (strCommand == null)
			{
				throw new ArgumentNullException();
			}
			int num = -1;
			using (Process process = new Process())
			{
				process.StartInfo.FileName = strCommand;
				process.StartInfo.Arguments = strArguments;
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.RedirectStandardError = true;
				process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				process.StartInfo.CreateNoWindow = true;
				process.Start();
				using (SPAdministrationServiceUtilities.StreamReaderHelper streamReaderHelper = new SPAdministrationServiceUtilities.StreamReaderHelper(process.StandardOutput))
				{
					using (SPAdministrationServiceUtilities.StreamReaderHelper streamReaderHelper2 = new SPAdministrationServiceUtilities.StreamReaderHelper(process.StandardError))
					{
						Thread thread = new Thread(new ThreadStart(streamReaderHelper.Read));
						Thread thread2 = new Thread(new ThreadStart(streamReaderHelper2.Read));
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
									throw new global::System.TimeoutException();
								}
							}
						}
						finally
						{
							thread.Join();
							thread2.Join();
						}
						num = process.ExitCode;
					}
				}
			}
			return num;
		}

		// Token: 0x0600883F RID: 34879 RVA: 0x003C343C File Offset: 0x003C163C
		public static bool TryToRestartIis()
		{
			bool flag = true;
			try
			{
				ULS.SendTraceTag(1768454519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Attempting to restart IIS.");
				int num = SPAdministrationServiceUtilities.RunCommand("iisreset.exe", "/restart /noforce", new TimeSpan(0, 0, 300));
				if (num == 0)
				{
					ServiceController serviceController = new ServiceController("W3SVC");
					if (serviceController.Status == ServiceControllerStatus.Running)
					{
						flag = false;
						ULS.SendTraceTag(1768454520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IIS restarted successfully.");
					}
					else
					{
						ULS.SendTraceTag(1768454521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "IISReset returned successfully, but w3svc is not started.  Starting w3svc now.");
						serviceController.Start();
						serviceController.Refresh();
						if (serviceController.Status == ServiceControllerStatus.Running)
						{
							flag = false;
							ULS.SendTraceTag(1768454522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "w3svc was started successfully.");
						}
						else
						{
							ULS.SendTraceTag(1768454753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "w3svc was not started successfully.");
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1768454754U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IIS Reset returned with the error code {0}", new object[] { num.ToString(NumberFormatInfo.InvariantInfo) });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1768454755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following exception was thrown while trying to restart iis: {0}", new object[] { ex.Message });
			}
			if (flag)
			{
				ULS.SendTraceTag(1768454756U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An error occurred while restarting IIS.  Run iisreset manually.");
			}
			return !flag;
		}

		// Token: 0x06008840 RID: 34880 RVA: 0x003C35A0 File Offset: 0x003C17A0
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
					registryKey.DeleteValue("ULSException14", false);
					registryKey.DeleteValue("ULSShipAssert12", false);
					registryKey.DeleteValue("ULSClientScriptException14", false);
				}
			}
			return true;
		}

		// Token: 0x06008841 RID: 34881 RVA: 0x003C3640 File Offset: 0x003C1840
		public static void AddBindingInIIS(string serverComment, int port, bool isSSL)
		{
			ULS.SendTraceTag(2885664U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to add binding to IIS site: {0} at port {1} SSL = {2}", new object[] { serverComment, port, isSSL });
			int num;
			if (SPIisWebSite.LookupByServerComment(serverComment, out num))
			{
				using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
				{
					if (isSSL)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						string[] secureBindings = spiisWebSite.SecureBindings;
						foreach (string text in secureBindings)
						{
							dictionary[text] = null;
						}
						dictionary[string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[] { port })] = null;
						string[] array2 = new string[dictionary.Count];
						dictionary.Keys.CopyTo(array2, 0);
						spiisWebSite.SecureBindings = array2;
					}
					else
					{
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						string[] serverBindings = spiisWebSite.ServerBindings;
						foreach (string text2 in serverBindings)
						{
							dictionary2[text2] = null;
						}
						dictionary2[string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[] { port })] = null;
						string[] array4 = new string[dictionary2.Count];
						dictionary2.Keys.CopyTo(array4, 0);
						spiisWebSite.ServerBindings = array4;
					}
					spiisWebSite.Update();
					ULS.SendTraceTag(2885665U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succeeded in adding binding to IIS site: {0} at port {1} SSL = {2}", new object[] { serverComment, port, isSSL });
					return;
				}
			}
			ULS.SendTraceTag(2885666U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed while adding binding to IIS site: {0} at port {1} SSL = {2}. LookupByServerComment failed.", new object[] { serverComment, port, isSSL });
		}

		// Token: 0x06008842 RID: 34882 RVA: 0x003C384C File Offset: 0x003C1A4C
		public static void RemoveBindingFromIIS(string serverComment, int port, bool isSSL)
		{
			ULS.SendTraceTag(2885667U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to remove binding for IIS site: {0} at port {1} SSL = {2}", new object[] { serverComment, port, isSSL });
			int num;
			if (SPIisWebSite.LookupByServerComment(serverComment, out num))
			{
				using (SPIisWebSite spiisWebSite = new SPIisWebSite(num))
				{
					string text = string.Format(CultureInfo.InvariantCulture, ":{0}:", new object[] { port });
					if (isSSL)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						string[] secureBindings = spiisWebSite.SecureBindings;
						foreach (string text2 in secureBindings)
						{
							if (string.Compare(text2, text, StringComparison.OrdinalIgnoreCase) != 0)
							{
								dictionary[text2] = null;
							}
						}
						string[] array2 = new string[dictionary.Count];
						dictionary.Keys.CopyTo(array2, 0);
						spiisWebSite.SecureBindings = array2;
					}
					else
					{
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						string[] serverBindings = spiisWebSite.ServerBindings;
						foreach (string text3 in serverBindings)
						{
							if (string.Compare(text3, text, StringComparison.OrdinalIgnoreCase) != 0)
							{
								dictionary2[text3] = null;
							}
						}
						string[] array4 = new string[dictionary2.Count];
						dictionary2.Keys.CopyTo(array4, 0);
						spiisWebSite.ServerBindings = array4;
					}
					spiisWebSite.Update();
					ULS.SendTraceTag(2885696U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succeeded in removing binding from IIS site: {0} at port {1} SSL = {2}", new object[] { serverComment, port, isSSL });
					return;
				}
			}
			ULS.SendTraceTag(2885697U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed while removing binding from IIS site: {0} at port {1} SSL = {2}. LookupByServerComment failed.", new object[] { serverComment, port, isSSL });
		}

		// Token: 0x04004C61 RID: 19553
		internal const string VKEY_HKLM = "HKEY_LOCAL_MACHINE\\";

		// Token: 0x04004C62 RID: 19554
		internal const int V3BuildVersion = 12;

		// Token: 0x04004C63 RID: 19555
		internal const int MajorBuildVersion = 16;

		// Token: 0x04004C64 RID: 19556
		internal const string VKEY_FPSE = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

		// Token: 0x04004C65 RID: 19557
		internal const string VKEY_ROOT = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

		// Token: 0x04004C66 RID: 19558
		internal const string c_strDWHeadlessKey = "SOFTWARE\\Microsoft\\PCHealth\\ErrorReporting\\DW";

		// Token: 0x04004C67 RID: 19559
		internal const string c_strDWHeadlessValue = "DWAllQueuesHeadless";

		// Token: 0x04004C68 RID: 19560
		internal static readonly string VKEY_FPSEVer = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\" + 16 + ".0";

		// Token: 0x04004C69 RID: 19561
		private static string m_wwwRootPath = "";

		// Token: 0x04004C6A RID: 19562
		private static CultureInfo s_ServerCulture;

		// Token: 0x02000C59 RID: 3161
		private class StreamReaderHelper : IDisposable
		{
			// Token: 0x06008844 RID: 34884 RVA: 0x003C3A63 File Offset: 0x003C1C63
			internal StreamReaderHelper(StreamReader sr)
			{
				this.m_sr = sr;
			}

			// Token: 0x06008845 RID: 34885 RVA: 0x003C3A72 File Offset: 0x003C1C72
			internal void Read()
			{
				this.m_sr.ReadToEnd();
			}

			// Token: 0x06008846 RID: 34886 RVA: 0x003C3A80 File Offset: 0x003C1C80
			public void Dispose()
			{
				if (this.m_sr != null)
				{
					this.m_sr.Dispose();
					this.m_sr = null;
					GC.SuppressFinalize(this);
				}
			}

			// Token: 0x04004C6B RID: 19563
			private StreamReader m_sr;
		}
	}
}
