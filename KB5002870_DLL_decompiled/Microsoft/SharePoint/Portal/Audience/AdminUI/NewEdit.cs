using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NewEdit : ProfileAdminPage
{
	private const int m_ciMaxNameLength = 50;

	private const int m_ciMaxDescLength = 250;

	private const string csEditMode = "Edit";

	private const string csReferrer = "Referrer";

	private const string csGuid = "Guid";

	protected PageLevelError PageLevelError1;

	protected InputForm InputForm1;

	protected InputFormTextBox txtName;

	protected InputFormTextBox txtDescription;

	protected PeopleEditor OwnerValue;

	protected InputFormRadioButtonList rbtAllAnyRules;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	private string strQS_Page;

	private string strQS_FindText;

	private bool m_bEdit
	{
		get
		{
			return (bool)((Control)(object)this).ViewState["Edit"];
		}
		set
		{
			((Control)(object)this).ViewState["Edit"] = value;
		}
	}

	private string m_strReferrer
	{
		get
		{
			return (string)((Control)(object)this).ViewState["Referrer"];
		}
		set
		{
			((Control)(object)this).ViewState["Referrer"] = value;
		}
	}

	private string m_sAudienceGuid
	{
		get
		{
			return (string)((Control)(object)this).ViewState["Guid"];
		}
		set
		{
			((Control)(object)this).ViewState["Guid"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			InitializeComponent();
			base.OnInit(e);
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593447u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceNewEditUI.OnInit(): {0}.", ex);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			if (!((Page)(object)this).IsPostBack)
			{
				if (m_strReferrer == null || m_strReferrer.Length == 0)
				{
					string urlReferer = PageInfo.GetUrlReferer();
					if (urlReferer != null && urlReferer.Length > 0)
					{
						m_strReferrer = urlReferer;
					}
					else
					{
						m_strReferrer = null;
					}
				}
				if (m_bEdit)
				{
					FillData();
				}
				else
				{
					PageHeader1.LocId = (LocStringId)2863;
					PageTitle1.LocId = (LocStringId)2863;
					InputForm1.DescriptionLocId = (LocStringId)2864;
				}
			}
			btnCancel.CausesValidation = false;
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				OwnerValue.ForceClaims = true;
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (AudienceArgumentException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2882;
		}
		catch (Exception ex3)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593448u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceNewEditUI.OnLoad(): {0}.", ex3);
		}
	}

	private void InitializeComponent()
	{
		strQS_Page = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Page");
		strQS_Page = ((strQS_Page == null) ? string.Empty : strQS_Page);
		strQS_FindText = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FindText");
		strQS_FindText = ((strQS_FindText == null) ? string.Empty : strQS_FindText);
		m_sAudienceGuid = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "AudienceGUID");
		m_bEdit = m_sAudienceGuid != null;
		txtName.Text = "";
		txtDescription.Text = "";
		rbtAllAnyRules.SelectedIndex = 0;
		rbtAllAnyRules.Items[0].Text = StringResourceManager.GetString((LocStringId)2875);
		rbtAllAnyRules.Items[1].Text = StringResourceManager.GetString((LocStringId)2876);
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (((Control)(object)this).Page.IsValid)
			{
				Save();
				if (!m_bEdit)
				{
					AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
					AudienceCollection audiences = currentAudienceManager.Audiences;
					Microsoft.Office.Server.Audience.Audience audience = audiences[txtName.Text];
					m_sAudienceGuid = audience.AudienceID.ToString();
					string strFileName = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("Audience_DefRuleEdit.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID", m_sAudienceGuid) + "&" + SPHttpUtility.UrlKeyValueEncode("Page", strQS_Page) + "&" + SPHttpUtility.UrlKeyValueEncode("FindText", strQS_FindText));
					AdminUIGlobal.Redirect((Page)(object)this, strFileName);
				}
				ButtonCancel_Click(sender, e);
			}
			else
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (AudienceArgumentException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2882;
		}
		catch (AudienceDuplicateNameException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2880;
		}
		catch (AudienceInCompilationException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2883;
		}
		catch (Exception ex5)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593449u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceNewEditUI.ButtonCancel_Click(): {0}.", ex5);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		try
		{
			if (!string.IsNullOrEmpty(m_sAudienceGuid))
			{
				string strFileName = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("Audience_View.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID", m_sAudienceGuid) + "&" + SPHttpUtility.UrlKeyValueEncode("Page", strQS_Page) + "&" + SPHttpUtility.UrlKeyValueEncode("FindText", strQS_FindText));
				AdminUIGlobal.Redirect((Page)(object)this, strFileName);
			}
			else
			{
				string strFileName2 = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("Audience_List.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("GoToECBGuid", m_sAudienceGuid) + "&" + SPHttpUtility.UrlKeyValueEncode("Page", strQS_Page) + "&" + SPHttpUtility.UrlKeyValueEncode("FindText", strQS_FindText));
				AdminUIGlobal.Redirect((Page)(object)this, strFileName2);
			}
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593450u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceNewEditUI.ButtonCancel_Click(): {0}.", ex);
		}
	}

	private void FillData()
	{
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
		PageTitle1.EncodedText += SPHttpUtility.HtmlEncode(audienceByGUIDString.AudienceName);
		PageHeader1.EncodedText += SPHttpUtility.HtmlEncode(audienceByGUIDString.AudienceName);
		AudienceUIGlobal.CheckIsEditable(audienceByGUIDString, PageLevelError1, btnOK);
		if (audienceByGUIDString.GroupOperation == AudienceGroupOperation.AUDIENCE_AND_OPERATION)
		{
			rbtAllAnyRules.SelectedIndex = 0;
		}
		else
		{
			rbtAllAnyRules.SelectedIndex = 1;
		}
		txtName.Text = audienceByGUIDString.AudienceName;
		txtDescription.Text = audienceByGUIDString.AudienceDescription;
		OwnerValue.CommaSeparatedAccounts = audienceByGUIDString.OwnerAccountName;
	}

	private void Save()
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.ValidateFormDigest();
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audience = null;
		string text = txtName.Text;
		if (!m_bEdit && audiences.AudienceExist(txtName.Text))
		{
			throw new Microsoft.SharePoint.Portal.WebControls.UIException(StringResourceManager.GetString((LocStringId)2880));
		}
		if (m_bEdit)
		{
			audience = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
			if (text.Length > 50)
			{
				text = text.Substring(0, 50);
			}
			audience.AudienceName = text;
			string text2 = txtDescription.Text;
			if (text2.Length > 250)
			{
				text2 = text2.Substring(0, 250);
			}
			audience.AudienceDescription = text2;
		}
		else
		{
			audience = audiences.Create(text, txtDescription.Text);
		}
		if (rbtAllAnyRules.SelectedIndex == 0)
		{
			audience.GroupOperation = AudienceGroupOperation.AUDIENCE_AND_OPERATION;
		}
		else
		{
			audience.GroupOperation = AudienceGroupOperation.AUDIENCE_OR_OPERATION;
		}
		((EntityEditor)OwnerValue).Validate();
		if (((EntityEditor)OwnerValue).Entities.Count == 0)
		{
			audience.OwnerAccountName = string.Empty;
		}
		else
		{
			audience.OwnerAccountName = ((PickerEntity)((EntityEditor)OwnerValue).Entities[0]).Key;
		}
		audience.Commit();
	}
}
