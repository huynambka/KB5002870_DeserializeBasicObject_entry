using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class QueueErrorTextPage : PJDlgPage
{
	protected HtmlContainerControl idDivDialog;

	protected override void OnInit(EventArgs e)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		AddClientIDReference(idDivDialog);
		try
		{
			CodeToRunElevated val = null;
			if (base.PjContext.Request["JobGuid"] == null)
			{
				throw new ArgumentException();
			}
			Guid jobGuid = default(Guid);
			ref Guid reference = ref jobGuid;
			reference = new Guid(base.PjContext.Request["JobGuid"]);
			string queueErrorXml = string.Empty;
			if (base.PjContext.IsCentralAdmin)
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						base.PjContext.InProc.QueueSystem.GetJobCompletionState(jobGuid, out queueErrorXml);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			else
			{
				base.PjContext.PSI.QueueSystemWebService.GetJobCompletionState(jobGuid, out queueErrorXml);
			}
			idDivDialog.InnerHtml = GetDialogHtml(queueErrorXml, idDivDialog.InnerHtml);
		}
		catch (Exception ex)
		{
			idDivDialog.InnerText = ex.Message;
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}

	private static string GetDialogHtml(string queueErrorXml, string dialogTemplateHtml)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(queueErrorXml)))
		{
			xmlDocument.Load(reader);
		}
		OutputDatasetErrors(stringBuilder, xmlDocument);
		OutputArrayErrors(stringBuilder, xmlDocument);
		OutputGeneralErrors(stringBuilder, xmlDocument);
		stringBuilder.AppendFormat("<pre/>{0}</pre>", dialogTemplateHtml);
		return stringBuilder.ToString();
	}

	private static void OutputDatasetErrors(StringBuilder htmlBuffer, XmlDocument queueErrorsDoc)
	{
		XmlNodeList xmlNodeList = queueErrorsDoc.SelectNodes("/errinfo/dataset");
		if (xmlNodeList.Count < 1)
		{
			return;
		}
		htmlBuffer.AppendFormat("<u><b>{0}:</b></u>", SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_DATASET_ERRORS_TITLE")));
		htmlBuffer.Append("<ul>");
		foreach (XmlElement item in xmlNodeList)
		{
			htmlBuffer.AppendFormat("<li><b>{0}</b>", SPHttpUtility.HtmlEncode(item.GetAttribute("name")));
			htmlBuffer.Append("<ul>");
			foreach (XmlElement item2 in item.SelectNodes("table"))
			{
				htmlBuffer.AppendFormat("<li>Table <b>{0}</b>", SPHttpUtility.HtmlEncode(item2.GetAttribute("name")));
				htmlBuffer.Append("<ul>");
				foreach (XmlElement item3 in item2.SelectNodes("row"))
				{
					htmlBuffer.Append("<li>Row: ");
					OutputAllNodeAttributes(htmlBuffer, item3);
					htmlBuffer.Append("<ul>");
					foreach (XmlElement item4 in item3.SelectNodes("error"))
					{
						htmlBuffer.AppendFormat("<li>Error <b>{0}</b> ({1}) - column <b>{2}</b></li>", SPHttpUtility.HtmlEncode(item4.GetAttribute("name")), SPHttpUtility.HtmlEncode(item4.GetAttribute("id")), SPHttpUtility.HtmlEncode(item4.GetAttribute("column")));
					}
					htmlBuffer.Append("</ul>");
					htmlBuffer.Append("</li>");
				}
				htmlBuffer.Append("</ul>");
				htmlBuffer.Append("</li>");
			}
			htmlBuffer.Append("</ul>");
			htmlBuffer.Append("</li>");
		}
		htmlBuffer.Append("</ul>");
		htmlBuffer.Append("<br/>");
	}

	private static void OutputArrayErrors(StringBuilder htmlBuffer, XmlDocument queueErrorsDoc)
	{
		XmlNodeList xmlNodeList = queueErrorsDoc.SelectNodes("/errinfo/array");
		if (xmlNodeList.Count < 1)
		{
			return;
		}
		htmlBuffer.AppendFormat("<u><b>{0}:</b></u>", SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_ARRAY_ERRORS_TITLE")));
		htmlBuffer.Append("<ul>");
		foreach (XmlElement item in xmlNodeList)
		{
			htmlBuffer.AppendFormat("<li><b>{0}</b> ({1}) :", SPHttpUtility.HtmlEncode(item.GetAttribute("name")), SPHttpUtility.HtmlEncode(item.GetAttribute("type")));
			htmlBuffer.Append("<ul>");
			foreach (XmlElement item2 in item.SelectNodes("item"))
			{
				htmlBuffer.AppendFormat("<li>Item value = '{0}' :", SPHttpUtility.HtmlEncode(item2.GetAttribute("value")));
				htmlBuffer.Append("<ul>");
				foreach (XmlElement item3 in item2.SelectNodes("error"))
				{
					htmlBuffer.Append("<li>Error: ");
					OutputAllNodeAttributes(htmlBuffer, item3);
					htmlBuffer.Append("</li>");
				}
				htmlBuffer.Append("</ul>");
				htmlBuffer.Append("</li>");
			}
			htmlBuffer.Append("</ul>");
			htmlBuffer.Append("</li>");
		}
		htmlBuffer.Append("</ul>");
		htmlBuffer.Append("<br/>");
	}

	private static void OutputGeneralErrors(StringBuilder htmlBuffer, XmlDocument doc)
	{
		XmlNodeList xmlNodeList = doc.SelectNodes("/errinfo/general/class");
		if (xmlNodeList.Count < 1)
		{
			return;
		}
		string arg = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_DETAILS_TEXT"));
		string format = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_QUEUE_DETAILS_TEXT"));
		htmlBuffer.AppendFormat("<u><b>{0}</b></u>", SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString("ADMIN_QUEUE_ERROR_DLG_GENERAL_ERRORS_TITLE")));
		htmlBuffer.Append("<ul>");
		foreach (XmlElement item in xmlNodeList)
		{
			bool flag = string.Compare("Queue", item.GetAttribute("name"), StringComparison.OrdinalIgnoreCase) == 0;
			string text = (string.IsNullOrEmpty(item.GetAttribute("name")) ? "Error" : item.GetAttribute("name"));
			text = SPHttpUtility.HtmlEncode(text);
			htmlBuffer.AppendFormat("<li><b>{0}:</b>", text);
			htmlBuffer.Append("<ul>");
			XmlNodeList xmlNodeList2 = item.SelectNodes("error");
			foreach (XmlElement item2 in xmlNodeList2)
			{
				htmlBuffer.Append("<li>");
				if (flag)
				{
					htmlBuffer.AppendFormat("<b>{0}</b> ({1}) - <b>{2}.{3}</b>. ", SPHttpUtility.HtmlEncode(item2.GetAttribute("name")), SPHttpUtility.HtmlEncode(item2.GetAttribute("id")), SPHttpUtility.HtmlEncode(item2.GetAttribute("GroupType")), SPHttpUtility.HtmlEncode(item2.GetAttribute("MessageType")));
					htmlBuffer.AppendFormat("{0}:", arg);
					OutputAllNodeAttributes(htmlBuffer, item2);
					htmlBuffer.AppendFormat(format, "<b>" + SPHttpUtility.HtmlEncode(item2.GetAttribute("ComputerName")) + "</b>", "<b>" + SPHttpUtility.HtmlEncode(item2.GetAttribute("JobUID")) + "</b>");
					htmlBuffer.Append(". ");
				}
				else
				{
					htmlBuffer.AppendFormat("<b>{0}</b> ({1})", SPHttpUtility.HtmlEncode(item2.GetAttribute("name")), SPHttpUtility.HtmlEncode(item2.GetAttribute("id")));
					if (!string.IsNullOrEmpty(item2.GetAttribute("Error")))
					{
						htmlBuffer.AppendFormat(" - {0}", SPHttpUtility.HtmlEncode(item2.GetAttribute("Error")));
					}
					htmlBuffer.Append(". ");
					htmlBuffer.AppendFormat("{0}:", arg);
					OutputAllNodeAttributes(htmlBuffer, item2);
					htmlBuffer.Append(". ");
				}
				htmlBuffer.Append("</li>");
			}
			htmlBuffer.Append("</ul>");
			htmlBuffer.Append("</li>");
		}
		htmlBuffer.Append("</ul>");
		htmlBuffer.Append("<br/>");
	}

	private static void OutputAllNodeAttributes(StringBuilder buffer, XmlElement node)
	{
		foreach (XmlAttribute attribute in node.Attributes)
		{
			buffer.AppendFormat(" {0}='{1}' <br />", SPHttpUtility.HtmlEncode(attribute.Name), SPHttpUtility.HtmlEncode(attribute.Value));
		}
	}
}
