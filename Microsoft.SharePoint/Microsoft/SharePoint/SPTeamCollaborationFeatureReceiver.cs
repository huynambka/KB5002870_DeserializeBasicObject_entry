using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016AF RID: 5807
	internal sealed class SPTeamCollaborationFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x1700484B RID: 18507
		// (get) Token: 0x0600EC56 RID: 60502 RVA: 0x005C7ADB File Offset: 0x005C5CDB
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

		// Token: 0x0600EC57 RID: 60503 RVA: 0x005C7AFC File Offset: 0x005C5CFC
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPTeamCollaborationFeatureReceiver.FeatureUpgrading", TaggingUtilities.ReserveTag(19142689U), TaggingUtilities.ReserveTag(19142690U), TaggingUtilities.ReserveTag(19142691U), SPLogType.Engagement, null))
			{
				try
				{
					if (properties == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19142720U), "Upgrading and SPFeatureReceiverProperties is null", null);
						throw new ArgumentNullException("properties");
					}
					SPWeb spweb = properties.Feature.Parent as SPWeb;
					if (spweb == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19142721U), "Upgrading and no SPWeb in properties", null);
						throw new SPException(SPResource.GetString(spweb.UICulture, "NoWebException", new object[0]));
					}
					this.Log.InfoTag(19142722U, string.Concat(new string[] { "Begin Do ", upgradeActionName, "() [SPWeb Url=", spweb.Url, "]" }));
					if (upgradeActionName != null)
					{
						if (!(upgradeActionName == "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver"))
						{
							if (!(upgradeActionName == "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2"))
							{
								if (upgradeActionName == "TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3")
								{
									this.TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3(spweb);
								}
							}
							else
							{
								this.TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2(spweb);
							}
						}
						else
						{
							this.TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver(spweb);
						}
					}
					this.Log.InfoTag(19142723U, string.Concat(new string[] { "End Do ", upgradeActionName, "() [SPWeb Url=", spweb.Url, "]" }));
				}
				catch (Exception ex)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "SPTeamCollaborationFeatureReceiver.FeatureUpgrading:Exception:", new object[] { ex });
					this.Log.InfoTag(19142724U, text);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19142725U), text, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600EC58 RID: 60504 RVA: 0x005C7D0C File Offset: 0x005C5F0C
		private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver(SPWeb web)
		{
		}

		// Token: 0x0600EC59 RID: 60505 RVA: 0x005C7D0E File Offset: 0x005C5F0E
		private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver2(SPWeb web)
		{
		}

		// Token: 0x0600EC5A RID: 60506 RVA: 0x005C7D10 File Offset: 0x005C5F10
		private void TeamSiteDocumentLibrary_EnsureOneNoteItemEventReceiver3(SPWeb web)
		{
		}

		// Token: 0x04009472 RID: 38002
		private static readonly Guid SpoOneNoteItemEventRegistrationKillSwitchId = new Guid("3FAEF11F-D205-489A-BFD4-5AE406640BD5");

		// Token: 0x04009473 RID: 38003
		private SPLog log;
	}
}
