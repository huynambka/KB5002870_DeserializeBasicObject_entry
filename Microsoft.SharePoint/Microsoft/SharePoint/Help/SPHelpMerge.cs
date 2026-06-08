using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AEB RID: 6891
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPHelpMerge
	{
		// Token: 0x0601127B RID: 70267 RVA: 0x006A6DA4 File Offset: 0x006A4FA4
		public SPHelpMerge()
		{
		}

		// Token: 0x0601127C RID: 70268 RVA: 0x006A6DBA File Offset: 0x006A4FBA
		public SPHelpMerge(int nThrottleCountBetweenSleeps, int nThrottlePerSleepDurationMs)
		{
			this.SetThrottleValues(nThrottleCountBetweenSleeps, nThrottlePerSleepDurationMs);
		}

		// Token: 0x1700540B RID: 21515
		// (get) Token: 0x0601127D RID: 70269 RVA: 0x006A6DD8 File Offset: 0x006A4FD8
		public int ThrottleCountBetweenSleeps
		{
			get
			{
				return this.m_nThrottleCountBetweenSleeps;
			}
		}

		// Token: 0x1700540C RID: 21516
		// (get) Token: 0x0601127E RID: 70270 RVA: 0x006A6DE0 File Offset: 0x006A4FE0
		public int ThrottlePerSleepDurationMs
		{
			get
			{
				return this.m_nThrottlePerSleepDurationMs;
			}
		}

		// Token: 0x0601127F RID: 70271 RVA: 0x006A6DE8 File Offset: 0x006A4FE8
		public void SetThrottleValues(int nThrottleCountBetweenSleeps, int nThrottlePerSleepDurationMs)
		{
			SPHelpMerge.ValidateThrottleParams(ref nThrottleCountBetweenSleeps, ref nThrottlePerSleepDurationMs);
			this.m_nThrottleCountBetweenSleeps = nThrottleCountBetweenSleeps;
			this.m_nThrottlePerSleepDurationMs = nThrottlePerSleepDurationMs;
		}

		// Token: 0x06011280 RID: 70272 RVA: 0x006A6E04 File Offset: 0x006A5004
		public void UninstallOneHelpCollection(string sExistingManifestNamespace, uint nLocaleNumId, bool bOverruleIfLocked)
		{
			if (string.IsNullOrEmpty(sExistingManifestNamespace))
			{
				return;
			}
			string text = sExistingManifestNamespace + "." + nLocaleNumId.ToString(CultureInfo.InvariantCulture);
			HelpCollectionManager.UninstallOneHelpCollection(text);
		}

		// Token: 0x06011281 RID: 70273 RVA: 0x006A6E38 File Offset: 0x006A5038
		public void UninstallAllHelpCollections(string sOnlyLcidToDelete)
		{
			uint num;
			if (string.IsNullOrEmpty(sOnlyLcidToDelete))
			{
				num = 0U;
			}
			try
			{
				num = uint.Parse(sOnlyLcidToDelete, CultureInfo.InvariantCulture);
			}
			catch
			{
				num = 0U;
			}
			HelpCollectionManager.UninstallAllHelpCollections(num);
		}

		// Token: 0x06011282 RID: 70274 RVA: 0x006A6E78 File Offset: 0x006A5078
		public void InstallAllHelpCollections(string sHCRootPathToManifests, string[] sHCNamespaces, bool bIncludeNotExcludeHCNamespaces, uint nLocaleNumId, bool bUpgradeRequiresNewerManifestVersion, bool bWantSPTimerUse, bool bOverruleIfLocked)
		{
			string text = "*.HC.Cab";
			List<string> list = new List<string>();
			try
			{
				List<string> list2 = new List<string>();
				if (sHCNamespaces != null)
				{
					foreach (string text2 in sHCNamespaces)
					{
						if (!string.IsNullOrEmpty(text2) && text2.EndsWith(".cab", StringComparison.OrdinalIgnoreCase))
						{
							list2.Add(text2.ToUpperInvariant());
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
						new HelpCollectionInstallerJob("HcInstall_JobDef AllHelpCollections", SPServer.Local, sHCRootPathToManifests, nLocaleNumId, sHCNamespaces)
						{
							Schedule = new SPOneTimeSchedule(DateTime.Now)
						}.Update();
					}
					catch (SPDuplicateObjectException ex)
					{
						ULS.SendTraceTag(1630629730U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
					}
				}
				else if (!Directory.Exists(sHCRootPathToManifests))
				{
					ULSEvent.eventULS5499.Send(SPResource.GetString("HelpFileSysPathToManifestsNotExist", new object[] { sHCRootPathToManifests }));
				}
				else
				{
					string[] directories = Directory.GetDirectories(sHCRootPathToManifests);
					string[] array = directories;
					int j = 0;
					while (j < array.Length)
					{
						string text3 = array[j];
						string[] array2 = text3.Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
						string text4 = array2[array2.Length - 1];
						try
						{
							uint num = Convert.ToUInt32(text4, CultureInfo.InvariantCulture);
							if (0U < nLocaleNumId && nLocaleNumId != num)
							{
								goto IL_0204;
							}
						}
						catch
						{
							goto IL_0204;
						}
						goto IL_015F;
						IL_0204:
						j++;
						continue;
						IL_015F:
						string[] files = Directory.GetFiles(text3, text);
						string[] array3 = files;
						int k = 0;
						while (k < array3.Length)
						{
							string text5 = array3[k];
							string fileName = Path.GetFileName(text5);
							if (list2 != null && list2.Count > 0)
							{
								using (List<string>.Enumerator enumerator = list2.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										string text6 = enumerator.Current;
										bool flag = fileName.StartsWith(text6, StringComparison.OrdinalIgnoreCase);
										if (flag && bIncludeNotExcludeHCNamespaces)
										{
											list.Add(text5);
											break;
										}
										if (!flag && !bIncludeNotExcludeHCNamespaces)
										{
											list.Add(text5);
											break;
										}
									}
									goto IL_01F3;
								}
								goto IL_01EB;
							}
							goto IL_01EB;
							IL_01F3:
							k++;
							continue;
							IL_01EB:
							list.Add(text5);
							goto IL_01F3;
						}
						goto IL_0204;
					}
					foreach (string text7 in list)
					{
						HelpCollectionManager.InstallOneHelpCollection(text7);
					}
				}
			}
			catch (Exception ex2)
			{
				this.m_excepLatest = ex2;
			}
		}

		// Token: 0x06011283 RID: 70275 RVA: 0x006A7158 File Offset: 0x006A5358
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
					ULS.SendTraceTag(1630629732U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { "InstallOneHelpCollection, for HC " + sHCManifestNamespace + ", using SpTimer, with guid " + guid.ToString("D", CultureInfo.InvariantCulture) });
					HelpCollectionManager.EnsureHelpSiteCollection();
					new HelpCollectionInstallerJob("HcInstall_JobDef OneHC " + guid.ToString(), SPServer.Local, sHCManifestFileRootPath, nLocaleNumId, new string[] { text })
					{
						Schedule = new SPOneTimeSchedule(DateTime.Now)
					}.Update();
				}
				else
				{
					HelpCollectionManager.InstallHelpCollections(sHCManifestFileRootPath, nLocaleNumId, new string[] { text });
				}
			}
			catch (Exception ex)
			{
				this.m_excepLatest = ex;
				ULS.SendTraceTag(1630629733U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06011284 RID: 70276 RVA: 0x006A727C File Offset: 0x006A547C
		internal static void ValidateThrottleParams(ref int nThrottleCountBetweenSleeps, ref int nThrottlePerSleepDurationMs)
		{
			if (0 >= nThrottleCountBetweenSleeps || 0 >= nThrottlePerSleepDurationMs)
			{
				nThrottleCountBetweenSleeps = -1;
				nThrottlePerSleepDurationMs = -1;
				return;
			}
			if (nThrottlePerSleepDurationMs > 9999)
			{
				nThrottlePerSleepDurationMs = 9999;
				return;
			}
			if (nThrottlePerSleepDurationMs < 100)
			{
				nThrottlePerSleepDurationMs = 100;
			}
		}

		// Token: 0x0400B660 RID: 46688
		private Exception m_excepLatest;

		// Token: 0x0400B661 RID: 46689
		private int m_nThrottleCountBetweenSleeps = -1;

		// Token: 0x0400B662 RID: 46690
		private int m_nThrottlePerSleepDurationMs = -1;

		// Token: 0x02001AEC RID: 6892
		[Flags]
		private enum CabManifestStatus
		{
			// Token: 0x0400B664 RID: 46692
			CabExists = 1,
			// Token: 0x0400B665 RID: 46693
			ManifestExists = 2,
			// Token: 0x0400B666 RID: 46694
			ManifestInTempDir = 4,
			// Token: 0x0400B667 RID: 46695
			NoInformation = 128
		}
	}
}
