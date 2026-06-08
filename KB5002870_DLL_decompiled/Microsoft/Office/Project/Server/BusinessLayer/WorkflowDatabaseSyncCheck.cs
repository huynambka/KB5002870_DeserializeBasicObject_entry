using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowDatabaseSyncCheck
{
	internal class Warnings
	{
		public const string NoPDPListedInConfigDatabase = "No Project Detail Pages were found in the SharePoint configuration database.";

		public const string NoPDPLinksInPublishedDatabase = "No Project Detail Page Links were found in the Project Server published   database.";

		public const string EPTLinkedPDPMissing = "The Enterprise Project Type {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.";

		public const string StatusLinkedPDPMissing = "The Status page for the Workflow Stage {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.";

		public const string StageLinkedPDPMissing = "The Workflow Stage {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.";

		public const string PDPLinkMissing = "Warning: The Project Server published database references the Project Detail Page {0}, which was not found in the SharePoint configuration database. This missing Project Detail Page will cause errors when using project server. The SharePoint site needs to be restored to a version that is synchronized with the Project Server published database.";

		public const string UnknownLinkedPDPMissing = "An unknown reference ({0}) of a Project Detail Page (Name = {1}, Unique Id = {2}) was not found in the SharePoint configuration database.";
	}

	internal class Information
	{
		public const string CheckingPDPInSharePoint = "Checking to see if a PDP with the unique id of {0} exists in the SharePoint configuration database.";
	}

	public static bool CheckSharePointReferences(IPlatformContext context)
	{
		return CheckPDPLinks(context.Error, PDPListItem.GetAllPdpListItems(PDPUtility.GetPDPListObject(context.Site)), context.Dal.Operational.Workflow.AllProjectDetailPageLinks());
	}

	internal static bool CheckPDPLinks(IPSError error, PDPListItem[] pdpItemsInSharePoint, AllProjectDetailPageLinksDataSet pdpItemsLinkedFromPublished)
	{
		if (!IsPDPInputDataValid(error, pdpItemsInSharePoint, pdpItemsLinkedFromPublished))
		{
			return false;
		}
		bool result = true;
		HashSet<Guid> hashSet = new HashSet<Guid>((from item in pdpItemsInSharePoint.OfType<PDPListItem>()
			select item.UniqueId).Distinct());
		foreach (AllProjectDetailPageLinksDataSet.UniquePagesRow row in pdpItemsLinkedFromPublished.UniquePages.Rows)
		{
			error.SendTraceTag(1731293040u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Checking to see if a PDP with the unique id of {0} exists in the SharePoint configuration database.", row.PDP_UID);
			if (!hashSet.Contains(row.PDP_UID))
			{
				ReportMissingPDP(error, row.PDP_UID, pdpItemsLinkedFromPublished);
				result = false;
			}
		}
		return result;
	}

	private static bool IsPDPInputDataValid(IPSError error, PDPListItem[] pdpItemsInSharePoint, AllProjectDetailPageLinksDataSet pdpItemsLinkedFromPublished)
	{
		bool flag = IsSharePointListEmptyOrNull(error, pdpItemsInSharePoint);
		bool flag2 = IsPDPLinksEmptyOrNull(error, pdpItemsLinkedFromPublished);
		if (!flag)
		{
			return !flag2;
		}
		return false;
	}

	private static void ReportMissingPDP(IPSError error, Guid pdpUid, AllProjectDetailPageLinksDataSet pdpItemsLinkedFromPublished)
	{
		error.SendTraceTag(1731293041u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Warning: The Project Server published database references the Project Detail Page {0}, which was not found in the SharePoint configuration database. This missing Project Detail Page will cause errors when using project server. The SharePoint site needs to be restored to a version that is synchronized with the Project Server published database.", pdpUid);
		AllProjectDetailPageLinksDataSet.PageLinksRow[] array = (from row in pdpItemsLinkedFromPublished.PageLinks.Rows.OfType<AllProjectDetailPageLinksDataSet.PageLinksRow>()
			where row.PDP_UID == pdpUid
			select row).ToArray();
		AllProjectDetailPageLinksDataSet.PageLinksRow[] array2 = array;
		foreach (AllProjectDetailPageLinksDataSet.PageLinksRow pageLinksRow in array2)
		{
			string empty = string.Empty;
			error.SendTraceTag(formatStr: pageLinksRow.LINK_TYPE switch
			{
				1 => "The Enterprise Project Type {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.", 
				3 => "The Workflow Stage {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.", 
				2 => "The Status page for the Workflow Stage {0} references a Project Detail Page (Name = {1}, Unique Id = {2}) that was not found in the SharePoint configuration database.", 
				_ => "An unknown reference ({0}) of a Project Detail Page (Name = {1}, Unique Id = {2}) was not found in the SharePoint configuration database.", 
			}, ulsID: 1731293042u, catID: ULSCat.msoulscat_PS_ProjectServerProvisioning, traceLevel: ULSTraceLevel.High, attributeValues: new object[3] { pageLinksRow.LINK_NAME, pageLinksRow.PDP_NAME, pageLinksRow.PDP_UID });
		}
	}

	private static bool IsPDPLinksEmptyOrNull(IPSError error, AllProjectDetailPageLinksDataSet pdpItemsLinkedFromPublished)
	{
		if (pdpItemsLinkedFromPublished == null || pdpItemsLinkedFromPublished.UniquePages == null || pdpItemsLinkedFromPublished.UniquePages.Rows == null || pdpItemsLinkedFromPublished.UniquePages.Rows.Count == 0)
		{
			error.SendTraceTag(1731293043u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "No Project Detail Page Links were found in the Project Server published   database.");
			return true;
		}
		return false;
	}

	private static bool IsSharePointListEmptyOrNull(IPSError error, PDPListItem[] pdpItemsInSharePoint)
	{
		if (pdpItemsInSharePoint == null || pdpItemsInSharePoint.Length == 0)
		{
			error.SendTraceTag(1731293044u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "No Project Detail Pages were found in the SharePoint configuration database.");
			return true;
		}
		return false;
	}
}
