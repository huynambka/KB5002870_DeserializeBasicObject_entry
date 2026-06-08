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
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D74 RID: 11636
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ChartViewWebPart : WebPart
	{
		// Token: 0x0601C331 RID: 115505 RVA: 0x0099B248 File Offset: 0x00999448
		private bool GenerateHistogram(ArrayList alQuestions, string strUserMemberID)
		{
			bool flag = false;
			ChartViewWebPart.ResponseParser responseParser = new ChartViewWebPart.ResponseParser();
			for (int i = 0; i < alQuestions.Count; i++)
			{
				ChartViewWebPart.QuestionEntry questionEntry = (ChartViewWebPart.QuestionEntry)alQuestions[i];
				ArrayList alAnswers = questionEntry.m_alAnswers;
				Hashtable mpsziAnswer = questionEntry.m_mpsziAnswer;
				SPFieldType type = questionEntry.m_field.Type;
				switch (type)
				{
				case SPFieldType.Choice:
				{
					SPFieldChoice spfieldChoice = (SPFieldChoice)questionEntry.m_field;
					StringCollection choices = spfieldChoice.Choices;
					for (int j = 0; j < choices.Count; j++)
					{
						string text = SPHttpUtility.HtmlEncode(choices[j]);
						ChartViewWebPart.ResponseEntry responseEntry = new ChartViewWebPart.ResponseEntry(text, 0);
						mpsziAnswer[text] = j;
						alAnswers.Add(responseEntry);
					}
					break;
				}
				case SPFieldType.Lookup:
					break;
				case SPFieldType.Boolean:
					mpsziAnswer["1"] = 0;
					alAnswers.Add(new ChartViewWebPart.ResponseEntry(SPHttpUtility.HtmlEncode(this.Yes), 0));
					mpsziAnswer["0"] = 1;
					alAnswers.Add(new ChartViewWebPart.ResponseEntry(SPHttpUtility.HtmlEncode(this.No), 0));
					break;
				default:
					switch (type)
					{
					case SPFieldType.MultiChoice:
					{
						SPFieldMultiChoice spfieldMultiChoice = (SPFieldMultiChoice)questionEntry.m_field;
						StringCollection choices2 = spfieldMultiChoice.Choices;
						for (int k = 0; k < choices2.Count; k++)
						{
							string text2 = SPHttpUtility.HtmlEncode(choices2[k]);
							ChartViewWebPart.ResponseEntry responseEntry2 = new ChartViewWebPart.ResponseEntry(text2, 0);
							mpsziAnswer[text2] = k;
							alAnswers.Add(responseEntry2);
						}
						break;
					}
					case SPFieldType.GridChoice:
					{
						SPFieldRatingScale spfieldRatingScale = (SPFieldRatingScale)questionEntry.m_field;
						StringCollection choices3 = spfieldRatingScale.Choices;
						questionEntry.m_iRatingMin = spfieldRatingScale.GridStartNumber;
						questionEntry.m_iRatingMax = spfieldRatingScale.GridEndNumber;
						questionEntry.m_fNAIsIncluded = !string.IsNullOrEmpty(spfieldRatingScale.GridNAOptionText);
						if (questionEntry.m_fNAIsIncluded)
						{
							questionEntry.m_iRatingMax++;
						}
						int num = questionEntry.m_iRatingMax - questionEntry.m_iRatingMin + 1;
						for (int l = 0; l < choices3.Count; l++)
						{
							string text3 = SPHttpUtility.HtmlEncode(choices3[l]);
							ChartViewWebPart.ResponseEntry responseEntry3 = new ChartViewWebPart.ResponseEntry(text3, 0);
							responseEntry3.m_alRatings = ArrayList.Repeat(0, num);
							mpsziAnswer[text3] = l;
							alAnswers.Add(responseEntry3);
						}
						break;
					}
					}
					break;
				}
			}
			while (this.FGotoNextRenderedRow())
			{
				for (int m = 0; m < alQuestions.Count; m++)
				{
					ChartViewWebPart.QuestionEntry questionEntry2 = (ChartViewWebPart.QuestionEntry)alQuestions[m];
					string szInternalName = questionEntry2.m_szInternalName;
					string text4 = this.StrNextRenderedItem();
					if (text4 != null && text4.Length > 0)
					{
						SPFieldType type2 = questionEntry2.m_field.Type;
						if (type2 != SPFieldType.MultiChoice)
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
				}
				if (strUserMemberID != null && !flag)
				{
					string text5 = this.StrNextRenderedItem();
					if (text5 == strUserMemberID)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601C332 RID: 115506 RVA: 0x0099B58C File Offset: 0x0099978C
		private void GenerateHtmlChartQuestionGeneric(int question, ChartViewWebPart.QuestionEntry qe, StringBuilder htmlView)
		{
			htmlView.Append(string.Concat(new object[]
			{
				"<h3 class=\"ms-standardheader, ms-vb\"><b>",
				question + 1,
				". ",
				SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(qe.m_szTitle),
				"</b></h3>\n<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\">\n"
			}));
			ArrayList alAnswers = qe.m_alAnswers;
			bool flag = qe.m_cTotalResponses > 0;
			SPFieldType type = qe.m_field.Type;
			int num = 0;
			while (flag)
			{
				if (num >= alAnswers.Count)
				{
					flag = false;
				}
				else
				{
					if (num < 1)
					{
						htmlView.Append("<tr><td style=\"height:3.75pt\"></td></tr>\n");
					}
					else
					{
						htmlView.Append("<tr><td style=\"height:7.5pt\"></td></tr>\n");
					}
					ChartViewWebPart.ResponseEntry responseEntry = (ChartViewWebPart.ResponseEntry)alAnswers[num++];
					string szTitle = responseEntry.m_szTitle;
					int c = responseEntry.m_c;
					float num2 = (float)c / (float)qe.m_cTotalResponses;
					int num3 = (int)(num2 * 300f);
					htmlView.Append(string.Concat(new object[]
					{
						"<tr><td style=\"font-size:.01em;width:1pt;padding-right:",
						17.ToString(CultureInfo.InvariantCulture),
						"pt\">&#160</td><td class=\"ms-vb\" style=\"padding-bottom:5px\">",
						SPHttpUtility.NoEncode(szTitle),
						"</td></tr>\n<tr><td></td><td align=\"left\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"width:",
						375.ToString(CultureInfo.InvariantCulture),
						"pt\"><tr><td class=\"ms-surveyHBarLabel\" style=\"font-size:.01em;width:",
						5.ToString(CultureInfo.InvariantCulture),
						"pt\">&#160</td><td class=\"ms-SurveyHBarLabel\" style=\"width:",
						70.ToString(CultureInfo.InvariantCulture),
						"pt\"><label class=\"ms-hidden\">",
						this.NumberOfResponses,
						"</label>",
						c,
						"&#160<label class=\"ms-hidden\">",
						this.PercentageOfResponses,
						"</label>(",
						(int)((double)num2 * 100.0 + 0.5),
						"%)&#160</td>"
					}));
					if (num3 == 0)
					{
						htmlView.Append("<td class=\"ms-surveyHBarB\" style=\"height:" + 11.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td>");
					}
					else if (num3 == 300)
					{
						htmlView.Append("<td class=\"ms-surveyHBar\" style=\"height:" + 11.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td>");
					}
					else
					{
						htmlView.Append(string.Concat(new object[]
						{
							"<td class=\"ms-surveyHBarB\" style=\"height:",
							11,
							"pt\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" height=\"100%\" width=\"",
							((int)(num2 * 10000f) / 100).ToString(CultureInfo.InvariantCulture),
							"%\"><tr><td class=\"ms-surveyHBar\">&#160</td></tr></table></td>"
						}));
					}
					htmlView.Append("</tr></table></td></tr>\n");
				}
			}
			htmlView.Append(string.Concat(new object[]
			{
				"<tr><td",
				(qe.m_cTotalResponses < 1) ? " style=\"width:18.75pt\"" : "",
				"></td><td valign=\"top\" colspan=\"3\"",
				(qe.m_cTotalResponses < 1) ? " style=\"width:56.25pt\"" : "",
				"><hr size=\"1\" class=\"ms-surveyHR\"><div class=\"ms-surveyTotal\">",
				this.Total,
				": ",
				qe.m_cTotalResponses,
				"</div></td></tr>"
			}));
			htmlView.Append("</table><br>\n");
		}

		// Token: 0x0601C333 RID: 115507 RVA: 0x0099B8F0 File Offset: 0x00999AF0
		private void GenerateHtmlChartQuestionGridChoice(int question, ChartViewWebPart.QuestionEntry qe, StringBuilder htmlView)
		{
			string gridNAOptionText = ((SPFieldRatingScale)qe.m_field).GridNAOptionText;
			string text = question + 1 + ". " + SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(qe.m_szTitle);
			ArrayList alAnswers = qe.m_alAnswers;
			int num = qe.m_iRatingMax - qe.m_iRatingMin + 1;
			int num2;
			if (qe.m_fNAIsIncluded)
			{
				num2 = num - 1;
			}
			else
			{
				num2 = num;
			}
			int num3 = ((qe.m_cTotalResponses > 0) ? qe.m_alAnswers.Count : 0);
			if (SPUtility.IsAccessibilityMode(this.Context.Request))
			{
				htmlView.Append(string.Concat(new object[]
				{
					"<table summary=\"", text, "\" style=\"border:1px; border-style:solid;\"><thead><tr><h3 class=\"ms-standardheader\">", text, "</h3></tr></thead><tfoot><tr>", this.Total, ": ", qe.m_cTotalResponses, "</tr></tfoot><tbody><tr><th scope=\"col\">", this.SubQuestion,
					"</th>"
				}));
				for (int i = 0; i < num2; i++)
				{
					htmlView.Append(string.Concat(new string[]
					{
						"<th scope=\"col\">",
						this.Value,
						" ",
						(i + qe.m_iRatingMin).ToString(),
						"</th>"
					}));
				}
				if (qe.m_fNAIsIncluded)
				{
					htmlView.Append("<th scope=\"col\">" + SPHttpUtility.HtmlEncode(gridNAOptionText) + "</th>");
				}
				htmlView.Append("</tr>\n<tr>");
				htmlView.Append(string.Concat(new string[]
				{
					"<th scope=\"row\">",
					this.RatingText,
					"</th><td>",
					SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeLow),
					"</td>"
				}));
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
					ChartViewWebPart.ResponseEntry responseEntry = (ChartViewWebPart.ResponseEntry)alAnswers[l];
					string szTitle = responseEntry.m_szTitle;
					htmlView.Append("<tr><th scope=\"row\">" + SPHttpUtility.HtmlEncode(szTitle) + "</th>");
					for (int m = 0; m < num; m++)
					{
						htmlView.Append("<td>" + Math.Round((double)((float)((int)responseEntry.m_alRatings[m] * 100) / (float)qe.m_cTotalResponses)) + "%</td>");
					}
					htmlView.Append("</tr>\n");
				}
				htmlView.Append("</tbody></table>");
				return;
			}
			htmlView.Append("<h3 class=\"ms-standardheader, ms-vb\"><b>" + text + "</b></h3>\n<table cellspacing=\"0\" cellpadding=\"0\" border=\"0\">");
			htmlView.Append(string.Concat(new string[]
			{
				"<tr><td class=\"ms-surveyVBarT\" style=\"width:18.75pt\">&#160</td><td></td><td class=\"ms-surveyVBarT\" style=\"width:7.5pt\">&#160</td><td></td><td class=\"ms-surveyVBarT\" colspan=\"",
				num2.ToString(CultureInfo.InvariantCulture),
				"\"><table class=\"ms-surveyVBarT\" style=\"table-layout:fixed;width:",
				((double)num2 * 21.75).ToString(CultureInfo.InvariantCulture),
				"pt\"><tr><td width=\"33%\"><table class=\"ms-surveyVBarT\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr><td>",
				SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeLow),
				"</td><td width=\"100%\"></td></tr></table></td><td width=\"34%\" style=\"text-align:center\">",
				SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeAverage),
				"</td><td width=\"33%\"><table class=\"ms-surveyVBarT\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"><tr><td width=\"100%\"></td><td>",
				SPHttpUtility.HtmlEncode(((SPFieldRatingScale)qe.m_field).GridTextRangeHigh),
				"</td></tr></table></td></tr></table></td></tr>"
			}));
			for (int n = 0; n < num3; n++)
			{
				ChartViewWebPart.ResponseEntry responseEntry2 = (ChartViewWebPart.ResponseEntry)alAnswers[n];
				string szTitle2 = responseEntry2.m_szTitle;
				htmlView.Append("<tr valign=\"bottom\"><td class=\"ms-surveyVBarTC\" colspan=\"3\"></td><td class=\"ms-surveyVBarTC\">(%)</td>");
				for (int num5 = 0; num5 < num; num5++)
				{
					htmlView.Append("<td class=\"ms-surveyVBarTC\" style=\"width:21.75pt\">" + Math.Round((double)((float)((int)responseEntry2.m_alRatings[num5] * 100) / (float)qe.m_cTotalResponses)) + "</td>");
				}
				htmlView.Append("</tr>\n");
				htmlView.Append("<tr><td></td><td class=\"ms-vb\" rowspan=\"2\" style=\"width:180pt\" valign=\"top\">" + SPHttpUtility.NoEncode(szTitle2) + "</td><td></td><td></td>");
				htmlView.Append(string.Concat(new string[]
				{
					"<td style=\"height:",
					30.ToString(CultureInfo.InvariantCulture),
					"pt\" colspan=\"",
					num.ToString(CultureInfo.InvariantCulture),
					"\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:",
					((double)num * 21.75 - 7.5).ToString(CultureInfo.InvariantCulture),
					"pt;height:",
					30.ToString(CultureInfo.InvariantCulture),
					"pt\"><tr>\n"
				}));
				for (int num6 = 0; num6 < num; num6++)
				{
					htmlView.Append("<td class=\"ms-surveyVBarS\" style=\"width:" + ((num6 == 0) ? "7.5" : "15") + "pt\">&#160</td>");
					float num7 = (float)((int)responseEntry2.m_alRatings[num6]) / (float)qe.m_cTotalResponses;
					int num8;
					if ((double)num7 >= 0.9)
					{
						num8 = (int)(num7 * 30f);
					}
					else
					{
						num8 = (int)((double)(num7 * 30f) + 0.5);
					}
					if (num8 == 0 && (int)responseEntry2.m_alRatings[num6] > 0)
					{
						num8 = 1;
					}
					if (num8 == 0)
					{
						htmlView.Append("<td class=\"ms-surveyVBarB\" style=\"width:6.75pt\">&#160</td>");
					}
					else if (num8 == 1)
					{
						htmlView.Append("<td align=\"center\" valign=\"top\" class=\"ms-surveyVBar\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:6.75pt\"><tr><td class=\"ms-surveyVBarB\" style=\"height:" + 29.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td></tr></table></td>\n");
					}
					else if (num8 == 30)
					{
						htmlView.Append("<td class=\"ms-surveyVBar\" style=\"width:6.75pt\">&#160</td>");
					}
					else
					{
						htmlView.Append("<td align=\"center\" valign=\"bottom\" class=\"ms-surveyVBarB\"><table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"width:6.75pt\"><tr><td class=\"ms-surveyVBar\" style=\"height:" + num8.ToString(CultureInfo.InvariantCulture) + "pt\">&#160</td></tr></table></td>\n");
					}
				}
				htmlView.Append("</tr></table></td></tr>");
				htmlView.Append("<tr valign=\"top\"><td colspan=\"4\">" + ((n == num3 - 1) ? "" : "&#160") + "</td>");
				for (int num9 = 0; num9 < num2; num9++)
				{
					htmlView.Append("<td class=\"ms-surveyVBarTC\">" + (num9 + qe.m_iRatingMin).ToString() + "</td>");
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
			htmlView.Append(string.Concat(new object[]
			{
				"<tr><td></td><td valign=\"top\" colspan=\"",
				(num + 3).ToString(CultureInfo.InvariantCulture),
				"\"",
				(num3 < 1) ? " style=\"width:56.25pt\"" : "",
				"><hr size=\"1\" class=\"ms-surveyHR\"><div class=\"ms-surveyTotal\">",
				this.Total,
				": ",
				qe.m_cTotalResponses,
				"</div></td></tr>"
			}));
			htmlView.Append("</table><br>\n");
		}

		// Token: 0x0601C334 RID: 115508 RVA: 0x0099C10C File Offset: 0x0099A30C
		private void GenerateHtmlChart(ArrayList alQuestions, StringBuilder htmlView)
		{
			for (int i = 0; i < alQuestions.Count; i++)
			{
				ChartViewWebPart.QuestionEntry questionEntry = (ChartViewWebPart.QuestionEntry)alQuestions[i];
				if (questionEntry.m_field.Type == SPFieldType.GridChoice)
				{
					this.GenerateHtmlChartQuestionGridChoice(i, questionEntry, htmlView);
				}
				else
				{
					this.GenerateHtmlChartQuestionGeneric(i, questionEntry, htmlView);
				}
			}
		}

		// Token: 0x0601C335 RID: 115509 RVA: 0x0099C15C File Offset: 0x0099A35C
		private void GenerateHtmlQuestionList(ArrayList alQuestions, StringBuilder htmlView)
		{
			htmlView.Append("<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\" style=\"font-size: 12pt\">");
			for (int i = 0; i < alQuestions.Count; i++)
			{
				ChartViewWebPart.QuestionEntry questionEntry = (ChartViewWebPart.QuestionEntry)alQuestions[i];
				htmlView.Append(string.Concat(new object[]
				{
					"<tr><td class=\"ms-vb\" style=\"vertical-align:top;height:25;\"><b>",
					i + 1,
					". ",
					SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(questionEntry.m_szTitle),
					"</b></td></tr>\n"
				}));
			}
			htmlView.Append("</table>\n");
		}

		// Token: 0x0601C336 RID: 115510 RVA: 0x0099C1E4 File Offset: 0x0099A3E4
		private void RenderNoResponses(StringBuilder htmlView)
		{
			htmlView.Append("<table width=\"100%\" border=\"0\" rules=\"rows\"><tr><td class=\"ms-vb\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoResponses")) + "</td></tr></table>\n");
		}

		// Token: 0x0601C337 RID: 115511 RVA: 0x0099C20C File Offset: 0x0099A40C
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
				ChartViewWebPart.QuestionEntry questionEntry = (ChartViewWebPart.QuestionEntry)alQuestions[i];
				if (questionEntry.m_field is SPFieldMultiColumn || (questionEntry.m_field is SPFieldLookup && ((SPFieldLookup)questionEntry.m_field).AllowMultipleValues))
				{
					text += "<ows:Field Name=\"";
				}
				else
				{
					text += "<ows:LookupColumn Name=\"";
				}
				text = text + questionEntry.m_szInternalName + "\"";
				switch (questionEntry.m_field.Type)
				{
				case SPFieldType.Text:
					text += " AutoHyperLink=\"TRUE\"";
					break;
				case SPFieldType.Note:
				{
					SPFieldMultiLineText spfieldMultiLineText = questionEntry.m_field as SPFieldMultiLineText;
					if (spfieldMultiLineText.RichText)
					{
						if (spfieldMultiLineText.RichTextMode == SPRichTextMode.Compatible)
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
				default:
					if (!(questionEntry.m_field is SPFieldMultiColumn) && (!(questionEntry.m_field is SPFieldLookup) || !((SPFieldLookup)questionEntry.m_field).AllowMultipleValues))
					{
						text += " HTMLEncode=\"TRUE\"";
					}
					break;
				}
				text += "/><HTML><![CDATA[<F>]]></HTML>";
				text2 = text2 + "<FieldRef Name=\"" + questionEntry.m_szInternalName + "\"/>";
			}
			if (this.FDoHasRespondedCheck)
			{
				text += "<ows:Column Name=\"Author\" HTMLEncode=\"TRUE\"/><HTML><![CDATA[<F>]]></HTML>";
				text2 += "<FieldRef Name=\"Author\"/>";
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(base.Web))
			{
				base.Web.MeetingInformation.InitInstanceInfo();
				if (SPRequestParameterUtility.IsNotNull(this.Context.Request))
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "View", SPRequestParameterSource.QueryStringValues);
					if (value == null || value == this.ViewGuid || HttpUtility.UrlDecode(value) == this.ViewGuid)
					{
						string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InstanceID", SPRequestParameterSource.QueryStringValues);
						if (value2 != null)
						{
							base.Web.Request.SetVar(base.Web.Url, "InstanceID", value2);
						}
					}
				}
			}
			string text3 = string.Concat(new string[]
			{
				"<View Type=\"HTML\" Name=\"Test\" ShowHeaderUI=\"FALSE\"><ViewBody>",
				text,
				"<HTML><![CDATA[<R>]]></HTML></ViewBody><ViewFields>",
				text2,
				"</ViewFields><Query><Where><Neq><FieldRef Name=\"_Level\"/><Value Type=\"Integer\">",
				Convert.ToString(255, CultureInfo.InvariantCulture),
				"</Value></Neq></Where></Query></View>"
			});
			bool flag = false;
			bool flag2 = false;
			SPStringCallback spstringCallback = new SPStringCallback();
			base.Web.Request.RenderViewAsHtml("", this.ListID, "", text3, base.Qualifier, spstringCallback, out flag, out flag2);
			string stringResult = spstringCallback.StringResult;
			if (flag2)
			{
				throw new ChartViewWebPart.ChartViewWebPartException(stringResult);
			}
			if (this.rpRenderedFields != null)
			{
				this.rpRenderedFields.Response = stringResult;
			}
			else
			{
				this.rpRenderedFields = new ChartViewWebPart.ResponseParser(stringResult);
			}
			return stringResult.Length > 0;
		}

		// Token: 0x0601C338 RID: 115512 RVA: 0x0099C510 File Offset: 0x0099A710
		private bool FGotoNextRenderedRow()
		{
			if (this.rpRenderedRow == null)
			{
				this.rpRenderedRow = new ChartViewWebPart.ResponseParser(this.rpRenderedFields.SzNext("<R>"));
			}
			else
			{
				this.rpRenderedRow.Response = this.rpRenderedFields.SzNext("<R>");
			}
			return this.rpRenderedRow.Response != null;
		}

		// Token: 0x0601C339 RID: 115513 RVA: 0x0099C56E File Offset: 0x0099A76E
		private string StrNextRenderedItem()
		{
			if (this.rpRenderedRow == null)
			{
				return null;
			}
			return this.rpRenderedRow.SzNext("<F>");
		}

		// Token: 0x0601C33A RID: 115514 RVA: 0x0099C58C File Offset: 0x0099A78C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public ChartViewWebPart()
		{
			this.htmlView = new StringBuilder();
			this.ChromeType = PartChromeType.None;
			this.Yes = WebPartPageResource.GetString("Yes");
			this.No = WebPartPageResource.GetString("No");
			this.Total = WebPartPageResource.GetString("Total");
			this.NumberOfResponses = WebPartPageResource.GetString("NumberOfResponses");
			this.Value = WebPartPageResource.GetString("Value");
			this.SubQuestion = WebPartPageResource.GetString("SubQuestion");
			this.RatingText = WebPartPageResource.GetString("RatingText");
			this.PercentageOfResponses = WebPartPageResource.GetString("PercentageOfResponses");
		}

		// Token: 0x170092C6 RID: 37574
		// (get) Token: 0x0601C33B RID: 115515 RVA: 0x0099C63C File Offset: 0x0099A83C
		// (set) Token: 0x0601C33C RID: 115516 RVA: 0x0099C644 File Offset: 0x0099A844
		[DefaultValue(false)]
		[XmlElement(ElementName = "FDoHasRespondedCheck", Namespace = "urn:schemas-microsoft-com:office:solutions")]
		[WebPartStorage(Storage.Shared)]
		public bool FDoHasRespondedCheck
		{
			get
			{
				return this.m_fDoHasRespondedCheck;
			}
			set
			{
				this.m_fDoHasRespondedCheck = value;
			}
		}

		// Token: 0x0601C33D RID: 115517 RVA: 0x0099C64D File Offset: 0x0099A84D
		public bool ShouldSerializeFDoHasRespondedCheck()
		{
			return base.SerializeAll || this.m_fDoHasRespondedCheck;
		}

		// Token: 0x170092C7 RID: 37575
		// (get) Token: 0x0601C33E RID: 115518 RVA: 0x0099C65F File Offset: 0x0099A85F
		// (set) Token: 0x0601C33F RID: 115519 RVA: 0x0099C667 File Offset: 0x0099A867
		[WebPartStorage(Storage.Shared)]
		[DefaultValue(false)]
		[XmlElement(ElementName = "FQuestionsOnly", Namespace = "urn:schemas-microsoft-com:office:solutions")]
		public bool FQuestionsOnly
		{
			get
			{
				return this.m_fQuestionsOnly;
			}
			set
			{
				this.m_fQuestionsOnly = value;
			}
		}

		// Token: 0x0601C340 RID: 115520 RVA: 0x0099C670 File Offset: 0x0099A870
		public bool ShouldSerializeFQuestionsOnly()
		{
			return base.SerializeAll || this.m_fQuestionsOnly;
		}

		// Token: 0x170092C8 RID: 37576
		// (get) Token: 0x0601C341 RID: 115521 RVA: 0x0099C682 File Offset: 0x0099A882
		// (set) Token: 0x0601C342 RID: 115522 RVA: 0x0099C68A File Offset: 0x0099A88A
		[XmlIgnore]
		[WebPartStorage(Storage.None)]
		public SPList List
		{
			get
			{
				return this.sharePointList;
			}
			set
			{
				this.sharePointList = value;
			}
		}

		// Token: 0x170092C9 RID: 37577
		// (get) Token: 0x0601C343 RID: 115523 RVA: 0x0099C693 File Offset: 0x0099A893
		// (set) Token: 0x0601C344 RID: 115524 RVA: 0x0099C69B File Offset: 0x0099A89B
		[XmlElement(ElementName = "ListID", IsNullable = true, Namespace = "urn:schemas-microsoft-com:office:solutions")]
		[DefaultValue(null)]
		[WebPartStorage(Storage.Shared)]
		public string ListID
		{
			get
			{
				return this._strListID;
			}
			set
			{
				this._strListID = value;
			}
		}

		// Token: 0x0601C345 RID: 115525 RVA: 0x0099C6A4 File Offset: 0x0099A8A4
		public bool ShouldSerializeListID()
		{
			return base.SerializeAll || (this._strListID != null && this._strListID != "");
		}

		// Token: 0x170092CA RID: 37578
		// (get) Token: 0x0601C347 RID: 115527 RVA: 0x0099C6D8 File Offset: 0x0099A8D8
		// (set) Token: 0x0601C346 RID: 115526 RVA: 0x0099C6CA File Offset: 0x0099A8CA
		[DefaultValue("")]
		[WebPartStorage(Storage.None)]
		public string ViewGuid
		{
			get
			{
				return Utility.GetMemberString(this.viewguid);
			}
			set
			{
				Utility.SetMemberString(ref this.viewguid, value);
			}
		}

		// Token: 0x170092CB RID: 37579
		// (get) Token: 0x0601C348 RID: 115528 RVA: 0x0099C6E5 File Offset: 0x0099A8E5
		// (set) Token: 0x0601C349 RID: 115529 RVA: 0x0099C6ED File Offset: 0x0099A8ED
		public override string CssStyleSheet
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_strStyleSheet;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_strStyleSheet = value;
			}
		}

		// Token: 0x0601C34A RID: 115530 RVA: 0x0099C6F6 File Offset: 0x0099A8F6
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			this.EnsureData();
			output.Write(SPHttpUtility.NoEncode(this.htmlView.ToString()));
		}

		// Token: 0x0601C34B RID: 115531 RVA: 0x0099C714 File Offset: 0x0099A914
		public void EnsureData()
		{
			if (this.dataIsEnsured)
			{
				return;
			}
			if (base.RenderMode == RenderMode.Preview)
			{
				this.htmlView.Append("<B>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ChartViewPreviewText")) + "</B>");
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			try
			{
				if (contextWeb == null)
				{
					throw new ChartViewWebPart.ChartViewWebPartException();
				}
				if (this.ListID == null || this.ListID.Length == 0)
				{
					if (this.List != null)
					{
						this.ListID = this.List.InternalName;
					}
					if (this.ListID == null || this.ListID.Length == 0)
					{
						this.ListID = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "List");
					}
					if (this.ListID == null || this.ListID.Length == 0)
					{
						throw new ChartViewWebPart.ChartViewWebPartException();
					}
				}
				if (this.List == null)
				{
					try
					{
						this.List = contextWeb.Lists.ItemByInternalName(this.ListID);
					}
					catch
					{
						throw new ChartViewWebPart.ChartViewWebPartException();
					}
				}
				bool flag = false;
				ArrayList arrayList = new ArrayList();
				SPFieldCollection fields = this.List.Fields;
				for (int i = 0; i < fields.Count; i++)
				{
					SPField spfield = fields[i];
					if (!spfield.Hidden && !spfield.ReadOnlyField && spfield.Type != SPFieldType.PageSeparator && spfield.Type != SPFieldType.Computed)
					{
						arrayList.Add(new ChartViewWebPart.QuestionEntry
						{
							m_field = spfield,
							m_szInternalName = spfield.InternalName,
							m_szTitle = spfield.Title
						});
					}
				}
				bool flag2 = !this.FQuestionsOnly && this.FGetResponsesAsDisplayed(arrayList);
				if (flag2)
				{
					string text = null;
					if (this.FDoHasRespondedCheck)
					{
						try
						{
							text = Convert.ToString(contextWeb.CurrentUser.ID);
						}
						catch
						{
						}
					}
					flag = this.GenerateHistogram(arrayList, text);
				}
				if (this.FQuestionsOnly || (this.FDoHasRespondedCheck && !flag))
				{
					this.GenerateHtmlQuestionList(arrayList, this.htmlView);
				}
				else if (!flag2)
				{
					this.RenderNoResponses(this.htmlView);
				}
				else
				{
					this.GenerateHtmlChart(arrayList, this.htmlView);
				}
				this.dataIsEnsured = true;
			}
			catch (ChartViewWebPart.ChartViewWebPartException ex)
			{
				this.htmlView.Append(ex.ToString());
			}
		}

		// Token: 0x0601C34C RID: 115532 RVA: 0x0099C998 File Offset: 0x0099AB98
		public string RenderViewAsHtml()
		{
			this.EnsureData();
			return this.htmlView.ToString();
		}

		// Token: 0x04017802 RID: 96258
		private const int VerticalBarHeight = 30;

		// Token: 0x04017803 RID: 96259
		private const int HorizontalBarWidth = 300;

		// Token: 0x04017804 RID: 96260
		private const int HorizontalBarHeight = 11;

		// Token: 0x04017805 RID: 96261
		private const int AnswerBlockIndent = 17;

		// Token: 0x04017806 RID: 96262
		private const int AnswerCountIndent = 5;

		// Token: 0x04017807 RID: 96263
		private const int AnswerCountWidth = 70;

		// Token: 0x04017808 RID: 96264
		private string Yes;

		// Token: 0x04017809 RID: 96265
		private string No;

		// Token: 0x0401780A RID: 96266
		private string Total;

		// Token: 0x0401780B RID: 96267
		private string SubQuestion;

		// Token: 0x0401780C RID: 96268
		private string Value;

		// Token: 0x0401780D RID: 96269
		private string RatingText;

		// Token: 0x0401780E RID: 96270
		private string NumberOfResponses;

		// Token: 0x0401780F RID: 96271
		private string PercentageOfResponses;

		// Token: 0x04017810 RID: 96272
		private bool dataIsEnsured;

		// Token: 0x04017811 RID: 96273
		private StringBuilder htmlView;

		// Token: 0x04017812 RID: 96274
		private ChartViewWebPart.ResponseParser rpRenderedFields;

		// Token: 0x04017813 RID: 96275
		private ChartViewWebPart.ResponseParser rpRenderedRow;

		// Token: 0x04017814 RID: 96276
		private bool m_fDoHasRespondedCheck;

		// Token: 0x04017815 RID: 96277
		private bool m_fQuestionsOnly;

		// Token: 0x04017816 RID: 96278
		private SPList sharePointList;

		// Token: 0x04017817 RID: 96279
		private string _strListID;

		// Token: 0x04017818 RID: 96280
		private string viewguid;

		// Token: 0x04017819 RID: 96281
		private string m_strStyleSheet = "Survey.css";

		// Token: 0x02002D75 RID: 11637
		[Serializable]
		private class ChartViewWebPartException : Exception
		{
			// Token: 0x0601C34D RID: 115533 RVA: 0x0099C9AB File Offset: 0x0099ABAB
			public ChartViewWebPartException()
			{
				this.m_strMessage = WebPartPageResource.GetString("ChartViewErrorText");
			}

			// Token: 0x0601C34E RID: 115534 RVA: 0x0099C9C3 File Offset: 0x0099ABC3
			public ChartViewWebPartException(string message)
				: base(message)
			{
			}

			// Token: 0x0601C34F RID: 115535 RVA: 0x0099C9CC File Offset: 0x0099ABCC
			protected ChartViewWebPartException(SerializationInfo info, StreamingContext context)
				: base(info, context)
			{
			}

			// Token: 0x170092CC RID: 37580
			// (get) Token: 0x0601C350 RID: 115536 RVA: 0x0099C9D6 File Offset: 0x0099ABD6
			public override string Message
			{
				get
				{
					if (this.m_strMessage != null)
					{
						return this.m_strMessage;
					}
					return base.Message;
				}
			}

			// Token: 0x0401781A RID: 96282
			private string m_strMessage;
		}

		// Token: 0x02002D76 RID: 11638
		private class QuestionEntry
		{
			// Token: 0x0601C351 RID: 115537 RVA: 0x0099C9ED File Offset: 0x0099ABED
			public QuestionEntry()
			{
				this.m_alAnswers = new ArrayList();
				this.m_mpsziAnswer = new Hashtable();
			}

			// Token: 0x0601C352 RID: 115538 RVA: 0x0099CA0C File Offset: 0x0099AC0C
			public void StoreResponse(string szResponse)
			{
				SPFieldType type = this.m_field.Type;
				if (type != SPFieldType.GridChoice)
				{
					this.StoreGenericResponse(szResponse);
					return;
				}
				this.StoreGridChoiceResponse(szResponse);
			}

			// Token: 0x0601C353 RID: 115539 RVA: 0x0099CA3C File Offset: 0x0099AC3C
			public void StoreGenericResponse(string szResponse)
			{
				ChartViewWebPart.ResponseEntry responseEntry;
				if (this.m_mpsziAnswer[szResponse] == null)
				{
					responseEntry = new ChartViewWebPart.ResponseEntry(szResponse, 1);
					this.m_mpsziAnswer[szResponse] = this.m_alAnswers.Count;
					this.m_alAnswers.Add(responseEntry);
					return;
				}
				responseEntry = (ChartViewWebPart.ResponseEntry)this.m_alAnswers[(int)this.m_mpsziAnswer[szResponse]];
				responseEntry.m_c++;
			}

			// Token: 0x0601C354 RID: 115540 RVA: 0x0099CABC File Offset: 0x0099ACBC
			public void StoreGridChoiceResponse(string szResponse)
			{
				ChartViewWebPart.ResponseParser responseParser = new ChartViewWebPart.ResponseParser(szResponse);
				string text = responseParser.SzNext();
				while (text != null)
				{
					string text2 = responseParser.SzNext("#");
					if (text2 == null)
					{
						break;
					}
					if (text2.Length == 0)
					{
						return;
					}
					int num;
					try
					{
						num = int.Parse(text2);
					}
					catch
					{
						goto IL_00A6;
					}
					goto IL_003A;
					IL_00A6:
					text = responseParser.SzNext();
					continue;
					IL_003A:
					if (num < this.m_iRatingMin || num > this.m_iRatingMax)
					{
						goto IL_00A6;
					}
					num -= this.m_iRatingMin;
					object obj = this.m_mpsziAnswer[text];
					if (obj != null)
					{
						ChartViewWebPart.ResponseEntry responseEntry = (ChartViewWebPart.ResponseEntry)this.m_alAnswers[(int)obj];
						responseEntry.m_alRatings[num] = (int)responseEntry.m_alRatings[num] + 1;
						goto IL_00A6;
					}
					goto IL_00A6;
				}
			}

			// Token: 0x0401781B RID: 96283
			public string m_szInternalName;

			// Token: 0x0401781C RID: 96284
			public string m_szTitle;

			// Token: 0x0401781D RID: 96285
			public SPField m_field;

			// Token: 0x0401781E RID: 96286
			public ArrayList m_alAnswers;

			// Token: 0x0401781F RID: 96287
			public Hashtable m_mpsziAnswer;

			// Token: 0x04017820 RID: 96288
			public int m_cTotalResponses;

			// Token: 0x04017821 RID: 96289
			public int m_iRatingMin;

			// Token: 0x04017822 RID: 96290
			public int m_iRatingMax;

			// Token: 0x04017823 RID: 96291
			public bool m_fNAIsIncluded;
		}

		// Token: 0x02002D77 RID: 11639
		private class ResponseEntry
		{
			// Token: 0x0601C355 RID: 115541 RVA: 0x0099CB8C File Offset: 0x0099AD8C
			public ResponseEntry(string szTitle, int c)
			{
				this.m_szTitle = szTitle;
				this.m_c = c;
			}

			// Token: 0x04017824 RID: 96292
			public string m_szTitle;

			// Token: 0x04017825 RID: 96293
			public int m_c;

			// Token: 0x04017826 RID: 96294
			public ArrayList m_alRatings;
		}

		// Token: 0x02002D78 RID: 11640
		private class ResponseParser
		{
			// Token: 0x0601C356 RID: 115542 RVA: 0x0099CBA2 File Offset: 0x0099ADA2
			public ResponseParser()
			{
				this.m_iPos = -1;
			}

			// Token: 0x0601C357 RID: 115543 RVA: 0x0099CBB1 File Offset: 0x0099ADB1
			public ResponseParser(string sz)
			{
				this.m_sz = sz;
			}

			// Token: 0x170092CD RID: 37581
			// (get) Token: 0x0601C358 RID: 115544 RVA: 0x0099CBC0 File Offset: 0x0099ADC0
			// (set) Token: 0x0601C359 RID: 115545 RVA: 0x0099CBC8 File Offset: 0x0099ADC8
			public string Response
			{
				get
				{
					return this.m_sz;
				}
				set
				{
					this.m_sz = value;
					this.m_iPos = 0;
				}
			}

			// Token: 0x0601C35A RID: 115546 RVA: 0x0099CBD8 File Offset: 0x0099ADD8
			public string SzNext()
			{
				return this.SzNext(";#");
			}

			// Token: 0x0601C35B RID: 115547 RVA: 0x0099CBE8 File Offset: 0x0099ADE8
			public string SzNext(string szDelimiter)
			{
				string text = null;
				if (this.m_sz != null && this.m_iPos >= 0 && this.m_iPos < this.m_sz.Length)
				{
					int num = this.m_sz.IndexOf(szDelimiter, this.m_iPos);
					if (num < 0)
					{
						text = this.m_sz;
						this.m_iPos = -1;
					}
					else
					{
						text = this.m_sz.Substring(this.m_iPos, num - this.m_iPos);
						this.m_iPos = num + szDelimiter.Length;
					}
				}
				return text;
			}

			// Token: 0x04017827 RID: 96295
			protected string m_sz;

			// Token: 0x04017828 RID: 96296
			protected int m_iPos;
		}
	}
}
