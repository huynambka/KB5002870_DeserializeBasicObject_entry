using System;
using System.Diagnostics;
using System.IO;
using System.Web;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA;

internal class SRAddEditDeleteCallBack : PJServerCallBack
{
	private struct MyForm
	{
		internal Guid SrUid;

		internal string SrName;

		internal string Format;

		internal Guid[] ResListAdd;

		internal Guid[] ResListDel;

		internal DateTime StartDate;

		internal int Freq;

		internal int FreqPar1;

		internal int FreqPar2;

		internal int FreqPar3;

		internal int FreqPar4;

		internal int FreqPar5;

		internal int FreqPar6;

		internal DateTime FreqParDate;
	}

	protected TextConverter _textConv;

	protected override void ProcessRequest()
	{
		_textConv = new TextConverter(base.PjContext);
		ProcessSrMainForm();
	}

	private void ProcessSrMainForm()
	{
		try
		{
			string text = HttpUtility.HtmlEncode(GetInputAsString("Operation"));
			switch (text)
			{
			case "Add":
				Main(isCreate: true);
				break;
			case "Edit":
				Main(isCreate: false);
				break;
			case "Delete":
				DisableRequest();
				break;
			default:
				base.Error = -1;
				base.Message = "Invalid Operation: " + text;
				break;
			}
		}
		catch (Exception)
		{
			base.Error = -1;
			base.Message = "Failed";
		}
	}

	private void Main(bool isCreate)
	{
		MyForm myForm = ExtractFormData(isCreate);
		StatusReportsDataSet statusReportsDataSet = new StatusReportsDataSet();
		StatusReportsDataSet.ReportsRow reportsRow = statusReportsDataSet.Reports.NewReportsRow();
		reportsRow.SR_UID = myForm.SrUid;
		reportsRow.SR_MGR_RES_UID = base.PjContext.UserGuid;
		reportsRow.SR_NAME = myForm.SrName;
		reportsRow.SR_IS_ENABLED = true;
		reportsRow.SR_IS_UNREQUESTED = false;
		reportsRow.SR_FORMAT = myForm.Format;
		statusReportsDataSet.Reports.AddReportsRow(reportsRow);
		statusReportsDataSet.Frequencies.AddFrequenciesRow(statusReportsDataSet.Reports[0], myForm.StartDate, myForm.Freq, myForm.FreqPar1, myForm.FreqPar2, myForm.FreqPar3, myForm.FreqPar4, myForm.FreqPar5, myForm.FreqPar6, myForm.FreqParDate);
		if (myForm.ResListDel.Length > 0)
		{
			Guid[] resListDel = myForm.ResListDel;
			foreach (Guid sR_REQ_RECEIVER_RES_UID in resListDel)
			{
				StatusReportsDataSet.RequestsRow requestsRow = statusReportsDataSet.Requests.NewRequestsRow();
				requestsRow.ReportsRow = statusReportsDataSet.Reports[0];
				requestsRow.SR_REQ_RECEIVER_RES_UID = sR_REQ_RECEIVER_RES_UID;
				requestsRow.SR_REQ_IS_NEW_REQUEST = false;
				requestsRow.SR_REQ_IS_ENABLED = false;
				statusReportsDataSet.Requests.AddRequestsRow(requestsRow);
			}
			statusReportsDataSet.Requests.AcceptChanges();
			foreach (StatusReportsDataSet.RequestsRow row in statusReportsDataSet.Requests.Rows)
			{
				row.SetModified();
			}
		}
		Guid[] resListAdd = myForm.ResListAdd;
		foreach (Guid sR_REQ_RECEIVER_RES_UID2 in resListAdd)
		{
			StatusReportsDataSet.RequestsRow requestsRow3 = statusReportsDataSet.Requests.NewRequestsRow();
			requestsRow3.ReportsRow = statusReportsDataSet.Reports[0];
			requestsRow3.SR_REQ_RECEIVER_RES_UID = sR_REQ_RECEIVER_RES_UID2;
			requestsRow3.SR_REQ_IS_NEW_REQUEST = true;
			requestsRow3.SR_REQ_IS_ENABLED = true;
			statusReportsDataSet.Requests.AddRequestsRow(requestsRow3);
		}
		if (isCreate)
		{
			CallPSIWithErrorHandling(statusReportsDataSet, bCreate: true);
		}
		else
		{
			UpdateRequest(statusReportsDataSet);
		}
	}

