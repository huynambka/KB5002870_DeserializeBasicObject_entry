using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[Guid("E9398192-2DAB-4c6c-A940-70B09972958B")]
internal class ProjectPolicyTeamMailBoxJobDefinition : SPWorkItemJobDefinition
{
	internal const string JobName = "ProjectPolicyTeamMailBoxJob";

	private ExchangeWrapper exchangeTeamMailBoxWrapper;

	internal static Guid WorkItemTypeGuid => new Guid("736739DB-A489-4485-930E-AEE200160B53");

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.ProjectPolicyTeamMailBoxTimerJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.ProjectPolicyTeamMailBoxTimerJobDescription);

	public override bool EnableBackup => true;

	public ProjectPolicyTeamMailBoxJobDefinition()
	{
	}

	public ProjectPolicyTeamMailBoxJobDefinition(SPWebApplication webApplication)
		: base("ProjectPolicyTeamMailBoxJob", webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return WorkItemTypeGuid;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)workItem, "workItem");
		CommonUtilities.ConfirmNotNull((object)workItems, "workItems");
		ULS.SendTraceTag(1385822u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Entering ProcessWorkItem for class '{0}' .", ((object)this).GetType().ToString());
		using (new SPReliabilityMonitor("ProcessSiteMailbox", TaggingUtilities.ReserveTag(21630990u), TaggingUtilities.ReserveTag(21630991u), TaggingUtilities.ReserveTag(21630992u), (SPLogType)0))
		{
			ProjectPolicyTeamMailBoxActionWorkItem projectPolicyTeamMailBoxActionWorkItem = ProjectPolicyTeamMailBoxActionWorkItem.Deserialize(workItem.TextPayload);
			ProjectPolicyTeamMailBoxActionOption teamMailBoxActionOption = projectPolicyTeamMailBoxActionWorkItem.TeamMailBoxActionOption;
			ULS.SendTraceTag(1385823u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "The work item with id {0} will perform action {1} on the following team mail boxes: {2}.", workItem.Id.ToString(), teamMailBoxActionOption.ToString(), projectPolicyTeamMailBoxActionWorkItem.PayLoad);
			int retriedNumber = projectPolicyTeamMailBoxActionWorkItem.RetriedNumber;
			Guid siteSubscriptionGuid = projectPolicyTeamMailBoxActionWorkItem.SiteSubscriptionGuid;
			ExchangeSettings exchangeSettings = ExchangeUtility.GetExchangeSettings(siteSubscriptionGuid, contentDatabase.WebApplication, "SiteMailboxPolicy");
			exchangeTeamMailBoxWrapper = new ExchangeWrapper();
			bool flag = true;
			if (retriedNumber < 20)
			{
				switch (teamMailBoxActionOption)
				{
				case ProjectPolicyTeamMailBoxActionOption.CloseTeamMailBox:
				case ProjectPolicyTeamMailBoxActionOption.OpenTeamMailBox:
					flag = OpenOrCloseTeamMailBox(workItem, projectPolicyTeamMailBoxActionWorkItem, exchangeSettings);
					break;
				case ProjectPolicyTeamMailBoxActionOption.DeleteTeamMailBox_PolicyDelete:
					flag = DeleteTeamMailBoxOnPolicyDeleting(projectPolicyTeamMailBoxActionWorkItem, exchangeSettings);
					break;
				case ProjectPolicyTeamMailBoxActionOption.DeleteTeamMailBox_WebDelete:
					flag = DeleteTeamMailBoxOnWebDeleting(projectPolicyTeamMailBoxActionWorkItem, exchangeSettings);
					break;
				case ProjectPolicyTeamMailBoxActionOption.DeleteTeamMailBox_SiteDelete:
					flag = DeleteTeamMailBoxOnSiteDeleting(projectPolicyTeamMailBoxActionWorkItem, exchangeSettings);
					break;
				default:
					ULS.SendTraceTag(1385824u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Invalid action on the work item with id {0}. Skip the following team mail boxes: {1}.", workItem.Id, projectPolicyTeamMailBoxActionWorkItem.PayLoad);
					break;
				}
			}
			else
			{
				ULS.SendTraceTag(1385825u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "The retry number of the action {0} on the team mail boxes {1} reaches its max allowed number {2}. Hence no longer retry.", teamMailBoxActionOption.ToString(), projectPolicyTeamMailBoxActionWorkItem.PayLoad, 20);
			}
			if (flag)
			{
				if (workItem != null)
				{
					SPSite site = null;
					try
					{
						if (ProjectPolicyTeamMailBoxActionTimerJobUtility.IsSiteExisting(workItem.SiteId, out site) && !site.Archived)
						{
							SPWorkItemCollection val = workItems.SubCollection(site, site.RootWeb, 0u, (uint)((SPBaseCollection)workItems).Count);
							val.DeleteWorkItem(workItem.Id);
						}
						else
						{
							workItems.DeleteWorkItem(workItem.Id);
						}
					}
					finally
					{
						if (site != null)
						{
							site.Close();
						}
					}
				}
			}
			else
			{
				projectPolicyTeamMailBoxActionWorkItem.RetriedNumber++;
				workItems.UpdateWorkItem(workItem.Id, workItem.DeliveryDate, (byte[])null, projectPolicyTeamMailBoxActionWorkItem.Serialize());
			}
		}
		ULS.SendTraceTag(1385826u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Leaving ProcessWorkItem for class '{0}' .", ((object)this).GetType().ToString());
		return true;
	}

	private bool OpenOrCloseTeamMailBox(SPWorkItem workItem, ProjectPolicyTeamMailBoxActionWorkItem pptmbawi, ExchangeSettings exchangeSettings)
	{
		ULS.SendTraceTag(1385827u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Entering OpenOrCloseTeamMailBox.");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("OpenOrCloseTeamMailBox", TaggingUtilities.ReserveTag(21630993u), TaggingUtilities.ReserveTag(21630994u), TaggingUtilities.ReserveTag(21630995u), (SPLogType)0);
		bool flag = true;
		Guid siteGuid = pptmbawi.SiteGuid;
		SPSite site = null;
		try
		{
			if (ProjectPolicyTeamMailBoxActionTimerJobUtility.IsSiteExisting(siteGuid, out site))
			{
				SPList projectPolicyItemList = ProjectPolicyItemListUtility.GetProjectPolicyItemList(site);
				if (projectPolicyItemList != null)
				{
					Guid webGuid = pptmbawi.WebGuid;
					SPListItem projectPolicyItemWithProjectWebGuid = ProjectPolicyItemListUtility.GetProjectPolicyItemWithProjectWebGuid(projectPolicyItemList, webGuid);
					if (projectPolicyItemWithProjectWebGuid != null)
					{
						Guid projectTeamMailBoxWorkItemId = ProjectPolicyItemListUtility.GetProjectTeamMailBoxWorkItemId(projectPolicyItemWithProjectWebGuid);
						if (projectTeamMailBoxWorkItemId.Equals(workItem.Id))
						{
							KeyValuePair<string, string> keyValuePair = ProjectPolicyTeamMailBoxActionTimerJobUtility.PayLoadToTeamMailBoxId(pptmbawi.PayLoad);
							flag = ((pptmbawi.TeamMailBoxActionOption != ProjectPolicyTeamMailBoxActionOption.OpenTeamMailBox) ? exchangeTeamMailBoxWrapper.CloseTeamMailBox(keyValuePair, exchangeSettings) : exchangeTeamMailBoxWrapper.OpenTeamMailBox(keyValuePair, exchangeSettings));
							if (flag)
							{
								sPReliabilityMonitor.Success();
							}
							else
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21630996u), "Failed to open or close the mailbox.");
							}
						}
						else
						{
							string text = string.Format(CultureInfo.InvariantCulture, "The work item with id {0} is not the latest work item with id {1}. Skip the action {2} on the following team mail boxes: {3}.", workItem.Id.ToString(), projectTeamMailBoxWorkItemId.ToString(), pptmbawi.TeamMailBoxActionOption.ToString(), pptmbawi.PayLoad);
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21630997u), text);
							ULS.SendTraceTag(1385856u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
						}
					}
					else
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "The project policy item with web id {0} does not exist on the site with id {1}. Skip the action {2} on the following team mail boxes: {3}.", webGuid.ToString(), siteGuid.ToString(), pptmbawi.TeamMailBoxActionOption.ToString(), pptmbawi.PayLoad);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21630998u), text2);
						ULS.SendTraceTag(1385857u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text2);
					}
				}
				else
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "The project policy item list does not exist on the site with id {0}. Skip the action {1} on the following team mail boxes: {2}.", new object[3]
					{
						siteGuid.ToString(),
						pptmbawi.TeamMailBoxActionOption.ToString(),
						pptmbawi.PayLoad
					});
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21630999u), text3);
					ULS.SendTraceTag(1385858u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text3);
				}
			}
			else
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "The site with id {0} does not exist. Skip the action {1} on the following team mail boxes: {2}.", new object[3]
				{
					siteGuid.ToString(),
					pptmbawi.TeamMailBoxActionOption.ToString(),
					pptmbawi.PayLoad
				});
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631000u), text4);
				ULS.SendTraceTag(1385859u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text4);
			}
		}
		finally
		{
			if (site != null)
			{
				site.Close();
			}
		}
		ULS.SendTraceTag(1385860u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Leaving OpenOrCloseTeamMailBox.");
		return flag;
	}

	private bool DeleteTeamMailBoxOnSiteDeleting(ProjectPolicyTeamMailBoxActionWorkItem pptmbawi, ExchangeSettings exchangeSettings)
	{
		ULS.SendTraceTag(1385861u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Entering DeleteTeamMailBoxOnSiteDeleting.");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteTeamMailBoxOnSiteDeleting", TaggingUtilities.ReserveTag(21631001u), TaggingUtilities.ReserveTag(21631002u), TaggingUtilities.ReserveTag(21631003u), (SPLogType)0);
		bool result = true;
		Guid siteGuid = pptmbawi.SiteGuid;
		SPSite site = null;
		try
		{
			if (!ProjectPolicyTeamMailBoxActionTimerJobUtility.IsSiteExisting(siteGuid, out site))
			{
				Dictionary<string, string> dictionary = ProjectPolicyTeamMailBoxActionTimerJobUtility.PayLoadToTeamMailBoxIds(pptmbawi.PayLoad);
				Dictionary<string, string> dictionary2 = null;
				exchangeTeamMailBoxWrapper.DeleteTeamMailBox(dictionary, ref dictionary2, exchangeSettings);
				if (dictionary2.Count > 0)
				{
					result = false;
					pptmbawi.PayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdsToPayLoad(dictionary2);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631004u), "Failed to delete team mailbox.");
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "The site with id {0} still exists. Skip the action delete team mail box on site deleting on the following team mail boxes: {1}.", new object[2]
				{
					siteGuid.ToString(),
					pptmbawi.PayLoad
				});
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631005u), text);
				ULS.SendTraceTag(1385862u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			}
		}
		finally
		{
			if (site != null)
			{
				site.Close();
			}
		}
		ULS.SendTraceTag(1385863u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Leaving DeleteTeamMailBoxOnSiteDeleting.");
		return result;
	}

	private bool DeleteTeamMailBoxOnWebDeleting(ProjectPolicyTeamMailBoxActionWorkItem pptmbawi, ExchangeSettings exchangeSettings)
	{
		ULS.SendTraceTag(1385864u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Entering DeleteTeamMailBoxOnWebDeleting.");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteTeamMailBoxOnWebDeleting", TaggingUtilities.ReserveTag(21631006u), TaggingUtilities.ReserveTag(21631007u), TaggingUtilities.ReserveTag(21631008u), (SPLogType)0);
		bool result = true;
		Guid siteGuid = pptmbawi.SiteGuid;
		Guid webGuid = pptmbawi.WebGuid;
		SPSite site = null;
		SPWeb web = null;
		try
		{
			bool flag = ProjectPolicyTeamMailBoxActionTimerJobUtility.IsSiteExisting(siteGuid, out site);
			if (flag)
			{
				flag = ProjectPolicyTeamMailBoxActionTimerJobUtility.IsWebExisting(site, webGuid, out web);
			}
			if (!flag)
			{
				Dictionary<string, string> dictionary = ProjectPolicyTeamMailBoxActionTimerJobUtility.PayLoadToTeamMailBoxIds(pptmbawi.PayLoad);
				Dictionary<string, string> dictionary2 = null;
				exchangeTeamMailBoxWrapper.DeleteTeamMailBox(dictionary, ref dictionary2, exchangeSettings);
				if (dictionary2.Count > 0)
				{
					result = false;
					pptmbawi.PayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdsToPayLoad(dictionary2);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631009u), "Failed to delete team mailbox.");
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			else
			{
				string text = string.Format(CultureInfo.InvariantCulture, "The web with id {0} still exists. Skip the action delete team mail box on web deleting on the following team mail boxes: {1}.", new object[2]
				{
					webGuid.ToString(),
					pptmbawi.PayLoad
				});
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631010u), text);
				ULS.SendTraceTag(1385865u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, text);
			}
		}
		finally
		{
			if (web != null)
			{
				web.Close();
			}
			if (site != null)
			{
				site.Close();
			}
		}
		ULS.SendTraceTag(1385867u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Leaving DeleteTeamMailBoxOnWebDeleting.");
		return result;
	}

	private bool DeleteTeamMailBoxOnPolicyDeleting(ProjectPolicyTeamMailBoxActionWorkItem pptmbawi, ExchangeSettings exchangeSettings)
	{
		ULS.SendTraceTag(1385868u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Entering DeleteTeamMailBoxOnPolicyDeleting.");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteTeamMailBoxOnPolicyDeleting", TaggingUtilities.ReserveTag(21631011u), TaggingUtilities.ReserveTag(21631040u), TaggingUtilities.ReserveTag(21631041u), (SPLogType)0);
		bool result = true;
		Dictionary<string, string> dictionary = ProjectPolicyTeamMailBoxActionTimerJobUtility.PayLoadToTeamMailBoxIds(pptmbawi.PayLoad);
		Dictionary<string, string> dictionary2 = null;
		exchangeTeamMailBoxWrapper.DeleteTeamMailBox(dictionary, ref dictionary2, exchangeSettings);
		if (dictionary2.Count > 0)
		{
			result = false;
			pptmbawi.PayLoad = ProjectPolicyTeamMailBoxActionTimerJobUtility.TeamMailBoxIdsToPayLoad(dictionary2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21631042u), "Failed to delete team mailbox.");
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		ULS.SendTraceTag(1385869u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Leaving DeleteTeamMailBoxOnPolicyDeleting.");
		return result;
	}
}
