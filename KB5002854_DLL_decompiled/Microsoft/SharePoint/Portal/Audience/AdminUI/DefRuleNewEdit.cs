using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DefRuleNewEdit : ProfileAdminPage
{
	private const string m_csEveryone = "Everyone";

	private const string m_csDL = "DL";

	private const string m_csAndOp = "AND";

	private const string m_csOrOp = "OR";

	private const NumberStyles STYLE_INTEGER = NumberStyles.Integer | NumberStyles.AllowTrailingSign | NumberStyles.AllowThousands;

	private const NumberStyles STYLE_FLOAT = NumberStyles.Number | NumberStyles.AllowExponent;

	private const string js_ConfirmDeleteRule = "ConfirmDeleteRule";

	private const int Len_AccountName = 250;

	private const string m_csGuid = "Guid";

	private const string m_csRuleNo = "RuleNo";

	private const string m_csOldRules = "Rules";

	private const string csEditMode = "Edit";

	private const string csTypeArray = "TypeArray";

	private const string csFriendlyTypeArray = "FriendlyType";

	private const string csLengthArray = "LengthArray";

	protected PageLevelError PageLevelError1;

	protected InputForm InputForm1;

	protected InputFormRadioButtonList rbtUserValue;

	protected InputFormRadioButtonList rbtBool;

	protected InputFormDropDownList drpOperator;

	protected InputFormDropDownList drpLeftValue;

	protected InputFormTextBox Value;

	protected InputFormAudienceEditor MemberValue;

	protected InputFormCustomValidator vdtLeftValue;

	protected InputFormCustomValidator vdtOperator;

	protected InputFormCustomValidator vdtValue;

	protected InputFormRequiredFieldValidator vdtBool;

	protected InputFormButtonAtBottom btnDelete;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected DateTimeControl DateValue;

	protected PeopleEditor PersonValue;

	protected TaxonomyWebTaggingControl TaxonomyValue;

	protected InputFormSectionHelpText Valuelabel1;

	private DateTimeFormatInfo FORMAT_DB_DATETIME;

	private string strQS_Page;

	private string strQS_FindText;

	private bool fIsFirstLoad;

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

	private string m_sRuleNo
	{
		get
		{
			return (string)((Control)(object)this).ViewState["RuleNo"];
		}
		set
		{
			((Control)(object)this).ViewState["RuleNo"] = value;
		}
	}

	private ArrayList m_rglOldRules
	{
		get
		{
			return (ArrayList)((Control)(object)this).ViewState["Rules"];
		}
		set
		{
			((Control)(object)this).ViewState["Rules"] = value;
		}
	}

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

	private ArrayList m_alTypeArray
	{
		get
		{
			return (ArrayList)((Control)(object)this).ViewState["TypeArray"];
		}
		set
		{
			((Control)(object)this).ViewState["TypeArray"] = value;
		}
	}

	private ArrayList m_alFriendlyTypeArray
	{
		get
		{
			return (ArrayList)((Control)(object)this).ViewState["FriendlyType"];
		}
		set
		{
			((Control)(object)this).ViewState["FriendlyType"] = value;
		}
	}

	private ArrayList m_alLengthArray
	{
		get
		{
			return (ArrayList)((Control)(object)this).ViewState["LengthArray"];
		}
		set
		{
			((Control)(object)this).ViewState["LengthArray"] = value;
		}
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		object result;
		try
		{
			result = ((Page)(object)this).LoadPageStateFromPersistenceMedium();
		}
		catch (Exception)
		{
			result = null;
			fIsFirstLoad = true;
			((Control)(object)this).ClearChildViewState();
		}
		return result;
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			FORMAT_DB_DATETIME = CultureInfo.InvariantCulture.DateTimeFormat;
			strQS_Page = ((Page)(object)this).Request.Params["Page"];
			strQS_Page = ((strQS_Page == null) ? string.Empty : strQS_Page);
			strQS_FindText = ((Page)(object)this).Request.Params["FindText"];
			strQS_FindText = ((strQS_FindText == null) ? string.Empty : strQS_FindText);
			SPPageContentManager.RegisterClientScriptBlock((Page)(object)this, ((object)this).GetType(), "__ConfirmUserAction__", strConfirmDel());
			btnDelete.Attributes.Add("onclick", "javascript: return " + SPHttpUtility.NoEncode("ConfirmDeleteRule") + "();");
			btnOK.Click += ButtonOK_Click;
			btnDelete.Click += ButtonDelete_Click;
			btnCancel.Click += ButtonCancel_Click;
			rbtUserValue.SelectedIndexChanged += UserValue_SelectedIndexChanged;
			drpLeftValue.SelectedIndexChanged += LeftValue_SelectedIndexChanged;
			drpOperator.SelectedIndexChanged += Operator_SelectedIndexChanged;
			vdtOperator.IsValid = true;
			base.OnInit(e);
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593395u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.OnInit(): {0}.", ex);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
			if (m_alLengthArray == null)
			{
				InitializeComponent(currentAudienceManager);
			}
			else
			{
				string value = drpLeftValue.SelectedItem.Value;
				FillProp(currentAudienceManager);
				SetPropertySelection(value);
				if (!value.Equals(drpLeftValue.SelectedItem.Value))
				{
					LeftValue_SelectedIndexChanged(null, null);
				}
			}
			InitializeDatePicker(DateValue);
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				PersonValue.ForceClaims = true;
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
			ULS.SendTraceTag(929593396u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.OnLoad(): {0}.", ex3);
		}
	}

	private static void InitializeDatePicker(DateTimeControl datePicker)
	{
		SPWeb web = SPContext.Current.Web;
		SPRegionalSettings regionalSettings = web.CurrentUser.RegionalSettings;
		if (regionalSettings == null)
		{
			regionalSettings = web.RegionalSettings;
		}
		datePicker.LocaleId = checked((int)regionalSettings.LocaleId);
		datePicker.TimeZoneID = regionalSettings.TimeZone.ID;
		datePicker.UseTimeZoneAdjustment = false;
		datePicker.HijriAdjustment = regionalSettings.AdjustHijriDays;
		datePicker.HoursMode24 = regionalSettings.Time24;
		datePicker.Calendar = (SPCalendarType)regionalSettings.CalendarType;
		datePicker.DatePickerFrameUrl = UrlUtility.EnsureTrailingSlash(SPContext.Current.Web.ServerRelativeUrl) + "_layouts/iframe.aspx";
	}

	private void InitializeComponent(AudienceManager AudMgr)
	{
		m_sAudienceGuid = ((Page)(object)this).Request.Params["AudienceGUID"];
		m_sRuleNo = ((Page)(object)this).Request.Params["RuleNo"];
		m_bEdit = m_sRuleNo != null && m_sRuleNo.Trim().Length > 0;
		btnDelete.Visible = m_bEdit;
		string text = ((Page)(object)this).Request.Params["__OldRules__"];
		if (text == null)
		{
			Uri urlRefererAsUri = PageInfo.GetUrlRefererAsUri();
			if (urlRefererAsUri == null || urlRefererAsUri.LocalPath.ToUpper(CultureInfo.InvariantCulture).IndexOf("Audience_Edit.aspx".ToUpper(CultureInfo.InvariantCulture)) <= 0)
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)2936;
				btnOK.Visible = false;
			}
		}
		m_rglOldRules = AudienceView.DeserializeOldRules(text);
		rbtUserValue.Items[0].Text = StringResourceManager.GetString((LocStringId)2913);
		rbtUserValue.Items[1].Text = StringResourceManager.GetString((LocStringId)2914);
		drpLeftValue.Attributes.Add("Title", StringResourceManager.GetString((LocStringId)2914));
		rbtBool.Items[0].Text = StringResourceManager.GetString((LocStringId)2916);
		rbtBool.Items[1].Text = StringResourceManager.GetString((LocStringId)2917);
		if (!m_bEdit)
		{
			PageHeader1.LocId = (LocStringId)2899;
			PageTitle1.LocId = (LocStringId)2899;
			InputForm1.DescriptionLocId = (LocStringId)2900;
		}
		AudienceCollection audiences = AudMgr.Audiences;
		Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
		FillProp(AudMgr);
		AudienceUIGlobal.CheckIsEditable(audienceByGUIDString, PageLevelError1, btnOK);
		FillData(AudMgr, audienceByGUIDString);
	}

	private void ButtonDelete_Click(object sender, EventArgs e)
	{
		try
		{
			ProcessDelete();
			ButtonCancel_Click(sender, e);
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (AudienceArgumentException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2882;
		}
		catch (AudienceRuleLeftContentException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2849;
		}
		catch (AudienceInCompilationException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2940;
		}
		catch (Exception ex5)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593397u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.ButtonDelete_Click(): {0}.", ex5);
		}
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (((Control)(object)this).Page.IsValid)
			{
				Save();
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
		catch (AudienceDataValueOutOfRangeException)
		{
			vdtValue.ErrorMessageLocId = (LocStringId)2937;
			vdtValue.IsValid = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (AudienceWrongAccountNameFormatException)
		{
			vdtValue.ErrorMessageLocId = (LocStringId)2938;
			vdtValue.IsValid = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (AudienceAccountNameNotResolvedException)
		{
			vdtValue.ErrorMessageLocId = (LocStringId)1987;
			vdtValue.IsValid = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (AudienceOperatorException)
		{
			vdtOperator.IsValid = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (AudienceRuleRightContentException)
		{
			vdtValue.ErrorMessageLocId = (LocStringId)2935;
			vdtValue.IsValid = false;
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (AudienceRuleLeftContentException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2941;
		}
		catch (AudienceInCompilationException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2940;
		}
		catch (Exception ex10)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593398u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.ButtonOK_Click(): {0}.", ex10);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		((Control)(object)this).Page.MaintainScrollPositionOnPostBack = false;
		string strFileName = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("Audience_View.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("AudienceGUID", m_sAudienceGuid) + "&" + SPHttpUtility.UrlKeyValueEncode("RuleNo", (m_sRuleNo == null) ? "" : m_sRuleNo) + "&" + SPHttpUtility.UrlKeyValueEncode("Page", strQS_Page) + "&" + SPHttpUtility.UrlKeyValueEncode("FindText", strQS_FindText));
		AdminUIGlobal.Redirect((Page)(object)this, strFileName);
	}

	private void Operator_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			UpdateControlStatus();
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (Exception ex2)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593399u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.Operator_SelectedIndexChanged(): {0}.", ex2);
		}
	}

	private void UserValue_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
			if (rbtUserValue.SelectedIndex == 0)
			{
				drpLeftValue.Enabled = false;
				FillOp(currentAudienceManager, bUser: true, null);
			}
			else
			{
				drpLeftValue.Enabled = true;
				FillOp(currentAudienceManager, bUser: false, drpLeftValue.SelectedItem.Value);
			}
			UpdateControlStatus();
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (Exception ex2)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593400u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.UserValue_SelectedIndexChanged(): {0}.", ex2);
		}
	}

	private void LeftValue_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
			FillOp(currentAudienceManager, bUser: false, drpLeftValue.SelectedItem.Value);
			UpdateControlStatus();
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelError1.ErrorText = ex.Message;
		}
		catch (Exception ex2)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)2824;
			ULS.SendTraceTag(929593401u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceDefRuleNewEdit.LeftValue_SelectedIndexChanged(): {0}.", ex2);
		}
	}

	private void FillProp(AudienceManager AudMgr)
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		ArrayList arrayList3 = new ArrayList();
		drpLeftValue.Items.Clear();
		foreach (AudienceLeftContent audienceLeftContent in AudMgr.AudienceLeftContentList)
		{
			if (audienceLeftContent.bProperty && audienceLeftContent.DataType != "varbinary" && audienceLeftContent.DataTypeName != "datenoyear")
			{
				arrayList3.Add(audienceLeftContent.IsTaxonomic ? "taxonomic" : audienceLeftContent.DataTypeName);
				arrayList.Add(audienceLeftContent.DataType);
				arrayList2.Add(audienceLeftContent.DataLength);
				drpLeftValue.Items.Add(new ListItem(audienceLeftContent.DisplayName, audienceLeftContent.Name));
			}
		}
		m_alTypeArray = arrayList;
		m_alLengthArray = arrayList2;
		m_alFriendlyTypeArray = arrayList3;
	}

	private void FillOp(AudienceManager AudMgr, bool bUser, string LeftContent)
	{
		drpOperator.Items.Clear();
		if (bUser)
		{
			drpOperator.AutoPostBack = true;
			AudienceOperator audienceOperator = (AudienceOperator)AudMgr.GetAudienceOperator("Everyone")[0];
			AudienceOperator audienceOperator2 = (AudienceOperator)AudMgr.GetAudienceOperator("DL")[0];
			drpOperator.Items.Add(new ListItem(audienceOperator.OperatorDisplayName, audienceOperator.OperatorName));
			drpOperator.Items.Add(new ListItem(audienceOperator2.OperatorDisplayName, audienceOperator2.OperatorName));
			return;
		}
		drpOperator.AutoPostBack = false;
		ArrayList audienceOperator3 = AudMgr.GetAudienceOperator(LeftContent);
		if (audienceOperator3 != null)
		{
			for (int i = 0; i < audienceOperator3.Count; i = checked(i + 1))
			{
				AudienceOperator audienceOperator4 = (AudienceOperator)audienceOperator3[i];
				drpOperator.Items.Add(new ListItem(audienceOperator4.OperatorDisplayName, audienceOperator4.OperatorName));
			}
		}
	}

	private void FillData(AudienceManager AudMgr, Microsoft.Office.Server.Audience.Audience Aud)
	{
		PageTitle1.EncodedText += SPHttpUtility.HtmlEncode(Aud.AudienceName);
		PageHeader1.EncodedText += SPHttpUtility.HtmlEncode(Aud.AudienceName);
		checked
		{
			if (m_bEdit)
			{
				int num = Convert.ToInt16(m_sRuleNo, NumberFormatInfo.CurrentInfo) * 2 - 2;
				if (num >= m_rglOldRules.Count)
				{
					throw new Microsoft.SharePoint.Portal.WebControls.UIException(StringResourceManager.GetString((LocStringId)2939));
				}
				string leftContent = ((AudienceRuleComponent)m_rglOldRules[num]).LeftContent;
				string text = ((AudienceRuleComponent)m_rglOldRules[num]).Operator;
				string rightContent = ((AudienceRuleComponent)m_rglOldRules[num]).RightContent;
				if (leftContent == "Everyone" || leftContent == "DL")
				{
					rbtUserValue.SelectedIndex = 0;
					drpLeftValue.Enabled = false;
					FillOp(AudMgr, bUser: true, null);
					drpOperator.SelectedIndex = ((!(text == ((AudienceOperator)AudMgr.GetAudienceOperator("Everyone")[0]).OperatorName)) ? 1 : 0);
				}
				else
				{
					rbtUserValue.SelectedIndex = 1;
					drpLeftValue.Enabled = true;
					SetPropertySelection(leftContent);
					FillOp(AudMgr, bUser: false, drpLeftValue.SelectedItem.Value);
					for (int i = 0; i < drpOperator.Items.Count; i++)
					{
						if (text == drpOperator.Items[i].Value)
						{
							drpOperator.SelectedIndex = i;
							break;
						}
					}
				}
				if (IsBooleanValue())
				{
					if (rightContent == "1")
					{
						rbtBool.SelectedIndex = 0;
					}
					else
					{
						rbtBool.SelectedIndex = 1;
					}
				}
				else if (IsDateTime())
				{
					DateValue.SelectedDate = DateTime.Parse(rightContent, FORMAT_DB_DATETIME);
				}
				if (IsMemberValue())
				{
					MemberValue.Text = ";;" + rightContent + ";;";
				}
				else if (IsPersonValue())
				{
					PersonValue.CommaSeparatedAccounts = rightContent;
				}
				else if (IsTaxonomicValue())
				{
					Guid? guid = new Guid(rightContent);
					UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
					TermStore termStore = currentApplicationProxy.GetTaxonomySession(ProfileAdminPage.CurrentPartitionId)?.DefaultKeywordsTermStore;
					if (termStore != null && guid.HasValue && guid != Guid.Empty)
					{
						TaxonomyValue.SSPList = termStore.Id.ToString();
						Term term = termStore.GetTerm(guid.Value);
						string name = term.Name;
						TaxonomyValue.Text = name + '|' + guid.ToString();
					}
				}
				else
				{
					Value.Text = rightContent;
				}
			}
			else
			{
				rbtUserValue.SelectedIndex = 0;
				drpLeftValue.Enabled = false;
				FillOp(AudMgr, bUser: true, null);
			}
			UpdateControlStatus();
		}
	}

	private void ProcessDelete()
	{
		SPUtility.ValidateFormDigest();
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
		ArrayList arrayList = new ArrayList();
		if (m_rglOldRules != null)
		{
			arrayList = (ArrayList)m_rglOldRules.Clone();
		}
		int num = Convert.ToInt16(m_sRuleNo, NumberFormatInfo.CurrentInfo);
		ArrayList arrayList2 = new ArrayList();
		string ruleOperator = ((audienceByGUIDString.GroupOperation == AudienceGroupOperation.AUDIENCE_AND_OPERATION) ? "AND" : "OR");
		bool flag = true;
		checked
		{
			for (int i = 0; i < arrayList.Count; i += 2)
			{
				if (unchecked(i / 2) + 1 != num)
				{
					if (!flag)
					{
						arrayList2.Add(new AudienceRuleComponent(null, ruleOperator, null));
					}
					arrayList2.Add(arrayList[i]);
					flag = false;
				}
			}
			audienceByGUIDString.AudienceRules = arrayList2;
			audienceByGUIDString.Commit();
		}
	}

	private void Save()
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.ValidateFormDigest();
		AudienceManager currentAudienceManager = ProfileAdminPage.CurrentAudienceManager;
		AudienceCollection audiences = currentAudienceManager.Audiences;
		Microsoft.Office.Server.Audience.Audience audienceByGUIDString = Utilities.GetAudienceByGUIDString(audiences, m_sAudienceGuid);
		SiteInfo.GetSiteInfo();
		bool flag = IsBooleanValue();
		bool flag2 = IsDateTime();
		bool flag3 = IsTaxonomicValue();
		ArrayList arrayList = new ArrayList();
		if (m_rglOldRules != null)
		{
			arrayList = (ArrayList)m_rglOldRules.Clone();
		}
		if (m_bEdit)
		{
			int index = checked((Convert.ToInt16(m_sRuleNo, NumberFormatInfo.CurrentInfo) - 1) * 2);
			if (rbtUserValue.SelectedIndex == 0)
			{
				if (drpOperator.SelectedIndex == 0)
				{
					((AudienceRuleComponent)arrayList[index]).LeftContent = "Everyone";
					((AudienceRuleComponent)arrayList[index]).RightContent = ((PickerEntity)((EntityEditor)PersonValue).Entities[0]).Key;
				}
				else
				{
					((AudienceRuleComponent)arrayList[index]).LeftContent = "DL";
					((AudienceRuleComponent)arrayList[index]).RightContent = ((PickerEntity)((EntityEditor)MemberValue).Entities[0]).Key;
				}
				((AudienceRuleComponent)arrayList[index]).Operator = drpOperator.SelectedItem.Value;
			}
			else
			{
				((AudienceRuleComponent)arrayList[index]).LeftContent = drpLeftValue.SelectedItem.Value;
				((AudienceRuleComponent)arrayList[index]).Operator = drpOperator.SelectedItem.Value;
				if (flag)
				{
					((AudienceRuleComponent)arrayList[index]).RightContent = ((rbtBool.SelectedIndex == 0) ? "1" : "0");
				}
				else if (flag2)
				{
					((AudienceRuleComponent)arrayList[index]).RightContent = DateValue.SelectedDate.ToString(FORMAT_DB_DATETIME);
				}
				else if (flag3)
				{
					((AudienceRuleComponent)arrayList[index]).RightContent = TermIdFromTaxonomyValueControl(TaxonomyValue);
				}
				else
				{
					((AudienceRuleComponent)arrayList[index]).RightContent = Value.Text;
				}
			}
			audienceByGUIDString.AudienceRules = arrayList;
			audienceByGUIDString.Commit();
			return;
		}
		if (arrayList == null || arrayList.Count == 0)
		{
			arrayList = new ArrayList();
		}
		else
		{
			string ruleOperator = ((audienceByGUIDString.GroupOperation == AudienceGroupOperation.AUDIENCE_AND_OPERATION) ? "AND" : "OR");
			arrayList.Add(new AudienceRuleComponent(null, ruleOperator, null));
		}
		if (rbtUserValue.SelectedIndex == 0)
		{
			if (drpOperator.SelectedIndex == 0)
			{
				arrayList.Add(new AudienceRuleComponent("Everyone", drpOperator.SelectedItem.Value, ((PickerEntity)((EntityEditor)PersonValue).Entities[0]).Key));
			}
			else
			{
				arrayList.Add(new AudienceRuleComponent("DL", drpOperator.SelectedItem.Value, ((PickerEntity)((EntityEditor)MemberValue).Entities[0]).Key));
			}
		}
		else if (flag)
		{
			arrayList.Add(new AudienceRuleComponent(drpLeftValue.SelectedItem.Value, drpOperator.SelectedItem.Value, (rbtBool.SelectedIndex == 0) ? "1" : "0"));
		}
		else if (flag2)
		{
			arrayList.Add(new AudienceRuleComponent(drpLeftValue.SelectedItem.Value, drpOperator.SelectedItem.Value, DateValue.SelectedDate.ToString(FORMAT_DB_DATETIME)));
		}
		else if (flag3)
		{
			arrayList.Add(new AudienceRuleComponent(drpLeftValue.SelectedItem.Value, drpOperator.SelectedItem.Value, TermIdFromTaxonomyValueControl(TaxonomyValue)));
		}
		else
		{
			arrayList.Add(new AudienceRuleComponent(drpLeftValue.SelectedItem.Value, drpOperator.SelectedItem.Value, Value.Text));
		}
		audienceByGUIDString.AudienceRules = arrayList;
		audienceByGUIDString.Commit();
	}

	private void UpdateControlStatus()
	{
		rbtBool.Visible = IsBooleanValue();
		((Control)(object)MemberValue).Visible = IsMemberValue();
		((Control)(object)DateValue).Visible = IsDateTime();
		((Control)(object)PersonValue).Visible = IsPersonValue();
		TaxonomyValue.Visible = IsTaxonomic();
		Value.Visible = !rbtBool.Visible && !((Control)(object)MemberValue).Visible && !((Control)(object)DateValue).Visible && !((Control)(object)PersonValue).Visible && !TaxonomyValue.Visible;
		vdtBool.Enabled = rbtBool.Visible;
		vdtValue.Enabled = Value.Visible | ((Control)(object)MemberValue).Visible | ((Control)(object)PersonValue).Visible | ((Control)(object)DateValue).Visible;
		if (((Control)(object)MemberValue).Visible)
		{
			Valuelabel1.TextLocId = (LocStringId)2922;
		}
		else if (((Control)(object)PersonValue).Visible)
		{
			Valuelabel1.TextLocId = (LocStringId)2923;
		}
		else
		{
			Valuelabel1.TextLocId = (LocStringId)2924;
		}
		SetExampleText();
	}

	private bool IsMemberValue()
	{
		if (rbtUserValue.SelectedIndex == 0)
		{
			return 1 == drpOperator.SelectedIndex;
		}
		return false;
	}

	private bool IsPersonValue()
	{
		if (rbtUserValue.SelectedIndex == 0)
		{
			return 0 == drpOperator.SelectedIndex;
		}
		return false;
	}

	private bool IsBooleanValue()
	{
		if (1 == rbtUserValue.SelectedIndex)
		{
			return "bit" == (string)m_alTypeArray[drpLeftValue.SelectedIndex];
		}
		return false;
	}

	private bool IsTaxonomicValue()
	{
		return "taxonomic" == (string)m_alFriendlyTypeArray[drpLeftValue.SelectedIndex];
	}

	private bool IsDateTime()
	{
		if (1 == rbtUserValue.SelectedIndex)
		{
			if (!("datetime" == (string)m_alTypeArray[drpLeftValue.SelectedIndex]))
			{
				return "smalldatetime" == (string)m_alTypeArray[drpLeftValue.SelectedIndex];
			}
			return true;
		}
		return false;
	}

	private bool IsGUID()
	{
		if (1 == rbtUserValue.SelectedIndex)
		{
			return "uniqueidentifier" == (string)m_alTypeArray[drpLeftValue.SelectedIndex];
		}
		return false;
	}

	private bool IsAccountName()
	{
		if (1 == rbtUserValue.SelectedIndex)
		{
			return string.Equals("Person", (string)m_alFriendlyTypeArray[drpLeftValue.SelectedIndex]);
		}
		return false;
	}

	private bool IsTaxonomic()
	{
		if (1 == rbtUserValue.SelectedIndex)
		{
			return string.Equals("taxonomic", (string)m_alFriendlyTypeArray[drpLeftValue.SelectedIndex]);
		}
		return false;
	}

	private void SetExampleText()
	{
		Value.ExampleText = "";
		if (IsAccountName())
		{
			Value.ExampleText = ComposeExampleText((LocStringId)2912);
		}
		else if (IsGUID())
		{
			Value.ExampleText = ComposeExampleText((LocStringId)2911);
		}
	}

	private string ComposeExampleText(LocStringId ExampleLocID)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ComposeExampleText(StringResourceManager.GetString(ExampleLocID));
	}

	private string ComposeExampleText(string ExampleText)
	{
		return StringResourceManager.GetString((LocStringId)2909) + ExampleText;
	}

	private static string TermIdFromTaxonomyValueControl(TaxonomyWebTaggingControl taxonomyValue)
	{
		if (taxonomyValue.Validate(out var _))
		{
			string[] array = taxonomyValue.Text.Split('|');
			if (array.Length == 2)
			{
				return array[1];
			}
		}
		return null;
	}

	private void ValidateLength(ServerValidateEventArgs args)
	{
		try
		{
			int num = 0;
			if (rbtUserValue.SelectedIndex == 0)
			{
				num = 250;
			}
			else
			{
				int num2 = (int)m_alLengthArray[drpLeftValue.SelectedIndex];
				if (num2 <= 0)
				{
					args.IsValid = true;
					return;
				}
				num = num2;
			}
			((EntityEditor)MemberValue).Validate();
			((EntityEditor)PersonValue).Validate();
			if ((Value.Visible && Value.Text.Trim().Length == 0) || (((Control)(object)MemberValue).Visible && ((EntityEditor)MemberValue).Entities.Count == 0) || (((Control)(object)PersonValue).Visible && ((EntityEditor)PersonValue).Entities.Count == 0))
			{
				args.IsValid = false;
				vdtValue.ErrorMessage = StringResourceManager.GetString((LocStringId)2928);
			}
			else if (Value.Visible)
			{
				args.IsValid = Value.Text.Length <= num;
				if (!args.IsValid)
				{
					vdtValue.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2933), new object[1] { num });
				}
			}
		}
		catch
		{
			vdtValue.ErrorMessageLocId = (LocStringId)2927;
			args.IsValid = false;
		}
	}

	private void ValidateType(ServerValidateEventArgs args)
	{
		try
		{
			string text = null;
			text = ((rbtUserValue.SelectedIndex != 0) ? ((string)m_alTypeArray[drpLeftValue.SelectedIndex]) : "nvarchar");
			object obj = null;
			object obj2 = null;
			string text2 = null;
			try
			{
				switch (text)
				{
				case "uniqueidentifier":
				{
					text2 = StringResourceManager.GetString((LocStringId)2932);
					Guid guid = new Guid(Value.Text);
					Value.Text = guid.ToString();
					break;
				}
				case "int":
					text2 = StringResourceManager.GetString((LocStringId)2930);
					obj = int.MaxValue;
					obj2 = int.MinValue;
					int.Parse(Value.Text, NumberStyles.Integer | NumberStyles.AllowTrailingSign | NumberStyles.AllowThousands, NumberFormatInfo.CurrentInfo);
					break;
				case "bigint":
					text2 = StringResourceManager.GetString((LocStringId)2930);
					obj = long.MaxValue;
					obj2 = long.MinValue;
					long.Parse(Value.Text, NumberStyles.Integer | NumberStyles.AllowTrailingSign | NumberStyles.AllowThousands, NumberFormatInfo.CurrentInfo);
					break;
				case "float":
					text2 = StringResourceManager.GetString((LocStringId)2930);
					obj = double.MaxValue;
					obj2 = double.MinValue;
					double.Parse(Value.Text, NumberStyles.Number | NumberStyles.AllowExponent, NumberFormatInfo.CurrentInfo);
					break;
				case "datetime":
				case "smalldatetime":
					text2 = StringResourceManager.GetString((LocStringId)2931);
					if (DateValue.SelectedDate.Equals(DateTime.MinValue))
					{
						throw new FormatException("Error parsing date time value.");
					}
					break;
				}
				args.IsValid = true;
			}
			catch (OverflowException)
			{
				vdtValue.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2005), new object[2] { obj2, obj });
				args.IsValid = false;
			}
			catch
			{
				vdtValue.ErrorMessage = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)2929), new object[1] { text2 });
				args.IsValid = false;
			}
		}
		catch
		{
			vdtValue.ErrorMessageLocId = (LocStringId)2927;
			args.IsValid = false;
		}
	}

	protected void ValueValidation(object source, ServerValidateEventArgs args)
	{
		if (!fIsFirstLoad)
		{
			ValidateLength(args);
			if (args.IsValid)
			{
				ValidateType(args);
			}
		}
	}

	private void SetPropertySelection(string sLeftValue)
	{
		drpLeftValue.SelectedIndex = 0;
		for (int i = 0; i < drpLeftValue.Items.Count; i = checked(i + 1))
		{
			if (sLeftValue == drpLeftValue.Items[i].Value)
			{
				drpLeftValue.SelectedIndex = i;
				break;
			}
		}
	}

	private string strConfirmDel()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                function " + SPHttpUtility.NoEncode("ConfirmDeleteRule") + "()\r\n                {\r\n                    return confirm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)2857)) + "');\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}
}
