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

namespace Microsoft.SharePoint.Administration;

public class MachineKeyPersistedConfiguration
{
	internal struct WebConfigInfo
	{
		public XmlDocument Document;

		public string Path;

		public Configuration Config;
	}

	internal const string CredentialName = "MachineKeyConfiguration_";

	private static readonly Regex validKeyCharacters = new Regex("\\A\\b[0-9a-fA-F]+\\b\\Z", RegexOptions.Compiled);

	private static DateTime currentMachineKeyLastUpdateTime = DateTime.MinValue;

	private static object s_ensureViewstateKeyUpgradeObject = new object();

	private static bool isMachineKeyUpdateSuccess = true;

	public static void Persist(string validationKey, string decryptionKey, Guid webAppID, bool validateKeys = true)
	{
		try
		{
			if (string.IsNullOrEmpty(validationKey) || (validateKeys && !CheckIfKeyIsValid(validationKey)))
			{
				throw new ArgumentException("Invalid parameter.", "validationKey");
			}
			if (string.IsNullOrEmpty(decryptionKey) || (validateKeys && !CheckIfKeyIsValid(decryptionKey)))
			{
				throw new ArgumentException("Invalid parameter.", "decryptionKey");
			}
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPSecureDBCredential sPSecureDBCredential = GetMachineKeyPersistedConfiguration(localOrThrow, webAppID);
			string text = "MachineKeyConfiguration_" + webAppID.ToString();
			string text2 = validationKey + "|" + decryptionKey;
			bool flag = false;
			if (sPSecureDBCredential == null)
			{
				sPSecureDBCredential = SPSecureDBCredential.EnsureDefaultSettings(text, bNeedEncrypt: true, SPUtilityInternal.VKEY_FPSECredentials, localOrThrow);
				flag = true;
				ULS.SendTraceTag(506324041u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "{0} not found. Needs update.", text);
			}
			else if (!string.Equals(sPSecureDBCredential.Password, text2, StringComparison.InvariantCultureIgnoreCase))
			{
				flag = true;
				ULS.SendTraceTag(506324040u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0} password changed. Needs update.", text);
			}
			if (flag)
			{
				sPSecureDBCredential.Username = text;
				sPSecureDBCredential.Password = text2;
				sPSecureDBCredential.Update(ensure: true);
				ULS.SendTraceTag(506324039u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Successfully persisted {0} credential.", text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(506324038u, ULSCat.msoulscat_WSS_Runtime, ex);
			throw;
		}
	}

	internal static void EnsureViewstateKeyUpgrade(SPWebApplication webApp)
	{
		try
		{
			SPSecureDBCredential machineKeyPersistedConfiguration = GetMachineKeyPersistedConfiguration(webApp.Farm, webApp.Id);
			if (machineKeyPersistedConfiguration == null)
			{
				ULS.SendTraceTag(506324035u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Could not fetch MachineKeyPersistedConfiguration SPSecureDBCredential.");
				return;
			}
			if (machineKeyPersistedConfiguration.LastUpdateInfo.Time <= currentMachineKeyLastUpdateTime)
			{
				ULS.SendTraceTag(506311515u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Skipping Update as MachineKey values are already updated");
				return;
			}
			lock (s_ensureViewstateKeyUpgradeObject)
			{
				if (machineKeyPersistedConfiguration.LastUpdateInfo.Time > currentMachineKeyLastUpdateTime)
				{
					string[] array = machineKeyPersistedConfiguration.Password.Split('|');
					string text = ((array != null && array.Length == 2) ? array[0] : null);
					string text2 = ((array != null && array.Length == 2) ? array[1] : null);
					if (text2 != null && text != null)
					{
						Type typeFromHandle = typeof(MachineKeySection);
						MethodInfo method = typeFromHandle.GetMethod("GetApplicationConfig", BindingFlags.Static | BindingFlags.NonPublic);
						if (method != null)
						{
							MachineKeySection machineKeySection = (MachineKeySection)method.Invoke(null, new object[0]);
							if ((!string.Equals(machineKeySection.ValidationKey, text, StringComparison.OrdinalIgnoreCase) && !string.Equals(machineKeySection.DecryptionKey, text2, StringComparison.OrdinalIgnoreCase)) || !isMachineKeyUpdateSuccess)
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
										isMachineKeyUpdateSuccess = true;
										currentMachineKeyLastUpdateTime = machineKeyPersistedConfiguration.LastUpdateInfo.Time;
										ULS.SendTraceTag(554259475u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Successfully updated machine key.");
										return;
									}
									catch (Exception ex)
									{
										isMachineKeyUpdateSuccess = false;
										ULS.SendExceptionTag(541884559u, ULSCat.msoulscat_WSS_Runtime, ex);
										return;
									}
								}
								ULS.SendTraceTag(554259474u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Unable to retrieve field via reflection for machine key update. Fields that could be null: _bReadOnly = " + (field == null) + ", dataInitialized = " + (field2 == null) + ", s_initComplete = " + (field3 == null));
							}
							else
							{
								currentMachineKeyLastUpdateTime = machineKeyPersistedConfiguration.LastUpdateInfo.Time;
								ULS.SendTraceTag(554259473u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "web.config machine key matches key config DB. No machine key upgrade required.");
							}
						}
						else
						{
							ULS.SendTraceTag(554259472u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Could not find method GetApplicationConfig on MachineKeySection type.");
						}
					}
					else
					{
						ULS.SendTraceTag(506321096u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Cannot parse machine key from MachineKeyPersistedConfiguration password.");
					}
				}
				else
				{
					ULS.SendTraceTag(506321095u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Skipping Update as MachineKey values are already updated");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(506321094u, ULSCat.msoulscat_WSS_Runtime, ex2);
		}
	}

	private static SPSecureDBCredential GetMachineKeyPersistedConfiguration(SPFarm farm, Guid webAppID)
	{
		string name = "MachineKeyConfiguration_" + webAppID.ToString();
		if (farm != null)
		{
			_ = farm.Id;
			return (SPSecureDBCredential)farm.GetObject(name, farm.Id, typeof(SPSecureDBCredential));
		}
		return null;
	}

	private static IEnumerable<WebConfigInfo> GetLocalWebConfigFiles(SPWebApplication webApp)
	{
		foreach (SPIisSettings site in webApp.IisSettings.Values)
		{
			string webConfig = Path.Combine(site.Path.FullName, "web.config");
			XmlDocument xd = new XmlDocument();
			try
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
				xmlReaderSettings.XmlResolver = null;
				XmlReaderSettings settings = xmlReaderSettings;
				using XmlReader reader = XmlReader.Create(webConfig, settings);
				xd.Load(reader);
			}
			catch (DirectoryNotFoundException ex)
			{
				ULS.SendTraceTag(506321093u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The directory containing the web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the directory is being created.  If this problem persists, it might indicate a significant problem.  The exception contains the following additional information: {1}.", webConfig, ex.Message);
				continue;
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(506321092u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The web.config file {0} was not found while attempting to check its request filtering settings.  This might happen if the health check runs while the file is being created.  If this problem persists, it might indicate a significant problem.  The exception contains the following additional information: {1}.", webConfig, ex2.Message);
				continue;
			}
			WebConfigInfo retval = new WebConfigInfo
			{
				Path = webConfig,
				Document = xd
			};
			Configuration confg = WebConfigurationManager.OpenWebConfiguration("/", site.ServerComment);
			retval.Config = confg;
			yield return retval;
		}
	}

	private static bool CheckIfKeyIsValid(string key)
	{
		if (key.Length == 64)
		{
			return validKeyCharacters.IsMatch(key);
		}
		return false;
	}
}
