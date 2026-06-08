using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHelpMerge
{
	[Flags]
	private enum CabManifestStatus
	{
		CabExists = 1,
		ManifestExists = 2,
		ManifestInTempDir = 4,
		NoInformation = 0x80
	}

	private Exception m_excepLatest;

	private int m_nThrottleCountBetweenSleeps = -1;

	private int m_nThrottlePerSleepDurationMs = -1;

	public int ThrottleCountBetweenSleeps => m_nThrottleCountBetweenSleeps;

	public int ThrottlePerSleepDurationMs => m_nThrottlePerSleepDurationMs;

	public SPHelpMerge()
	{
	}

	public SPHelpMerge(int nThrottleCountBetweenSleeps, int nThrottlePerSleepDurationMs)
	{
		SetThrottleValues(nThrottleCountBetweenSleeps, nThrottlePerSleepDurationMs);
	}

	public void SetThrottleValues(int nThrottleCountBetweenSleeps, int nThrottlePerSleepDurationMs)
	{
		ValidateThrottleParams(ref nThrottleCountBetweenSleeps, ref nThrottlePerSleepDurationMs);
		m_nThrottleCountBetweenSleeps = nThrottleCountBetweenSleeps;
		m_nThrottlePerSleepDurationMs = nThrottlePerSleepDurationMs;
	}

	public void UninstallOneHelpCollection(string sExistingManifestNamespace, uint nLocaleNumId, bool bOverruleIfLocked)
	{
		if (!string.IsNullOrEmpty(sExistingManifestNamespace))
		{
			string helpCollectionName = sExistingManifestNamespace + "." + nLocaleNumId.ToString(CultureInfo.InvariantCulture);
			HelpCollectionManager.UninstallOneHelpCollection(helpCollectionName);
		}
	}

	public void UninstallAllHelpCollections(string sOnlyLcidToDelete)
	{
		uint num;
		if (string.IsNullOrEmpty(sOnlyLcidToDelete))
		{
			num = 0u;
		}
		try
		{
			num = uint.Parse(sOnlyLcidToDelete, CultureInfo.InvariantCulture);
		}
		catch
		{
			num = 0u;
		}
		HelpCollectionManager.UninstallAllHelpCollections(num);
	}

	public void InstallAllHelpCollections(string sHCRootPathToManifests, string[] sHCNamespaces, bool bIncludeNotExcludeHCNamespaces, uint nLocaleNumId, bool bUpgradeRequiresNewerManifestVersion, bool bWantSPTimerUse, bool bOverruleIfLocked)
	{
		string searchPattern = "*.HC.Cab";
		List<string> list = new List<string>();
		try
		{
			List<string> list2 = new List<string>();
			if (sHCNamespaces != null)
			{
				foreach (string text in sHCNamespaces)
				{
					if (!string.IsNullOrEmpty(text) && text.EndsWith(".cab", StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(text.ToUpperInvariant());
					}
				}
			}
			if (sHCRootPathToManifests == null)
			{
				sHCRootPathToManifests = HelpCollectionManager.GetDefaultRootPathToManifests();
			}
			if (bWantSPTimerUse)
			{
				try
				{
					HelpCollectionManager.EnsureHelpSiteCollection();
					HelpCollectionInstallerJob helpCollectionInstallerJob = new HelpCollectionInstallerJob("HcInstall_JobDef AllHelpCollections", SPServer.Local, sHCRootPathToManifests, nLocaleNumId, sHCNamespaces);
					helpCollectionInstallerJob.Schedule = new SPOneTimeSchedule(DateTime.Now);
					helpCollectionInstallerJob.Update();
					return;
				}
				catch (SPDuplicateObjectException ex)
				{
					ULS.SendTraceTag(1630629730u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex.ToString());
					return;
				}
			}
			if (!Directory.Exists(sHCRootPathToManifests))
			{
				ULSEvent.eventULS5499.Send(SPResource.GetString("HelpFileSysPathToManifestsNotExist", sHCRootPathToManifests));
				return;
			}
			string[] directories = Directory.GetDirectories(sHCRootPathToManifests);
			string[] array = directories;
			foreach (string text2 in array)
			{
				string[] array2 = text2.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				string value = array2[array2.Length - 1];
				try
				{
					uint num = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
					if (0 < nLocaleNumId && nLocaleNumId != num)
					{
						continue;
					}
				}
				catch
				{
					continue;
				}
				string[] files = Directory.GetFiles(text2, searchPattern);
				string[] array3 = files;
				foreach (string text3 in array3)
				{
					string fileName = Path.GetFileName(text3);
					if (list2 != null && list2.Count > 0)
					{
						foreach (string item in list2)
						{
							bool flag = fileName.StartsWith(item, StringComparison.OrdinalIgnoreCase);
							if (flag && bIncludeNotExcludeHCNamespaces)
							{
								list.Add(text3);
								break;
							}
							if (!flag && !bIncludeNotExcludeHCNamespaces)
							{
								list.Add(text3);
								break;
							}
						}
					}
					else
					{
						list.Add(text3);
					}
				}
			}
			foreach (string item2 in list)
			{
				HelpCollectionManager.InstallOneHelpCollection(item2);
			}
		}
		catch (Exception excepLatest)
		{
			m_excepLatest = excepLatest;
		}
	}

	public void InstallOneHelpCollection(string sHCManifestFileRootPath, string sHCManifestNamespace, uint nLocaleNumId, bool bUpgradeRequiresNewerManifestVersion, bool bDeleteItemsNotInNewManifest, bool bWantProcessManifest, bool bWantSPTimerUse, bool bOverruleIfLocked)
	{
		try
		{
			if (sHCManifestFileRootPath == null)
			{
				sHCManifestFileRootPath = HelpCollectionManager.GetDefaultRootPathToManifests();
			}
			string text = sHCManifestNamespace + ".HC.Cab";
			if (bWantSPTimerUse)
			{
				Guid guid = Guid.NewGuid();
				ULS.SendTraceTag(1630629732u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", "InstallOneHelpCollection, for HC " + sHCManifestNamespace + ", using SpTimer, with guid " + guid.ToString("D", CultureInfo.InvariantCulture));
				HelpCollectionManager.EnsureHelpSiteCollection();
				HelpCollectionInstallerJob helpCollectionInstallerJob = new HelpCollectionInstallerJob("HcInstall_JobDef OneHC " + guid.ToString(), SPServer.Local, sHCManifestFileRootPath, nLocaleNumId, new string[1] { text });
				helpCollectionInstallerJob.Schedule = new SPOneTimeSchedule(DateTime.Now);
				helpCollectionInstallerJob.Update();
			}
			else
			{
				HelpCollectionManager.InstallHelpCollections(sHCManifestFileRootPath, nLocaleNumId, new string[1] { text });
			}
		}
		catch (Exception excepLatest)
		{
			Exception ex = (m_excepLatest = excepLatest);
			ULS.SendTraceTag(1630629733u, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", ex.ToString());
		}
	}

	internal static void ValidateThrottleParams(ref int nThrottleCountBetweenSleeps, ref int nThrottlePerSleepDurationMs)
	{
		if (0 >= nThrottleCountBetweenSleeps || 0 >= nThrottlePerSleepDurationMs)
		{
			nThrottleCountBetweenSleeps = -1;
			nThrottlePerSleepDurationMs = -1;
		}
		else if (nThrottlePerSleepDurationMs > 9999)
		{
			nThrottlePerSleepDurationMs = 9999;
		}
		else if (nThrottlePerSleepDurationMs < 100)
		{
			nThrottlePerSleepDurationMs = 100;
		}
	}
}
