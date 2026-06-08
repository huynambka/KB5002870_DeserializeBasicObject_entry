using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MemberList : ProfileAdminPage
{
	private const string m_csAudienceGuid = "AudienceGuid";

	protected PageLevelError PageLevelError1;

	protected TextBoxLoc txtStartsWith;

	protected DropDownListLoc listSearchBy;

	protected ButtonLoc btnFind;

	protected LabelLoc lblLastCompDate;

	protected LabelLoc lblChgCount;

	protected Member_List MemberList1;

	protected string PageLevelErrorText = string.Empty;

	private string m_sAudienceGuid;

	private string strQS_Page;

	private string strQS_FindText;

	protected override void OnInit(EventArgs e)
	{
		try
		{
			base.OnInit(e);
			MemberList1.TxtStartsWith = txtStartsWith;
			MemberList1.ListSearchBy = listSearchBy;
			InitializeComponent();
			if (!((Control)(object)this).Page.IsPostBack)
			{
				listSearchBy.Items.Clear();
				listSearchBy.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1851), "AccountName"));
				listSearchBy.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1853), "PreferredName"));
				listSearchBy.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1852), "Email"));
				listSearchBy.SelectedValue = "AccountName";
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelErrorText = ex.Message;
		}
		catch (Exception ex2)
		{
			PageLevelErrorText = StringResourceManager.GetString((LocStringId)2824);
			ULS.SendTraceTag(929593445u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceMemberListUI.OnInit(): {0}.", ex2);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			if (!((Page)(object)this).IsPostBack)
			{
				FillData();
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelErrorText = ex.Message;
		}
		catch (AudienceArgumentException)
		{
			PageLevelErrorText = StringResourceManager.GetString((LocStringId)2882);
		}
		catch (Exception ex3)
		{
			PageLevelErrorText = StringResourceManager.GetString((LocStringId)2824);
			ULS.SendTraceTag(929593446u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceMemberListUI.OnLoad(): {0}.", ex3);
		}
	}

	private void InitializeComponent()
	{
		strQS_Page = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Page");
		strQS_Page = ((strQS_Page == null) ? string.Empty : strQS_Page);
		strQS_FindText = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FindText");
		strQS_FindText = ((strQS_FindText == null) ? string.Empty : strQS_FindText);
		m_sAudienceGuid = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "AudienceGuid");
		lblChgCount.Text = StringResourceManager.GetString((LocStringId)2877);
		lblLastCompDate.Text = StringResourceManager.GetString((LocStringId)2879);
		if (m_sAudienceGuid == null || m_sAudienceGuid.Trim().Length == 0)
		{
			throw new Microsoft.SharePoint.Portal.WebControls.UIException(StringResourceManager.GetString((LocStringId)2896));
		}
		txtStartsWith.Text = string.Empty;
		btnFind.Attributes.Add("onClick", "javascript:" + SPHttpUtility.NoEncode("RestartNumberingAndSubmit") + "();");
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (PageLevelErrorText.Length > 0)
		{
			PageLevelError1.ErrorText = PageLevelErrorText;
		}
		base.OnPreRender(e);
	}

	private void FillData()
	{
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
		SiteContext currentSiteContext = ProfileAdminPage.CurrentSiteContext;
		if (audienceByGUIDString.LastCompilation != new DateTime(1, 1, 1))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			lblLastCompDate.Text = SPUtility.FormatDate(contextWeb, audienceByGUIDString.LastCompilation, (SPDateFormat)0);
		}
		try
		{
			lblChgCount.Text = AdminUIGlobal.ToStringWithNumberFormat(audienceByGUIDString.MemberShipCount, currentSiteContext, 0);
		}
		catch (AudienceInCompilationException)
		{
			lblChgCount.TextLocId = (LocStringId)2878;
			PageLevelErrorText = StringResourceManager.GetString((LocStringId)2889);
			((Control)(object)MemberList1).Visible = false;
		}
		PageTitle1.EncodedText += SPHttpUtility.HtmlEncode(audienceByGUIDString.AudienceName);
		PageHeader1.EncodedText += SPHttpUtility.HtmlEncode(audienceByGUIDString.AudienceName);
	}
}
