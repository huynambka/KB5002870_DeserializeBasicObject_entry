using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AccessRequestsCSRBridge : System.Web.UI.WebControls.WebParts.WebPart
{
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
		if (sPWebPartManager != null)
		{
			sPWebPartManager.IsBasicPage = true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterOnDemand(Page, "accessrequestscontrol.js", localizable: false);
		CssRegistration.Register("accessRequestsControl.css");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SPWeb sPWeb = SPContext.Current?.Web;
		if (sPWeb == null)
		{
			return;
		}
		SPGroupCollection groups = sPWeb.Groups;
		SPRoleAssignmentCollection roleAssignments = sPWeb.RoleAssignments;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push('{0}');}}", new object[1] { "accessrequestscontrol.js" });
		stringBuilder.Append("g_accReqCSRBridgeSPGroups = new Array();");
		stringBuilder.Append("g_accReqCSRBridgeSPIndvPerms = new Array();");
		stringBuilder.Append("g_accReqCSRBridgeSPSecToGrps = new Array();");
		stringBuilder.Append("g_accReqCSRBridgeHasEditPerms = new Array();");
		foreach (SPGroup item in groups)
		{
			if (!item.Hidden)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPGroups[\"{0}\"] =", new object[1] { item.ID });
				bool useFormatStrings = true;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\";", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(item, roleAssignments, useFormatStrings)) });
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeHasEditPerms[\"{0}\"] = {1};", new object[2]
				{
					item.ID,
					AccessRequestsHelper.DoesGroupHaveEditPermissions(item, roleAssignments) ? "true" : "false"
				});
			}
		}
		SPRoleDefinitionCollection roleDefinitions = sPWeb.RoleDefinitions;
		if (roleDefinitions != null)
		{
			foreach (SPRoleDefinition item2 in roleDefinitions)
			{
				if (item2.Type != SPRoleType.Guest && item2.Type != SPRoleType.System)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPIndvPerms[\"{0}\"] = \"{1}\";", new object[2]
					{
						item2.Id,
						SPHttpUtility.EcmaScriptStringLiteralEncode(item2.Name)
					});
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeHasEditPerms[\"{0}\"] = {1};", new object[2]
					{
						item2.Id,
						SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(item2.BasePermissions) ? "true" : "false"
					});
				}
			}
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPSecToGrps[\"{0}\"] = [", new object[1] { sPWeb.ID.ToString("B").ToUpperInvariant() });
		foreach (SPGroup group in sPWeb.Groups)
		{
			if (!group.Hidden)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0},", new object[1] { group.ID }));
			}
		}
		stringBuilder.Append("];");
		Guid accessRequestsListId = SPAccessRequestsUtility.GetAccessRequestsListId(sPWeb);
		string value = string.Format(CultureInfo.InvariantCulture, "g_AccReqListId=\"{0}\";", new object[1] { accessRequestsListId.ToString() });
		string value2 = string.Format(CultureInfo.InvariantCulture, "g_CurrentWebUser=\"{0}\";", new object[1] { SPHttpUtility.HtmlEncode(sPWeb.CurrentUser.Name) });
		stringBuilder.Append(value2);
		stringBuilder.Append(value);
		if (CreateAccReqDlgObj(sPWeb, out var accReqDlgObjStr))
		{
			stringBuilder.Append(accReqDlgObjStr);
			stringBuilder.Append("processAccessRequestFromEmail();");
		}
		SPPageContentManager.RegisterStartupScript(this, typeof(AccessRequestsCSRBridge), "AccessRequestsCSRBridge", stringBuilder.ToString());
	}

	internal static bool CreateAccReqDlgObj(SPWeb web, out string accReqDlgObjStr)
	{
		accReqDlgObjStr = string.Empty;
		bool approveAccessRequestAction = false;
		Guid accReqID = Guid.Empty;
		if (!ParseAcceptOrDenyQueryStringParameter(out approveAccessRequestAction, out accReqID))
		{
			return false;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EmailAccessRequest_CreateAccReqDlgObj", TaggingUtilities.ReserveTag(6637649u), TaggingUtilities.ReserveTag(6637650u), TaggingUtilities.ReserveTag(6637651u));
		SPListItem retItem = null;
		if (!SPAccessRequestsUtility.TryGetPendingInvitation(web, accReqID, out retItem))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6637653u), "Failed to get the access request list item.");
			return false;
		}
		if ((int)retItem[SPAccessRequestsUtility.FieldIds.Status] != 0)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6637654u), "This request no longer exists in list of pending access requests.");
			return false;
		}
		string scriptLiteralToEncode = (string)retItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
		string scriptLiteralToEncode2 = (string)retItem[SPAccessRequestsUtility.FieldIds.PermissionType];
		string scriptLiteralToEncode3 = (string)retItem[SPAccessRequestsUtility.FieldIds.RequestedForDisplayName];
		string scriptLiteralToEncode4 = (string)retItem[SPAccessRequestsUtility.FieldIds.Conversation];
		string scriptLiteralToEncode5 = (string)retItem[SPAccessRequestsUtility.FieldIds.ListItemId];
		string scriptLiteralToEncode6 = (string)retItem[SPAccessRequestsUtility.FieldIds.ListId];
		int num = 0;
		int iD = retItem.ID;
		if (SPAccessRequestsUtility.TryParseValueAsInt(retItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out var valueAsInt))
		{
			num = valueAsInt;
		}
		accReqDlgObjStr = "var accReqDlgObj = { \"reqObjTitle\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "\",\"reqPermissionType\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2) + "\",\"reqForDisplayName\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode3) + "\",\"reqPermissionLevel\":" + num.ToString(CultureInfo.InvariantCulture) + ",\"conversation\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode4) + "\",\"itemID\":" + iD.ToString(CultureInfo.InvariantCulture) + ",\"approveAccessRequest\":" + (approveAccessRequestAction ? "true" : "false").ToString(CultureInfo.InvariantCulture) + ",\"reqlistID\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode6) + "\",\"reqListItemID\":\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode5) + "\" };";
		sPReliabilityMonitor.Success();
		return true;
	}

	internal static bool ParseAcceptOrDenyQueryStringParameter(out bool approveAccessRequestAction, out Guid accReqID)
	{
		SPContext current = SPContext.Current;
		accReqID = Guid.Empty;
		approveAccessRequestAction = false;
		if (current != null && current.HttpRequestContext != null && current.HttpRequestContext.Request != null)
		{
			HttpRequest request = current.HttpRequestContext.Request;
			if (!SPRequestParameterUtility.HasParameter(request, SPSharingEmailHelper.AccessRequestIDQuery) || !SPRequestParameterUtility.HasParameter(request, SPSharingEmailHelper.ApproveAccessRequestActionQuery))
			{
				return false;
			}
			try
			{
				approveAccessRequestAction = SPRequestParameterUtility.GetValue<bool>(request, SPSharingEmailHelper.ApproveAccessRequestActionQuery);
			}
			catch (FormatException)
			{
				approveAccessRequestAction = false;
				return false;
			}
			try
			{
				accReqID = SPRequestParameterUtility.GetValue<Guid>(request, SPSharingEmailHelper.AccessRequestIDQuery);
			}
			catch (FormatException)
			{
				accReqID = Guid.Empty;
				return false;
			}
			return true;
		}
		return false;
	}
}
