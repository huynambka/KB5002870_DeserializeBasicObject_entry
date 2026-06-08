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

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002521 RID: 9505
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPWorkflowTask : SPListItem
	{
		// Token: 0x06017550 RID: 95568 RVA: 0x008E8B8E File Offset: 0x008E6D8E
		internal SPWorkflowTask(SPWorkflowInternalTaskCollection tasks, int iIndex)
			: base(tasks, iIndex)
		{
		}

		// Token: 0x17006F89 RID: 28553
		// (get) Token: 0x06017551 RID: 95569 RVA: 0x008E8B98 File Offset: 0x008E6D98
		[SubsetCallableForceNewKeyword]
		public new string Xml
		{
			get
			{
				if (base.Index == -1)
				{
					return null;
				}
				SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
				XmlHelperFlags xmlHelperFlags = XmlHelperFlags.AddNameSpace | XmlHelperFlags.AllProperties | XmlHelperFlags.AllowRichText;
				base.ListItems.XmlHelper(ref spchunkedStringBuffer, base.Index, null, xmlHelperFlags);
				return spchunkedStringBuffer.ToString();
			}
		}

		// Token: 0x17006F8A RID: 28554
		// (get) Token: 0x06017552 RID: 95570 RVA: 0x008E8BD4 File Offset: 0x008E6DD4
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

		// Token: 0x06017553 RID: 95571 RVA: 0x008E8C08 File Offset: 0x008E6E08
		internal static void SendOffsiteMail(SPListItem item)
		{
			using (WorkflowTaskUpdateMailUtil workflowTaskUpdateMailUtil = new WorkflowTaskUpdateMailUtil(item))
			{
				object obj = item[SPBuiltInFieldId.ContentTypeId];
				string text = obj as string;
				SPContentTypeId spcontentTypeId;
				if (text != null)
				{
					spcontentTypeId = new SPContentTypeId(text);
				}
				else
				{
					spcontentTypeId = (SPContentTypeId)obj;
				}
				if (!spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
				{
					throw new SPException(SPResource.GetString("SendMailOnNonWorkflowTask", new object[0]));
				}
				SPWeb web = item.Web;
				string text2 = item[SPBuiltInFieldId.AssignedTo].ToString();
				int num = Convert.ToInt32(text2.Substring(0, text2.IndexOf(';')), CultureInfo.InvariantCulture);
				SPUser byID = web.SiteUsers.GetByID(num);
				MailMessage mailMessage = new MailMessage(byID.Email, (string)item[SPBuiltInFieldId.OffsiteParticipant]);
				string text3 = (string)item[SPBuiltInFieldId.Title];
				string @string = SPResource.GetString("WorkflowTaskOffsiteSuffix", new object[0]);
				if (text3.EndsWith(@string))
				{
					text3 = text3.Substring(0, text3.Length - @string.Length);
				}
				mailMessage.Subject = item.ParentList.Title + " - " + text3;
				string text4 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowTaskEmailTitleAssign", new object[0]), new object[] { byID.Name, workflowTaskUpdateMailUtil.StrToday }));
				string text5 = workflowTaskUpdateMailUtil.StrFormattedDueDateForEmail();
				string text6 = workflowTaskUpdateMailUtil.StrItemLink();
				string text7 = string.Concat(new string[] { text4, "<br>", text5, "<br>", text6 });
				Guid guid = new Guid((string)item[SPBuiltInFieldId.WorkflowInstanceID]);
				SPWorkflow spworkflow = new SPWorkflow(web, guid);
				SPList splist = web.Lists[spworkflow.ListId];
				SPListItem itemById = splist.GetItemById(spworkflow.ItemId);
				SPFile file = itemById.File;
				string text8;
				string text9;
				if (file == null)
				{
					text8 = "WorkflowTaskEmailInstructionsItemToOffsite";
					text9 = "<br>" + SPWorkflowTask.StrListItemTableHtml(item);
				}
				else if (file.IsIRMed)
				{
					text8 = "WorkflowTaskEmailInstructionsIRMDocumentToOffsite";
					text9 = null;
				}
				else
				{
					text8 = "WorkflowTaskEmailInstructionsDocumentToOffsite";
					text9 = null;
				}
				string text10 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPResource.GetString(text8, new object[0]), new object[] { byID.Name }));
				string text11 = (string)item[SPBuiltInFieldId.Body];
				mailMessage.Body = SPWorkflowUtility.StrFormattedEmailBody(item.ParentList.Direction, text7, text11, text10, text9);
				mailMessage.IsBodyHtml = true;
				FileInfo fileInfo = null;
				bool flag = false;
				if (file != null && !file.IsIRMed)
				{
					global::System.Net.Mail.Attachment attachment = null;
					try
					{
						string text12 = SPServer.GetWindowsTempDirectory();
						string text13;
						do
						{
							text12 += "\\wftemp";
							DirectoryInfo directoryInfo = new DirectoryInfo(text12);
							directoryInfo.Create();
							text13 = text12 + "\\" + file.Name;
							fileInfo = new FileInfo(text13);
						}
						while (fileInfo.Exists && text12.Length < 248 - "\\wftemp".Length);
						if (!fileInfo.Exists)
						{
							FileStream fileStream = fileInfo.Open(FileMode.Create);
							flag = true;
							byte[] array = file.OpenBinary();
							fileStream.Write(array, 0, array.Length);
							fileStream.Close();
							attachment = new global::System.Net.Mail.Attachment(text13);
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
				bool flag2 = SPMailMessageHelper.IsEwsForWorkflowV3EmailEnabled();
				SPMailMessageHelper.SendMailMessage(web.Site, mailMessage, flag2);
				mailMessage.Dispose();
				if (flag)
				{
					fileInfo.Delete();
				}
			}
		}

		// Token: 0x06017554 RID: 95572 RVA: 0x008E8FF0 File Offset: 0x008E71F0
		private static string StrListItemTableHtml(SPListItem item)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table border=\"0\" cellspacing=\"0\" {0} width=\"100%\">", SPWorkflowUtility.StrDirectionAttribForListDirection(item.ParentList.Direction));
			bool flag = true;
			foreach (object obj in item.Fields)
			{
				SPField spfield = (SPField)obj;
				if (!spfield.Hidden && spfield.Type != SPFieldType.Guid && spfield.Type != SPFieldType.Computed && !SPWorkflowTask.IsExcludedFieldId(spfield.Id) && item[spfield.Id] != null)
				{
					string text = item[spfield.Id].ToString();
					if (!string.IsNullOrEmpty(text))
					{
						if (spfield.Type == SPFieldType.User)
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
						stringBuilder.Append(spfield.Title);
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
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x06017555 RID: 95573 RVA: 0x008E9184 File Offset: 0x008E7384
		private static bool IsExcludedFieldId(Guid id)
		{
			return id == SPBuiltInFieldId.ContentType || id == SPBuiltInFieldId.AssignedTo || id == SPBuiltInFieldId.Body || id == SPBuiltInFieldId.Created_x0020_Date || id == SPBuiltInFieldId.ID || id == SPBuiltInFieldId.Last_x0020_Modified || id == SPBuiltInFieldId.OffsiteParticipant || id == SPBuiltInFieldId.OffsiteParticipantReason || id == SPBuiltInFieldId.WorkflowLink;
		}

		// Token: 0x06017556 RID: 95574 RVA: 0x008E9208 File Offset: 0x008E7408
		public static bool AlterTask(SPListItem task, Hashtable htData, bool fSynchronous)
		{
			if (task == null)
			{
				throw new ArgumentNullException();
			}
			ULS.SendTraceTag(1878169U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Updating workflow task with id {0} on list {1} in AlterTask()", new object[]
			{
				task.ID,
				task.ParentList.ID
			});
			if (htData != null)
			{
				SPWorkflowTask.SetWorkflowData(task, htData, true);
			}
			DateTime now = DateTime.Now;
			task[SPBuiltInFieldId.PendingModTime] = now;
			task.Update();
			if (!fSynchronous)
			{
				return true;
			}
			int num = 200;
			int id = task.ID;
			SPList parentList = task.ParentList;
			do
			{
				num += 200;
				Thread.Sleep(num);
				try
				{
					task = parentList.GetItemById(id);
				}
				catch (ArgumentException)
				{
					task = null;
					break;
				}
			}
			while ((int)task[SPBuiltInFieldId.WorkflowVersion] > 1 && num < 3400);
			bool flag = task == null;
			object obj = ((task == null) ? null : task[SPBuiltInFieldId.PendingModTime]);
			if (obj != null)
			{
				DateTime dateTime = (DateTime)obj;
				flag = now.Date == dateTime.Date && now.Hour == dateTime.Hour && now.Minute == dateTime.Minute && now.Second == dateTime.Second;
			}
			return flag;
		}

		// Token: 0x06017557 RID: 95575 RVA: 0x008E9360 File Offset: 0x008E7560
		internal static void SetWorkflowData(SPListItem task, Hashtable newValues, bool ignoreReadOnly)
		{
			object obj = task[SPBuiltInFieldId.ContentTypeId];
			string text = obj as string;
			SPContentTypeId spcontentTypeId;
			if (text != null)
			{
				spcontentTypeId = new SPContentTypeId(text);
			}
			else
			{
				spcontentTypeId = (SPContentTypeId)obj;
			}
			if (!spcontentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new NotSupportedException();
			}
			Hashtable extendedPropertiesAsHashtable = SPWorkflowTask.GetExtendedPropertiesAsHashtable(task);
			foreach (object obj2 in newValues)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				extendedPropertiesAsHashtable[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			foreach (object obj3 in extendedPropertiesAsHashtable)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj3;
				object obj4 = dictionaryEntry2.Key;
				SPField spfield = ((obj4 is string) ? task.Fields.GetField((string)obj4, false) : ((obj4 is Guid) ? task.Fields.GetFieldById((Guid)obj4, false) : null));
				if (spfield == null && obj4 is string && ((string)obj4).StartsWith("FieldName_"))
				{
					spfield = task.Fields.TryGetFieldByStaticName((string)obj4);
					if (spfield != null)
					{
						obj4 = spfield.Id;
					}
				}
				if (spfield != null)
				{
					if (!ignoreReadOnly || !spfield.ReadOnlyField)
					{
						if (obj4 is string)
						{
							task[(string)obj4] = dictionaryEntry2.Value;
						}
						else
						{
							task[(Guid)obj4] = dictionaryEntry2.Value;
						}
					}
				}
				else if (dictionaryEntry2.Value != null)
				{
					if (!obj4.ToString().StartsWith("ows_"))
					{
						stringBuilder.Append("ows_");
					}
					stringBuilder.Append(obj4.ToString());
					stringBuilder.Append("='");
					stringBuilder.Append(SPEncode.HtmlEncode(dictionaryEntry2.Value.ToString()));
					stringBuilder.Append("' ");
				}
			}
			task[SPBuiltInFieldId.ExtendedProperties] = stringBuilder.ToString();
		}

		// Token: 0x06017558 RID: 95576 RVA: 0x008E95D0 File Offset: 0x008E77D0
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
						string text2 = xmlTextReader.Name;
						text2 = text2.Substring(4);
						hashtable[text2] = xmlTextReader.Value;
					}
				}
			}
			return hashtable;
		}

		// Token: 0x06017559 RID: 95577 RVA: 0x008E9660 File Offset: 0x008E7860
		public static string GetWorkflowData(SPListItem task)
		{
			if (task == null)
			{
				throw new ArgumentNullException();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
			dictionary["ows_TaskListId"] = task.ParentList.ID.ToString(null, CultureInfo.InvariantCulture);
			dictionary["ows_EditFormURL"] = SPWorkflowTask.GetEditFormUrlForTask(task);
			dictionary["ows_WorkflowFormURL"] = SPWorkflowTask.GetWorkflowFormUrlForTask(task);
			dictionary["ows_FormData"] = SPEncode.HtmlEncode(SPWorkflowTask.GetWorkflowFormDataForTask(task));
			SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
			XmlHelperFlags xmlHelperFlags = XmlHelperFlags.AddNameSpace | XmlHelperFlags.AllowRichText | XmlHelperFlags.Workflow;
			task.ListItems.XmlHelperCore(ref spchunkedStringBuffer, task.Index, null, dictionary, null, xmlHelperFlags);
			return spchunkedStringBuffer.ToString();
		}

		// Token: 0x0601755A RID: 95578 RVA: 0x008E9702 File Offset: 0x008E7902
		internal static string GetEditFormUrlForTask(SPListItem task)
		{
			if (!string.IsNullOrEmpty(task.ContentType.EditFormUrl))
			{
				return task.ContentType.EditFormUrl;
			}
			return task.ParentList.EditFormUrl;
		}

		// Token: 0x0601755B RID: 95579 RVA: 0x008E9730 File Offset: 0x008E7930
		internal static string GetWorkflowFormUrlForTask(SPListItem task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			string text = string.Empty;
			if (task.ContentType.XmlDocuments.Contains(SPWorkflowTask.s_strWorkflowFormUrlNamespaces))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(task.ContentType.XmlDocuments[SPWorkflowTask.s_strWorkflowFormUrlNamespaces])))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("wf", SPWorkflowTask.s_strWorkflowFormUrlNamespaces);
				XmlNode xmlNode = xmlDocument.SelectSingleNode("/wf:WorkflowForm", xmlNamespaceManager);
				if (xmlNode != null)
				{
					text = xmlNode.InnerText;
				}
			}
			return text;
		}

		// Token: 0x0601755C RID: 95580 RVA: 0x008E97F0 File Offset: 0x008E79F0
		internal static string GetWorkflowFormDataForTask(SPListItem task)
		{
			if (task == null)
			{
				throw new ArgumentNullException("task");
			}
			string text = string.Empty;
			if (task.ContentType.XmlDocuments.Contains(SPWorkflowTask.s_strWorkflowFormDataNamespaces))
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(task.ContentType.XmlDocuments[SPWorkflowTask.s_strWorkflowFormDataNamespaces])))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("wfd", SPWorkflowTask.s_strWorkflowFormDataNamespaces);
				XmlElement xmlElement = xmlDocument.SelectSingleNode("/wfd:WorkflowFormData", xmlNamespaceManager) as XmlElement;
				if (xmlElement != null)
				{
					XmlNodeList xmlNodeList = xmlElement.SelectNodes(".//wfd:*", xmlNamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement2 = xmlNode as XmlElement;
						if (xmlElement2 != null)
						{
							xmlElement2.SetAttribute("xmlns", "");
						}
					}
					text = xmlElement.InnerXml;
				}
			}
			return text;
		}

		// Token: 0x0400F14D RID: 61773
		private static string s_strWorkflowFormUrlNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

		// Token: 0x0400F14E RID: 61774
		private static string s_strWorkflowFormDataNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/formdata";
	}
}
