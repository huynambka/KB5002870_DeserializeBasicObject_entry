using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChartViewWebPart : WebPart
{
	[Serializable]
	private class ChartViewWebPartException : Exception
	{
		private string m_strMessage;

		public override string Message
		{
			get
			{
				if (m_strMessage != null)
				{
					return m_strMessage;
				}
				return base.Message;
			}
		}

		public ChartViewWebPartException()
		{
			m_strMessage = WebPartPageResource.GetString("ChartViewErrorText");
		}

		public ChartViewWebPartException(string message)
			: base(message)
		{
		}

		protected ChartViewWebPartException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}

	private class QuestionEntry
	{
		public string m_szInternalName;

		public string m_szTitle;

		public SPField m_field;

		public ArrayList m_alAnswers;

		public Hashtable m_mpsziAnswer;

		public int m_cTotalResponses;

		public int m_iRatingMin;

		public int m_iRatingMax;

		public bool m_fNAIsIncluded;

		public QuestionEntry()
		{
			m_alAnswers = new ArrayList();
			m_mpsziAnswer = new Hashtable();
		}

		public void StoreResponse(string szResponse)
		{
			SPFieldType type = m_field.Type;
			if (type != SPFieldType.GridChoice)
			{
				StoreGenericResponse(szResponse);
			}
			else
			{
				StoreGridChoiceResponse(szResponse);
			}
		}

		public void StoreGenericResponse(string szResponse)
		{
			object obj = m_mpsziAnswer[szResponse];
			if (obj == null)
			{
				ResponseEntry value = new ResponseEntry(szResponse, 1);
				m_mpsziAnswer[szResponse] = m_alAnswers.Count;
				m_alAnswers.Add(value);
			}
			else
			{
				ResponseEntry value = (ResponseEntry)m_alAnswers[(int)m_mpsziAnswer[szResponse]];
				value.m_c++;
			}
		}

		public void StoreGridChoiceResponse(string szResponse)
		{
			ResponseParser responseParser = new ResponseParser(szResponse);
			for (string text = responseParser.SzNext(); text != null; text = responseParser.SzNext())
			{
				string text2 = responseParser.SzNext("#");
				if (text2 == null || text2.Length == 0)
				{
					break;
				}
				int num;
				try
				{
					num = int.Parse(text2);
				}
				catch
				{
					continue;
				}
				if (num >= m_iRatingMin && num <= m_iRatingMax)
				{
					num -= m_iRatingMin;
					object obj2 = m_mpsziAnswer[text];
					if (obj2 != null)
					{
						ResponseEntry responseEntry = (ResponseEntry)m_alAnswers[(int)obj2];
						responseEntry.m_alRatings[num] = (int)responseEntry.m_alRatings[num] + 1;
					}
				}
			}
		}
	}

	private class ResponseEntry
	{
		public string m_szTitle;

		public int m_c;

		public ArrayList m_alRatings;

		public ResponseEntry(string szTitle, int c)
		{
			m_szTitle = szTitle;
			m_c = c;
		}
	}

	private class ResponseParser
	{
		protected string m_sz;

		protected int m_iPos;

		public string Response
		{
			get
			{
				return m_sz;
			}
			set
			{
				m_sz = value;
				m_iPos = 0;
			}
		}

		public ResponseParser()
		{
			m_iPos = -1;
		}

		public ResponseParser(string sz)
		{
			m_sz = sz;
		}

		public string SzNext()
		{
			return SzNext(";#");
		}

		public string SzNext(string szDelimiter)
		{
			string result = null;
			if (m_sz != null && m_iPos >= 0 && m_iPos < m_sz.Length)
			{
				int num = m_sz.IndexOf(szDelimiter, m_iPos);
				if (num < 0)
				{
					result = m_sz;
					m_iPos = -1;
				}
				else
				{
					result = m_sz.Substring(m_iPos, num - m_iPos);
					m_iPos = num + szDelimiter.Length;
				}
			}
			return result;
		}
	}

	private const int VerticalBarHeight = 30;

	private const int HorizontalBarWidth = 300;

	private const int HorizontalBarHeight = 11;

	private const int AnswerBlockIndent = 17;

	private const int AnswerCountIndent = 5;

	private const int AnswerCountWidth = 70;

	private string Yes;

	private string No;

	private string Total;

	private string SubQuestion;

	private string Value;

	private string RatingText;

	private string NumberOfResponses;

	private string PercentageOfResponses;

	private bool dataIsEnsured;

	private StringBuilder htmlView;

	private ResponseParser rpRenderedFields;

	private ResponseParser rpRenderedRow;

	private bool m_fDoHasRespondedCheck;

	private bool m_fQuestionsOnly;

	private SPList sharePointList;

	private string _strListID;

	private string viewguid;

	private string m_strStyleSheet = "Survey.css";

	[DefaultValue(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement(ElementName = "FDoHasRespondedCheck", Namespace = "urn:schemas-microsoft-com:office:solutions")]
	public bool FDoHasRespondedCheck
	{
		get
		{
			return m_fDoHasRespondedCheck;
		}
		set
		{
			m_fDoHasRespondedCheck = value;
		}
	}

	[DefaultValue(false)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement(ElementName = "FQuestionsOnly", Namespace = "urn:schemas-microsoft-com:office:solutions")]
	public bool FQuestionsOnly
	{
		get
		{
			return m_fQuestionsOnly;
		}
		set
		{
			m_fQuestionsOnly = value;
		}
	}

	[WebPartStorage(Storage.None)]
	[XmlIgnore]
	public SPList List
	{
		get
		{
			return sharePointList;
		}
		set
		{
			sharePointList = value;
		}
	}

	[DefaultValue(null)]
	[WebPartStorage(Storage.Shared)]
	[XmlElement(ElementName = "ListID", IsNullable = true, Namespace = "urn:schemas-microsoft-com:office:solutions")]
	public string ListID
	{
		get
		{
			return _strListID;
		}
		set
		{
			_strListID = value;
		}
	}

	[DefaultValue("")]
	[WebPartStorage(Storage.None)]
	public string ViewGuid
	{
		get
		{
			return Utility.GetMemberString(viewguid);
		}
		set
		{
			Utility.SetMemberString(ref viewguid, value);
		}
	}

	public override string CssStyleSheet
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_strStyleSheet;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_strStyleSheet = value;
		}
	}

	private bool GenerateHistogram(ArrayList alQuestions, string strUserMemberID)
	{
		bool flag = false;
		ResponseParser responseParser = new ResponseParser();
		for (int i = 0; i < alQuestions.Count; i++)
		{
			QuestionEntry questionEntry = (QuestionEntry)alQuestions[i];
			ArrayList alAnswers = questionEntry.m_alAnswers;
			Hashtable mpsziAnswer = questionEntry.m_mpsziAnswer;
			switch (questionEntry.m_field.Type)
			{
			case SPFieldType.Choice:
			{
				SPFieldChoice sPFieldChoice = (SPFieldChoice)questionEntry.m_field;
				StringCollection choices2 = sPFieldChoice.Choices;
				for (int k = 0; k < choices2.Count; k++)
				{
					string text2 = SPHttpUtility.HtmlEncode(choices2[k]);
					ResponseEntry value2 = new ResponseEntry(text2, 0);
					mpsziAnswer[text2] = k;
					alAnswers.Add(value2);
				}
				break;
			}
			case SPFieldType.GridChoice:
			{
				SPFieldRatingScale sPFieldRatingScale = (SPFieldRatingScale)questionEntry.m_field;
				StringCollection choices3 = sPFieldRatingScale.Choices;
				questionEntry.m_iRatingMin = sPFieldRatingScale.GridStartNumber;
				questionEntry.m_iRatingMax = sPFieldRatingScale.GridEndNumber;
				questionEntry.m_fNAIsIncluded = !string.IsNullOrEmpty(sPFieldRatingScale.GridNAOptionText);
				if (questionEntry.m_fNAIsIncluded)
				{
					questionEntry.m_iRatingMax++;
				}
				int count = questionEntry.m_iRatingMax - questionEntry.m_iRatingMin + 1;
				for (int l = 0; l < choices3.Count; l++)
				{
					string text3 = SPHttpUtility.HtmlEncode(choices3[l]);
					ResponseEntry responseEntry = new ResponseEntry(text3, 0);
					responseEntry.m_alRatings = ArrayList.Repeat(0, count);
					mpsziAnswer[text3] = l;
					alAnswers.Add(responseEntry);
				}
				break;
			}
			case SPFieldType.MultiChoice:
			{
				SPFieldMultiChoice sPFieldMultiChoice = (SPFieldMultiChoice)questionEntry.m_field;
				StringCollection choices = sPFieldMultiChoice.Choices;
				for (int j = 0; j < choices.Count; j++)
				{
					string text = SPHttpUtility.HtmlEncode(choices[j]);
					ResponseEntry value = new ResponseEntry(text, 0);
					mpsziAnswer[text] = j;
					alAnswers.Add(value);
				}
				break;
			}
			case SPFieldType.Boolean:
				mpsziAnswer["1"] = 0;
				alAnswers.Add(new ResponseEntry(SPHttpUtility.HtmlEncode(Yes), 0));
				mpsziAnswer["0"] = 1;
				alAnswers.Add(new ResponseEntry(SPHttpUtility.HtmlEncode(No), 0));
				break;
			}
		}
		while (FGotoNextRenderedRow())
		{
			for (int m = 0; m < alQuestions.Count; m++)
			{
				QuestionEntry questionEntry2 = (QuestionEntry)alQuestions[m];
				_ = questionEntry2.m_szInternalName;
				string text4 = StrNextRenderedItem();
				if (text4 == null || text4.Length <= 0)
				{
					continue;
				}
				SPFieldType type = questionEntry2.m_field.Type;
				if (type != SPFieldType.MultiChoice)
				{
					questionEntry2.StoreResponse(text4);
				}
				else
				{
					responseParser.Response = text4;
					for (text4 = responseParser.SzNext(); text4 != null; text4 = responseParser.SzNext())
					{
						if (text4 != "")
						{
							questionEntry2.StoreResponse(text4);
						}
					}
				}
				questionEntry2.m_cTotalResponses++;
			}
			if (strUserMemberID != null && !flag)
			{
				string text5 = StrNextRenderedItem();
				if (text5 == strUserMemberID)
				{
					flag = true;
				}
			}
		}
		return flag;
	}

	private void GenerateHtmlChartQuestionGeneric(int question, QuestionEntry qe, StringBuilder htmlView)
	{
		htmlView.Append("<h3 class=\"ms-standardheader, ms-vb\"><b>" + (question + 1) + ". " + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(qe.m_szTitle) + "</b></h3>\n<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\n");
		ArrayList alAnswers = qe.m_alAnswers;
		bool flag = qe.m_cTotalResponses > 0;
		_ = qe.m_field.Type;
		int num = 0;
		while (flag)
		{
			if (num >= alAnswers.Count)
			{
				flag = false;
				continue;
			}
			if (num < 1)
			{
				htmlView.Append("<tr><td style=\"height:3.75pt\"></td></tr>\n");
			}
			else
			{
				htmlView.Append("<tr><td style=\"height:7.5pt\"></td></tr>\n");
			}
			ResponseEntry responseEntry = (ResponseEntry)alAnswers[num++];
			string szTitle = responseEntry.m_szTitle;
			int c = responseEntry.m_c;
			float num2 = (float)c / (float)qe.m_cTotalResponses;
			int num3 = (int)(num2 * 300f);
			htmlView.Append("<tr><td style=\"font-size:.01em;width:1pt;padding-right:" + 17.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td><td class=\"ms-vb\" style=\"padding-bottom:5px\">" + SPHttpUtility.NoEncode(szTitle) + "</td></tr>\n<tr><td></td><td align=\"left\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"width:" + 375.ToString(CultureInfo.InvariantCulture) + "pt\"><tr><td class=\"ms-surveyHBarLabel\" style=\"font-size:.01em;width:" + 5.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td><td class=\"ms-SurveyHBarLabel\" style=\"width:" + 70.ToString(CultureInfo.InvariantCulture) + "pt\"><label class=\"ms-hidden\">" + NumberOfResponses + "</label>" + c + "&#160<label class=\"ms-hidden\">" + PercentageOfResponses + "</label>(" + (int)((double)num2 * 100.0 + 0.5) + "%)&#160</td>");
			switch (num3)
			{
			case 0:
				htmlView.Append("<td class=\"ms-surveyHBarB\" style=\"height:" + 11.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td>");
				break;
			case 300:
				htmlView.Append("<td class=\"ms-surveyHBar\" style=\"height:" + 11.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td>");
				break;
			default:
				htmlView.Append("<td class=\"ms-surveyHBarB\" style=\"height:" + 11 + "pt\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" height=\"100%\" width=\"" + ((int)(num2 * 10000f) / 100).ToString(CultureInfo.InvariantCulture) + "%\"><tr><td class=\"ms-surveyHBar\">&#160</td></tr></table></td>");
				break;
			}
			htmlView.Append("</tr></table></td></tr>\n");
		}
		htmlView.Append("<tr><td" + ((qe.m_cTotalResponses < 1) ? " style=\"width:18.75pt\"" : "") + "></td><td valign=\"top\" colspan=\"3\"" + ((qe.m_cTotalResponses < 1) ? " style=\"width:56.25pt\"" : "") + "><hr size=\"1\" class=\"ms-surveyHR\"><div class=\"ms-surveyTotal\">" + Total + ": " + qe.m_cTotalResponses + "</div></td></tr>");
		htmlView.Append("</table><br>\n");
	}

	private void GenerateHtmlChartQuestionGridChoice(int question, QuestionEntry qe, StringBuilder htmlView)
	{
		string gridNAOptionText = ((SPFieldRatingScale)qe.m_field).GridNAOptionText;
		string text = question + 1 + ". " + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(qe.m_szTitle);
		ArrayList alAnswers = qe.m_alAnswers;
		int num = qe.m_iRatingMax - qe.m_iRatingMin + 1;
		int num2 = ((!qe.m_fNAIsIncluded) ? num : (num - 1));
		int num3 = ((qe.m_cTotalResponses > 0) ? qe.m_alAnswers.Count : 0);
		if (SPUtility.IsAccessibilityMode(Context.Request))
		{
			htmlView.Append("<table summary=\"" + text + "\" style=\"border:1px; border-style:solid;\"><thead><tr><h3 class=\"ms-standardheader\">" + text + "</h3></tr></thead><tfoot><tr>" + Total + ": " + qe.m_cTotalResponses + "</tr></tfoot><tbody><tr><th scope=\"col\">" + SubQuestion + "</th>");
			for (int i = 0; i < num2; i++)
			{
				htmlView.Append("<th scope=\"col\">" + Value + " " + (i + qe.m_iRatingMin) + "</th>");
			}
			if (qe.m_fNAIsIncluded)
			{
				htmlView.Append("<th scope=\"col\">" + SPHttpUtility.HtmlEncode(gridNAOptionText) + "</th>");
			}
			htmlView.Append("</tr>\n<tr>");
			htmlView.Append("<th scope=\"row\">" + RatingText + "</th><td>" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeLow) + "</td>");
			int num4 = num2 - 3;
			for (int j = 0; j < num4 / 2; j++)
			{
				htmlView.Append("<td></td>");
			}
			htmlView.Append("<td");
			if (num4 % 2 == 1)
			{
				htmlView.Append(" colspan=\"2\"");
			}
			htmlView.Append(">" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeAverage) + "</td>");
			for (int k = 0; k < num4 / 2; k++)
			{
				htmlView.Append("<td></td>");
			}
			htmlView.Append("<td>" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeHigh) + "</td>");
			if (qe.m_fNAIsIncluded)
			{
				htmlView.Append("<td>" + SPHttpUtility.HtmlEncode(gridNAOptionText) + "</td>");
			}
			htmlView.Append("</tr>\n");
			for (int l = 0; l < num3; l++)
			{
				ResponseEntry responseEntry = (ResponseEntry)alAnswers[l];
				string szTitle = responseEntry.m_szTitle;
				htmlView.Append("<tr><th scope=\"row\">" + SPHttpUtility.HtmlEncode(szTitle) + "</th>");
				for (int m = 0; m < num; m++)
				{
					htmlView.Append("<td>" + Math.Round((float)((int)responseEntry.m_alRatings[m] * 100) / (float)qe.m_cTotalResponses) + "%</td>");
				}
				htmlView.Append("</tr>\n");
			}
			htmlView.Append("</tbody></table>");
			return;
		}
		htmlView.Append("<h3 class=\"ms-standardheader, ms-vb\"><b>" + text + "</b></h3>\n<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
		htmlView.Append("<tr><td class=\"ms-surveyVBarT\" style=\"width:18.75pt\">&#160</td><td></td><td class=\"ms-surveyVBarT\" style=\"width:7.5pt\">&#160</td><td></td><td class=\"ms-surveyVBarT\" colspan=\"" + num2.ToString(CultureInfo.InvariantCulture) + "\"><table class=\"ms-surveyVBarT\" style=\"table-layout:fixed;width:" + ((double)num2 * 21.75).ToString(CultureInfo.InvariantCulture) + "pt\"><tr><td width=\"33%\"><table class=\"ms-surveyVBarT\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr><td>" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeLow) + "</td><td width=\"100%\"></td></tr></table></td><td width=\"34%\" style=\"text-align:center\">" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeAverage) + "</td><td width=\"33%\"><table class=\"ms-surveyVBarT\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr><td width=\"100%\"></td><td>" + SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeHigh) + "</td></tr></table></td></tr></table></td></tr>");
		for (int n = 0; n < num3; n++)
		{
			ResponseEntry responseEntry2 = (ResponseEntry)alAnswers[n];
			string szTitle2 = responseEntry2.m_szTitle;
			htmlView.Append("<tr valign=\"bottom\"><td class=\"ms-surveyVBarTC\" colspan=\"3\"></td><td class=\"ms-surveyVBarTC\">(%)</td>");
			for (int num5 = 0; num5 < num; num5++)
			{
				htmlView.Append("<td class=\"ms-surveyVBarTC\" style=\"width:21.75pt\">" + Math.Round((float)((int)responseEntry2.m_alRatings[num5] * 100) / (float)qe.m_cTotalResponses) + "</td>");
			}
			htmlView.Append("</tr>\n");
			htmlView.Append("<tr><td></td><td class=\"ms-vb\" rowspan=\"2\" style=\"width:180pt\" valign=\"top\">" + SPHttpUtility.NoEncode(szTitle2) + "</td><td></td><td></td>");
			htmlView.Append("<td style=\"height:" + 30.ToString(CultureInfo.InvariantCulture) + "pt\" colspan=\"" + num.ToString(CultureInfo.InvariantCulture) + "\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:" + ((double)num * 21.75 - 7.5).ToString(CultureInfo.InvariantCulture) + "pt;height:" + 30.ToString(CultureInfo.InvariantCulture) + "pt\"><tr>\n");
			for (int num6 = 0; num6 < num; num6++)
			{
				htmlView.Append("<td class=\"ms-surveyVBarS\" style=\"width:" + ((num6 == 0) ? "7.5" : "15") + "pt\">&#160</td>");
				float num7 = (float)(int)responseEntry2.m_alRatings[num6] / (float)qe.m_cTotalResponses;
				int num8 = ((!((double)num7 >= 0.9)) ? ((int)((double)(num7 * 30f) + 0.5)) : ((int)(num7 * 30f)));
				if (num8 == 0 && (int)responseEntry2.m_alRatings[num6] > 0)
				{
					num8 = 1;
				}
				switch (num8)
				{
				case 0:
					htmlView.Append("<td class=\"ms-surveyVBarB\" style=\"width:6.75pt\">&#160</td>");
					break;
				case 1:
					htmlView.Append("<td align=\"center\" valign=\"top\" class=\"ms-surveyVBar\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:6.75pt\"><tr><td class=\"ms-surveyVBarB\" style=\"height:" + 29.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td></tr></table></td>\n");
					break;
				case 30:
					htmlView.Append("<td class=\"ms-surveyVBar\" style=\"width:6.75pt\">&#160</td>");
					break;
				default:
					htmlView.Append("<td align=\"center\" valign=\"bottom\" class=\"ms-surveyVBarB\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:6.75pt\"><tr><td class=\"ms-surveyVBar\" style=\"height:" + num8.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td></tr></table></td>\n");
					break;
				}
			}
			htmlView.Append("</tr></table></td></tr>");
			htmlView.Append("<tr valign=\"top\"><td colspan=\"4\">" + ((n == num3 - 1) ? "" : "&#160") + "</td>");
			for (int num9 = 0; num9 < num2; num9++)
			{
				htmlView.Append("<td class=\"ms-surveyVBarTC\">" + (num9 + qe.m_iRatingMin) + "</td>");
			}
			if (qe.m_fNAIsIncluded)
			{
				htmlView.Append("<td class=\"ms-surveyVBarTC\">" + SPHttpUtility.HtmlEncode(gridNAOptionText) + "</td></tr>\n");
			}
			else
			{
				htmlView.Append("</tr>\n");
			}
		}
		htmlView.Append("<tr><td></td><td valign=\"top\" colspan=\"" + (num + 3).ToString(CultureInfo.InvariantCulture) + "\"" + ((num3 < 1) ? " style=\"width:56.25pt\"" : "") + "><hr size=\"1\" class=\"ms-surveyHR\"><div class=\"ms-surveyTotal\">" + Total + ": " + qe.m_cTotalResponses + "</div></td></tr>");
		htmlView.Append("</table><br>\n");
	}

	private void GenerateHtmlChart(ArrayList alQuestions, StringBuilder htmlView)
	{
		for (int i = 0; i < alQuestions.Count; i++)
		{
			QuestionEntry questionEntry = (QuestionEntry)alQuestions[i];
			if (questionEntry.m_field.Type == SPFieldType.GridChoice)
			{
				GenerateHtmlChartQuestionGridChoice(i, questionEntry, htmlView);
			}
			else
			{
				GenerateHtmlChartQuestionGeneric(i, questionEntry, htmlView);
			}
		}
	}

	private void GenerateHtmlQuestionList(ArrayList alQuestions, StringBuilder htmlView)
	{
		htmlView.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"font-size: 12pt\">");
		for (int i = 0; i < alQuestions.Count; i++)
		{
			QuestionEntry questionEntry = (QuestionEntry)alQuestions[i];
			htmlView.Append("<tr><td class=\"ms-vb\" style=\"vertical-align:top;height:25;\"><b>" + (i + 1) + ". " + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(questionEntry.m_szTitle) + "</b></td></tr>\n");
		}
		htmlView.Append("</table>\n");
	}

	private void RenderNoResponses(StringBuilder htmlView)
	{
		htmlView.Append("<table width=\"100%\" border=\"0\" rules=\"rows\"><tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoResponses")) + "</td></tr></table>\n");
	}

	private bool FGetResponsesAsDisplayed(ArrayList alQuestions)
	{
		string text = "";
		string text2 = "";
		if (alQuestions.Count < 1)
		{
			return false;
		}
		for (int i = 0; i < alQuestions.Count; i++)
		{
			QuestionEntry questionEntry = (QuestionEntry)alQuestions[i];
			text = ((!(questionEntry.m_field is SPFieldMultiColumn) && (!(questionEntry.m_field is SPFieldLookup) || !((SPFieldLookup)questionEntry.m_field).AllowMultipleValues)) ? (text + "<ows:LookupColumn Name=\"") : (text + "<ows:Field Name=\""));
			text = text + questionEntry.m_szInternalName + "\"";
			switch (questionEntry.m_field.Type)
			{
			default:
				if (!(questionEntry.m_field is SPFieldMultiColumn) && (!(questionEntry.m_field is SPFieldLookup) || !((SPFieldLookup)questionEntry.m_field).AllowMultipleValues))
				{
					text += " HTMLEncode=\"TRUE\"";
				}
				break;
			case SPFieldType.Note:
			{
				SPFieldMultiLineText sPFieldMultiLineText = questionEntry.m_field as SPFieldMultiLineText;
				if (sPFieldMultiLineText.RichText)
				{
					if (sPFieldMultiLineText.RichTextMode == SPRichTextMode.Compatible)
					{
						text += " AutoHyperLinkNoEncoding=\"TRUE\"";
					}
				}
				else
				{
					text += " AutoHyperLink=\"TRUE\"";
				}
				break;
			}
			case SPFieldType.Text:
				text += " AutoHyperLink=\"TRUE\"";
				break;
			}
			text += "/><HTML><![CDATA[<F>]]></HTML>";
			text2 = text2 + "<FieldRef Name=\"" + questionEntry.m_szInternalName + "\"/>";
		}
		if (FDoHasRespondedCheck)
		{
			text += "<ows:Column Name=\"Author\" HTMLEncode=\"TRUE\"/><HTML><![CDATA[<F>]]></HTML>";
			text2 += "<FieldRef Name=\"Author\"/>";
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(base.Web))
		{
			base.Web.MeetingInformation.InitInstanceInfo();
			if (SPRequestParameterUtility.IsNotNull(Context.Request))
			{
				string value = SPRequestParameterUtility.GetValue<string>(Context.Request, "View", SPRequestParameterSource.QueryStringValues);
				if (value == null || value == ViewGuid || HttpUtility.UrlDecode(value) == ViewGuid)
				{
					string value2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
					if (value2 != null)
					{
						base.Web.Request.SetVar(base.Web.Url, "InstanceID", value2);
					}
				}
			}
		}
		string bstrViewXml = "<View Type=\"HTML\" Name=\"Test\" ShowHeaderUI=\"FALSE\"><ViewBody>" + text + "<HTML><![CDATA[<R>]]></HTML></ViewBody><ViewFields>" + text2 + "</ViewFields><Query><Where><Neq><FieldRef Name=\"_Level\"/><Value Type=\"Integer\">" + Convert.ToString(255, CultureInfo.InvariantCulture) + "</Value></Neq></Where></Query></View>";
		bool pbSharedList = false;
		bool pbThrottled = false;
		SPStringCallback sPStringCallback = new SPStringCallback();
		base.Web.Request.RenderViewAsHtml("", ListID, "", bstrViewXml, base.Qualifier, (ISPDataCallback)(object)sPStringCallback, out pbSharedList, out pbThrottled);
		string stringResult = sPStringCallback.StringResult;
		if (pbThrottled)
		{
			throw new ChartViewWebPartException(stringResult);
		}
		if (rpRenderedFields != null)
		{
			rpRenderedFields.Response = stringResult;
		}
		else
		{
			rpRenderedFields = new ResponseParser(stringResult);
		}
		return stringResult.Length > 0;
	}

	private bool FGotoNextRenderedRow()
	{
		if (rpRenderedRow == null)
		{
			rpRenderedRow = new ResponseParser(rpRenderedFields.SzNext("<R>"));
		}
		else
		{
			rpRenderedRow.Response = rpRenderedFields.SzNext("<R>");
		}
		return rpRenderedRow.Response != null;
	}

	private string StrNextRenderedItem()
	{
		if (rpRenderedRow == null)
		{
			return null;
		}
		return rpRenderedRow.SzNext("<F>");
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public ChartViewWebPart()
	{
		htmlView = new StringBuilder();
		ChromeType = PartChromeType.None;
		Yes = WebPartPageResource.GetString("Yes");
		No = WebPartPageResource.GetString("No");
		Total = WebPartPageResource.GetString("Total");
		NumberOfResponses = WebPartPageResource.GetString("NumberOfResponses");
		Value = WebPartPageResource.GetString("Value");
		SubQuestion = WebPartPageResource.GetString("SubQuestion");
		RatingText = WebPartPageResource.GetString("RatingText");
		PercentageOfResponses = WebPartPageResource.GetString("PercentageOfResponses");
	}

	public bool ShouldSerializeFDoHasRespondedCheck()
	{
		if (!base.SerializeAll)
		{
			return m_fDoHasRespondedCheck;
		}
		return true;
	}

	public bool ShouldSerializeFQuestionsOnly()
	{
		if (!base.SerializeAll)
		{
			return m_fQuestionsOnly;
		}
		return true;
	}

	public bool ShouldSerializeListID()
	{
		if (!base.SerializeAll)
		{
			if (_strListID != null)
			{
				return _strListID != "";
			}
			return false;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter output)
	{
		EnsureData();
		output.Write(SPHttpUtility.NoEncode(htmlView.ToString()));
	}

	public void EnsureData()
	{
		if (dataIsEnsured)
		{
			return;
		}
		if (base.RenderMode == RenderMode.Preview)
		{
			htmlView.Append("<B>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ChartViewPreviewText")) + "</B>");
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		try
		{
			if (contextWeb == null)
			{
				throw new ChartViewWebPartException();
			}
			if (ListID == null || ListID.Length == 0)
			{
				if (List != null)
				{
					ListID = List.InternalName;
				}
				if (ListID == null || ListID.Length == 0)
				{
					ListID = SPRequestParameterUtility.GetValue<string>(Context.Request, "List");
				}
				if (ListID == null || ListID.Length == 0)
				{
					throw new ChartViewWebPartException();
				}
			}
			if (List == null)
			{
				try
				{
					List = contextWeb.Lists.ItemByInternalName(ListID);
				}
				catch
				{
					throw new ChartViewWebPartException();
				}
			}
			bool flag = false;
			ArrayList arrayList = new ArrayList();
			SPFieldCollection fields = List.Fields;
			for (int i = 0; i < fields.Count; i++)
			{
				SPField sPField = fields[i];
				if (!sPField.Hidden && !sPField.ReadOnlyField && sPField.Type != SPFieldType.PageSeparator && sPField.Type != SPFieldType.Computed)
				{
					QuestionEntry questionEntry = new QuestionEntry();
					questionEntry.m_field = sPField;
					questionEntry.m_szInternalName = sPField.InternalName;
					questionEntry.m_szTitle = sPField.Title;
					arrayList.Add(questionEntry);
				}
			}
			bool flag2 = !FQuestionsOnly && FGetResponsesAsDisplayed(arrayList);
			if (flag2)
			{
				string strUserMemberID = null;
				if (FDoHasRespondedCheck)
				{
					try
					{
						strUserMemberID = Convert.ToString(contextWeb.CurrentUser.ID);
					}
					catch
					{
					}
				}
				flag = GenerateHistogram(arrayList, strUserMemberID);
			}
			if (FQuestionsOnly || (FDoHasRespondedCheck && !flag))
			{
				GenerateHtmlQuestionList(arrayList, htmlView);
			}
			else if (!flag2)
			{
				RenderNoResponses(htmlView);
			}
			else
			{
				GenerateHtmlChart(arrayList, htmlView);
			}
			dataIsEnsured = true;
		}
		catch (ChartViewWebPartException ex)
		{
			htmlView.Append(ex.ToString());
		}
	}

	public string RenderViewAsHtml()
	{
		EnsureData();
		return htmlView.ToString();
	}
}
