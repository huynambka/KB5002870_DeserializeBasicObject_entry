using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Portal.Administration;

[Guid("BDAD7BBE-F177-493F-9C4D-0A54B29735FA")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = true)]
internal sealed class SkuUpgradeJob : ConversionJob
{
	public const string JobName = "SkuUpgradeJob";

	private const string PsConfigFeaturesAndServicesInstallTaskName = "-cmd services -install -cmd installfeatures";

	internal const string ComponentsToRegisterRegistryName = "ComponentsToRegister";

	internal const string OfficeServerPremiumGuid = "{7ED6CD55-B479-4EB7-A529-E99A24C10BD3}";

	internal const string ExcelServicesSolutionGuid = "{A992B0F0-7B6B-4315-B687-649DCAEEF726}";

	private static readonly string ConfigPath = SPUtility.GetCurrentGenericSetupPath("config");

	private static readonly string ExtendedXmlPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\extended", 0);

	private static readonly string TemplateAdminExtendedPath = SPUtility.GetCurrentGenericSetupPath("template\\admin\\extended");

	private static readonly string TemplateAdminPath = SPUtility.GetCurrentGenericSetupPath("template\\admin");

	private static readonly string XmlPath = SPUtility.GetVersionedGenericSetupPath("template\\xml", 0);

	private string m_psConfigFullPath;

	internal string PsConfigFullPath
	{
		get
		{
			if (m_psConfigFullPath == null)
			{
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("BIN");
				m_psConfigFullPath = Path.Combine(currentGenericSetupPath, "psconfig.exe");
			}
			return m_psConfigFullPath;
		}
	}

	public override string DisplayName => StringResourceManager.GetString((LocStringId)7013);

	public override string Description => StringResourceManager.GetString((LocStringId)7014);

	public SkuUpgradeJob()
	{
	}

	internal SkuUpgradeJob(string name, SPService service)
		: base(name, service)
	{
	}

