using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002CFD RID: 11517
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AccessRequestsCSRBridge : WebPart
	{
		// Token: 0x0601BDE5 RID: 114149 RVA: 0x00977468 File Offset: 0x00975668
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			if (spwebPartManager != null)
			{
				spwebPartManager.IsBasicPage = true;
			}
		}

		// Token: 0x0601BDE6 RID: 114150 RVA: 0x00977497 File Offset: 0x00975697
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			ScriptLink.RegisterOnDemand(this.Page, "accessrequestscontrol.js", false);
			CssRegistration.Register("accessRequestsControl.css");
		}

		// Token: 0x0601BDE7 RID: 114151 RVA: 0x009774BC File Offset: 0x009756BC
		protected override void Render(HtmlTextWriter writer)
		{
			SPContext spcontext = SPContext.Current;
			SPWeb spweb = ((spcontext != null) ? spcontext.Web : null);
			if (spweb != null)
			{
				SPGroupCollection groups = spweb.Groups;
				SPRoleAssignmentCollection roleAssignments = spweb.RoleAssignments;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "if(g_spPreFetchKeys) {{ g_spPreFetchKeys.push('{0}');}}", new object[] { "accessrequestscontrol.js" });
				stringBuilder.Append("g_accReqCSRBridgeSPGroups = new Array();");
				stringBuilder.Append("g_accReqCSRBridgeSPIndvPerms = new Array();");
				stringBuilder.Append("g_accReqCSRBridgeSPSecToGrps = new Array();");
				stringBuilder.Append("g_accReqCSRBridgeHasEditPerms = new Array();");
				foreach (object obj in groups)
				{
					SPGroup spgroup = (SPGroup)obj;
					if (!spgroup.Hidden)
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPGroups[\"{0}\"] =", new object[] { spgroup.ID });
						bool flag = true;
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\";", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(AccessRequestsHelper.GetGroupNameWithRoleDefinitionNames(spgroup, roleAssignments, flag)) });
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeHasEditPerms[\"{0}\"] = {1};", new object[]
						{
							spgroup.ID,
							AccessRequestsHelper.DoesGroupHaveEditPermissions(spgroup, roleAssignments) ? "true" : "false"
						});
					}
				}
				SPRoleDefinitionCollection roleDefinitions = spweb.RoleDefinitions;
				if (roleDefinitions != null)
				{
					foreach (object obj2 in roleDefinitions)
					{
						SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
						if (sproleDefinition.Type != SPRoleType.Guest && sproleDefinition.Type != SPRoleType.System)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPIndvPerms[\"{0}\"] = \"{1}\";", new object[]
							{
								sproleDefinition.Id,
								SPHttpUtility.EcmaScriptStringLiteralEncode(sproleDefinition.Name)
							});
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeHasEditPerms[\"{0}\"] = {1};", new object[]
							{
								sproleDefinition.Id,
								SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(sproleDefinition.BasePermissions) ? "true" : "false"
							});
						}
					}
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "g_accReqCSRBridgeSPSecToGrps[\"{0}\"] = [", new object[] { spweb.ID.ToString("B").ToUpperInvariant() });
				foreach (object obj3 in spweb.Groups)
				{
					SPGroup spgroup2 = (SPGroup)obj3;
					if (!spgroup2.Hidden)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0},", new object[] { spgroup2.ID }));
					}
				}
				stringBuilder.Append("];");
				Guid accessRequestsListId = SPAccessRequestsUtility.GetAccessRequestsListId(spweb);
				string text = string.Format(CultureInfo.InvariantCulture, "g_AccReqListId=\"{0}\";", new object[] { accessRequestsListId.ToString() });
				string text2 = string.Format(CultureInfo.InvariantCulture, "g_CurrentWebUser=\"{0}\";", new object[] { SPHttpUtility.HtmlEncode(spweb.CurrentUser.Name) });
				stringBuilder.Append(text2);
				stringBuilder.Append(text);
				string text3;
				if (AccessRequestsCSRBridge.CreateAccReqDlgObj(spweb, out text3))
				{
					stringBuilder.Append(text3);
					stringBuilder.Append("processAccessRequestFromEmail();");
				}
				SPPageContentManager.RegisterStartupScript(this, typeof(AccessRequestsCSRBridge), "AccessRequestsCSRBridge", stringBuilder.ToString());
			}
		}

		// Token: 0x0601BDE8 RID: 114152 RVA: 0x009778CC File Offset: 0x00975ACC
		internal static bool CreateAccReqDlgObj(SPWeb web, out string accReqDlgObjStr)
		{
			accReqDlgObjStr = string.Empty;
			bool flag = false;
			Guid empty = Guid.Empty;
			if (!AccessRequestsCSRBridge.ParseAcceptOrDenyQueryStringParameter(out flag, out empty))
			{
				return false;
			}
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EmailAccessRequest_CreateAccReqDlgObj", TaggingUtilities.ReserveTag(6637649U), TaggingUtilities.ReserveTag(6637650U), TaggingUtilities.ReserveTag(6637651U), SPLogType.Engagement, null))
			{
				SPListItem splistItem = null;
				if (!SPAccessRequestsUtility.TryGetPendingInvitation(web, empty, out splistItem))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6637653U), "Failed to get the access request list item.", null);
					flag2 = false;
				}
				else
				{
					int num = (int)splistItem[SPAccessRequestsUtility.FieldIds.Status];
					if (num != 0)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6637654U), "This request no longer exists in list of pending access requests.", null);
						flag2 = false;
					}
					else
					{
						string text = (string)splistItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
						string text2 = (string)splistItem[SPAccessRequestsUtility.FieldIds.PermissionType];
						string text3 = (string)splistItem[SPAccessRequestsUtility.FieldIds.RequestedForDisplayName];
						string text4 = (string)splistItem[SPAccessRequestsUtility.FieldIds.Conversation];
						string text5 = (string)splistItem[SPAccessRequestsUtility.FieldIds.ListItemId];
						string text6 = (string)splistItem[SPAccessRequestsUtility.FieldIds.ListId];
						int num2 = 0;
						int id = splistItem.ID;
						int num3;
						if (SPAccessRequestsUtility.TryParseValueAsInt(splistItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num3))
						{
							num2 = num3;
						}
						accReqDlgObjStr = string.Concat(new string[]
						{
							"var accReqDlgObj = { \"reqObjTitle\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text),
							"\",\"reqPermissionType\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text2),
							"\",\"reqForDisplayName\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
							"\",\"reqPermissionLevel\":",
							num2.ToString(CultureInfo.InvariantCulture),
							",\"conversation\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text4),
							"\",\"itemID\":",
							id.ToString(CultureInfo.InvariantCulture),
							",\"approveAccessRequest\":",
							(flag ? "true" : "false").ToString(CultureInfo.InvariantCulture),
							",\"reqlistID\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text6),
							"\",\"reqListItemID\":\"",
							SPHttpUtility.EcmaScriptStringLiteralEncode(text5),
							"\" };"
						});
						spreliabilityMonitor.Success(null);
						flag2 = true;
					}
				}
			}
			return flag2;
		}

		// Token: 0x0601BDE9 RID: 114153 RVA: 0x00977B38 File Offset: 0x00975D38
		internal static bool ParseAcceptOrDenyQueryStringParameter(out bool approveAccessRequestAction, out Guid accReqID)
		{
			SPContext spcontext = SPContext.Current;
			accReqID = Guid.Empty;
			approveAccessRequestAction = false;
			if (spcontext == null || spcontext.HttpRequestContext == null || spcontext.HttpRequestContext.Request == null)
			{
				return false;
			}
			HttpRequest request = spcontext.HttpRequestContext.Request;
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
	}
}
