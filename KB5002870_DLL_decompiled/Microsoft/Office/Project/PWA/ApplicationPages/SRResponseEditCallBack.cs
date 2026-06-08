using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Threading;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class SRResponseEditCallBack : PJServerCallBack
{
	private struct MyForm
	{
		internal Guid SrUid;

		internal string SrName;

		internal Guid RespUid;

		internal Guid[] DistrAdd;

		internal Guid[] DistrDel;

		internal DateTime Start;

		internal DateTime End;

		internal ArrayList Sections;

		internal bool IsNew;

		internal bool Unrequested;

		internal bool IsSend;
	}

	protected TextConverter _textConv;

	private MyForm g_form;

	protected override void ProcessRequest()
	{
		_textConv = new TextConverter(base.PjContext);
		g_form.SrUid = Guid.Empty;
		base.Error = 0;
		base.Message = "Success";
		try
		{
			Main();
		}
		catch (SoapException e)
		{
			PSClientError pSClientError = new PSClientError(e);
			PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
			AppendErrorList(allErrors);
			PSErrorID errId = allErrors[0].ErrId;
			if (errId == PSErrorID.StatusReportsPeriodUnmatched || errId == PSErrorID.StatusReportsPeriodUnavailable)
			{
				SetData("idMarkup", SRUtil.GeneratePeriodsHtml(g_form.SrUid, base.PjContext.UserGuid));
			}
		}
		catch (Exception)
		{
			base.Error = -1;
		}
	}

	private void Main()
	{
		if (!ExtractFormData())
		{
			return;
		}
		SetData("isSend", g_form.IsSend ? "1" : "0");
		StatusReportsDataSet ds = new StatusReportsDataSet();
		ds.Responses.AddResponsesRow(g_form.RespUid, g_form.SrUid, base.PjContext.UserGuid, g_form.Start, g_form.End, (!g_form.IsSend) ? 1 : 3, PJUtility.GetTodaysLocalDate(), g_form.RespUid, g_form.Sections.Count, SR_RESP_IS_MATCHING: true, SR_RESP_IS_NEW_RESPONSE: true);
		if (!g_form.IsNew)
		{
			ds.Responses.AcceptChanges();
			ds.Responses[0].SetModified();
		}
		if (g_form.DistrDel.Length > 0)
		{
			Guid[] distrDel = g_form.DistrDel;
			foreach (Guid sR_DISTR_RECIP_RES_UID in distrDel)
			{
				ds.Distribution.AddDistributionRow(sR_DISTR_RECIP_RES_UID, ds.Responses[0], string.Empty);
			}
			ds.Distribution.AcceptChanges();
			foreach (StatusReportsDataSet.DistributionRow row in ds.Distribution.Rows)
			{
				row.Delete();
			}
		}
		Guid[] distrAdd = g_form.DistrAdd;
		foreach (Guid sR_DISTR_RECIP_RES_UID2 in distrAdd)
		{
			ds.Distribution.AddDistributionRow(sR_DISTR_RECIP_RES_UID2, ds.Responses[0], string.Empty);
		}
		string text = string.Format(PJUtility.GetLocalizedString("SR_RESPONSE_RESPONSE_DATE"), _textConv.Date.ToString(PJUtility.GetTodaysLocalDate(), DateFormatType.ShortDate));
		string text2 = (g_form.IsSend ? PJUtility.FormatString("<div class=\"ms-textXSmall\">{0}</div>", text) : string.Empty);
		foreach (SRSection section in g_form.Sections)
		{
			ds.Sections.AddSectionsRow(PSUtility.NewSequentialUid(), ds.Responses[0], text2 + section.Text, section.Index, section.Name, section.Desc);
		}
		if (g_form.IsNew)
		{
			if (g_form.Unrequested)
			{
				CreateUnrequestedReport(ref ds);
			}
			base.PjContext.PSI.PWAWebService.StatusReportsCreateResponse(ds);
		}
		else
		{
			UpdateResponse(ds, g_form.IsSend);
		}
	}

	private void UpdateResponse(StatusReportsDataSet dsNew, bool isSend)
	{
		StatusReportsDataSet.ResponsesRow responsesRow = dsNew.Responses[0];
		StatusReportsDataSet statusReportsDataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadResponses(new Guid[1] { responsesRow.SR_RESP_UID });
		StatusReportsDataSet.ResponsesRow responsesRow2 = statusReportsDataSet.Responses[0];
		responsesRow.SR_RESP_SENT_UID = responsesRow2.SR_RESP_SENT_UID;
		dsNew.Reports.Merge(statusReportsDataSet.Reports);
		if (g_form.Unrequested && responsesRow2.SR_RESP_SUBMIT_STATUS == 1)
		{
			dsNew.Reports[0].SR_NAME = g_form.SrName;
		}
		if (isSend)
		{
			switch ((SRConstants.SubmitStatus)responsesRow2.SR_RESP_SUBMIT_STATUS)
			{
			case SRConstants.SubmitStatus.Saved:
				responsesRow.SR_RESP_SUBMIT_STATUS = 3;
				UpdateSections(statusReportsDataSet, dsNew);
				break;
			case SRConstants.SubmitStatus.Updated:
			{
				StatusReportsDataSet statusReportsDataSet2 = base.PjContext.PSI.PWAWebService.StatusReportsReadResponses(new Guid[1] { responsesRow.SR_RESP_SENT_UID });
				StatusReportsDataSet.ResponsesRow responsesRow3 = dsNew.Responses.AddResponsesRow(responsesRow.SR_RESP_SENT_UID, responsesRow.SR_UID, responsesRow.RES_UID, responsesRow.SR_RESP_PERIOD_START_DATE, responsesRow.SR_RESP_PERIOD_FINISH_DATE, 4, responsesRow.SR_RESP_SUBMIT_DATE, responsesRow.SR_RESP_SENT_UID, responsesRow.SR_RESP_NUM_SECTIONS, responsesRow.SR_RESP_IS_MATCHING, responsesRow.SR_RESP_IS_NEW_RESPONSE);
				UpdateSections(statusReportsDataSet, dsNew);
				dsNew.Sections.AcceptChanges();
				foreach (StatusReportsDataSet.SectionsRow section in statusReportsDataSet2.Sections)
				{
					StatusReportsDataSet.SectionsRow sectionsRow2 = dsNew.Sections[section.SR_SECTION_INDEX];
					section.SR_SECTION_TEXT = section.SR_SECTION_TEXT + "<br>" + sectionsRow2.SR_SECTION_TEXT;
					sectionsRow2.Delete();
				}
				dsNew.Sections.Merge(statusReportsDataSet2.Sections);
				foreach (StatusReportsDataSet.SectionsRow section2 in dsNew.Sections)
				{
					if (section2.RowState == DataRowState.Unchanged)
					{
						section2.SR_RESP_UID = responsesRow.SR_RESP_SENT_UID;
						section2.AcceptChanges();
						section2.SetAdded();
					}
				}
				dsNew.Distribution.Merge(statusReportsDataSet.Distribution);
				foreach (StatusReportsDataSet.DistributionRow item in dsNew.Distribution)
				{
					item.Delete();
				}
				dsNew.Responses.AcceptChanges();
				responsesRow3.SetModified();
				responsesRow.Delete();
				break;
			}
			case SRConstants.SubmitStatus.Sent:
			case SRConstants.SubmitStatus.SentUpdated:
				responsesRow.SR_RESP_SUBMIT_STATUS = 4;
				MergeSections(statusReportsDataSet, dsNew);
				break;
			}
		}
		else
		{
			switch ((SRConstants.SubmitStatus)responsesRow2.SR_RESP_SUBMIT_STATUS)
			{
			case SRConstants.SubmitStatus.Saved:
				responsesRow.SR_RESP_SUBMIT_STATUS = 1;
				UpdateSections(statusReportsDataSet, dsNew);
				break;
			case SRConstants.SubmitStatus.Updated:
				responsesRow.SR_RESP_SUBMIT_STATUS = 2;
				UpdateSections(statusReportsDataSet, dsNew);
				break;
			case SRConstants.SubmitStatus.Sent:
			case SRConstants.SubmitStatus.SentUpdated:
				responsesRow.SR_RESP_UID = PSUtility.NewSequentialUid();
				responsesRow.SR_RESP_SUBMIT_STATUS = 2;
				responsesRow.AcceptChanges();
				responsesRow.SetAdded();
				foreach (StatusReportsDataSet.DistributionRow item2 in statusReportsDataSet.Distribution)
				{
					dsNew.Distribution.AddDistributionRow(item2.SR_DISTR_RECIP_RES_UID, responsesRow, string.Empty);
				}
				foreach (StatusReportsDataSet.SectionsRow section3 in dsNew.Sections)
				{
					section3.SR_SECTION_UID = PSUtility.NewSequentialUid();
					section3.SR_RESP_UID = responsesRow.SR_RESP_UID;
				}
				break;
			}
		}
		base.PjContext.PSI.PWAWebService.StatusReportsUpdateResponse(dsNew);
	}

	private bool ExtractFormData()
	{
		string[] stringArray = GetStringArray("DistrAdd");
		string[] stringArray2 = GetStringArray("DistrDel");
		g_form.SrUid = GetInputAsGuid("SrUid");
		g_form.IsNew = GetInputAsBoolean("IsNew");
		g_form.Unrequested = GetInputAsBoolean("Unrequested");
		g_form.IsSend = GetInputAsBoolean("IsSend");
		g_form.RespUid = (g_form.IsNew ? PSUtility.NewSequentialUid() : GetInputAsGuid("RespUid"));
		g_form.Sections = GetSections(GetInputAsString("Sections"));
		if (g_form.Unrequested)
		{
			g_form.SrName = GetInputAsString("SrName");
			try
			{
				g_form.Start = GetInputAsLocalizedDateTime("StartDate", _textConv);
				g_form.End = GetInputAsLocalizedDateTime("EndDate", _textConv);
			}
			catch (FormatException)
			{
				base.Error = 12103;
				return false;
			}
			if (g_form.Start > g_form.End)
			{
				base.Error = 12103;
				return false;
			}
		}
		else
		{
			string inputAsString = GetInputAsString("StartEndTicks");
			g_form.Start = new DateTime(long.Parse(inputAsString.Substring(0, 18), Thread.CurrentThread.CurrentCulture));
			g_form.End = new DateTime(long.Parse(inputAsString.Substring(18), Thread.CurrentThread.CurrentCulture));
		}
		g_form.DistrAdd = new Guid[stringArray.Length];
		for (int i = 0; i < stringArray.Length; i++)
		{
			ref Guid reference = ref g_form.DistrAdd[i];
			reference = new Guid(stringArray[i]);
		}
		g_form.DistrDel = new Guid[stringArray2.Length];
		for (int j = 0; j < stringArray2.Length; j++)
		{
			ref Guid reference2 = ref g_form.DistrDel[j];
			reference2 = new Guid(stringArray2[j]);
		}
		return true;
	}

	private string[] GetStringArray(string fldName)
	{
		string inputAsString = GetInputAsString(fldName);
		if (inputAsString.Length <= 0)
		{
			return new string[0];
		}
		return inputAsString.Split(',');
	}

	private ArrayList GetSections(string xml)
	{
		ArrayList arrayList = new ArrayList();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(xml)))
		{
			xmlDocument.Load(reader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		int num = 0;
		foreach (XmlElement childNode in documentElement.ChildNodes)
		{
			arrayList.Add(new SRSection
			{
				Index = num++,
				Name = childNode["Name"].InnerText,
				Desc = childNode["Description"].InnerText,
				Text = childNode["Text"].InnerText
			});
		}
		arrayList.Sort();
		return arrayList;
	}

	private void UpdateSections(StatusReportsDataSet dsOld, StatusReportsDataSet dsNew)
	{
		foreach (StatusReportsDataSet.SectionsRow section in dsOld.Sections)
		{
			StatusReportsDataSet.SectionsRow sectionsRow2 = dsNew.Sections[section.SR_SECTION_INDEX];
			sectionsRow2.AcceptChanges();
			sectionsRow2.SR_SECTION_UID = section.SR_SECTION_UID;
		}
	}

	private void MergeSections(StatusReportsDataSet dsOld, StatusReportsDataSet dsNew)
	{
		foreach (StatusReportsDataSet.SectionsRow section in dsOld.Sections)
		{
			StatusReportsDataSet.SectionsRow sectionsRow2 = dsNew.Sections[section.SR_SECTION_INDEX];
			sectionsRow2.AcceptChanges();
			sectionsRow2.SR_SECTION_UID = section.SR_SECTION_UID;
			sectionsRow2.SR_SECTION_TEXT = section.SR_SECTION_TEXT + "<br>" + sectionsRow2.SR_SECTION_TEXT;
		}
	}

	private void CreateUnrequestedReport(ref StatusReportsDataSet ds)
	{
		Guid sR_UID = PSUtility.NewSequentialUid();
		StatusReportsDataSet.ReportsRow reportsRow = ds.Reports.NewReportsRow();
		reportsRow.SR_UID = sR_UID;
		reportsRow.SR_MGR_RES_UID = base.PjContext.UserGuid;
		reportsRow.SR_NAME = g_form.SrName;
		reportsRow.SR_IS_ENABLED = true;
		reportsRow.SR_IS_UNREQUESTED = true;
		ds.Reports.AddReportsRow(reportsRow);
		StatusReportsDataSet.RequestsRow requestsRow = ds.Requests.NewRequestsRow();
		requestsRow.ReportsRow = ds.Reports[0];
		requestsRow.SR_REQ_RECEIVER_RES_UID = base.PjContext.UserGuid;
		requestsRow.SR_REQ_IS_NEW_REQUEST = true;
		requestsRow.SR_REQ_IS_ENABLED = true;
		ds.Requests.AddRequestsRow(requestsRow);
		ds.Responses[0].SR_UID = sR_UID;
	}
}
