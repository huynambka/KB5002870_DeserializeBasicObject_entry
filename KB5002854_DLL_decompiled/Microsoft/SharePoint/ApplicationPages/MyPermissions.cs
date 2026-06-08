using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class MyPermissions : LayoutsPageBase
{
	private const string LiteralWPTitleStyle = "<span class='ms-standardheader ms-WPTitle'>{0}</span>";

	private const string LiteralHeaderStyle = "<h2>{0}</h2>";

	private const string AclInvRelativeUrl = "/aclinv.aspx";

	protected Literal LiteralPageTitle;

	protected Literal LiteralPageDescription;

	protected Literal TextMessage;

	protected HyperLink HLinkInviteOthers;

	protected DataTable DTable;

	protected SPGridView RequestsGrid;

	protected bool isConvUpdate;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((GridView)(object)RequestsGrid).PagerTemplate = null;
		if (SPRequestParameterUtility.IsNotNull(((Page)this).Request) && SPRequestParameterUtility.IsNotNull(((Page)this).Request, (SPRequestParameterSource)1) && SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "isConvUpdate", "1", StringComparison.OrdinalIgnoreCase))
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "message", (SPRequestParameterSource)1);
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "itemId", (SPRequestParameterSource)1);
			UpdateConversation(value, value2);
		}
		CssRegistration.Register("accessRequestsControl.css");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion <= 4)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		((LayoutsPageBase)this).OnLoad(e);
		if (isConvUpdate)
		{
			return;
		}
		LiteralPageTitle.Text = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageTitle", new object[0]);
		LiteralPageDescription.Text = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageSubTitle", new object[0]);
		string empty = string.Empty;
		if (!SPUtility.IsUserAnonymous && ((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled)
		{
			empty = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageLiteralText2", new object[0]);
			if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)4611686018427387904L))
			{
				empty = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageLiteralText1", new object[0]);
			}
			HLinkInviteOthers.Text = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageLinkInviteOthers", new object[0]);
			HLinkInviteOthers.NavigateUrl = "#";
			HLinkInviteOthers.Attributes.Add("onclick", GetShowAccessRequestsDialogLink(((UnsecuredLayoutsPageBase)this).Web));
			string text = string.Format(CultureInfo.InvariantCulture, "g_CurrentWebUser=\"{0}\";", new object[1] { SPHttpUtility.HtmlEncode(((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).Name) });
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(MyPermissions), "CurWebUserOnStrtUp", text);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "accessrequestscontrol.js", false);
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(MyPermissions), "SetupCallouts", "EnsureScript(\"callout.js\",typeof(CalloutManager),EnsureScriptParams(\"accessrequestscontrol.js\", \"SetupCalloutHandlersFrPrsnlPrmsPg\"));");
		}
		else
		{
			HLinkInviteOthers.Visible = false;
			((Control)(object)RequestsGrid).Visible = false;
			empty = SPResource.GetString(CultureInfo.CurrentCulture, "AccReqPersPermPageLiteralText3", new object[0]);
		}
		TextMessage.Text = string.Format(CultureInfo.InvariantCulture, "<h2>{0}</h2>", new object[1] { empty });
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (!isConvUpdate)
		{
			((UnsecuredLayoutsPageBase)this).Render(writer);
		}
	}

	protected void DsRequests_ObjectCreating(object sender, ObjectDataSourceEventArgs e)
	{
		e.ObjectInstance = new AccReqPersPermDataSource(((UnsecuredLayoutsPageBase)this).Web);
	}

	protected void RequestsGrid_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
		((GridView)(object)RequestsGrid).PageIndex = e.NewPageIndex;
		((Control)(object)RequestsGrid).DataBind();
	}

	private void UpdateConversation(string strMessage, string strItemId)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		CodeToRunElevated val = null;
		isConvUpdate = true;
		int itemId = -1;
		try
		{
			itemId = int.Parse(strItemId, CultureInfo.InvariantCulture);
		}
		catch (ArgumentException)
		{
		}
		if (itemId == -1 || string.IsNullOrWhiteSpace(strMessage))
		{
			return;
		}
		((UnsecuredLayoutsPageBase)this).Web.ValidateFormDigest();
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Expected O, but got Unknown
				SPSite val2 = new SPSite(((UnsecuredLayoutsPageBase)this).Web.Site.ID);
				try
				{
					SPWeb val3 = val2.OpenWeb(((UnsecuredLayoutsPageBase)this).Web.ID);
					try
					{
						SPAccessRequests.UpdateConversation(itemId, strMessage, val3);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	private static string GetShowAccessRequestsDialogLink(SPWeb web)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ShowPopupDialog('");
		bool flag = false;
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(web.Url + "/" + SPUtility.GetLayoutsFolder(web.Site) + "/aclinv.aspx", flag)));
		stringBuilder.Append("'); PreventDefaultNavigation(); return false;");
		return stringBuilder.ToString();
	}
}
