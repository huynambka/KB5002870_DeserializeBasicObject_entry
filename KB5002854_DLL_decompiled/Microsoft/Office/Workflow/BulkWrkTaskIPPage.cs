using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.XPath;
using Microsoft.Office.InfoPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BulkWrkTaskIPPage : ListPage
{
	protected string m_strBulkModeName;

	protected XmlFormView m_XmlFormControl;

	protected string m_strFormData;

	protected bool m_fIsSubmitted;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_XmlFormControl.Initialize += XmlFormControl_Initialize;
		m_XmlFormControl.SubmitToHost += XmlFormControl_OnSubmitToHost;
		m_XmlFormControl.Close += XmlFormControl_OnClose;
	}

	protected override void OnLoad(EventArgs ea)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(ea);
		((SPSecurableObject)base.List).CheckPermissions((SPBasePermissions)4);
		m_XmlFormControl.ShowHeader = false;
		m_XmlFormControl.ShowFooter = false;
		if (!((Page)(object)this).IsPostBack)
		{
			Guid guid = new Guid(((Page)(object)this).Request.QueryString["WorkflowTemplateId"]);
			int num = int.Parse(((Page)(object)this).Request.QueryString["TaskType"], CultureInfo.InvariantCulture);
			SPWorkflowTemplate val = Web.WorkflowTemplates[guid];
			if (val == null)
			{
				throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("dlc", "BulkWrkTaskIP_TaskNotBulkActionable"));
			}
			m_strBulkModeName = (string)val["Task" + num.ToString(CultureInfo.InvariantCulture) + "_BulkActionableFormName"];
			string text = (string)val["Task" + num.ToString(CultureInfo.InvariantCulture) + "_FormURN"];
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("dlc", "BulkWrkTaskIP_TaskNotBulkActionable"));
			}
			if (text.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
			{
				m_XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
			}
			else
			{
				m_XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text, Web);
			}
			m_XmlFormControl.DataConnectionBaseUrl = new Uri(Web.Url);
		}
		m_fIsSubmitted = false;
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	protected void XmlFormControl_Initialize(object sender, InitializeEventArgs ea)
	{
		Guid guid = new Guid(((Page)(object)this).Request.QueryString["UniqueTaskId"]);
		string empty = string.Empty;
		try
		{
			SPListItem val = base.List.Items[guid];
			empty = SPWorkflowTask.GetWorkflowData(val);
		}
		catch
		{
			empty = string.Empty;
		}
		if (!string.IsNullOrEmpty(empty))
		{
			IPPage.PopulateDataObject(m_XmlFormControl.XmlForm.DataSources["ItemMetadata"], empty);
		}
		DataSource val2 = IPPage.FindDataObject(m_XmlFormControl.XmlForm.DataSources, "Context");
		if (val2 != null)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("isRunAtServer", "true"));
			list.Add(new KeyValuePair<string, string>("isBulkMode", "true"));
			IPPage.PopulateDataObject(val2, "Context", list);
		}
	}

	protected void XmlFormControl_OnSubmitToHost(object sender, SubmitToHostEventArgs e)
	{
		XPathNavigator xPathNavigator = m_XmlFormControl.XmlForm.DataSources[""].CreateNavigator();
		xPathNavigator.MoveToChild(XPathNodeType.Element);
		m_strFormData = xPathNavigator.OuterXml;
		m_fIsSubmitted = true;
	}

	protected void XmlFormControl_OnClose(object sender, EventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		if (!m_fIsSubmitted)
		{
			return;
		}
		SPUser user = Web.CurrentUser;
		BulkWorkflowWorkItem bwwi = new BulkWorkflowWorkItem(m_strFormData, ((Page)(object)this).Request.QueryString, new Guid(((Page)(object)this).Request.QueryString["WorkflowTemplateId"]), int.Parse(((Page)(object)this).Request.QueryString["TaskType"], CultureInfo.InvariantCulture));
		bwwi.UsersToNotify = user.Email;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			SPSite val = new SPSite(Web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(Web.ID);
				try
				{
					bwwi.Add(val2, DateTime.UtcNow, base.List.ID, 1, fRememberWebId: true, Guid.Empty, Guid.Empty, ((SPMember)user).ID);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		string text = SPHttpUtility.UrlPathDecode(((Page)(object)this).Request.QueryString["Source"], true);
		string text2 = Web.Url.TrimEnd('/');
		if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(text2.Length);
		}
		SPUtility.TransferToSuccessPage(GetLocString("BulkWrkTaskIP_Success"), text, (string)null, (string)null);
	}
}
