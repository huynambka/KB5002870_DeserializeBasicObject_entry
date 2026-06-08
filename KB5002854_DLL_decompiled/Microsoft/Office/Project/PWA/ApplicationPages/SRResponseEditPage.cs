using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SRResponseEditPage : PJWebPage
{
	private const int MAX_TITLE_LENGTH = 40;

	protected HtmlContainerControl idTitleContainer;

	protected HtmlContainerControl idSrToContainer;

	protected HtmlContainerControl idPeriodContainer;

	protected HtmlContainerControl idStartContainer;

	protected HtmlContainerControl idEndContainer;

	protected HtmlContainerControl idDivSections_Container;

	protected SRReportSection idSrSection_Template;

	protected ItemSwapper idSrTo;

	protected HtmlContainerControl idPageDescription;

	protected Literal idPeriodDescription;

	protected InputFormControl idPeriodInputFormControlsDescription;

	protected Literal idSectionsDescription;

	protected Literal lblSectionSummary1;

	protected Literal lblSectionSummary2;

	protected Literal idSRNameDescription;

	protected PageProperty idPageProperty;

	protected TextConverter _tc;

	protected SRForm g_form;

	protected StatusReportsDataSet g_ds;

	protected DateTime g_dtPeriodStart;

	protected DateTime g_dtPeriodFinish;

	protected string g_periodStartShortDate;

	protected string g_periodFinishShortDate;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SRResponseEdit;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_SRRESPONSEEDIT");
		InitGlobals();
		InitControls();
		InitItemSwapperTo();
		AddClientIDReferences();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("SRResponseEdit");
	}

	private void InitGlobals()
	{
		_tc = new TextConverter(base.PjContext);
		g_form = ExtractFormData();
		if (g_form.IsNew)
		{
			if (g_form.Unrequested)
			{
				g_ds = new StatusReportsDataSet();
				StatusReportsDataSet.ReportsRow reportsRow = g_ds.Reports.NewReportsRow();
				reportsRow.SR_UID = Guid.Empty;
				reportsRow.SR_MGR_RES_UID = base.PjContext.UserGuid;
				g_ds.Reports.AddReportsRow(reportsRow);
			}
			else
			{
				g_ds = base.PjContext.PSI.PWAWebService.StatusReportsReadRequests(new Guid[1] { g_form.SrUid }, SRConstants.ReadMode.Receiver, ReadInactive: false);
			}
			g_form.Enabled = true;
		}
		else
		{
			g_ds = base.PjContext.PSI.PWAWebService.StatusReportsReadResponses(new Guid[1] { g_form.RespUid });
			g_dtPeriodStart = g_ds.Responses[0].SR_RESP_PERIOD_START_DATE;
			g_dtPeriodFinish = g_ds.Responses[0].SR_RESP_PERIOD_FINISH_DATE;
			g_periodStartShortDate = _tc.Date.ToString(g_dtPeriodStart, DateFormatType.ShortDate);
			g_periodFinishShortDate = _tc.Date.ToString(g_dtPeriodFinish, DateFormatType.ShortDate);
			g_form.Unrequested = g_ds.Reports[0].SR_IS_UNREQUESTED;
			g_form.Enabled = g_ds.Requests[0].SR_REQ_IS_ENABLED;
		}
	}

	private void InitControls()
	{
		InitTitle();
		if (g_form.Unrequested)
		{
			idPageProperty.Title = PJUtility.GetLocalizedString("SHELL_SR_SUBMIT_UNREQUESTED");
			idSRNameDescription.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_TITLE_DESCRIPTION");
		}
		if (g_form.IsNew)
		{
			if (g_form.Unrequested)
			{
				idPageDescription.InnerText = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_PAGE_DESCRIPTION");
				idPeriodDescription.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_PERIOD_DESCRIPTION");
				idPeriodInputFormControlsDescription.LabelText = string.Empty;
				idSectionsDescription.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_SECTIONS_DESCRIPTION");
				lblSectionSummary1.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_SECTIONS_SUMMARY_1");
				lblSectionSummary2.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_UNREQUESTED_SECTIONS_SUMMARY_2");
				DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
				AddDatePicker("idStartDate", idStartContainer, todaysLocalDate);
				AddDatePicker("idEndDate", idEndContainer, todaysLocalDate);
				SRReportSection sRReportSection = new SRReportSection();
				sRReportSection.Uid = Guid.Empty;
				sRReportSection.SectionName = default(Guid).ToString();
				sRReportSection.SectionText = "";
				sRReportSection.IsDeletable = false;
				sRReportSection.ControlIndex = 0;
				sRReportSection.IsCollapsed = true;
				idDivSections_Container.Controls.Add(sRReportSection);
				return;
			}
			idPageDescription.InnerText = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_PAGE_DESCRIPTION");
			idPeriodDescription.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_PERIOD_DESCRIPTION");
			idPeriodInputFormControlsDescription.LabelText = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_PERIOD_SUMMARY");
			idSectionsDescription.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_SECTIONS_DESCRIPTION");
			lblSectionSummary1.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_SECTIONS_SUMMARY_1");
			lblSectionSummary2.Text = PJUtility.GetLocalizedString("SR_RESPONSEEDIT_SECTIONS_SUMMARY_2");
			idPeriodContainer.InnerHtml = SRUtil.GeneratePeriodsHtml(g_form.SrUid, base.PjContext.UserGuid);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(new StringReader(g_ds.Reports[0].SR_FORMAT)))
			{
				xmlDocument.Load(reader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			int num = 0;
			{
				foreach (XmlElement childNode in documentElement.ChildNodes)
				{
					SRReportSection sRReportSection2 = new SRReportSection();
					sRReportSection2.Uid = Guid.Empty;
					sRReportSection2.SectionName = childNode["Name"].InnerText;
					sRReportSection2.SectionDescription = childNode["Description"].InnerText;
					sRReportSection2.SectionText = "";
					sRReportSection2.IsDeletable = false;
					sRReportSection2.ControlIndex = num++;
					idDivSections_Container.Controls.Add(sRReportSection2);
				}
				return;
			}
		}
		if (g_ds.Responses[0].SR_RESP_SUBMIT_STATUS == 1 && g_form.Enabled)
		{
			if (g_form.Unrequested)
			{
				AddDatePicker("idStartDate", idStartContainer, g_dtPeriodStart);
				AddDatePicker("idEndDate", idEndContainer, g_dtPeriodFinish);
			}
			else
			{
				idPeriodContainer.InnerHtml = SRUtil.GeneratePeriodsHtml(g_form.SrUid, base.PjContext.UserGuid, new SrPeriod(g_dtPeriodStart.Ticks, g_dtPeriodFinish.Ticks));
			}
		}
		else if (g_form.Unrequested)
		{
			idStartContainer.InnerHtml = g_periodStartShortDate;
			idEndContainer.InnerHtml = g_periodFinishShortDate;
		}
		else
		{
			idPeriodContainer.InnerText = g_periodStartShortDate + PJUtility.GetLocalizedString("SHARED_DATE_RANGE_SEPARATOR") + g_periodFinishShortDate;
		}
		StatusReportsDataSet statusReportsDataSet = null;
		StatusReportsDataSet statusReportsDataSet2 = null;
		bool flag = false;
		bool flag2 = false;
		switch ((SRConstants.SubmitStatus)g_ds.Responses[0].SR_RESP_SUBMIT_STATUS)
		{
		case SRConstants.SubmitStatus.Saved:
			flag = true;
			statusReportsDataSet = g_ds;
			break;
		case SRConstants.SubmitStatus.Updated:
			flag = true;
			flag2 = true;
			statusReportsDataSet = g_ds;
			statusReportsDataSet2 = base.PjContext.PSI.PWAWebService.StatusReportsReadResponses(new Guid[1] { g_ds.Responses[0].SR_RESP_SENT_UID });
			break;
		case SRConstants.SubmitStatus.Sent:
		case SRConstants.SubmitStatus.SentUpdated:
			flag2 = true;
			statusReportsDataSet2 = g_ds;
			break;
		}
		foreach (StatusReportsDataSet.SectionsRow section in g_ds.Sections)
		{
			SRReportSection sRReportSection3 = new SRReportSection();
			sRReportSection3.Uid = section.SR_SECTION_UID;
			sRReportSection3.SectionName = section.SR_SECTION_NAME;
			sRReportSection3.SectionDescription = section.SR_SECTION_DESC;
			sRReportSection3.ControlIndex = section.SR_SECTION_INDEX;
			sRReportSection3.IsDeletable = false;
			if (flag)
			{
				sRReportSection3.SectionText = statusReportsDataSet.Sections[section.SR_SECTION_INDEX].SR_SECTION_TEXT;
			}
			if (flag2 && section.SR_SECTION_INDEX < statusReportsDataSet2.Sections.Rows.Count)
			{
				sRReportSection3.SentText = statusReportsDataSet2.Sections[section.SR_SECTION_INDEX].SR_SECTION_TEXT;
			}
			idDivSections_Container.Controls.Add(sRReportSection3);
		}
	}

	private void InitTitle()
	{
		string format = "<input type=\"text\" id=\"idTitle\" aria-required=\"true\" name=\"idTitle\" size=\"50\" maxlength=\"255\" value=\"{0}\"/>";
		string text = string.Empty;
		if (g_ds.Reports[0]["SR_NAME"] != DBNull.Value)
		{
			text = HttpUtility.HtmlEncode(g_ds.Reports[0].SR_NAME);
		}
		if (g_form.Unrequested)
		{
			if (g_form.IsNew)
			{
				idTitleContainer.InnerHtml = PJUtility.FormatString(format, string.Empty);
			}
			else if (g_ds.Responses[0].SR_RESP_SUBMIT_STATUS == 1)
			{
				idTitleContainer.InnerHtml = PJUtility.FormatString(format, text);
			}
			else
			{
				idTitleContainer.InnerHtml = text;
			}
		}
		else
		{
			idTitleContainer.InnerHtml = text;
		}
	}

	private void AddDatePicker(string clientId, HtmlContainerControl container, DateTime date)
	{
		HtmlInputText htmlInputText = new HtmlInputText("text");
		htmlInputText.ID = clientId;
		htmlInputText.Value = _tc.Date.ToString(date, DateFormatType.ShortDate);
		htmlInputText.Attributes.Add("aria-required", "true");
		container.Controls.Add(htmlInputText);
		Literal literal = new Literal();
		literal.Text = "&nbsp;";
		container.Controls.Add(literal);
		container.Controls.Add(new DatePickerLink(htmlInputText.ClientID, "value", base.PjContext));
		AddClientIDReference(htmlInputText);
	}

	private SRForm ExtractFormData()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		SRForm result = default(SRForm);
		try
		{
			if (base.PjContext.Request.HttpMethod == "GET" && GetQSNumber("Unrequested") == 1)
			{
				result.Unrequested = true;
				result.IsNew = true;
			}
			else
			{
				result.SrUid = new Guid(base.PjContext.Request["SrUid"]);
				result.IsNew = bool.Parse(base.PjContext.Request["IsNew"]);
				result.RespUid = (result.IsNew ? Guid.Empty : new Guid(base.PjContext.Request["RespUid"]));
			}
		}
		catch (Exception)
		{
			throw new SPException(PJUtility.GetLocalizedString("GENERAL_ERROR_INVALID_FORM_DATA"));
		}
		return result;
	}

	private void InitItemSwapperTo()
	{
		if (g_form.IsNew)
		{
			idSrTo.TrackBetaListChanges = true;
		}
		else
		{
			switch (g_ds.Responses[0].SR_RESP_SUBMIT_STATUS)
			{
			case 2:
			case 3:
			case 4:
				idSrTo.TrackBetaListChanges = false;
				break;
			default:
				idSrTo.TrackBetaListChanges = true;
				break;
			}
		}
		idSrTo.ShowRemoveAllButton = false;
		idSrTo.ShowRestoreAllButton = false;
		idSrTo.BetaItemsAreRequired = true;
		idSrTo.BtnRemoveItem.InnerHtml = PJUtility.GetLocalizedString("SR_WIZ_STEP3_ADD_LBL");
		idSrTo.BtnRemoveItem.Attributes.Add("accesskey", "$");
		idSrTo.BtnRemoveItem.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP3_ADD_ALT"));
		idSrTo.BtnRestoreItem.InnerHtml = PJUtility.GetLocalizedString("SR_WIZ_STEP3_REMOVE_LBL");
		idSrTo.BtnRestoreItem.Attributes.Add("accesskey", "M");
		idSrTo.BtnRestoreItem.Attributes.Add("title", PJUtility.GetLocalizedString("SR_WIZ_STEP3_REMOVE_ALT"));
		idSrTo.LblAlphaList.Text = PJUtility.GetLocalizedString("SR_WIZ_STEP3_AVAILABLE_RESOURCES_LBL");
		idSrTo.LblAlphaList.AccessKey = "U";
		idSrTo.LblAlphaList.ToolTip = PJUtility.GetLocalizedString("SR_RESPONSE_EDIT_AVAILABLE_RESOURCES_LABEL_TOOLTIP");
		idSrTo.LblBetaList.Text = PJUtility.GetLocalizedString("SR_RESPONSE_EDIT_COPIED_RESOURCES_LABEL_TEXT");
		idSrTo.LblBetaList.AccessKey = "R";
		idSrTo.LblBetaList.ToolTip = PJUtility.GetLocalizedString("SR_RESPONSE_EDIT_COPIED_RESOURCES_LABEL_TOOLTIP");
		DataBindItemSwapperSelectElements();
	}

	private void DataBindItemSwapperSelectElements()
	{
		if (g_form.IsNew)
		{
			ResourceDataSet.ResourcesDataTable resources = base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Active).Resources;
			if (!g_form.Unrequested)
			{
				ResourceDataSet.ResourcesRow resourcesRow = resources.FindByRES_UID(g_ds.Reports[0].SR_MGR_RES_UID);
				if (resourcesRow != null)
				{
					resources.FindByRES_UID(g_ds.Reports[0].SR_MGR_RES_UID).Delete();
				}
			}
			resources.AcceptChanges();
			idSrTo.AlphaSelect.DataTextField = "RES_NAME";
			idSrTo.AlphaSelect.DataValueField = "RES_UID";
			idSrTo.AlphaSelect.DataSource = resources;
			if (!g_form.Unrequested)
			{
				idSrTo.BetaSelect.DataSource = GetRequestorForBetaList();
			}
			return;
		}
		idSrTo.BetaSelect.DataSource = GetRecipientsForBetaList();
		if (g_ds.Responses[0].SR_RESP_SUBMIT_STATUS == 1)
		{
			ResourceDataSet.ResourcesDataTable resources2 = base.PjContext.PSI.ResourceWebService.ReadUserList(ResourceActiveFilter.Active).Resources;
			if (!g_form.Unrequested)
			{
				resources2.FindByRES_UID(g_ds.Reports[0].SR_MGR_RES_UID).Delete();
			}
			foreach (StatusReportsDataSet.DistributionRow item in g_ds.Distribution)
			{
				resources2.FindByRES_UID(item.SR_DISTR_RECIP_RES_UID)?.Delete();
			}
			resources2.AcceptChanges();
			idSrTo.AlphaSelect.DataTextField = "RES_NAME";
			idSrTo.AlphaSelect.DataValueField = "RES_UID";
			idSrTo.AlphaSelect.DataSource = resources2;
		}
		else
		{
			idSrTo.ShowAlphaList = false;
		}
	}

	private DataTable GetRequestorForBetaList()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		DataRow dataRow = dataTable.NewRow();
		dataRow[0] = g_ds.Reports[0].SR_MGR_RES_UID;
		dataRow[1] = "*" + g_ds.Reports[0].RES_NAME;
		dataRow[2] = true;
		dataTable.Rows.Add(dataRow);
		return dataTable;
	}

	private DataTable GetRecipientsForBetaList()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Value", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("Text", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Fixed", typeof(bool)));
		foreach (StatusReportsDataSet.DistributionRow item in g_ds.Distribution)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = item.SR_DISTR_RECIP_RES_UID;
			if (item.SR_DISTR_RECIP_RES_UID == g_ds.Reports[0].SR_MGR_RES_UID)
			{
				dataRow[1] = "*" + item.RES_NAME;
				dataRow[2] = true;
			}
			else
			{
				dataRow[1] = item.RES_NAME;
				dataRow[2] = false;
			}
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idSrToContainer);
		AddClientIDReference(idPeriodContainer);
		AddClientIDReference(idDivSections_Container);
		AddClientIDReference(idSrSection_Template);
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new SRResponseEditCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