	private void UpdateRequest(StatusReportsDataSet dsNew)
	{
		StatusReportsDataSet statusReportsDataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadRequests(new Guid[1] { dsNew.Reports[0].SR_UID }, SRConstants.ReadMode.Sender, ReadInactive: true);
		statusReportsDataSet.Reports.Merge(dsNew.Reports);
		statusReportsDataSet.Requests.Merge(dsNew.Requests);
		StatusReportsDataSet.FrequenciesRow frequenciesRow = dsNew.Frequencies[0];
		StatusReportsDataSet.FrequenciesRow frequenciesRow2 = statusReportsDataSet.Frequencies[statusReportsDataSet.Frequencies.Rows.Count - 1];
		if (frequenciesRow2.SR_START_DATE != frequenciesRow.SR_START_DATE || frequenciesRow2.SR_FREQ != frequenciesRow.SR_FREQ || frequenciesRow2.SR_FREQPAR1 != frequenciesRow.SR_FREQPAR1 || frequenciesRow2.SR_FREQPAR2 != frequenciesRow.SR_FREQPAR2 || frequenciesRow2.SR_FREQPAR3 != frequenciesRow.SR_FREQPAR3 || frequenciesRow2.SR_FREQPAR4 != frequenciesRow.SR_FREQPAR4 || frequenciesRow2.SR_FREQPAR5 != frequenciesRow.SR_FREQPAR5 || frequenciesRow2.SR_FREQPAR6 != frequenciesRow.SR_FREQPAR6 || frequenciesRow2.SR_FREQPAR_DATE != frequenciesRow.SR_FREQPAR_DATE)
		{
			statusReportsDataSet.Frequencies.Merge(dsNew.Frequencies);
			if (frequenciesRow2.SR_START_DATE != frequenciesRow.SR_START_DATE && frequenciesRow2.SR_START_DATE > PJUtility.GetTodaysLocalDate())
			{
				frequenciesRow2.Delete();
			}
		}
		CallPSIWithErrorHandling((StatusReportsDataSet)statusReportsDataSet.GetChanges(), bCreate: false);
	}

	private void DisableRequest()
	{
		Guid inputAsGuid = GetInputAsGuid("SrUid");
		StatusReportsDataSet statusReportsDataSet = base.PjContext.PSI.PWAWebService.StatusReportsReadRequests(new Guid[1] { inputAsGuid }, SRConstants.ReadMode.Sender, ReadInactive: false);
		statusReportsDataSet.Reports[0].SR_IS_ENABLED = false;
		statusReportsDataSet.Reports[0].SR_IS_UNREQUESTED = true;
		foreach (StatusReportsDataSet.RequestsRow request in statusReportsDataSet.Requests)
		{
			request.SR_REQ_IS_ENABLED = false;
		}
		CallPSIWithErrorHandling(statusReportsDataSet, bCreate: false);
	}

