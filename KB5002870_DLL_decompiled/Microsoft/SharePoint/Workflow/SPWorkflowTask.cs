using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowTask : SPListItem
{
	private static string s_strWorkflowFormUrlNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

	private static string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";

	[SubsetCallableForceNewKeyword]
	public new string Xml
	{
		get
		{
			if (base.Index == -1)
			{
				return null;
			}
			SPChunkedStringBuffer strXml = new SPChunkedStringBuffer();
			XmlHelperFlags flags = XmlHelperFlags.AddNameSpace | XmlHelperFlags.AllProperties | XmlHelperFlags.AllowRichText;
			base.ListItems.XmlHelper(ref strXml, base.Index, null, flags);
			return strXml.ToString();
		}
	}

	public Guid WorkflowId
	{
		get
		{
			object obj = base[SPBuiltInFieldId.WorkflowInstanceID];
			if (obj is string)
			{
				return new Guid((string)obj);
			}
			return (Guid)obj;
		}
	}

	internal SPWorkflowTask(SPWorkflowInternalTaskCollection tasks, int iIndex)
		: base(tasks, iIndex)
	{
	}

	internal static void SendOffsiteMail(SPListItem item)
	{
		using WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item);
		object obj = item[SPBuiltInFieldId.ContentTypeId];
		if (!((!(obj is string id)) ? ((SPContentTypeId)obj) : new SPContentTypeId(id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new SPException(SPResource.GetString("SendMailOnNonWorkflowTask"));
		}
		SPWeb web = item.Web;
		string text = item[SPBuiltInFieldId.AssignedTo].ToString();
		int id2 = Convert.ToInt32(text.Substring(0, text.IndexOf(';')), CultureInfo.InvariantCulture);
		SPUser byID = web.SiteUsers.GetByID(id2);
		System.Net.Mail.MailMessage mailMessage = new System.Net.Mail.MailMessage(byID.Email, (string)item[SPBuiltInFieldId.OffsiteParticipant]);
		string text2 = (string)item[SPBuiltInFieldId.Title];
		string text3 = SPResource.GetString("WorkflowTaskOffsiteSuffix");
		if (text2.EndsWith(text3))
		{
			text2 = text2.Substring(0, text2.Length - text3.Length);
		}
		mailMessage.Subject = item.ParentList.Title + " - " + text2;
		string text4 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleAssign"), new object[2] { byID.Name, workflowTaskUpdateMailUtil.StrToday }));
		string text5 = workflowTaskUpdateMailUtil.StrFormattedDueDateForEmail();
		string text6 = workflowTaskUpdateMailUtil.StrItemLink();
		string strRow = text4 + "<br>" + text5 + "<br>" + text6;
		Guid workflowInstanceId = new Guid((string)item[SPBuiltInFieldId.WorkflowInstanceID]);
		SPWorkflow sPWorkflow = new SPWorkflow(web, workflowInstanceId);
		SPList sPList = web.Lists[sPWorkflow.ListId];
		SPListItem itemById = sPList.GetItemById(sPWorkflow.ItemId);
		SPFile file = itemById.File;
		string name;
		string strTrailing;
		if (file == null)
		{
			name = "WorkflowTaskEmailInstructionsItemToOffsite";
			strTrailing = "<br>" + StrListItemTableHtml(item);
		}
		else if (file.IsIRMed)
		{
			name = "WorkflowTaskEmailInstructionsIRMDocumentToOffsite";
			strTrailing = null;
		}
		else
		{
			name = "WorkflowTaskEmailInstructionsDocumentToOffsite";
			strTrailing = null;
		}
		string strRow2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString(name), new object[1] { byID.Name }));
		string strRow3 = (string)item[SPBuiltInFieldId.Body];
		mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(item.ParentList.Direction, strRow, strRow3, strRow2, strTrailing);
		mailMessage.IsBodyHtml = true;
		FileInfo fileInfo = null;
		bool flag = false;
		if (file != null && !file.IsIRMed)
		{
			Attachment attachment = null;
			try
			{
				string text7 = SPServer.GetWindowsTempDirectory();
				string fileName;
				do
				{
					text7 += "\\wftemp";
					DirectoryInfo directoryInfo = new DirectoryInfo(text7);
					directoryInfo.Create();
					fileName = text7 + "\\" + file.Name;
					fileInfo = new FileInfo(fileName);
				}
				while (fileInfo.Exists && text7.Length < 248 - "\\wftemp".Length);
				if (!fileInfo.Exists)
				{
					FileStream fileStream = fileInfo.Open(FileMode.Create);
					flag = true;
					byte[] array = file.OpenBinary();
					fileStream.Write(array, 0, array.Length);
					fileStream.Close();
					attachment = new Attachment(fileName);
				}
			}
			catch
			{
			}
			if (attachment != null)
			{
				mailMessage.Attachments.Add(attachment);
			}
		}
		bool useEws = SPMailMessageHelper.IsEwsForWorkflowV3EmailEnabled();
		SPMailMessageHelper.SendMailMessage(web.Site, mailMessage, useEws);
		mailMessage.Dispose();
		if (flag)
		{
			fileInfo.Delete();
		}
	}

	private static string StrListItemTableHtml(SPListItem item)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" {0} width=\"100%\">", SPWorkflowUtility.StrDirectionAttribForListDirection(item.ParentList.Direction));
		bool flag = true;
		foreach (SPField field in item.Fields)
		{
			if (field.Hidden || field.Type == SPFieldType.Guid || field.Type == SPFieldType.Computed || IsExcludedFieldId(field.Id) || item[field.Id] == null)
			{
				continue;
			}
			string text = item[field.Id].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				if (field.Type == SPFieldType.User)
				{
					text = text.Substring(text.IndexOf('#') + 1);
				}
				stringBuilder.Append("<tr style=\"font: 0.8em Arial\">");
				if (flag)
				{
					stringBuilder.Append("<td style=\"border-top: 1px solid #cccccc; border-bottom: 1px solid #cccccc\">");
				}
				else
				{
					stringBuilder.Append("<td style=\"border-bottom: 1px solid #cccccc\">");
				}
				stringBuilder.Append(field.Title);
				stringBuilder.Append("</td>");
				if (flag)
				{
					stringBuilder.Append("<td style=\"background: #ebf4ff; border-top: 1px solid #cccccc; border-bottom: 1px solid #cccccc\">");
				}
				else
				{
					stringBuilder.Append("<td style=\"background: #ebf4ff; border-bottom: 1px solid #cccccc\">");
				}
				stringBuilder.Append(text);
				stringBuilder.Append("</td></tr>");
				flag = false;
			}
		}
		stringBuilder.Append("</table>");
		return stringBuilder.ToString();
	}

	private static bool IsExcludedFieldId(Guid id)
	{
		if (!(id == SPBuiltInFieldId.ContentType) && !(id == SPBuiltInFieldId.AssignedTo) && !(id == SPBuiltInFieldId.Body) && !(id == SPBuiltInFieldId.Created_x0020_Date) && !(id == SPBuiltInFieldId.ID) && !(id == SPBuiltInFieldId.Last_x0020_Modified) && !(id == SPBuiltInFieldId.OffsiteParticipant) && !(id == SPBuiltInFieldId.OffsiteParticipantReason))
		{
			return id == SPBuiltInFieldId.WorkflowLink;
		}
		return true;
	}

	public static bool AlterTask(SPListItem task, Hashtable htData, bool fSynchronous)
	{
		if (task == null)
		{
			throw new ArgumentNullException();
		}
		ULS.SendTraceTag(1878169u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Updating workflow task with id {0} on list {1} in AlterTask()", task.ID, task.ParentList.ID);
		if (htData != null)
		{
			SetWorkflowData(task, htData, ignoreReadOnly: true);
		}
		DateTime now = DateTime.Now;
		task[SPBuiltInFieldId.PendingModTime] = now;
		task.Update();
		if (!fSynchronous)
		{
			return true;
		}
		int num = 200;
		int iD = task.ID;
		SPList parentList = task.ParentList;
		do
		{
			num += 200;
			Thread.Sleep(num);
			try
			{
				task = parentList.GetItemById(iD);
			}
			catch (ArgumentException)
			{
				task = null;
				break;
			}
		}
		while ((int)task[SPBuiltInFieldId.WorkflowVersion] > 1 && num < 3400);
		bool result = task == null;
		object obj = task?[SPBuiltInFieldId.PendingModTime];
		if (obj != null)
		{
			DateTime dateTime = (DateTime)obj;
			result = now.Date == dateTime.Date && now.Hour == dateTime.Hour && now.Minute == dateTime.Minute && now.Second == dateTime.Second;
		}
		return result;
	}

	internal static void SetWorkflowData(SPListItem task, Hashtable newValues, bool ignoreReadOnly)
	{
		object obj = task[SPBuiltInFieldId.ContentTypeId];
		if (!((!(obj is string id)) ? ((SPContentTypeId)obj) : new SPContentTypeId(id)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
		{
			throw new NotSupportedException();
		}
		Hashtable extendedPropertiesAsHashtable = GetExtendedPropertiesAsHashtable(task);
		foreach (DictionaryEntry newValue in newValues)
		{
			extendedPropertiesAsHashtable[newValue.Key] = newValue.Value;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		foreach (DictionaryEntry item in extendedPropertiesAsHashtable)
		{
			object obj2 = item.Key;
			SPField sPField = ((obj2 is string) ? task.Fields.GetField((string)obj2, bThrowException: false) : ((obj2 is Guid) ? task.Fields.GetFieldById((Guid)obj2, bThrowException: false) : null));
			if (sPField == null && obj2 is string && ((string)obj2).StartsWith("FieldName_"))
			{
				sPField = task.Fields.TryGetFieldByStaticName((string)obj2);
				if (sPField != null)
				{
					obj2 = sPField.Id;
				}
			}
			if (sPField != null)
			{
				if (!ignoreReadOnly || !sPField.ReadOnlyField)
				{
					if (obj2 is string)
					{
						task[(string)obj2] = item.Value;
					}
					else
					{
						task[(Guid)obj2] = item.Value;
					}
				}
			}
			else if (item.Value != null)
			{
				if (!obj2.ToString().StartsWith("ows_"))
				{
					stringBuilder.Append("ows_");
				}
				stringBuilder.Append(obj2.ToString());
				stringBuilder.Append("='");
				stringBuilder.Append(SPEncode.HtmlEncode(item.Value.ToString()));
				stringBuilder.Append("' ");
			}
		}
		task[SPBuiltInFieldId.ExtendedProperties] = stringBuilder.ToString();
	}

	public static Hashtable GetExtendedPropertiesAsHashtable(SPListItem task)
	{
		if (task == null)
		{
			throw new ArgumentNullException();
		}
		Hashtable hashtable = new Hashtable();
		string text = (string)task[SPBuiltInFieldId.ExtendedProperties];
		if (!string.IsNullOrEmpty(text))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Root " + text + " />"));
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.HasAttributes)
			{
				while (xmlTextReader.MoveToNextAttribute())
				{
					string name = xmlTextReader.Name;
					name = name.Substring(4);
					hashtable[name] = xmlTextReader.Value;
				}
			}
		}
		return hashtable;
	}

	public static string GetWorkflowData(SPListItem task)
	{
		if (task == null)
		{
			throw new ArgumentNullException();
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
		dictionary["ows_TaskListId"] = task.ParentList.ID.ToString(null, CultureInfo.InvariantCulture);
		dictionary["ows_EditFormURL"] = GetEditFormUrlForTask(task);
		dictionary["ows_WorkflowFormURL"] = GetWorkflowFormUrlForTask(task);
		dictionary["ows_FormData"] = SPEncode.HtmlEncode(GetWorkflowFormDataForTask(task));
		SPChunkedStringBuffer strXml = new SPChunkedStringBuffer();
		XmlHelperFlags flags = XmlHelperFlags.AddNameSpace | XmlHelperFlags.AllowRichText | XmlHelperFlags.Workflow;
		task.ListItems.XmlHelperCore(ref strXml, task.Index, null, dictionary, null, flags);
		return strXml.ToString();
	}

	internal static string GetEditFormUrlForTask(SPListItem task)
	{
		if (!string.IsNullOrEmpty(task.ContentType.EditFormUrl))
		{
			return task.ContentType.EditFormUrl;
		}
		return task.ParentList.EditFormUrl;
	}

	internal static string GetWorkflowFormUrlForTask(SPListItem task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		string result = string.Empty;
		if (task.ContentType.XmlDocuments.Contains(s_strWorkflowFormUrlNamespaces))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(task.ContentType.XmlDocuments[s_strWorkflowFormUrlNamespaces])))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wf", s_strWorkflowFormUrlNamespaces);
			XmlNode xmlNode = xmlDocument.SelectSingleNode("/wf:WorkflowForm", xmlNamespaceManager);
			if (xmlNode != null)
			{
				result = xmlNode.InnerText;
			}
		}
		return result;
	}

	internal static string GetWorkflowFormDataForTask(SPListItem task)
	{
		if (task == null)
		{
			throw new ArgumentNullException("task");
		}
		string result = string.Empty;
		if (task.ContentType.XmlDocuments.Contains(s_strWorkflowFormDataNamespaces))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(task.ContentType.XmlDocuments[s_strWorkflowFormDataNamespaces])))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("wfd", s_strWorkflowFormDataNamespaces);
			if (xmlDocument.SelectSingleNode("/wfd:WorkflowFormData", xmlNamespaceManager) is XmlElement xmlElement)
			{
				XmlNodeList xmlNodeList = xmlElement.SelectNodes(".//wfd:*", xmlNamespaceManager);
				foreach (XmlNode item in xmlNodeList)
				{
					if (item is XmlElement xmlElement2)
					{
						xmlElement2.SetAttribute("xmlns", "");
					}
				}
				result = xmlElement.InnerXml;
			}
		}
		return result;
	}
}
