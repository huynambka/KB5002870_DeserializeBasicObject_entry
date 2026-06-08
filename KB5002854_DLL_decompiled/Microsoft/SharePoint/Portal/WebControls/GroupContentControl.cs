using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory.SharePoint.Utils;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class GroupContentControl : WebControl
{
	private static readonly Guid KillSwitchForceSwitchMasterPage = new Guid("AE8EFC21-C60B-4E93-B9EF-A6F2BBC0B006");

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	public string Behavior { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public GroupContentControl()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		base.OnPreRender(e);
		ScriptLink.RegisterOnDemand(Page, "group.js", false);
		CssRegistration.Register((Control)this, "QCB.css", false, (string)null);
		CssRegistration.Register("group.css");
		if (SPKillSwitch.IsActivated(KillSwitchForceSwitchMasterPage, "03/16/2017", "ForceSwitchMasterPage") || SPContext.Current == null || SPContext.Current.Web == null)
		{
			return;
		}
		CommonUtilities.RunWithElevatedSiteAndWebEx(SPContext.Current.Web.Site, SPContext.Current.Web, true, false, (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedGroupSite, SPWeb elevatedWeb, bool refreshSite)
		{
			//IL_0011: Expected O, but got Unknown
			try
			{
				if (GroupFeatureReceiver.SwitchMasterPageToTeamsite(elevatedWeb))
				{
					elevatedWeb.Update();
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (((Exception)(object)ex2).InnerException is COMException)
				{
					ULS.SendExceptionTag(22119964u, ULSCat.msoulscat_SPS_UserProfiles, (Exception)(object)ex2, "Switch masterpage.");
					return;
				}
				throw;
			}
		});
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		SPReliabilityMonitorBase.WriteStartTag(7616199u, "GroupContentControl - Start", null, default(Guid), (SPLogType)0);
		if (string.Equals(Behavior, "GroupHeader", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = SPRequestParameterUtility.TryGetValue<bool>(Page.Request, "NoRedirect");
			bool flag2 = SPRequestParameterUtility.HasParameter(Page.Request, "sharingDialogForListItemId");
			bool flag3 = SPUtility.IsSearchRequest(Page.Request);
			if (!flag && !flag2 && !flag3 && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupsDocLibInSites))
			{
				string text = UrlUtility.EnsureNoTrailingSlash(SPAlternateUrl.ContextUri.AbsolutePath);
				if (text.EndsWith("userDisp.aspx", StringComparison.OrdinalIgnoreCase))
				{
					string userSettingsUrl = GroupsUtility.GetUserSettingsUrl(SPAlternateUrl.ContextUri.Query);
					ULS.SendTraceTag(7976321u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - Redirecting to user settings page: ", userSettingsUrl);
					SPReliabilityMonitorBase.WriteFailureTag(8192986u, "GroupsDocuments page - Redirecting to user settings page.", null, default(Guid), (SPLogType)0);
					SPUtility.Redirect(userSettingsUrl, (SPRedirectFlags)1, Context);
				}
				else if (GroupsUtility.ShouldRedirectToGroupDocuments(text))
				{
					string groupDocumentsFullUrl = GroupsUtility.GetGroupDocumentsFullUrl();
					ULS.SendTraceTag(7685064u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - Redirecting to Group Documents page: ", groupDocumentsFullUrl);
					SPReliabilityMonitorBase.WriteFailureTag(7685065u, "GroupContentControl - Redirecting to Group Documents page.", null, default(Guid), (SPLogType)0);
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GroupAppRouter))
					{
						ULS.SendTraceTag(8431650u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "Group Home page - Redirecting to Group.aspx page: ", groupDocumentsFullUrl);
						SPReliabilityMonitorBase.WriteFailureTag(8431651u, "Group Home page - Redirecting to Group.aspx page for Files route.", null, default(Guid), (SPLogType)0);
					}
					else
					{
						ULS.SendTraceTag(8431680u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupsDocuments page - Redirecting to groupsdocuments.aspx page: ", groupDocumentsFullUrl);
						SPReliabilityMonitorBase.WriteFailureTag(8192987u, "GroupsDocuments page - Redirecting to groupsdocuments.aspx page.", null, default(Guid), (SPLogType)0);
					}
					SPUtility.Redirect(groupDocumentsFullUrl, (SPRedirectFlags)1, Context);
				}
			}
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (SPUtility.IsSearchRequest(Page.Request))
		{
			ULS.SendTraceTag(7685066u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - search crawler request. Aborting.", SPAlternateUrl.ContextUri.AbsolutePath);
			SPReliabilityMonitorBase.WriteFailureTag(7685067u, "GroupContentControl - search crawler request. Aborting.", null, default(Guid), (SPLogType)0);
			return;
		}
		SPWeb val = null;
		if (SPContext.Current.HasRemoteContext)
		{
			SPContext remoteContext = SPContext.Current.GetRemoteContext();
			val = remoteContext.Web;
		}
		else
		{
			val = SPContext.Current.Web;
		}
		if (val == null)
		{
			ULS.SendTraceTag(7616200u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - Web is null. Group url: ", SPAlternateUrl.ContextUri.AbsolutePath);
			SPReliabilityMonitorBase.WriteFailureTag(7616201u, "GroupContentControl - Web is null.", null, default(Guid), (SPLogType)0);
			return;
		}
		string groupId = string.Empty;
		if (val.Site.GroupId != Guid.Empty)
		{
			groupId = val.Site.GroupId.ToString();
		}
		else
		{
			ULS.SendTraceTag(7399236u, ULSCat.msoulscat_SPS_Group, ULSTraceLevel.Medium, "GroupContentControl - Group ID is not in web property bag and cannot be retrieved from federated directory. Group url: ", SPAlternateUrl.ContextUri.AbsolutePath);
			SPReliabilityMonitorBase.WriteFailureTag(7399237u, "GroupContentControl - Group ID is not in web property bag and cannot be retrieved from federated directory.", null, default(Guid), (SPLogType)0);
		}
		GroupsUtility.EnsureGroupHasCorrectFeaturesAndPermissions(val);
		string text = OutputGroupContextScript(val, groupId);
		if (Behavior == "CreateGroup" || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneJSGroupHeader))
		{
			writer.Write("<div id=\"{0}\" class=\"{1} {2}\"></div>", HttpEncodingUtility.HtmlAttributeEncode("groupHeaderControl"), HttpEncodingUtility.HtmlAttributeEncode("ms-groupheader"), HttpEncodingUtility.HtmlAttributeEncode("ms-dialogHidden"));
			string text2 = "function RenderGroupHeader() {\r\n                    EnsureScript(\r\n                        'group.js',\r\n                        typeof(SP.UI.Group),\r\n                        function() {\r\n                            SP.UI.Group.GroupContentControl.render('" + SPHttpUtility.EcmaScriptStringLiteralEncode(Behavior) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode("groupHeaderControl") + "', ['" + text + "']);\r\n                        }\r\n                    );}";
			string text3 = "\r\n                    if (typeof(_spBodyOnLoadCalled) == 'undefined' || _spBodyOnLoadCalled)\r\n                    {\r\n                        window.setTimeout(RenderGroupHeader, 0);\r\n                    }\r\n                    else\r\n                    {\r\n                        _spBodyOnLoadFunctionNames.push('RenderGroupHeader');\r\n                    }";
			string text4 = "SP.UI.Group.GroupContentControl" + ClientID;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(GroupContentControl), text4))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(GroupContentControl), text4, text2 + text3);
			}
		}
		SPReliabilityMonitorBase.WriteSuccessTag(7616202u, "GroupContentControl - Success", null, default(Guid), (SPLogType)0);
	}

	private static void AppendJSONKeyValuePair(StringBuilder sb, string key, string value)
	{
		sb.AppendFormat("\"{0}\":\"{1}\",", key, SPHttpUtility.EcmaScriptStringLiteralEncode(value));
	}

	private static void AppendJSONKeyValuePair(StringBuilder sb, string key, bool value)
	{
		sb.AppendFormat("\"{0}\":{1},", key, SPHttpUtility.EcmaScriptStringLiteralEncode(value.ToString(CultureInfo.InvariantCulture).ToLowerInvariant()));
	}

	private string OutputGroupContextScript(SPWeb web, string groupId)
	{
		string key = "unifiedgroup-" + groupId;
		string text = HttpContext.Current.Items[key] as string;
		if (text == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var ");
			stringBuilder.Append("groupContextData");
			stringBuilder.Append(" = ");
			stringBuilder.Append("{ ");
			stringBuilder.Append("\"Group\": {");
			if (Behavior == "ResolveGroupSite")
			{
				AppendJSONKeyValuePair(stringBuilder, "SiteUrlPrefix", CommonGroupsUtils.GetSharePointSiteLocation(web.Site.SiteSubscription, web.Site, string.Empty));
			}
			else if (Behavior == "CreateGroup")
			{
				AppendJSONKeyValuePair(stringBuilder, "IsPrivateGroupsEnabled", SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PrivateGroups));
			}
			else
			{
				AppendJSONKeyValuePair(stringBuilder, "Id", groupId);
				AppendJSONKeyValuePair(stringBuilder, "DisplayName", web.Title);
				AppendJSONKeyValuePair(stringBuilder, "IsShareByEmailGuestUser", web.CurrentUser.IsShareByEmailGuestUser);
			}
			stringBuilder.Append(" }");
			stringBuilder.Append("};");
			string text2 = "GroupContextScript" + text;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(GroupContentControl), text2))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(GroupContentControl), text2, stringBuilder.ToString());
			}
			HttpContext.Current.Items[key] = text;
		}
		return text;
	}
}