	private void CallPSIWithErrorHandling(StatusReportsDataSet ds, bool bCreate)
	{
		base.Error = 0;
		base.Message = "Success";
		try
		{
			base.PjContext.TryPSITag(1640401u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				if (bCreate)
				{
					psi.PWAWebService.StatusReportsCreateRequest(ds);
				}
				else
				{
					psi.PWAWebService.StatusReportsUpdateRequest(ds);
				}
			}, delegate(PSI psi, PSClientError err)
			{
				AppendErrorList(err.GetAllErrors());
				base.Error = -1;
				base.Message = err.ToString();
			}, () => false);
		}
		catch (Exception ex)
		{
			base.Error = -1;
			base.Message = ex.Message;
		}
	}

	private MyForm ExtractFormData(bool isCreate)
	{
		MyForm result = default(MyForm);
		try
		{
			string[] stringArray = GetStringArray("ResListAdd", ',');
			string[] stringArray2 = GetStringArray("ResListDel", ',');
			string[] stringArray3 = GetStringArray("SectionName", ' ');
			string[] stringArray4 = GetStringArray("SectionDesc", ' ');
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(new StringReader("<Sections/>")))
			{
				xmlDocument.Load(reader);
				for (int i = 0; i < stringArray3.Length; i++)
				{
					XmlElement xmlElement = xmlDocument.CreateElement("Section");
					XmlElement xmlElement2 = xmlDocument.CreateElement("Key");
					XmlElement xmlElement3 = xmlDocument.CreateElement("Name");
					XmlElement xmlElement4 = xmlDocument.CreateElement("Description");
					xmlElement3.InnerText = HttpUtility.UrlDecode(stringArray3[i]);
					xmlElement2.InnerText = PSUtility.NewSequentialUid().ToString();
					xmlElement4.InnerText = ((stringArray4.Length > 0) ? HttpUtility.UrlDecode(stringArray4[i]) : string.Empty);
					xmlElement.AppendChild(xmlElement3);
					xmlElement.AppendChild(xmlElement4);
					xmlElement.AppendChild(xmlElement2);
					xmlDocument.DocumentElement.AppendChild(xmlElement);
				}
				result.SrUid = (isCreate ? PSUtility.NewSequentialUid() : GetInputAsGuid("SrUid"));
				result.SrName = GetInputAsString("Name");
				result.Format = xmlDocument.OuterXml;
			}
			result.StartDate = GetInputAsLocalizedDateTime("Start", _textConv);
			result.Freq = GetInputAsInt("RecurRB");
			result.FreqPar1 = 0;
			result.FreqPar2 = 0;
			result.FreqPar3 = 0;
			result.FreqPar4 = 0;
			result.FreqPar5 = 0;
			result.FreqPar6 = 0;
			result.FreqParDate = PJUtility.GetTodaysLocalDate();
			switch (result.Freq)
			{
			case 1:
				result.FreqPar1 = GetInputAsInt("WeeklyEvery");
				result.FreqPar2 = GetInputAsInt("WeeklySelDays");
				break;
			case 2:
				result.FreqPar1 = GetInputAsInt("MonthlyDue");
				result.FreqPar2 = GetInputAsInt("MonthlyDayNum");
				result.FreqPar3 = GetInputAsInt("MonthlyDayEvery");
				result.FreqPar4 = GetInputAsInt("MonthlyDayPos");
				result.FreqPar5 = GetInputAsInt("MonthlyWeekDay");
				result.FreqPar6 = GetInputAsInt("MonthlyMonthEvery");
				break;
			case 3:
				result.FreqPar1 = GetInputAsInt("YearlyDue");
				result.FreqPar2 = GetInputAsInt("YearlyDayPos");
				result.FreqPar3 = GetInputAsInt("YearlyWeekDay");
				result.FreqPar4 = GetInputAsInt("YearlyMonth");
				result.FreqParDate = GetInputAsLocalizedDateTime("YearlyDate", _textConv);
				break;
			}
			result.ResListAdd = new Guid[stringArray.Length];
			for (int j = 0; j < stringArray.Length; j++)
			{
				ref Guid reference = ref result.ResListAdd[j];
				reference = new Guid(stringArray[j]);
			}
			result.ResListDel = new Guid[stringArray2.Length];
			for (int k = 0; k < stringArray2.Length; k++)
			{
				ref Guid reference2 = ref result.ResListDel[k];
				reference2 = new Guid(stringArray2[k]);
			}
			return result;
		}
		catch (Exception)
		{
			throw new ArgumentException("Invalid form input.");
		}
	}

	private string[] GetStringArray(string fldName, char sep)
	{
		string inputAsString = GetInputAsString(fldName);
		if (inputAsString == null)
		{
			return new string[0];
		}
		if (inputAsString.Length <= 0)
		{
			return new string[0];
		}
		return inputAsString.Split(sep);
	}
}
