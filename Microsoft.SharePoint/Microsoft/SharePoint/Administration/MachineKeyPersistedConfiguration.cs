using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Configuration;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000656 RID: 1622
	public class MachineKeyPersistedConfiguration
	{
		// Token: 0x06004001 RID: 16385 RVA: 0x002016F0 File Offset: 0x001FF8F0
		public static void Persist(string validationKey, string decryptionKey, Guid webAppID, bool validateKeys = true)
		{
			try
			{
				if (string.IsNullOrEmpty(validationKey) || (validateKeys && !MachineKeyPersistedConfiguration.CheckIfKeyIsValid(validationKey)))
				{
					throw new ArgumentException("Invalid parameter.", "validationKey");
				}
				if (string.IsNullOrEmpty(decryptionKey) || (validateKeys && !MachineKeyPersistedConfiguration.CheckIfKeyIsValid(decryptionKey)))
				{
					throw new ArgumentException("Invalid parameter.", "decryptionKey");
				}
				SPFarm localOrThrow = SPFarm.LocalOrThrow;
				SPSecureDBCredential spsecureDBCredential = MachineKeyPersistedConfiguration.GetMachineKeyPersistedConfiguration(localOrThrow, webAppID);
				string text = "MachineKeyConfiguration_" + webAppID.ToString();
				string text2 = validationKey + "|" + decryptionKey;
				bool flag = false;
				if (spsecureDBCredential == null)
				{
					spsecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings(text, true, SPUtilityInternal.VKEY_FPSECredentials, localOrThrow);
					flag = true;
					ULS.SendTraceTag(506324041U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "{0} not found. Needs update.", new object[] { text });
				}
				else if (!string.Equals(spsecureDBCredential.Password, text2, StringComparison.InvariantCultureIgnoreCase))
				{
					flag = true;
					ULS.SendTraceTag(506324040U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0} password changed. Needs update.", new object[] { text });
				}
				if (flag)
				{
					spsecureDBCredential.Username = text;
					spsecureDBCredential.Password = text2;
					spsecureDBCredential.Update(true);
					ULS.SendTraceTag(506324039U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Successfully persisted {0} credential.", new object[] { text });
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(506324038U, ULSCat.msoulscat_WSS_Runtime, ex);
				throw;
			}
		}

		// Token: 0x06004002 RID: 16386 RVA: 0x00201864 File Offset: 0x001FFA64
		internal static void EnsureViewstateKeyUpgrade(SPWebApplication webApp)
		{
			try
			{
				SPSecureDBCredential machineKeyPersistedConfiguration = MachineKeyPersistedConfiguration.GetMachineKeyPersistedConfiguration(webApp.Farm, webApp.Id);
				if (machineKeyPersistedConfiguration == null)
				{
					ULS.SendTraceTag(506324035U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Could not fetch MachineKeyPersistedConfiguration SPSecureDBCredential.");
				}
				else if (machineKeyPersistedConfiguration.LastUpdateInfo.Time <= MachineKeyPersistedConfiguration.currentMachineKeyLastUpdateTime)
				{
					ULS.SendTraceTag(506311515U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Skipping Update as MachineKey values are already updated");
				}
				else
				{
					lock (MachineKeyPersistedConfiguration.s_ensureViewstateKeyUpgradeObject)
					{
						if (machineKeyPersistedConfiguration.LastUpdateInfo.Time > MachineKeyPersistedConfiguration.currentMachineKeyLastUpdateTime)
						{
							string[] array = machineKeyPersistedConfiguration.Password.Split(new char[] { '|' });
							string text = ((array != null && array.Length == 2) ? array[0] : null);
							string text2 = ((array != null && array.Length == 2) ? array[1] : null);
							if (text2 != null && text != null)
							{
								Type typeFromHandle = typeof(MachineKeySection);
								MethodInfo method = typeFromHandle.GetMethod("GetApplicationConfig", BindingFlags.Static | BindingFlags.NonPublic);
								if (method != null)
								{
									MachineKeySection machineKeySection = (MachineKeySection)method.Invoke(null, new object[0]);
									if ((!string.Equals(machineKeySection.ValidationKey, text, StringComparison.OrdinalIgnoreCase) && !string.Equals(machineKeySection.DecryptionKey, text2, StringComparison.OrdinalIgnoreCase)) || !MachineKeyPersistedConfiguration.isMachineKeyUpdateSuccess)
									{
										Type typeFromHandle2 = typeof(ConfigurationElement);
										FieldInfo field = typeFromHandle2.GetField("_bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);
										FieldInfo field2 = typeFromHandle.GetField("DataInitialized", BindingFlags.Instance | BindingFlags.NonPublic);
										FieldInfo field3 = typeFromHandle.GetField("s_initComplete", BindingFlags.Static | BindingFlags.NonPublic);
										if (field != null && field2 != null && field3 != null)
										{
											try
											{
												field.SetValue(machineKeySection, false);
												machineKeySection.ValidationKey = text;
												machineKeySection.DecryptionKey = text2;
												field.SetValue(machineKeySection, true);
												field2.SetValue(machineKeySection, false);
												field3.SetValue(machineKeySection, false);
												MachineKeyPersistedConfiguration.isMachineKeyUpdateSuccess = true;
												MachineKeyPersistedConfiguration.currentMachineKeyLastUpdateTime = machineKeyPersistedConfiguration.LastUpdateInfo.Time;
												ULS.SendTraceTag(554259475U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Successfully updated machine key.");
												goto IL_0320;
											}
											catch (Exception ex)
											{
												MachineKeyPersistedConfiguration.isMachineKeyUpdateSuccess = false;
												ULS.SendExceptionTag(541884559U, ULSCat.msoulscat_WSS_Runtime, ex);
												return;
											}
										}
										ULS.SendTraceTag(554259474U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, string.Concat(new object[]
										{
											"Unable to retrieve field via reflection for machine key update. Fields that could be null: _bReadOnly = ",
											field == null,
											", dataInitialized = ",
											field2 == null,
											", s_initComplete = ",
											field3 == null
										}));
									}
									else
									{
										MachineKeyPersistedConfiguration.currentMachineKeyLastUpdateTime = machineKeyPersistedConfiguration.LastUpdateInfo.Time;
										ULS.SendTraceTag(554259473U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "web.config machine key matches key config DB. No machine key upgrade required.");
									}
								}
								else
								{
									ULS.SendTraceTag(554259472U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Could not find method GetApplicationConfig on MachineKeySection type.");
								}
							}
							else
							{
								ULS.SendTraceTag(506321096U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Cannot parse machine key from MachineKeyPersistedConfiguration password.");
							}
						}
						else
						{
							ULS.SendTraceTag(506321095U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Skipping Update as MachineKey values are already updated");
						}
						IL_0320:;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(506321094U, ULSCat.msoulscat_WSS_Runtime, ex2);
			}
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x00201C04 File Offset: 0x001FFE04
		private static SPSecureDBCredential GetMachineKeyPersistedConfiguration(SPFarm farm, Guid webAppID)
		{
			string text = "MachineKeyConfiguration_" + webAppID.ToString();
			if (farm != null)
			{
				Guid id = farm.Id;
				return (SPSecureDBCredential)farm.GetObject(text, farm.Id, typeof(SPSecureDBCredential));
			}
			return null;
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x00201F78 File Offset: 0x00200178
		private static IEnumerable<MachineKeyPersistedConfiguration.WebConfigInfo> GetLocalWebConfigFiles(SPWebApplication webApp)
		{
			foreach (SPIisSettings site in webApp.IisSettings.Values)
			{
				string webConfig = Path.Combine(site.Path.FullName, "web.config");
				XmlDocument xd = new XmlDocument();
				try
				{
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings
					{
						DtdProcessing = DtdProcessing.Prohibit,
						XmlResolver = null
					};
					using (XmlReader xmlReader = XmlReader.Create(webConfig, xmlReaderSettings))
					{
						xd.Load(xmlReader);
					}
				}
				catch (DirectoryNotFoundException ex)
				{
					ULS.SendTraceTag(506321093U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The directory containing the web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the directory is being created.  If this problem persists, it might indicate a significant problem.  The exception contains the following additional information: {1}.", new object[] { webConfig, ex.Message });
					continue;
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendTraceTag(506321092U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the file is being created.  If this problem persists, it might indicate a significant problem.  The exception contains the following additional information: {1}.", new object[] { webConfig, ex2.Message });
					continue;
				}
				MachineKeyPersistedConfiguration.WebConfigInfo retval = default(MachineKeyPersistedConfiguration.WebConfigInfo);
				retval.Path = webConfig;
				retval.Document = xd;
				Configuration confg = WebConfigurationManager.OpenWebConfiguration("/", site.ServerComment);
				retval.Config = confg;
				yield return retval;
			}
			yield break;
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x00201F95 File Offset: 0x00200195
		private static bool CheckIfKeyIsValid(string key)
		{
			return key.Length == 64 && MachineKeyPersistedConfiguration.validKeyCharacters.IsMatch(key);
		}

		// Token: 0x0400279F RID: 10143
		internal const string CredentialName = "MachineKeyConfiguration_";

		// Token: 0x040027A0 RID: 10144
		private static readonly Regex validKeyCharacters = new Regex("\\A\\b[0-9a-fA-F]+\\b\\Z", RegexOptions.Compiled);

		// Token: 0x040027A1 RID: 10145
		private static DateTime currentMachineKeyLastUpdateTime = DateTime.MinValue;

		// Token: 0x040027A2 RID: 10146
		private static object s_ensureViewstateKeyUpgradeObject = new object();

		// Token: 0x040027A3 RID: 10147
		private static bool isMachineKeyUpdateSuccess = true;

		// Token: 0x02000657 RID: 1623
		internal struct WebConfigInfo
		{
			// Token: 0x040027A4 RID: 10148
			public XmlDocument Document;

			// Token: 0x040027A5 RID: 10149
			public string Path;

			// Token: 0x040027A6 RID: 10150
			public Configuration Config;
		}
	}
}
