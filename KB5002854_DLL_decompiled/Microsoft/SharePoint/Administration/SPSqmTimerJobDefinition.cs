using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("AEC936BD-0A6C-4E78-A8E8-8F637B38E6E6")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSqmTimerJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-ceip-datacollection";

	private static string wssRegPath = SPAdministrationServiceUtilities.VKEY_FPSEVer + "\\WSS";

	private static string serverRoleRegPath = wssRegPath;

	private static string serverRoleRegName = "ServerRole";

	private static string setupTypeRegPath = wssRegPath;

	private static string setupTypeRegName = "SetupType";

	public override string DisplayName => SPResource.GetString("SqmTimerJobTitle");

	public override string Description => SPResource.GetString("SQMJobDescription");

	public SPSqmTimerJobDefinition()
	{
	}

	public SPSqmTimerJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.Job)
	{
	}

	private void TestWriteFile()
	{
		string[] array = new string[4]
		{
			SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH),
			SPUtility.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH),
			SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH),
			SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SOAP_PATH)
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			FileInfo fileInfo = null;
			StreamWriter streamWriter = null;
			try
			{
				fileInfo = new FileInfo(text + "\\WSS-TestWrite.temp");
				streamWriter = fileInfo.AppendText();
				streamWriter.Write(DateTime.Now.ToString("mmddyyy-hhmm", CultureInfo.InvariantCulture));
			}
			catch (IOException ex)
			{
				ULSEvent.eventWSSCannotWriteFile.Send(string.Empty, "WSS-TestWrite.temp", text, ex.Message);
			}
			catch (SecurityException ex2)
			{
				ULSEvent.eventWSSCannotWriteFile.Send(string.Empty, "WSS-TestWrite.temp", text, ex2.Message);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(943220579u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not write test file to {0}. {1}", text, ex3.Message);
			}
			finally
			{
				try
				{
					streamWriter.Close();
					fileInfo.Delete();
				}
				catch
				{
				}
			}
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		TestWriteFile();
		long num = 0L;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		uint num5 = 0u;
		uint num6 = 0u;
		uint num7 = 0u;
		uint num8 = 0u;
		uint num9 = 0u;
		uint num10 = 0u;
		uint num11 = 0u;
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
			{
				SQM.AddTo1WideStream(SQMDP.DATAID_SIZECONTENTDBS, Convert.ToUInt32(contentDatabase.GetSizeInMB()));
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetAllListsCount())
				{
					using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
					while (sqlDataReader.Read())
					{
						num += sqlDataReader.GetInt64(0);
					}
				}
				using (SqlCommand command = new SqlCommand("EXEC sp_spaceused 'AllWebs', false"))
				{
					using SqlDataReader sqlDataReader2 = contentDatabase.SqlSession.ExecuteReader(command, CommandBehavior.Default);
					char[] array = new char[10];
					while (sqlDataReader2.Read())
					{
						long chars = sqlDataReader2.GetChars(1, 0L, array, 0, 10);
						string s = new string(array, 0, (int)chars);
						num2 += uint.Parse(s, CultureInfo.InvariantCulture);
					}
				}
				using (SqlCommand command2 = new SqlCommand("EXEC sp_spaceused 'AllSites', false"))
				{
					using SqlDataReader sqlDataReader3 = contentDatabase.SqlSession.ExecuteReader(command2, CommandBehavior.Default);
					char[] array2 = new char[10];
					while (sqlDataReader3.Read())
					{
						long chars2 = sqlDataReader3.GetChars(1, 0L, array2, 0, 10);
						string s2 = new string(array2, 0, (int)chars2);
						num3 += uint.Parse(s2, CultureInfo.InvariantCulture);
					}
				}
				using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_GetAlertsSqmData();
				using SqlDataReader sqlDataReader4 = contentDatabase.SqlSession.ExecuteReader(sPSqlCommand2, CommandBehavior.Default);
				while (sqlDataReader4.Read())
				{
					num4 += (uint)sqlDataReader4.GetInt32(0);
					num5 += (uint)sqlDataReader4.GetInt32(1);
					num6 += (uint)sqlDataReader4.GetInt32(2);
					num7 += (uint)sqlDataReader4.GetInt32(3);
					num8 += (uint)sqlDataReader4.GetInt32(4);
				}
			}
			if (webApplication.RecycleBinEnabled && webApplication.RecycleBinRetentionPeriod >= 0)
			{
				num9 += (uint)webApplication.RecycleBinRetentionPeriod;
				num10++;
			}
			if (num11 < webApplication.MaxItemsPerThrottledOperation)
			{
				num11 = webApplication.MaxItemsPerThrottledOperation;
			}
		}
		SQM.SetDpValue(SQMDP.DATAID_TOTALFARMLISTS, Convert.ToUInt32(num));
		SQM.SetDpValue(SQMDP.DATAID_TOTALFARMWEBS, num2);
		SQM.SetDpValue(SQMDP.DATAID_TOTALFARMSITES, num3);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSTOTAL, num4 + num5);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSIMMEDIATE, num4);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSDIGEST, num5);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSITEM, num6);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSLIST, num7);
		SQM.SetDpValue(SQMDP.DATAID_ALERTSCUSTOM, num8);
		SQM.SetDpValue(SQMDP.DATAID_THROTTELLIMIT, num11);
		if (num10 != 0)
		{
			SQM.SetDpValue(SQMDP.DATAID_RECYCLETIMESETTING, num9 / num10);
		}
		SQM.SetDpValue(SQMDP.DATAID_SOLUTIONFARMSOLUTIONCOUNT, (uint)SPFarm.Local.Solutions.Count);
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(serverRoleRegPath, writable: false))
		{
			if (registryKey != null && registryKey.GetValue(serverRoleRegName) is string str)
			{
				int num12 = -1;
				if (SPUtility.StsCompareStrings(str, "SINGLESERVER"))
				{
					num12 = 0;
				}
				else if (SPUtility.StsCompareStrings(str, "WFE"))
				{
					num12 = 1;
				}
				else if (SPUtility.StsCompareStrings(str, "APPLICATION"))
				{
					num12 = 2;
				}
				if (num12 != -1)
				{
					SQM.SetDpValue(SQMDP.DATAID_SERVERROLE, Convert.ToUInt32(num12));
				}
			}
		}
		if (SPFarm.Joined)
		{
			uint hashCode = (uint)SPFarm.Local.Id.GetHashCode();
			SQM.SetDpValue(SQMDP.DATAID_SERVERFARMID, hashCode);
			Version buildVersion = SPFarm.Local.BuildVersion;
			SQM.SetDpValue(SQMDP.DATAID_BUILDVERSION, Convert.ToUInt32(buildVersion.MinorRevision));
			SQM.SetDpValue(SQMDP.DATAID_SERVERNUMFARMSERVERS, (uint)SPFarm.Local.Servers.Count);
			uint num13 = 0u;
			foreach (SPServer server in SPFarm.Local.Servers)
			{
				foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
				{
					SPDatabaseServiceInstance sPDatabaseServiceInstance = serviceInstance as SPDatabaseServiceInstance;
					if (sPDatabaseServiceInstance != null)
					{
						num13++;
					}
				}
			}
			SQM.SetDpValue(SQMDP.DATAID_SQLNUMFARMSERVERS, num13);
		}
		using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(setupTypeRegPath, writable: false))
		{
			if (registryKey2 != null && registryKey2.GetValue(setupTypeRegName) is string text)
			{
				string str2 = text.ToUpper(CultureInfo.InvariantCulture);
				uint num14 = 7u;
				num14 = ((!SPUtility.StsCompareStrings(str2, "CLEAN_INSTALL")) ? (SPUtility.StsCompareStrings(str2, "REPAIR") ? 1u : (SPUtility.StsCompareStrings(str2, "V2V_INPLACE_UPGRADE") ? 2u : (SPUtility.StsCompareStrings(str2, "V2V_GRADUAL_UPGRADE") ? 3u : (SPUtility.StsCompareStrings(str2, "B2B_UPGRADE") ? 4u : (SPUtility.StsCompareStrings(str2, "UNINSTALL") ? 5u : ((!SPUtility.StsCompareStrings(str2, "SKU2SKU_UPGRADE")) ? 7u : 6u)))))) : 0u);
				if (num14 != 7)
				{
					SQM.SetDpValue(SQMDP.DATAID_SETUPTYPE, num14);
				}
			}
		}
		SQM.SetDpBitsOr(SQMDP.DATAID_SERVERAPPLICATION, 1u);
		if (null != SPConfigurationDatabase.Local)
		{
			SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
			using SqlCommand command3 = new SqlCommand("SELECT SERVERPROPERTY('productversion'), SERVERPROPERTY('edition')");
			using SqlDataReader sqlDataReader5 = sqlSession.ExecuteReader(command3, CommandBehavior.CloseConnection);
			if (sqlDataReader5.Read())
			{
				string text2 = sqlDataReader5.GetString(1);
				uint value = 1u;
				if ("Desktop Engine" == text2 || "Embedded Edition (Windows)" == text2)
				{
					value = 2u;
				}
				else if ("Desktop Engine (Windows)" == text2)
				{
					value = 3u;
				}
				else if ("Express Edition" == text2)
				{
					value = 4u;
				}
				SQM.SetDpValue(SQMDP.DATAID_DATABASETYPE, value);
				Version version = new Version(sqlDataReader5.GetString(0));
				SQM.SetDpValue(SQMDP.DATAID_DATABASEVERSION, (uint)((version.Major << 24) | (version.Minor << 16) | version.Build));
			}
		}
		SQM.SetDpValue(SQMDP.DATAID_NUMBEROFVIRTUALSERVERS, (uint)SPWebService.ContentService.WebApplications.Count);
		SQM.SetDpValue(SQMDP.DATAID_SERVERSKULANG, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
		Version buildVersion2 = base.Farm.BuildVersion;
		SQM.SetDpValue(SQMDP.DATAID_SERVERMAJORMINORCODE, (uint)((buildVersion2.Major << 16) | buildVersion2.Minor));
		SQM.SetDpValue(SQMDP.DATAID_SERVERPRODUCTVER, (uint)buildVersion2.Revision);
	}
}
