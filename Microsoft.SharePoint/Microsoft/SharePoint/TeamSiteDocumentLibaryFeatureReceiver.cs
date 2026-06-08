using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200118F RID: 4495
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class TeamSiteDocumentLibaryFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700369B RID: 13979
		// (get) Token: 0x0600B519 RID: 46361 RVA: 0x0048D124 File Offset: 0x0048B324
		private SPLog Log
		{
			get
			{
				if (this.log == null)
				{
					this.log = SPLog.GetInstance(base.GetType());
				}
				return this.log;
			}
		}

		// Token: 0x0600B51A RID: 46362 RVA: 0x0048D148 File Offset: 0x0048B348
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TeamSiteDocumentLibaryFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(7177818U), TaggingUtilities.ReserveTag(7177819U), TaggingUtilities.ReserveTag(7177820U), SPLogType.Engagement, null))
			{
				try
				{
					if (properties == null)
					{
						throw new ArgumentNullException("properties");
					}
					SPWeb spweb = properties.Feature.Parent as SPWeb;
					if (spweb == null)
					{
						throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
					}
					this.Log.InfoTag(7177821U, string.Concat(new string[] { "Begin Do ", upgradeActionName, "() [SPWeb Url=", spweb.Url, "]" }));
					if (upgradeActionName != null)
					{
						if (!(upgradeActionName == "EnsureVersioningSettings"))
						{
							if (!(upgradeActionName == "EnsureOneNoteSortBehavior"))
							{
								if (upgradeActionName == "EnsureNavNodeListTemplateType")
								{
									this.DocumentLibrary_EnsureNavNodeListTemplateType(spweb);
								}
							}
							else
							{
								this.DocumentLibrary_EnsureOneNoteSortBehavior(spweb);
							}
						}
						else
						{
							this.DoTeamSiteDocumentLibrary_EnsureVersioningSettings(spweb);
						}
					}
					this.Log.InfoTag(7177822U, string.Concat(new string[] { "End Do ", upgradeActionName, "() [SPWeb Url=", spweb.Url, "]" }));
				}
				catch (Exception ex)
				{
					this.Log.InfoTag(7177823U, "TeamSiteDocumentLibaryFeatureReceiver.FeatureUpgrading:Exception:" + ex.ToString());
					throw;
				}
				base.FeatureUpgrading(properties, upgradeActionName, parameters);
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600B51B RID: 46363 RVA: 0x0048D30C File Offset: 0x0048B50C
		private void DoTeamSiteDocumentLibrary_EnsureVersioningSettings(SPWeb web)
		{
			if (!SPGlobal.IsSPO)
			{
				return;
			}
			int num = 500;
			try
			{
				SPListCollection listsOfTemplate = web.GetListsOfTemplate(SPListTemplateType.DocumentLibrary);
				foreach (object obj in listsOfTemplate)
				{
					SPList splist = (SPList)obj;
					if (splist != null)
					{
						try
						{
							if (!(splist is SPPictureLibrary) && !splist.IsCatalog_Client && !splist.IsSiteAssetsLibrary && !splist.IsApplicationList && !splist.RootFolder.ServerRelativeUrl.Equals(web.ServerRelativeUrl + "FormServerTemplates", StringComparison.OrdinalIgnoreCase))
							{
								if (!splist.EnableVersioning)
								{
									splist.EnableVersioning = true;
									splist.MajorVersionLimit = num;
									splist.Update();
									string text = string.Format(CultureInfo.InvariantCulture, "DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Updated DocLib {0} with version enabled and major version limit = {1}.", new object[] { splist.ID, num });
									this.Log.InfoTag(7177824U, text);
									ULS.SendTraceTag(7366237U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, text);
								}
								else
								{
									string text2 = string.Format(CultureInfo.InvariantCulture, "DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Doclib {0} already has versioning enabled.", new object[] { splist.ID });
									this.Log.InfoTag(7177825U, text2);
									ULS.SendTraceTag(7366238U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, text2);
								}
							}
						}
						catch (Exception ex)
						{
							string text3 = string.Concat(new object[] { "DoTeamSiteDocumentLibrary_EnsureVersioningSettings: Exception occured while trying to Upgrade the version of the Document Library: ", splist.ID, ", error: ", ex.Message });
							this.Log.WarningTag(7177826U, text3);
							ULS.SendExceptionTag(7366239U, ULSCat.msoulscat_WSS_Upgrade, ex, text3, new object[0]);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "Error ensuring versioning settings for [SPWeb Url= {0}]. Exception: {1}.", new object[] { web.Url, ex2.Message });
				this.Log.WarningTag(7366240U, text4);
				ULS.SendExceptionTag(7366241U, ULSCat.msoulscat_WSS_Upgrade, ex2, text4, new object[0]);
				throw;
			}
		}

		// Token: 0x0600B51C RID: 46364 RVA: 0x0048D5A4 File Offset: 0x0048B7A4
		private void DocumentLibrary_EnsureOneNoteSortBehavior(SPWeb web)
		{
			int num = 5000;
			int num2 = -1;
			try
			{
				if (web != null && web.Site != null)
				{
					while (num2 < 0 || num2 >= num)
					{
						num2 = web.Site.FixDocumentsSortBehavior("OneNote.Notebook", 0, num);
					}
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Error ensuring OneNote SortBehaviorToFile for [SPSite Url= {0}]. Exception: {1}.", new object[]
				{
					web.Site.Url,
					ex.Message
				});
				this.Log.WarningTag(17835974U, text);
				ULS.SendExceptionTag(17835975U, ULSCat.msoulscat_WSS_Upgrade, ex, text, new object[0]);
				throw;
			}
		}

		// Token: 0x0600B51D RID: 46365 RVA: 0x0048D654 File Offset: 0x0048B854
		private void DocumentLibrary_EnsureNavNodeListTemplateType(SPWeb web)
		{
			if (!SPKillSwitch.IsActivated(TeamSiteDocumentLibaryFeatureReceiver.s_EnsureNavNodeListTemplateTypeUpgraderKillSwitch, "08/17/2017", "DocumentLibrary_EnsureNavNodeListTemplateType upgrader killswitch"))
			{
				if (web != null && web.Site != null)
				{
					web.UpgradeWebNavigationListTemplateType();
					return;
				}
				ULS.SendTraceTag(24479624U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "DocumentLibrary_EnsureNavNodeListTemplateType failure: web or site is null");
			}
		}

		// Token: 0x04006762 RID: 26466
		private SPLog log;

		// Token: 0x04006763 RID: 26467
		private static readonly Guid s_EnsureNavNodeListTemplateTypeUpgraderKillSwitch = new Guid("D534E9B2-E6FB-41CA-BD72-95E1A25DBA36");
	}
}
