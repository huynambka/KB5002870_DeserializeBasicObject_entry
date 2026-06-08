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
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ModWrkflIPPage : LayoutsPageBase
{
	protected XmlFormView XmlFormControl;

	protected string m_workflowName;

	protected SPListItem m_listItem;

	protected string m_formData;

	protected bool m_isSubmitted;

	private SPWorkflow m_workflow;

	protected Guid m_workflowId;

	protected Guid m_modificationId;

	protected SPWorkflowModification m_modification;

	private SPList List;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		XmlFormControl.Initialize += XmlFormControl_Initialize;
		XmlFormControl.SubmitToHost += XmlFormControl_OnSubmitToHost;
		XmlFormControl.Close += XmlFormControl_OnClose;
	}

	protected override void OnLoad(EventArgs ea)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(ea);
		XmlFormControl.ShowHeader = false;
		XmlFormControl.ShowFooter = false;
		List = SPContext.Current.List;
		m_workflowId = new Guid(((Page)this).Request.Params["WorkflowInstanceID"]);
		m_modificationId = new Guid(((Page)this).Request.Params["ModificationID"]);
		m_workflow = new SPWorkflow(((UnsecuredLayoutsPageBase)this).Web, m_workflowId);
		SPWorkflowTemplate baseTemplate = m_workflow.ParentAssociation.BaseTemplate;
		m_modification = m_workflow.Modifications[m_modificationId];
		m_workflowName = m_workflow.ParentAssociation.Name;
		m_listItem = m_workflow.ParentItem;
		if (m_listItem != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_listItem;
		}
		string text = (string)baseTemplate["Modification_Format"];
		if (m_modification == null)
		{
			throw new SPException(GetLocString("ModWrkfl_WorkflowBadState"));
		}
		m_formData = m_modification.ContextData;
		if (m_workflow.Author != ((SPMember)m_workflow.ParentWeb.CurrentUser).ID)
		{
			if (m_workflow.ParentList != null)
			{
				((SPSecurableObject)m_workflow.ParentList).CheckPermissions((SPBasePermissions)2048);
			}
			else
			{
				((SPSecurableObject)m_workflow.ParentWeb).CheckPermissions((SPBasePermissions)1073741824);
			}
		}
		string text2 = (string)baseTemplate[string.Concat("Modification_", m_modification.TypeId, "_FormURN")];
		if (string.IsNullOrEmpty(text2))
		{
			throw new SPException(GetLocString("MultiPages_NoFormURNError"));
		}
		XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text2, ((UnsecuredLayoutsPageBase)this).Web);
		if (!string.IsNullOrEmpty(text))
		{
			m_formData = string.Format(CultureInfo.InvariantCulture, text, new object[1] { m_formData });
		}
		XmlFormControl.DataConnectionBaseUrl = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
		m_isSubmitted = false;
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	protected void XmlFormControl_Initialize(object sender, InitializeEventArgs ea)
	{
		if (m_formData != null)
		{
			IPPage.PopulateDataObject(XmlFormControl.XmlForm.DataSources[""], m_formData);
		}
		DataSource val = IPPage.FindDataObject(XmlFormControl.XmlForm.DataSources, "Context");
		if (val != null)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("isRunAtServer", "true"));
			IPPage.PopulateDataObject(val, "Context", list);
		}
	}

	protected void XmlFormControl_OnSubmitToHost(object sender, SubmitToHostEventArgs e)
	{
		XPathNavigator xPathNavigator = XmlFormControl.XmlForm.DataSources[""].CreateNavigator();
		xPathNavigator.MoveToChild(XPathNodeType.Element);
		SPContext context = SPContext.GetContext(((Control)(object)this).Context);
		m_formData = Microsoft.Office.Workflow.FormUtil.NormalizeDateTime(context, xPathNavigator.OuterXml);
		m_isSubmitted = true;
	}

	protected void XmlFormControl_OnClose(object sender, EventArgs e)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		string text = ((List != null) ? List.DefaultViewUrl : ((UnsecuredLayoutsPageBase)this).Web.Url);
		if (!m_isSubmitted)
		{
			SPUtility.Redirect(text, (SPRedirectFlags)16, ((Control)(object)this).Context);
		}
		string text2 = null;
		if (!SPUtility.DetermineRedirectUrl(text, (SPRedirectFlags)80, ((Control)(object)this).Context, (string)null, ref text2))
		{
			text2 = text;
		}
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.LeadingHTML = GetLocString("ModWrkfl_PreGears");
			val.Begin();
			((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.ModifyWorkflow(m_workflow, m_modification, m_formData);
			val.End(text2, (SPRedirectFlags)1, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected string GetLocString(string strName)
	{
		return (string)((TemplateControl)this).GetGlobalResourceObject("dlc", strName);
	}
}
