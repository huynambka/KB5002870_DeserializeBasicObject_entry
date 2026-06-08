using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class List : ProfileAdminPage
{
	protected PageLevelError PageLevelError1;

	protected LabelLoc lblTotalAudiencesCount;

	protected LabelLoc lblChangedTotal;

	protected LabelLoc lblFind;

	protected ToolBarButton btnNew;

	protected ToolBarButton btnDelete;

	protected TextBoxLoc txtFind;

	protected ButtonLoc btnFind;

	protected Audience_List AudienceList1;

	protected override void OnInit(EventArgs e)
	{
		try
		{
			AudienceList1.TxtStartsWith = txtFind;
			InitializeComponent();
			base.OnInit(e);
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593441u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceListUI.OnInit(): {0}.", ex);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "ConsoleView");
			if (value.HasValue)
			{
				AudienceList1.audienceSearchScope = (AudienceSearchScope)value.Value;
			}
			FillData();
			if (AudienceList1.ErrorText != null)
			{
				PageLevelError1.ErrorText = AudienceList1.ErrorText;
			}
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593442u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceListUI.OnLoad(): {0}.", ex);
		}
	}

	private void InitializeComponent()
	{
		lblTotalAudiencesCount.Text = "";
		lblChangedTotal.Text = "";
		txtFind.Text = "";
		txtFind.ToolTip = StringResourceManager.GetString((LocStringId)2831);
		btnFind.Attributes.Add("onClick", "javascript:" + SPHttpUtility.NoEncode("RestartNumberingAndSubmit") + "();");
	}

	private void FillData()
	{
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		SiteContext currentSiteContext = ProfileAdminPage.CurrentSiteContext;
		lblTotalAudiencesCount.Text = AdminUIGlobal.ToStringWithNumberFormat(audiences.Count, currentSiteContext, 0);
		lblChangedTotal.Text = AdminUIGlobal.ToStringWithNumberFormat(AudienceUIGlobal.GetUnCompiledCount(audiences), currentSiteContext, 0);
	}
}
