using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015FF RID: 5631
	internal class SPRecentlySharedItemEventReceiver : SPItemEventReceiver
	{
		// Token: 0x0600E55C RID: 58716 RVA: 0x005A17C4 File Offset: 0x0059F9C4
		public override void ItemAdded(SPItemEventProperties properties)
		{
			int i = 0;
			while (i < 3)
			{
				i++;
				try
				{
					this.HandleItemAddedUpdated(properties);
					break;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					if (i == 3)
					{
						throw;
					}
					ULS.SendTraceTag(6299670U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemEventReceiver.ItemAdded: SPUpdatedConcurrencyException, will retry. Ex: {0}", new object[] { ex });
					properties.InvalidateListItem();
				}
			}
			base.ItemAdded(properties);
		}

		// Token: 0x0600E55D RID: 58717 RVA: 0x005A1830 File Offset: 0x0059FA30
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			int i = 0;
			while (i < 3)
			{
				i++;
				try
				{
					this.HandleItemAddedUpdated(properties);
					break;
				}
				catch (SPUpdatedConcurrencyException ex)
				{
					if (i == 3)
					{
						throw;
					}
					ULS.SendTraceTag(6299671U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemEventReceiver.ItemUpdated: SPUpdatedConcurrencyException, will retry. Ex: {0}", new object[] { ex });
					properties.InvalidateListItem();
				}
			}
			base.ItemUpdated(properties);
		}

		// Token: 0x0600E55E RID: 58718 RVA: 0x005A189C File Offset: 0x0059FA9C
		private void HandleItemAddedUpdated(SPItemEventProperties properties)
		{
			SPListItem splistItem = null;
			SPFieldUserValueCollection spfieldUserValueCollection = null;
			using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Refetching list item.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				splistItem = properties.ListItem;
				spfieldUserValueCollection = (SPFieldUserValueCollection)splistItem["Shared With"];
				if (spfieldUserValueCollection == null)
				{
					spfieldUserValueCollection = new SPFieldUserValueCollection();
				}
			}
			string text = (string)splistItem["PendingSharedWithUsersList"];
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EnsurePendingSharedUsers", TaggingUtilities.ReserveTag(6170002U), TaggingUtilities.ReserveTag(6170003U), TaggingUtilities.ReserveTag(6170004U), SPLogType.Engagement, null))
			{
				if (!string.IsNullOrEmpty(text))
				{
					SPReliabilityMonitorBase.WriteStartTag(16831620U, "Recently Shared List item has pending users to resolve", null, default(Guid), SPLogType.Engagement, null, null);
					using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Ensuring all users.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
					{
						new SPExecutionTimeCounter(),
						new SPSqlQueryCounter()
					}))
					{
						ULS.SendTraceTag(6170005U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Resolving unresolved users when sharing item '{0}'", new object[] { properties.AfterUrl });
						SPWeb web = properties.Web;
						foreach (string text2 in text.Split(new char[] { ';' }))
						{
							using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("EnsurePendingSharedUser", TaggingUtilities.ReserveTag(6170006U), TaggingUtilities.ReserveTag(6170007U), TaggingUtilities.ReserveTag(6170008U), SPLogType.Engagement, null))
							{
								using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Ensuring one user.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
								{
									new SPExecutionTimeCounter(),
									new SPSqlQueryCounter()
								}))
								{
									try
									{
										ULS.SendTraceTag(6170009U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Resolving user '{0}' on item '{1}'", new object[] { text2, properties.AfterUrl });
										SPUser spuser = web.EnsureUser(text2);
										spfieldUserValueCollection.Add(new SPFieldUserValue(web, spuser.ID, spuser.Name));
										spreliabilityMonitor2.Success(null);
									}
									catch (Exception ex)
									{
										spreliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(8794560U), ex, null);
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9003864U), ex, null);
									}
								}
							}
						}
						splistItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedWith] = spfieldUserValueCollection;
						splistItem["PendingSharedWithUsersList"] = "";
						bool eventFiringEnabled = base.EventFiringEnabled;
						try
						{
							base.EventFiringEnabled = false;
							splistItem.SystemUpdate();
							spreliabilityMonitor.Success(null);
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794561U), ex2, null);
							throw;
						}
						finally
						{
							base.EventFiringEnabled = eventFiringEnabled;
						}
						goto IL_02ED;
					}
				}
				ULS.SendTraceTag(6170010U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: No unresolved users when sharing item '{0}'", new object[] { properties.AfterUrl });
				spreliabilityMonitor.Success(null);
				IL_02ED:;
			}
			this.CleanupOldPartitionFolders(properties);
		}

		// Token: 0x0600E55F RID: 58719 RVA: 0x005A1C70 File Offset: 0x0059FE70
		private void CleanupOldPartitionFolders(SPItemEventProperties properties)
		{
			SPList splist = null;
			int num = -1;
			using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.CleanupOldPartitionFolders: Determining if cleanup to be done.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				splist = properties.List;
				num = splist.RootFolder.SubFolders.Count - 2;
			}
			if (num > 2)
			{
				string text = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0)).ToString("yyyyMMdd");
				List<SPFolder> list = new List<SPFolder>();
				ULS.SendTraceTag(6299672U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Cleaning up old daily partition folders older than '{0}'.", new object[] { text });
				using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.CleanupOldPartitionFolders: Cleaning up old daily partition folders.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: QueryForOldPartitionFolders", TaggingUtilities.ReserveTag(6299673U), TaggingUtilities.ReserveTag(6299674U), TaggingUtilities.ReserveTag(6299675U), SPLogType.Engagement, null))
					{
						try
						{
							Regex regex = new Regex("^\\d+$");
							foreach (object obj in splist.RootFolder.SubFolders)
							{
								SPFolder spfolder = (SPFolder)obj;
								if (!regex.IsMatch(spfolder.Name))
								{
									ULS.SendTraceTag(6299676U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Skipping non-partition folder '{0}'.", new object[] { spfolder.Name });
								}
								else if (string.CompareOrdinal(spfolder.Name, text) < 0)
								{
									list.Add(spfolder);
								}
							}
							spreliabilityMonitor.Success(null);
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794562U), ex, null);
							ULS.SendTraceTag(6299677U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CleanupOldPartitionFolders: Failure fetching partition folders in list '{0}'. Exception: {1}", new object[]
							{
								splist.RootFolder.Url,
								ex.ToString()
							});
						}
					}
					foreach (SPFolder spfolder2 in list)
					{
						using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Delete old partition folders", TaggingUtilities.ReserveTag(6299678U), TaggingUtilities.ReserveTag(6299679U), TaggingUtilities.ReserveTag(6299680U), SPLogType.Engagement, null))
						{
							try
							{
								ULS.SendTraceTag(6299681U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "CleanupOldPartitionFolders: Deleting expired partition folder '{0}' in list '{1}'.", new object[]
								{
									spfolder2.Name,
									splist.RootFolder.Url
								});
								spfolder2.Delete();
								spreliabilityMonitor2.Success(null);
							}
							catch (Exception ex2)
							{
								spreliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(8794563U), ex2, null);
								ULS.SendTraceTag(6299682U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CleanupOldPartitionFolders: Failure deleting expired partition folder '{0}' in list '{1}'. Exception: {2}", new object[]
								{
									spfolder2.Name,
									splist.RootFolder.Url,
									ex2.ToString()
								});
							}
						}
					}
					return;
				}
			}
			ULS.SendTraceTag(6299683U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Not checking for old partition folders since only [{0}] folders and expiration window is [{1}] days.", new object[]
			{
				splist.RootFolder.SubFolders.Count,
				1
			});
		}

		// Token: 0x0400905B RID: 36955
		private const int s_ExpireTimeInDays = 1;

		// Token: 0x0400905C RID: 36956
		private const int s_NumRetries = 3;
	}
}
