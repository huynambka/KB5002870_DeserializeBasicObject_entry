using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This method is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudiencePicker : Control, INamingContainer
{
	private const int nMaxResults = 500;

	private const string m_strAudienceIDsKeyName = "__AudienceIDs__";

	private const string m_strAudiencePagingId = "__AudiencePaging__";

	private Hashtable m_htSelectedAudiences;

	private StringBuilder objArrays;

	private StringBuilder objArraySelected;

	private int nSelected;

	private string m_ctrlPaging = "";

	private ArrayList m_alSelectedAudienceIDs;

	private bool m_abSupportRuntimeFilter;

	public ArrayList AudienceIDs
	{
		get
		{
			if (m_alSelectedAudienceIDs == null)
			{
				m_alSelectedAudienceIDs = (ArrayList)ViewState["__AudienceIDs__"];
				if (m_alSelectedAudienceIDs == null)
				{
					m_alSelectedAudienceIDs = new ArrayList();
				}
			}
			return m_alSelectedAudienceIDs;
		}
		set
		{
			ViewState["__AudienceIDs__"] = value;
			m_alSelectedAudienceIDs = value;
		}
	}

	public bool SupportRuntimeFilter
	{
		get
		{
			return m_abSupportRuntimeFilter;
		}
		set
		{
			m_abSupportRuntimeFilter = value;
		}
	}

	private string SelectBoxSize
	{
		get
		{
			if (!SupportRuntimeFilter)
			{
				return "8";
			}
			return "12";
		}
	}

	protected string SelectedAudiencesHiddenTextID => "__Audiences_SelectedList";

	public AudiencePicker()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PortalContext context = PortalApplication.GetContext();
		if (context == null)
		{
			throw new SPException(StringResourceManager.GetString((LocStringId)3575));
		}
		base.Load += OnLoad;
	}

	private void GetScriptHTML(HtmlTextWriter output)
	{
		output.Write("<script language='Javascript'>");
		output.Write("\r\n\t\t\t\tfunction xEnterKey(netscapeevent) {\r\n\t\t\t\t\tvar objEvent = (netscapeevent) ? netscapeevent : event;\r\n\t\t\t\t\tvar objChar = (objEvent.which) ? objEvent.which : objEvent.keyCode;\r\n\t\t\t\t\tif (objChar == 13) { \r\n\t\t\t\t\t\tobjSubmit = document.getElementById('findaud');\r\n\t\t\t\t\t\tif (objSubmit != null)\r\n\t\t\t\t\t\t{\r\n\t\t\t\t\t\t\tobjSubmit.click();\r\n\t\t\t\t\t\t\treturn false;\r\n\t\t\t\t\t\t}\r\n\t\t\t\t\t} \r\n\t\t\t\t}\r\n\t\t\t\tdocument.getElementById('TextToFind').onkeypress = xEnterKey;\r\n\t\t\t");
		if (SupportRuntimeFilter)
		{
			output.Write("\r\n\t\t\t\tvar bValue = false;\r\n\t\t\t\tvar bButtonClick = false;\r\n\t\t\t\twindow.onunload=OnPageUnload;\r\n\r\n\t\t\t\tfunction OnPageUnload()\r\n\t\t\t\t{\r\n\t\t\t\t\tif(bValue == true)\r\n\t\t\t\t\t\tparent.window.returnValue=document.getElementById('");
			output.Write(SelectedAudiencesHiddenTextID);
			output.Write("').value;\r\n\t\t\t\r\n\t\t\t\t\tif((bValue == false) && (parent.window.dialogArguments != null))\r\n\t\t\t\t\t\tparent.window.returnValue=parent.window.dialogArguments.value;\r\n\t\t\r\n\t\t\t\t\tif (bButtonClick == true) {\r\n\t\t\t\t\t\tparent.window.close();\r\n\t\t\t\t\t}\r\n\t\t\t\t}\r\n\t\t\t\tfunction OnOkClick()\r\n\t\t\t\t{\r\n\t\t\t\t\tbValue = true;\r\n\t\t\t\t\tbButtonClick = true;\r\n\t\t\t\t\tOnPageUnload();\r\n\t\t\t\t}\r\n\r\n\t\t\t\tfunction OnCancelClick()\r\n\t\t\t\t{\r\n\t\t\t\t\tbButtonClick = true;\r\n\t\t\t\t\tOnPageUnload();\r\n\t\t\t\t}\r\n\t\t\t");
		}
		output.Write(objArrays);
		output.WriteLine();
		output.Write("var arrSel = new Array();\n");
		output.Write(objArraySelected);
		output.WriteLine();
		output.WriteLine("window.onload=OnPageLoad;");
		output.WriteLine("function OnPageLoad() {");
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, SelectedAudiencesHiddenTextID, (SPRequestParameterSource)1) == null)
		{
			output.WriteLine("\r\n\t\t\t\t\tif (parent.window.dialogArguments != null) {\r\n\t\t\t\t\t\tdocument.getElementById('" + SelectedAudiencesHiddenTextID + "').value = parent.window.dialogArguments.value;\r\n\t\t\t\t\t\tsetTimeout('document.forms[0].submit()',10);\r\n\t\t\t\t\t}\r\n\t\t\t\t\telse {");
		}
		output.WriteLine("\r\n\t\t\t\t\tvar test = '';\r\n\t\t\t\t\tif (test.localeCompare) {\r\n\t\t\t\t\t\tarrMain.sort(localecompare);\r\n\t\t\t\t\t\tarrSel.sort(localecompare);\r\n\t\t\t\t\t}\r\n\t\t\t\t\telse {\r\n\t\t\t\t\t\tarrMain.sort(stringcompare);\r\n\t\t\t\t\t\tarrSel.sort(stringcompare);\r\n\t\t\t\t\t}\r\n\t\t\t\t\txFillData(arrMain, document.getElementById('Audience_MainList'));\r\n\t\t\t\t\txFillData(arrSel, document.getElementById('Audience_SelectedList'));\r\n\t\t\t\t\txRecomputeSelected();\r\n\t\t\t\t}");
		if (SPRequestParameterUtility.GetValue<string>(Page.Request, SelectedAudiencesHiddenTextID, (SPRequestParameterSource)1) == null)
		{
			output.WriteLine("}");
		}
		output.WriteLine("</script>");
	}

	private void GenerateGlobalLists()
	{
		AudienceManager audienceManager = new AudienceManager();
		_ = audienceManager.Audiences;
		checked
		{
			objArrays = new StringBuilder(Math.Min(audienceManager.Audiences.Count, 500) * 120);
			objArraySelected = new StringBuilder(m_htSelectedAudiences.Count * 75);
			objArrays.Append("var arrMain = new Array();\n");
			objArrays.Append("var arrIds = new Array();\n");
			int num = 0;
			foreach (Microsoft.Office.Server.Audience.Audience audience in audienceManager.Audiences)
			{
				string value = SPHttpUtility.EcmaScriptStringLiteralEncode(audience.AudienceName);
				if (m_htSelectedAudiences.ContainsKey(audience.AudienceID))
				{
					objArraySelected.Append("arrSel[");
					objArraySelected.Append(num++);
					objArraySelected.Append("] = '");
					objArraySelected.Append(value);
					objArraySelected.Append("';\n");
					nSelected++;
					objArrays.Append("arrIds['");
					objArrays.Append(value);
					objArrays.Append("'] = '");
					objArrays.Append(audience.AudienceID.ToString());
					objArrays.Append("';\n");
				}
			}
			int num2 = SPRequestParameterUtility.TryGetValue<int?>(Page.Request, "__AudiencePaging__", (SPRequestParameterSource)1) ?? 1;
			string text = SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToFind", (SPRequestParameterSource)1);
			if (text != null)
			{
				if (ViewState["TextToFind"] != null && ViewState["TextToFind"].ToString() != text)
				{
					num2 = 1;
				}
				ViewState["TextToFind"] = text;
			}
			else
			{
				text = "";
			}
			int num3 = 1;
			int num4 = 1;
			try
			{
				num3 = (num2 - 1) * 500 + 1;
				num4 = num2 * 500;
			}
			catch
			{
			}
			if (num3 < 1 || num4 < num3)
			{
				num3 = 1;
				num4 = 1;
			}
			Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
			Guid guid = rawPartitionID;
			using SqlCommand sqlCommand = new SqlCommand();
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(PortalContext.Current.ServerContext.ServiceContext);
			string dbSchema;
			SqlSession profileDatabaseSqlSession = proxy.GetProfileDatabaseSqlSession(guid, out dbSchema);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.SetCommandText(dbSchema, "Orgle_SearchOrgle");
			sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = guid;
			sqlCommand.Parameters.Add("@SearchString", SqlDbType.NVarChar, 250).Value = text;
			sqlCommand.Parameters.Add("@RowCountStart", SqlDbType.Int).Value = num3;
			sqlCommand.Parameters.Add("@RowCountEnd", SqlDbType.Int).Value = num4;
			sqlCommand.Parameters.Add("@SearchScope", SqlDbType.Int).Value = 2;
			sqlCommand.Parameters.Add("@Collation", SqlDbType.NVarChar, 60).Value = SiteInfo.GetSiteInfo().Collation;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@TotalRowCount", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			num = 0;
			try
			{
				using SqlDataReader sqlDataReader = profileDatabaseSqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader.Read())
				{
					string value2 = SPHttpUtility.EcmaScriptStringLiteralEncode(sqlDataReader["OrgleName"].ToString());
					string text2 = sqlDataReader["OrgleID"].ToString();
					if (!m_htSelectedAudiences.ContainsKey(new Guid(text2)))
					{
						objArrays.Append("arrMain[");
						objArrays.Append(num++);
						objArrays.Append("] = '");
						objArrays.Append(value2);
						objArrays.Append("';\n");
						objArrays.Append("arrIds['");
						objArrays.Append(value2);
						objArrays.Append("'] = '");
						objArrays.Append(text2);
						objArrays.Append("';\n");
					}
				}
			}
			catch
			{
				SetError((LocStringId)1782, bWarning: false);
			}
			if (sqlParameter.Value != null && sqlParameter.Value != DBNull.Value && (int)sqlParameter.Value > 500)
			{
				m_ctrlPaging = CreatePagingControl((int)sqlParameter.Value, num2);
			}
		}
	}

	private void GetStartingHTML(HtmlTextWriter output)
	{
		output.Write("<table id='AutoNumber1' class='ms-authoringcontrols' cellSpacing='0' cellPadding='0' width='100%' border='0'>");
		if (SupportRuntimeFilter)
		{
			output.Write("<tr height=1><td colspan=3 class='ms-sectionline'></td></tr>");
			output.Write("<tr height=10><td></td></tr>");
		}
		output.Write("<tr>");
		if (SupportRuntimeFilter)
		{
			output.Write("<td width=10>&nbsp;</td>");
		}
		output.Write("<td style=\"white-space: nowrap\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2831), (TextWriter)output);
		output.Write("</td>");
		output.Write("<td width=10>&nbsp;</td>");
		output.Write("</tr>");
		output.Write("<tr><td>");
		if (SupportRuntimeFilter)
		{
			output.Write("</td><td>");
		}
		output.Write("<table width='100%'><tr><td width='100%'>");
		output.Write("<INPUT id='TextToFind' name='TextToFind' maxlength=50 style='WIDTH: 100%' onkeyup='xFind(TextToFind, Audience_MainList)' type='text' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1781), output);
		output.Write("' title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1773), output);
		output.Write("' value='");
		output.Write((SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToFind", (SPRequestParameterSource)1) != null) ? HttpEncodingUtility.HtmlAttributeEncode(SPRequestParameterUtility.GetValue<string>(Page.Request, "TextToFind", (SPRequestParameterSource)1)) : string.Empty);
		output.Write("'>");
		output.Write("</td><td>");
		output.Write("<INPUT TYPE=button NAME=findaud onclick='document.forms[0].submit();' VALUE='    ");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)2833), output);
		output.Write("    '>");
		output.Write("</td></tr></table>");
		output.Write("</td></tr>");
		output.Write("<tr height=10><td></td></tr>");
		output.Write("<tr><td>");
		if (SupportRuntimeFilter)
		{
			output.Write("</td><td>");
		}
		output.Write("<table id='Picker' class='ms-authoringcontrols' cellSpacing='0' cellPadding='0' width='100%' border='0'>");
		output.Write("<tr><td><label for=\"Audience_MainList\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1771), (TextWriter)output);
		output.Write("</label> ");
		output.Write(m_ctrlPaging);
		output.Write("</td>");
		output.Write("<td width=8>&nbsp;</td>");
		output.Write("<td></td>");
		output.Write("<td width=8>&nbsp;</td>");
		output.Write("<td><label for=\"Audience_SelectedList\">");
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1772), (TextWriter)output);
		output.Write("</label></td>");
		output.Write("</tr>");
		output.Write("<tr height=2><td></td></tr>");
		output.Write("<tr><td valign='top' width='40%'>");
		output.Write("<select style='WIDTH: 100%' multiple size='");
		output.Write(SelectBoxSize);
		output.Write("' title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1771), output);
		output.Write("' name='Audience_MainList' id='Audience_MainList' ondblclick='xMove(Audience_MainList, Audience_SelectedList);' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1779), output);
		output.Write("'>");
	}

	private void GetMiddleHTML(HtmlTextWriter output)
	{
		output.Write("</select>");
		output.Write("</td>");
		output.Write("<td></td>");
		output.Write("<td valign='top' width='20%'>");
		output.Write("<input id='Audience_AddButton' style='WIDTH: 100%' onclick='xMove(Audience_MainList, Audience_SelectedList);' type='button' value='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1775), output);
		output.Write("' name='Audience_AddButton' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1777), output);
		output.Write("'>");
		output.Write("<P>");
		output.Write("<input id='Audience_RemoveButton' style='WIDTH: 100%' onclick='xMove(Audience_SelectedList, Audience_MainList);' type='button' value='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1776), output);
		output.Write("' name='Audience_RemoveButton' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1778), output);
		output.Write("'>");
		output.Write("</td>");
		output.Write("<td></td>");
		output.Write("<td valign='top' width='40%'>");
		output.Write("<select style='WIDTH: 100%' title='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1772), output);
		output.Write("' multiple size='");
		output.Write(SelectBoxSize);
		output.Write("' name='Audience_SelectedList' id='Audience_SelectedList' ondblclick='xMove(Audience_SelectedList, Audience_MainList);' accesskey='");
		HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)1780), output);
		output.Write("'>");
	}

	private void GetEndingHTML(HtmlTextWriter output)
	{
		output.WriteLine("</SELECT>\r\n\t\t\t\t\t\t\t</td>\r\n\t\t\t\t\t\t</tr>\r\n\t\t\t\t\t\t</table>\r\n\t\t\t\t\t</td></tr>\r\n\t\t\t\t\t<tr height=20><td></td></tr>\r\n\t\t\t\t\t</table>");
		if (SupportRuntimeFilter)
		{
			output.WriteLine("</table>\r\n\t\t\t\t\t\t\t\t<table id='Buttons' cellspacing=0 cellpadding=0 width=100% border=0>\r\n\t\t\t\t\t\t\t\t<tr height=7><td></td></tr>\r\n\t\t\t\t\t\t\t\t<tr height=2><td class=\"ms-sectionline\" colspan=4></td></tr>\r\n\t\t\t\t\t\t\t\t<tr height=10><td></td></tr>\r\n\t\t\t\t\t\t\t\t<tr><td width=60%></td>\r\n\t\t\t\t\t\t\t\t\t<td width=20%><input style='WIDTH: 100%' type=button value=\"" + StringResourceManager.GetString((LocStringId)4773) + "\" onclick=\"OnOkClick();\"></td>\r\n\t\t\t\t\t\t\t\t\t<td width=10>&nbsp;</td>\r\n\t\t\t\t\t\t\t\t\t<td width=20%><input style='WIDTH: 100%' type=button value=\"" + StringResourceManager.GetString((LocStringId)4774) + "\" onclick=\"OnCancelClick();\"></td></tr>\r\n\t\t\t\t\t\t\t\t</table>");
		}
		output.Write("<input type=hidden id='");
		output.Write(SelectedAudiencesHiddenTextID);
		output.Write("' name='");
		output.Write(SelectedAudiencesHiddenTextID);
		output.WriteLine("' value=''>");
	}

	private string CreatePagingControl(int iTotal, int iCurrentPage)
	{
		checked
		{
			int num = (int)Math.Ceiling((double)iTotal / 500.0);
			string text = StringResourceManager.GetString((LocStringId)121).Replace("%2", num.ToString(NumberFormatInfo.CurrentInfo));
			HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)197));
			int num2 = text.IndexOf("%1");
			if (num2 < 0)
			{
				return null;
			}
			string value = ((num2 != 0) ? text.Substring(0, num2) : string.Empty);
			string value2 = text.Substring(num2 + "%1".Length);
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(value);
			stringBuilder.Append("<select id='");
			stringBuilder.Append("__AudiencePaging__");
			stringBuilder.Append("' name='");
			stringBuilder.Append("__AudiencePaging__");
			stringBuilder.Append("' accesskey='");
			stringBuilder.Append(StringResourceManager.GetString((LocStringId)129));
			stringBuilder.Append("' onchange='submit();'>");
			for (int i = 1; i <= num; i++)
			{
				stringBuilder.Append("<option name='");
				stringBuilder.Append(i.ToString(NumberFormatInfo.CurrentInfo));
				stringBuilder.Append("'");
				if (i == iCurrentPage)
				{
					stringBuilder.Append(" selected");
				}
				stringBuilder.Append(">");
				stringBuilder.Append(i.ToString(NumberFormatInfo.CurrentInfo));
				stringBuilder.Append("</option>");
			}
			stringBuilder.Append("</select>");
			stringBuilder.Append(value2);
			return stringBuilder.ToString();
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		GetStartingHTML(output);
		GetMiddleHTML(output);
		GetEndingHTML(output);
		GetScriptHTML(output);
	}

	private void SetError(LocStringId lsid, bool bWarning)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		PageLevelError pageLevelError = (PageLevelError)Page.FindControl("AudiencePageLevelError");
		if (pageLevelError != null && (pageLevelError.ErrorText == null || pageLevelError.ErrorText.Length == 0))
		{
			pageLevelError.ErrorText = StringResourceManager.GetString(lsid);
			if (bWarning)
			{
				pageLevelError.Image = PageLevelErrorImage.Warning;
			}
		}
	}

	protected void OnLoad(object sender, EventArgs rgea)
	{
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, SelectedAudiencesHiddenTextID, (SPRequestParameterSource)1);
		m_htSelectedAudiences = new Hashtable();
		if (value != null)
		{
			if (value.Length > 0)
			{
				char[] separator = new char[1] { ',' };
				string[] array = value.Split(separator);
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					try
					{
						Guid guid = new Guid(array[i].Replace("'", ""));
						if (!m_htSelectedAudiences.ContainsKey(guid))
						{
							m_htSelectedAudiences.Add(guid, true);
						}
					}
					catch (Exception)
					{
					}
				}
			}
			ArrayList arrayList = new ArrayList();
			foreach (Guid key in m_htSelectedAudiences.Keys)
			{
				arrayList.Add(key);
			}
			AudienceIDs = arrayList;
		}
		else
		{
			foreach (Guid audienceID in AudienceIDs)
			{
				if (!m_htSelectedAudiences.ContainsKey(audienceID))
				{
					m_htSelectedAudiences.Add(audienceID, true);
				}
			}
		}
		GenerateGlobalLists();
	}
}
