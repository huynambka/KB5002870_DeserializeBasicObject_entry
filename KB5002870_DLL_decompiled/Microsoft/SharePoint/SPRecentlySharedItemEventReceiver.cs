using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPRecentlySharedItemEventReceiver : SPItemEventReceiver
{
	private const int s_ExpireTimeInDays = 1;

	private const int s_NumRetries = 3;

	public override void ItemAdded(SPItemEventProperties properties)
	{
		int num = 0;
		while (num < 3)
		{
			num++;
			try
			{
				HandleItemAddedUpdated(properties);
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				if (num == 3)
				{
					throw;
				}
				ULS.SendTraceTag(6299670u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemEventReceiver.ItemAdded: SPUpdatedConcurrencyException, will retry. Ex: {0}", ex);
				properties.InvalidateListItem();
				continue;
			}
			break;
		}
		base.ItemAdded(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		int num = 0;
		while (num < 3)
		{
			num++;
			try
			{
				HandleItemAddedUpdated(properties);
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				if (num == 3)
				{
					throw;
				}
				ULS.SendTraceTag(6299671u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemEventReceiver.ItemUpdated: SPUpdatedConcurrencyException, will retry. Ex: {0}", ex);
				properties.InvalidateListItem();
				continue;
			}
			break;
		}
		base.ItemUpdated(properties);
	}

	private void HandleItemAddedUpdated(SPItemEventProperties properties)
	{
		SPListItem sPListItem = null;
		SPFieldUserValueCollection sPFieldUserValueCollection = null;
		using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Refetching list item.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			sPListItem = properties.ListItem;
			sPFieldUserValueCollection = (SPFieldUserValueCollection)sPListItem["Shared With"];
			if (sPFieldUserValueCollection == null)
			{
				sPFieldUserValueCollection = new SPFieldUserValueCollection();
			}
		}
		string text = (string)sPListItem["PendingSharedWithUsersList"];
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsurePendingSharedUsers", TaggingUtilities.ReserveTag(6170002u), TaggingUtilities.ReserveTag(6170003u), TaggingUtilities.ReserveTag(6170004u)))
		{
			if (!string.IsNullOrEmpty(text))
			{
				SPReliabilityMonitorBase.WriteStartTag(16831620u, "Recently Shared List item has pending users to resolve");
				using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Ensuring all users.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
				{
					ULS.SendTraceTag(6170005u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Resolving unresolved users when sharing item '{0}'", properties.AfterUrl);
					SPWeb web = properties.Web;
					string[] array = text.Split(';');
					foreach (string text2 in array)
					{
						using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("EnsurePendingSharedUser", TaggingUtilities.ReserveTag(6170006u), TaggingUtilities.ReserveTag(6170007u), TaggingUtilities.ReserveTag(6170008u));
						using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Ensuring one user.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
						{
							try
							{
								ULS.SendTraceTag(6170009u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: Resolving user '{0}' on item '{1}'", text2, properties.AfterUrl);
								SPUser sPUser = web.EnsureUser(text2);
								sPFieldUserValueCollection.Add(new SPFieldUserValue(web, sPUser.ID, sPUser.Name));
								sPReliabilityMonitor2.Success();
							}
							catch (Exception ex)
							{
								sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(8794560u), ex);
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9003864u), ex);
							}
						}
					}
					sPListItem[SPRecentlySharedItemsFeatureReceiver.RSIListFieldDisplayNames.SharedWith] = sPFieldUserValueCollection;
					sPListItem["PendingSharedWithUsersList"] = "";
					bool eventFiringEnabled = base.EventFiringEnabled;
					try
					{
						base.EventFiringEnabled = false;
						sPListItem.SystemUpdate();
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794561u), ex2);
						throw;
					}
					finally
					{
						base.EventFiringEnabled = eventFiringEnabled;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(6170010u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPRecentlySharedItemEventReceiver.HandleItemAddedUpdated: No unresolved users when sharing item '{0}'", properties.AfterUrl);
				sPReliabilityMonitor.Success();
			}
		}
		CleanupOldPartitionFolders(properties);
	}

	private void CleanupOldPartitionFolders(SPItemEventProperties properties)
	{
		SPList sPList = null;
		int num = -1;
		using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.CleanupOldPartitionFolders: Determining if cleanup to be done.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
		{
			sPList = properties.List;
			num = sPList.RootFolder.SubFolders.Count - 2;
		}
		if (num > 2)
		{
			string text = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0)).ToString("yyyyMMdd");
			List<SPFolder> list = new List<SPFolder>();
			ULS.SendTraceTag(6299672u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Cleaning up old daily partition folders older than '{0}'.", text);
			using (new SPMonitoredScope("SPRecentlySharedItemEventReceiver.CleanupOldPartitionFolders: Cleaning up old daily partition folders.", TraceSeverity.High, new SPExecutionTimeCounter(), new SPSqlQueryCounter()))
			{
				using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: QueryForOldPartitionFolders", TaggingUtilities.ReserveTag(6299673u), TaggingUtilities.ReserveTag(6299674u), TaggingUtilities.ReserveTag(6299675u)))
				{
					try
					{
						Regex regex = new Regex("^\\d+$");
						foreach (SPFolder subFolder in sPList.RootFolder.SubFolders)
						{
							if (!regex.IsMatch(subFolder.Name))
							{
								ULS.SendTraceTag(6299676u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Skipping non-partition folder '{0}'.", subFolder.Name);
							}
							else if (string.CompareOrdinal(subFolder.Name, text) < 0)
							{
								list.Add(subFolder);
							}
						}
						sPReliabilityMonitor.Success();
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8794562u), ex);
						ULS.SendTraceTag(6299677u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CleanupOldPartitionFolders: Failure fetching partition folders in list '{0}'. Exception: {1}", sPList.RootFolder.Url, ex.ToString());
					}
				}
				foreach (SPFolder item in list)
				{
					using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Delete old partition folders", TaggingUtilities.ReserveTag(6299678u), TaggingUtilities.ReserveTag(6299679u), TaggingUtilities.ReserveTag(6299680u));
					try
					{
						ULS.SendTraceTag(6299681u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "CleanupOldPartitionFolders: Deleting expired partition folder '{0}' in list '{1}'.", item.Name, sPList.RootFolder.Url);
						item.Delete();
						sPReliabilityMonitor2.Success();
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor2.UnexpectedFailure(TaggingUtilities.ReserveTag(8794563u), ex2);
						ULS.SendTraceTag(6299682u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "CleanupOldPartitionFolders: Failure deleting expired partition folder '{0}' in list '{1}'. Exception: {2}", item.Name, sPList.RootFolder.Url, ex2.ToString());
					}
				}
				return;
			}
		}
		ULS.SendTraceTag(6299683u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPRecentlySharedItemsEventReceiver.CleanupOldPartitionFolders: Not checking for old partition folders since only [{0}] folders and expiration window is [{1}] days.", sPList.RootFolder.SubFolders.Count, 1);
	}
}
