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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A0C RID: 2572
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("AEC936BD-0A6C-4E78-A8E8-8F637B38E6E6")]
	internal class SPSqmTimerJobDefinition : SPJobDefinition
	{
		// Token: 0x17001E97 RID: 7831
		// (get) Token: 0x06006BEA RID: 27626 RVA: 0x0032CFF8 File Offset: 0x0032B1F8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SqmTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x17001E98 RID: 7832
		// (get) Token: 0x06006BEB RID: 27627 RVA: 0x0032D00A File Offset: 0x0032B20A
		public override string Description
		{
			get
			{
				return SPResource.GetString("SQMJobDescription", new object[0]);
			}
		}

		// Token: 0x06006BEC RID: 27628 RVA: 0x0032D01C File Offset: 0x0032B21C
		public SPSqmTimerJobDefinition()
		{
		}

		// Token: 0x06006BED RID: 27629 RVA: 0x0032D024 File Offset: 0x0032B224
		public SPSqmTimerJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x06006BEE RID: 27630 RVA: 0x0032D030 File Offset: 0x0032B230
		private void TestWriteFile()
		{
			string[] array = new string[]
			{
				SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH),
				SPUtility.GetRootSetupPath(SPWebApplication.USER_LAYOUTS_PATH),
				SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SETTINGS_PATH),
				SPUtility.GetRootSetupPath(SPAdministrationWebApplication.ADMIN_SOAP_PATH)
			};
			foreach (string text in array)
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
					ULS.SendTraceTag(943220579U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Could not write test file to {0}. {1}", new object[] { text, ex3.Message });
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

		// Token: 0x06006BEF RID: 27631 RVA: 0x0032D1A8 File Offset: 0x0032B3A8
		public override void Execute(Guid targetInstanceId)
		{
			this.TestWriteFile();
			long num = 0L;
			uint num2 = 0U;
			uint num3 = 0U;
			uint num4 = 0U;
			uint num5 = 0U;
			uint num6 = 0U;
			uint num7 = 0U;
			uint num8 = 0U;
			uint num9 = 0U;
			uint num10 = 0U;
			uint num11 = 0U;
			foreach (SPWebApplication spwebApplication in SPWebService.ContentService.WebApplications)
			{
				foreach (SPDatabase spdatabase in spwebApplication.ContentDatabases)
				{
					SQM.AddTo1WideStream(SQMDP.DATAID_SIZECONTENTDBS, Convert.ToUInt32(spdatabase.GetSizeInMB()));
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetAllListsCount())
					{
						using (SqlDataReader sqlDataReader = spdatabase.SqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								num += sqlDataReader.GetInt64(0);
							}
						}
					}
					using (SqlCommand sqlCommand = new SqlCommand("EXEC sp_spaceused 'AllWebs', false"))
					{
						using (SqlDataReader sqlDataReader2 = spdatabase.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.Default))
						{
							char[] array = new char[10];
							while (sqlDataReader2.Read())
							{
								long chars = sqlDataReader2.GetChars(1, 0L, array, 0, 10);
								string text = new string(array, 0, (int)chars);
								num2 += uint.Parse(text, CultureInfo.InvariantCulture);
							}
						}
					}
					using (SqlCommand sqlCommand2 = new SqlCommand("EXEC sp_spaceused 'AllSites', false"))
					{
						using (SqlDataReader sqlDataReader3 = spdatabase.SqlSession.ExecuteReader(sqlCommand2, CommandBehavior.Default))
						{
							char[] array2 = new char[10];
							while (sqlDataReader3.Read())
							{
								long chars2 = sqlDataReader3.GetChars(1, 0L, array2, 0, 10);
								string text2 = new string(array2, 0, (int)chars2);
								num3 += uint.Parse(text2, CultureInfo.InvariantCulture);
							}
						}
					}
					using (SPSqlCommand spsqlCommand2 = SPStoredProceduresContent.proc_GetAlertsSqmData())
					{
						using (SqlDataReader sqlDataReader4 = spdatabase.SqlSession.ExecuteReader(spsqlCommand2, CommandBehavior.Default))
						{
							while (sqlDataReader4.Read())
							{
								num4 += (uint)sqlDataReader4.GetInt32(0);
								num5 += (uint)sqlDataReader4.GetInt32(1);
								num6 += (uint)sqlDataReader4.GetInt32(2);
								num7 += (uint)sqlDataReader4.GetInt32(3);
								num8 += (uint)sqlDataReader4.GetInt32(4);
							}
						}
					}
				}
				if (spwebApplication.RecycleBinEnabled && spwebApplication.RecycleBinRetentionPeriod >= 0)
				{
					num9 += (uint)spwebApplication.RecycleBinRetentionPeriod;
					num10 += 1U;
				}
				if (num11 < spwebApplication.MaxItemsPerThrottledOperation)
				{
					num11 = spwebApplication.MaxItemsPerThrottledOperation;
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
			if (num10 > 0U)
			{
				SQM.SetDpValue(SQMDP.DATAID_RECYCLETIMESETTING, num9 / num10);
			}
			SQM.SetDpValue(SQMDP.DATAID_SOLUTIONFARMSOLUTIONCOUNT, (uint)SPFarm.Local.Solutions.Count);
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPSqmTimerJobDefinition.serverRoleRegPath, false))
			{
				if (registryKey != null)
				{
					string text3 = registryKey.GetValue(SPSqmTimerJobDefinition.serverRoleRegName) as string;
					if (text3 != null)
					{
						int num12 = -1;
						if (SPUtility.StsCompareStrings(text3, "SINGLESERVER"))
						{
							num12 = 0;
						}
						else if (SPUtility.StsCompareStrings(text3, "WFE"))
						{
							num12 = 1;
						}
						else if (SPUtility.StsCompareStrings(text3, "APPLICATION"))
						{
							num12 = 2;
						}
						if (num12 != -1)
						{
							SQM.SetDpValue(SQMDP.DATAID_SERVERROLE, Convert.ToUInt32(num12));
						}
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
				uint num13 = 0U;
				foreach (SPServer spserver in SPFarm.Local.Servers)
				{
					foreach (SPServiceInstance spserviceInstance in spserver.ServiceInstances)
					{
						SPDatabaseServiceInstance spdatabaseServiceInstance = spserviceInstance as SPDatabaseServiceInstance;
						if (spdatabaseServiceInstance != null)
						{
							num13 += 1U;
						}
					}
				}
				SQM.SetDpValue(SQMDP.DATAID_SQLNUMFARMSERVERS, num13);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey(SPSqmTimerJobDefinition.setupTypeRegPath, false))
			{
				if (registryKey2 != null)
				{
					string text4 = registryKey2.GetValue(SPSqmTimerJobDefinition.setupTypeRegName) as string;
					if (text4 != null)
					{
						text4 = text4.ToUpper(CultureInfo.InvariantCulture);
						uint num14;
						if (SPUtility.StsCompareStrings(text4, "CLEAN_INSTALL"))
						{
							num14 = 0U;
						}
						else if (SPUtility.StsCompareStrings(text4, "REPAIR"))
						{
							num14 = 1U;
						}
						else if (SPUtility.StsCompareStrings(text4, "V2V_INPLACE_UPGRADE"))
						{
							num14 = 2U;
						}
						else if (SPUtility.StsCompareStrings(text4, "V2V_GRADUAL_UPGRADE"))
						{
							num14 = 3U;
						}
						else if (SPUtility.StsCompareStrings(text4, "B2B_UPGRADE"))
						{
							num14 = 4U;
						}
						else if (SPUtility.StsCompareStrings(text4, "UNINSTALL"))
						{
							num14 = 5U;
						}
						else if (SPUtility.StsCompareStrings(text4, "SKU2SKU_UPGRADE"))
						{
							num14 = 6U;
						}
						else
						{
							num14 = 7U;
						}
						if (num14 != 7U)
						{
							SQM.SetDpValue(SQMDP.DATAID_SETUPTYPE, num14);
						}
					}
				}
			}
			SQM.SetDpBitsOr(SQMDP.DATAID_SERVERAPPLICATION, 1U);
			if (null != SPConfigurationDatabase.Local)
			{
				SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
				using (SqlCommand sqlCommand3 = new SqlCommand("SELECT SERVERPROPERTY('productversion'), SERVERPROPERTY('edition')"))
				{
					using (SqlDataReader sqlDataReader5 = sqlSession.ExecuteReader(sqlCommand3, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader5.Read())
						{
							string @string = sqlDataReader5.GetString(1);
							uint num15 = 1U;
							if ("Desktop Engine" == @string || "Embedded Edition (Windows)" == @string)
							{
								num15 = 2U;
							}
							else if ("Desktop Engine (Windows)" == @string)
							{
								num15 = 3U;
							}
							else if ("Express Edition" == @string)
							{
								num15 = 4U;
							}
							SQM.SetDpValue(SQMDP.DATAID_DATABASETYPE, num15);
							Version version = new Version(sqlDataReader5.GetString(0));
							SQM.SetDpValue(SQMDP.DATAID_DATABASEVERSION, (uint)((version.Major << 24) | (version.Minor << 16) | version.Build));
						}
					}
				}
			}
			SQM.SetDpValue(SQMDP.DATAID_NUMBEROFVIRTUALSERVERS, (uint)SPWebService.ContentService.WebApplications.Count);
			SQM.SetDpValue(SQMDP.DATAID_SERVERSKULANG, (uint)SPRegionalSettings.GlobalServerLanguage.LCID);
			Version buildVersion2 = base.Farm.BuildVersion;
			SQM.SetDpValue(SQMDP.DATAID_SERVERMAJORMINORCODE, (uint)((buildVersion2.Major << 16) | buildVersion2.Minor));
			SQM.SetDpValue(SQMDP.DATAID_SERVERPRODUCTVER, (uint)buildVersion2.Revision);
		}

		// Token: 0x04003F75 RID: 16245
		internal const string DefaultName = "job-ceip-datacollection";

		// Token: 0x04003F76 RID: 16246
		private static string wssRegPath = SPAdministrationServiceUtilities.VKEY_FPSEVer + "\\WSS";

		// Token: 0x04003F77 RID: 16247
		private static string serverRoleRegPath = SPSqmTimerJobDefinition.wssRegPath;

		// Token: 0x04003F78 RID: 16248
		private static string serverRoleRegName = "ServerRole";

		// Token: 0x04003F79 RID: 16249
		private static string setupTypeRegPath = SPSqmTimerJobDefinition.wssRegPath;

		// Token: 0x04003F7A RID: 16250
		private static string setupTypeRegName = "SetupType";
	}
}