	internal static SPJobDefinition RegisterToRunNow(Guid fromProduct, Guid toProduct)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		SkuUpgradeJob skuUpgradeJob = null;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<PortalService>(string.Empty);
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				skuUpgradeJob = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<SkuUpgradeJob>("SkuUpgradeJob");
				if ((SPPersistedObject)null == (SPPersistedObject)(object)skuUpgradeJob)
				{
					skuUpgradeJob = new SkuUpgradeJob("SkuUpgradeJob", value);
					((SPJobDefinition)skuUpgradeJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
					skuUpgradeJob.FromProduct = fromProduct;
					skuUpgradeJob.ToProduct = toProduct;
					((SPPersistedObject)skuUpgradeJob).Update();
					return (SPJobDefinition)(object)skuUpgradeJob;
				}
				ULS.SendTraceTag(946432877u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "A SkuUpgradeJob already exists in the system. Check it's status on the 'Status of running Timer jobs' page");
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7011), new object[1] { ((SPPersistedObject)skuUpgradeJob).DisplayName }));
			}
			ULS.SendTraceTag(946432878u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Portal service not found in farm");
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)7007));
		}
		ULS.SendTraceTag(946432879u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Local farm not found");
		throw new InvalidOperationException();
	}

	public override void Execute(SPJobState jobState)
	{
		try
		{
			ULS.SendTraceTag(946432880u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Executing SkuUpgradeJob");
			string text = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\ComponentsToRegister";
			ULS.SendTraceTag(946432882u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Opening ComponentsToRegister registry key {{{0}}}", text);
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
			{
				if (registryKey == null)
				{
					string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7002), new object[1] { text });
					throw new SkuUpgradeJobException(message);
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				bool flag = false;
				string[] array = subKeyNames;
				foreach (string text2 in array)
				{
					if (text2.Substring(9, 4).Equals("1167", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						string text3 = Path.Combine(text, text2);
						ULS.SendTraceTag(1701326969u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Opening ComponentsToRegister registry key {{{0}}} for writing", text3);
						using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(text3, writable: true))
						{
							ULS.SendTraceTag(1701326970u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Writing Premium solution id {{{0}}} key value under registry key {{{1}}}", "{7ED6CD55-B479-4EB7-A529-E99A24C10BD3}", registryKey2.Name);
							registryKey2.SetValue("{7ED6CD55-B479-4EB7-A529-E99A24C10BD3}", string.Empty);
							registryKey2.SetValue("{A992B0F0-7B6B-4315-B687-649DCAEEF726}", string.Empty);
						}
						break;
					}
				}
				if (!flag)
				{
					string message2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7003), new object[1] { text });
					throw new SkuUpgradeJobException(message2);
				}
			}
			int num = -1;
			ULS.SendTraceTag(946432884u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Running post-setup configuration services and features install task");
			if (ExecuteProcess(PsConfigFullPath, "-cmd services -install -cmd installfeatures") != 0)
			{
				string message3 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7008), new object[1] { "-cmd services -install -cmd installfeatures" });
				throw new SkuUpgradeJobException(message3);
			}
			ULS.SendTraceTag(946432885u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Successfully completed post-setup configuration services and features install task");
			CopyFormsServerSupportFiles();
			CopyExcelServerSupportFiles();
			CopyAccessServerSupportFiles();
			base.Execute(jobState);
			ULS.SendTraceTag(946433076u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Successfully executed SkuUpgradeJob");
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946433077u, ULSCat.msoulscat_OSRV_SetupUpgrade, ex);
			throw;
		}
	}

	private static void CopyExcelServerSupportFiles()
	{
		ULS.SendTraceTag(946433078u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "Start copying Excel Server files.");
		try
		{
			string extendedXmlPath = ExtendedXmlPath;
			string[][] array = new string[2][]
			{
				new string[2] { XmlPath, "serverfilesExcelServer.xml" },
				new string[2] { ConfigPath, "stsadmcommands.xlsrv.extended.xml" }
			};
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				string path = array[i][0];
				string path2 = array[i][1];
				string text = Path.Combine(extendedXmlPath, path2);
				string text2 = Path.Combine(path, path2);
				if (!File.Exists(text))
				{
					ULS.SendTraceTag(946824753u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: source file '{0}' does not exist", text);
				}
				else if (!File.Exists(text2))
				{
					ULS.SendTraceTag(946824754u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: copying '{0}' to '{1}'", text, text2);
					File.Copy(text, text2);
				}
				else
				{
					ULS.SendTraceTag(946824755u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: destination file '{0}' already exists - no need to overwrite", text2);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(946433081u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "SkuUpgradeJob: Copying Excel Server files failed. See next exception.");
			throw;
		}
		ULS.SendTraceTag(946433121u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "SkuUpgradeJob: Finished copying Excel Server files.");
	}

	private static void CopyAccessServerSupportFiles()
	{
		ULS.SendTraceTag(1718104952u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "Start copying Access Server files.");
		try
		{
			string templateAdminExtendedPath = TemplateAdminExtendedPath;
			string[][] array = new string[1][] { new string[2] { TemplateAdminPath, "admin.sitemap.accsrv.xml" } };
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				string path = array[i][0];
				string path2 = array[i][1];
				string text = Path.Combine(templateAdminExtendedPath, path2);
				string text2 = Path.Combine(path, path2);
				if (!File.Exists(text))
				{
					ULS.SendTraceTag(1718104953u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: source file '{0}' does not exist", text);
				}
				else if (!File.Exists(text2))
				{
					ULS.SendTraceTag(1718104954u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: copying '{0}' to '{1}'", text, text2);
					File.Copy(text, text2);
				}
				else
				{
					ULS.SendTraceTag(1718105136u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: destination file '{0}' already exists - no need to overwrite", text2);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(1718105137u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "SkuUpgradeJob: Copying Access Server files failed. See next exception.");
			throw;
		}
		ULS.SendTraceTag(1718105138u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "SkuUpgradeJob: Finished copying Access Server files.");
	}

	private void CopyFormsServerSupportFiles()
	{
		ULS.SendTraceTag(946433122u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "Start copying Forms Server files.");
		try
		{
			string extendedXmlPath = ExtendedXmlPath;
			string[,] array = new string[2, 2]
			{
				{ XmlPath, "serverfiles_FormServer.xml" },
				{ ConfigPath, "stsadmcommands.ipfs.ex.xml" }
			};
			for (int i = 0; i <= array.GetUpperBound(0); i = checked(i + 1))
			{
				string path = array[i, 0];
				string path2 = array[i, 1];
				string text = Path.Combine(path, path2);
				if (!File.Exists(text))
				{
					ULS.SendTraceTag(946433123u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: copy to:{{{0}}}", text);
					File.Copy(Path.Combine(extendedXmlPath, path2), text);
				}
				else
				{
					ULS.SendTraceTag(946433124u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "SkuUpgradeJob: file already there:{{{0}}}", text);
				}
			}
		}
		catch
		{
			ULS.SendTraceTag(946433125u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "SkuUpgradeJob: Copying Forms Server files failed. See next exception.");
			throw;
		}
		ULS.SendTraceTag(946433126u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Medium, "SkuUpgradeJob: Finished copying Forms Server files.");
	}

	private int ExecuteProcess(string processName, string arguments)
	{
		ULS.SendTraceTag(946433127u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Entering ExecuteProcess({0}, {1})", processName, arguments);
		Process process = new Process();
		int num = -1;
		try
		{
			process.StartInfo.UseShellExecute = false;
			process.StartInfo.RedirectStandardOutput = true;
			process.StartInfo.FileName = processName;
			process.StartInfo.Arguments = arguments;
			ULS.SendTraceTag(946433128u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Starting process {0} with the commands {1}", processName, arguments);
			process.Start();
			ULS.SendTraceTag(946433129u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Waiting for process {0} to exit", processName);
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			process.Refresh();
			num = process.ExitCode;
			ULS.SendTraceTag(946433130u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Process {0} exited with code {1}", processName, num);
			ULS.SendTraceTag(946433131u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Process {0} output: {1}", processName, text);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(946433132u, ULSCat.msoulscat_OSRV_SetupUpgrade, ex);
		}
		finally
		{
			process.Close();
			ULS.SendTraceTag(946433133u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Exiting ExecuteProcess({0}, {1}) with exit code {2}", processName, arguments, num);
		}
		return num;
	}
}
