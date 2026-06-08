using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class WrkTaskIPPage : ListPage
{
	protected XmlFormView XmlFormControl;

	protected string m_workflowName;

	protected string m_taskName;

	protected string m_formData;

	protected bool m_isSubmitted;

	protected bool m_isCustomXsn;

	protected SPListItem m_task;

	protected string m_pageDescription;

	private string m_submitButton;

	private static string s_strWorkflowFormUrlNamespaces = "http://schemas.microsoft.com/sharepoint/v4/workflow/forms";

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		XmlFormControl.Initialize += XmlFormControl_Initialize;
		XmlFormControl.SubmitToHost += XmlFormControl_OnSubmitToHost;
		XmlFormControl.Close += XmlFormControl_OnClose;
	}

	protected override void OnLoad(EventArgs ea)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		base.OnLoad(ea);
		XmlFormControl.ShowHeader = false;
		XmlFormControl.ShowFooter = false;
		m_task = base.List.GetItemById(Convert.ToInt32(((Page)(object)this).Request.Params["ID"], CultureInfo.InvariantCulture));
		((SPSecurableObject)m_task).CheckPermissions((SPBasePermissions)4);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_task;
		int num = (int)m_task[SPBuiltInFieldId.TaskType];
		Guid guid = new Guid((string)m_task[SPBuiltInFieldId.WorkflowInstanceID]);
		SPWorkflow val = new SPWorkflow(Web, guid);
		SPWorkflowAssociation parentAssociation = val.ParentAssociation;
		SPWorkflowTemplate baseTemplate = parentAssociation.BaseTemplate;
		m_workflowName = parentAssociation.Name;
		m_taskName = (string)m_task[SPBuiltInFieldId.Title];
		m_formData = (string)m_task[SPBuiltInFieldId.FormData];
		Guid listId = val.ListId;
		if (!object.Equals(listId, Guid.Empty))
		{
			SPList val2 = null;
			try
			{
				val2 = val.ParentList;
			}
			catch
			{
				throw new SPException(GetLocString("WrkTask_MissingListError"));
			}
			if (val2 == null)
			{
				throw new SPException(GetLocString("WrkTask_MissingListError"));
			}
			if (!val.VisibleParentItem)
			{
				throw new SPException(GetLocString("WrkTask_MissingParentItemError"));
			}
			bool flag = (int)val2.BaseType == 1;
			SPListItem parentItem = val.ParentItem;
			string text = ListPage.SimpleNameFromItem(parentItem);
			string text2 = null;
			object obj2 = m_task[SPBuiltInFieldId.WorkflowLink];
			if (obj2 != null)
			{
				string text3 = obj2 as string;
				SPFieldUrlValue val3 = (SPFieldUrlValue)((obj2 is SPFieldUrlValue) ? obj2 : null);
				if (val3 == null && !string.IsNullOrEmpty(text3))
				{
					val3 = new SPFieldUrlValue(text3);
				}
				if (val3 != null)
				{
					text2 = val3.Url.Replace("%2C", ",");
					text = val3.Description;
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = (flag ? (Web.Url + '/' + parentItem.Url) : (Web.Url + '/' + val2.Forms[(PAGETYPE)4].Url + "?ID=" + ((SPItem)parentItem).ID.ToString(CultureInfo.InvariantCulture)));
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text2, true)));
			if (flag)
			{
				stringBuilder.Append("\" onclick=\"DispDocItemEx(this, 'FALSE', 'FALSE', 'FALSE', ");
				if (((SPSecurableObject)parentItem).DoesUserHavePermissions((SPBasePermissions)68719476736L))
				{
					stringBuilder.Append("'SharePoint.OpenDocuments.3');");
				}
				else
				{
					stringBuilder.Append("'');");
				}
			}
			else
			{
				stringBuilder.Append("\" target=\"_blank\" title=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, GetLocString("MultiPages_LinkInNewWindow"), new object[1] { text })));
			}
			stringBuilder.Append("\">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
			stringBuilder.Append("</a>");
			m_pageDescription = string.Format(CultureInfo.CurrentCulture, GetLocString("WrkTask_PageDescription"), new object[1] { stringBuilder.ToString() });
		}
		string text4 = m_task.ContentType.XmlDocuments[s_strWorkflowFormUrlNamespaces];
		string text5 = null;
		if (!string.IsNullOrEmpty(text4))
		{
			StringReader stringReader = null;
			try
			{
				stringReader = new StringReader(text4);
				using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				stringReader = null;
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				bool flag2 = false;
				xmlTextReader.MoveToContent();
				while (!flag2)
				{
					string localName = xmlTextReader.LocalName;
					string text6 = xmlTextReader.ReadInnerXml();
					string text7;
					if ((text7 = localName) != null && text7 == "WorkflowForm")
					{
						if (text5 == null)
						{
							text5 = text6;
						}
					}
					else
					{
						flag2 = true;
					}
				}
			}
			finally
			{
				if (stringReader != null)
				{
					stringReader.Close();
					stringReader = null;
				}
			}
		}
		if (!string.IsNullOrEmpty(text5) && text5.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			m_isCustomXsn = true;
		}
		if (m_isCustomXsn)
		{
			XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text5);
			if (num == 2)
			{
				XmlFormControl.DefaultView = "ChangeView";
			}
		}
		else
		{
			string text8 = (string)baseTemplate["Task" + num.ToString(CultureInfo.InvariantCulture) + "_FormURN"];
			if (string.IsNullOrEmpty(text8))
			{
				throw new SPException(GetLocString("MultiPages_NoFormURNError"));
			}
			XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text8, Web);
		}
		XmlFormControl.DataConnectionBaseUrl = new Uri(Web.Url);
		m_isSubmitted = false;
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	protected void XmlFormControl_Initialize(object sender, InitializeEventArgs ea)
	{
		if ((bool)m_task[SPBuiltInFieldId.Completed] && m_isCustomXsn)
		{
			XmlFormControl.PrintWindow = true;
			XmlFormControl.DisableOnInitCalculations();
		}
		if (m_isCustomXsn)
		{
			Microsoft.Office.Workflow.FormUtil.PopulateInfoPathXml(m_task, IPPage.GetDataFieldsNode(XmlFormControl.XmlForm.DataSources[""]));
		}
		else
		{
			if (m_formData != null)
			{
				IPPage.PopulateDataObject(XmlFormControl.XmlForm.DataSources[""], m_formData);
			}
			string workflowData = SPWorkflowTask.GetWorkflowData(m_task);
			if (!string.IsNullOrEmpty(workflowData))
			{
				DataSource val = IPPage.FindDataObject(XmlFormControl.XmlForm.DataSources, "ItemMetadata");
				if (val != null)
				{
					IPPage.PopulateDataObject(XmlFormControl.XmlForm.DataSources["ItemMetadata"], workflowData);
				}
			}
		}
		DataSource val2 = IPPage.FindDataObject(XmlFormControl.XmlForm.DataSources, "Context");
		if (val2 != null)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("isRunAtServer", "true"));
			list.Add(new KeyValuePair<string, string>("siteUrl", Web.Url));
			IPPage.PopulateDataObject(val2, "Context", list);
		}
	}

	protected void XmlFormControl_OnSubmitToHost(object sender, SubmitToHostEventArgs e)
	{
		XPathNavigator xPathNavigator = XmlFormControl.XmlForm.DataSources[""].CreateNavigator();
		xPathNavigator.MoveToChild(XPathNodeType.Element);
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		m_formData = Microsoft.Office.Workflow.FormUtil.NormalizeDateTime(context, xPathNavigator.OuterXml);
		if (e != null)
		{
			m_submitButton = e.AdapterName;
		}
		m_isSubmitted = true;
	}

	protected void XmlFormControl_OnClose(object sender, EventArgs e)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		if (!m_isSubmitted)
		{
			SPUtility.Redirect(base.List.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		if ((bool)m_task[SPBuiltInFieldId.Completed] && m_isCustomXsn)
		{
			SPUtility.Redirect(base.List.DefaultViewUrl, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		Hashtable hashtable = ((!m_isCustomXsn) ? XmlUtil.XmlToHashtable2(m_formData) : XmlUtil.XsnXmlToHashtable(m_formData));
		Microsoft.Office.Workflow.FormUtil.ConvertToWSSTypes(m_task, hashtable);
		if (m_isCustomXsn)
		{
			hashtable["TaskStatus"] = m_submitButton;
		}
		string text = null;
		if (!SPUtility.DetermineRedirectUrl(base.List.DefaultViewUrl, (SPRedirectFlags)80, ((Control)(object)this).Context, (string)null, ref text))
		{
			text = base.List.DefaultViewUrl;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.LeadingHTML = GetLocString("WrkTask_PreGears");
			val.TrailingHTML = string.Format(CultureInfo.CurrentCulture, GetLocString("WrkTask_PostGears"), new object[1] { text });
			val.Begin();
			if (!SPWorkflowTask.AlterTask(m_task, hashtable, true))
			{
				SPUtility.TransferToErrorPage(GetLocString("WrkTask_RollbackMessage") + "\n\n{0}", SPResource.GetString("WorkflowTaskRollbackPageLinkText", new object[0]), text);
			}
			if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
			{
				((LayoutsPageBase)this).SendResponseForPopUI();
			}
			else
			{
				val.End(text, (SPRedirectFlags)1, ((Control)(object)this).Context, (string)null);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
