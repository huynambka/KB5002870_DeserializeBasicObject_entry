using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml.XPath;
using Microsoft.Office.InfoPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WorkflowServices;
using Microsoft.SharePoint.WorkflowUtil;

namespace Microsoft.Office.Workflow;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class CstWrkflIPPage : WrkAssocPage
{
	protected XmlFormView XmlFormControl;

	protected bool m_provideAllFields;

	protected bool m_isSubmitted;

	protected bool m_isAutogenForm;

	protected bool m_disableCalculationsOnInit;

	protected bool m_isWorkflowOnSharePoint;

	protected WorkflowServicesManager m_workflowManager;

	protected WorkflowDefinition m_workflowDefinition;

	protected WorkflowSubscription m_workflowSubscription;

	protected IDictionary<string, string> m_metadata;

	protected string m_formFields;

	private bool? wf4Enabled = null;

	protected bool Wf4Enabled
	{
		get
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected O, but got Unknown
			if (!wf4Enabled.HasValue)
			{
				if (List == null && m_ct != null)
				{
					wf4Enabled = false;
				}
				else if (List != null && ((SPSecurableObject)List).HasUniqueRoleAssignments && !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					ULS.SendTraceTag(9041697u, ULSCat.msoulscat_DLC_Workflow, ULSTraceLevel.Medium, "Current user doesn't have enough permission to access 2013 workflow. WebId: {0}, UserId: {1}", ((UnsecuredLayoutsPageBase)this).Web.ID, ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID);
					wf4Enabled = false;
				}
				else
				{
					WorkflowServicesManager val = new WorkflowServicesManager(((UnsecuredLayoutsPageBase)this).Web);
					wf4Enabled = val.IsConnected;
				}
			}
			return wf4Enabled.Value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		XmlFormControl.Initialize += XmlFormControl_Initialize;
		XmlFormControl.SubmitToHost += XmlFormControl_OnSubmitToHost;
		XmlFormControl.Close += XmlFormControl_OnClose;
	}

	protected override void OnLoad(EventArgs ea)
	{
		base.OnLoad(ea);
		XmlFormControl.ShowHeader = false;
		XmlFormControl.ShowFooter = false;
		m_isWorkflowOnSharePoint = ((Page)(object)this).Request.Params["WF4"] == null || ((Page)(object)this).Request.Params["WF4"] == "0";
		if (m_isWorkflowOnSharePoint)
		{
			LoadFromWorkflowTemplate(ea);
		}
		else
		{
			LoadFromWorkflowDefinition(ea);
		}
	}

	protected void LoadFromWorkflowTemplate(EventArgs ea)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		AssociationOnLoad(ea);
		if (m_assocTemplate == null)
		{
			m_workflowManager = new WorkflowServicesManager(((UnsecuredLayoutsPageBase)this).Web);
			CheckDupWf4Name();
		}
		m_provideAllFields = m_autoStartCreate || m_autoStartChange;
		if (((Page)(object)this).Request.Params["IsPostBack"] == null)
		{
			if (m_assocTemplate == null)
			{
				m_formData = m_baseTemplate.AssociationData;
			}
			else
			{
				m_formData = m_assocTemplate.AssociationData;
				if (!string.IsNullOrEmpty(m_formData))
				{
					m_disableCalculationsOnInit = true;
				}
			}
			if (string.IsNullOrEmpty(m_formData))
			{
				m_formData = null;
			}
		}
		string text = null;
		if (m_baseTemplate != null)
		{
			text = (string)m_baseTemplate["Association_FormURN"];
		}
		if (string.IsNullOrEmpty(text))
		{
			m_isSubmitted = true;
			XmlFormControl_OnClose(this, null);
		}
		if (text.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			if (text.StartsWith("~", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
			}
			else if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text;
			}
			else
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Site.Url + text;
			}
			XmlFormControl.DefaultView = "Associate";
			m_isAutogenForm = true;
		}
		else
		{
			XmlFormControl.XsnLocation = IPPage.GetLocalizedFormUrn(text, ((UnsecuredLayoutsPageBase)this).Web);
		}
		XmlFormControl.DataConnectionBaseUrl = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
		PreservePostbackParameters();
		m_isSubmitted = false;
		((Control)(object)this).DataBind(raiseOnDataBinding: true);
	}

	protected void LoadFromWorkflowDefinition(EventArgs ea)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		m_workflowName = ((Page)(object)this).Request.Params["WorkflowName"];
		m_autoStartCreate = ((Page)(object)this).Request.Params["AutoStartCreate"] == "ON";
		m_autoStartChange = ((Page)(object)this).Request.Params["AutoStartChange"] == "ON";
		m_allowManual = ((Page)(object)this).Request.Params["AllowManual"] == "ON";
		_ = ((Page)(object)this).Request.Params["SubscriptionName"];
		string text = ((Page)(object)this).Request.Params["TemplateID"];
		m_workflowManager = new WorkflowServicesManager(((UnsecuredLayoutsPageBase)this).Web);
		if (!m_workflowManager.IsConnected)
		{
			throw new NotConnectedException();
		}
		Guid guid;
		if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out var result))
		{
			WorkflowSubscriptionService workflowSubscriptionService = m_workflowManager.GetWorkflowSubscriptionService();
			if (workflowSubscriptionService == null)
			{
				throw new NotConnectedException();
			}
			m_workflowSubscription = workflowSubscriptionService.GetSubscription(result);
			if (m_workflowSubscription == null)
			{
				return;
			}
			m_metadata = m_workflowSubscription.PropertyDefinitions;
			guid = m_workflowSubscription.DefinitionId;
		}
		else
		{
			CheckDupWfName();
			CheckDupWf4Name();
			m_metadata = new Dictionary<string, string>();
			guid = new Guid(((Page)(object)this).Request.Params["WorkflowDefinition"]);
		}
		WorkflowDeploymentService workflowDeploymentService = m_workflowManager.GetWorkflowDeploymentService();
		if (workflowDeploymentService == null)
		{
			throw new NotConnectedException();
		}
		m_workflowDefinition = workflowDeploymentService.GetDefinition(guid);
		if (m_workflowDefinition == null || m_workflowDefinition.Properties == null)
		{
			return;
		}
		CheckHistoryAndTaskLists();
		GetHistoryAndTaskLists(out var taskList, out var historyList);
		m_metadata["TaskList"] = taskList.ID.ToString();
		m_metadata["HistoryList"] = historyList.ID.ToString();
		m_provideAllFields = m_autoStartCreate || m_autoStartChange;
		if (((Page)(object)this).Request.Params["IsPostBack"] == null)
		{
			if (m_workflowSubscription == null && m_workflowDefinition.Properties.ContainsKey("FormData"))
			{
				m_formData = m_workflowDefinition.Properties["FormData"];
			}
			else
			{
				if (m_workflowSubscription.PropertyDefinitions.ContainsKey("FormData"))
				{
					m_formData = m_workflowSubscription.PropertyDefinitions["FormData"];
				}
				if (!string.IsNullOrEmpty(m_formData))
				{
					m_disableCalculationsOnInit = true;
				}
			}
			if (string.IsNullOrEmpty(m_formData))
			{
				m_formData = null;
			}
		}
		string text2 = m_workflowDefinition.Properties["AssociationFormUrl"];
		if (string.IsNullOrEmpty(text2))
		{
			m_isSubmitted = true;
			XmlFormControl_OnClose(this, null);
		}
		if (text2.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			if (text2.StartsWith("~", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = SPUtility.GetServerRelativeUrlFromPrefixedUrl(text2);
			}
			else if (!text2.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + text2;
			}
			else
			{
				XmlFormControl.XsnLocation = ((UnsecuredLayoutsPageBase)this).Web.Site.Url + text2;
			}
			XmlFormControl.DefaultView = "Associate";
			m_isAutogenForm = true;
			XmlFormControl.DataConnectionBaseUrl = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
			PreservePostbackParameters();
			m_isSubmitted = false;
			((Control)(object)this).DataBind(raiseOnDataBinding: true);
		}
	}

	protected void CheckDupWf4Name()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!Wf4Enabled)
		{
			return;
		}
		WorkflowSubscriptionService workflowSubscriptionService = m_workflowManager.GetWorkflowSubscriptionService();
		if (workflowSubscriptionService == null)
		{
			throw new NotConnectedException();
		}
		WorkflowSubscriptionCollection val = workflowSubscriptionService.EnumerateSubscriptionsByEventSource(base.EventSourceId);
		foreach (WorkflowSubscription item in (Collection<WorkflowSubscription>)(object)val)
		{
			if (item.Name == m_workflowName)
			{
				throw new SPException(StrDupNameError());
			}
		}
	}

	protected void XmlFormControl_Initialize(object sender, InitializeEventArgs ea)
	{
		if (m_isAutogenForm && m_disableCalculationsOnInit)
		{
			XmlFormControl.DisableOnInitCalculations();
		}
		if (m_formData != null)
		{
			IPPage.PopulateDataObject(XmlFormControl.XmlForm.DataSources[""], m_formData);
		}
		DataSource val = IPPage.FindDataObject(XmlFormControl.XmlForm.DataSources, "Context");
		if (val != null)
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			list.Add(new KeyValuePair<string, string>("isRunAtServer", "true"));
			list.Add(new KeyValuePair<string, string>("isStartWorkflow", "false"));
			list.Add(new KeyValuePair<string, string>("provideAllFields", m_provideAllFields ? "true" : "false"));
			list.Add(new KeyValuePair<string, string>("isDefaultWorkflow", m_setDefault ? "true" : "false"));
			list.Add(new KeyValuePair<string, string>("siteUrl", ((UnsecuredLayoutsPageBase)this).Web.Url));
			list.Add(new KeyValuePair<string, string>("isAutoStartChange", m_autoStartChange ? "true" : "false"));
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
		if (m_isSubmitted)
		{
			if (m_isWorkflowOnSharePoint)
			{
				PerformAssociation();
			}
			else
			{
				PerformSubscription();
			}
			string text = "WrkSetng.aspx" + m_strQueryParams;
			SPUtility.Redirect(text, (SPRedirectFlags)5, ((Control)(object)this).Context);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("AddWrkfl.aspx");
		stringBuilder.Append(m_strQueryParams);
		if ((m_isWorkflowOnSharePoint && m_assocTemplate != null) || (!m_isWorkflowOnSharePoint && m_workflowSubscription != null))
		{
			string text2 = (m_isWorkflowOnSharePoint ? m_assocTemplate.Id.ToString() : m_workflowSubscription.DefinitionId.ToString());
			if (!stringBuilder.ToString().Contains("?"))
			{
				stringBuilder.Append("?");
			}
			else
			{
				stringBuilder.Append("&");
			}
			stringBuilder.AppendFormat("TemplateID={0}", SPHttpUtility.UrlKeyValueEncode(text2));
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void PerformSubscription()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		AddFormDataToMetadata();
		WorkflowSubscriptionService workflowSubscriptionService = m_workflowManager.GetWorkflowSubscriptionService();
		if (workflowSubscriptionService == null)
		{
			throw new NotConnectedException();
		}
		List<string> list = new List<string>();
		if (m_autoStartCreate)
		{
			list.Add("ItemAdded");
		}
		if (m_autoStartChange)
		{
			list.Add("ItemUpdated");
		}
		if (m_allowManual)
		{
			list.Add("WorkflowStart");
		}
		if (m_workflowSubscription == null)
		{
			WorkflowSubscription val = new WorkflowSubscription();
			val.EventSourceId = base.EventSourceId;
			val.DefinitionId = m_workflowDefinition.Id;
			foreach (KeyValuePair<string, string> metadatum in m_metadata)
			{
				val.PropertyDefinitions.Add(metadatum);
			}
			val.Name = m_workflowName;
			val.EventTypes = list;
			workflowSubscriptionService.PublishSubscription(val);
			return;
		}
		m_workflowSubscription.Name = m_workflowName;
		m_workflowSubscription.EventSourceId = base.EventSourceId;
		m_workflowSubscription.EventTypes = list;
		foreach (string key in m_metadata.Keys)
		{
			m_workflowSubscription.PropertyDefinitions[key] = m_metadata[key];
		}
		workflowSubscriptionService.PublishSubscription(m_workflowSubscription);
	}

	protected void AddFormDataToMetadata()
	{
		m_metadata["FormData"] = m_formData;
		if (!m_workflowDefinition.Properties.ContainsKey("FormField"))
		{
			return;
		}
		string xmlFormFields = m_workflowDefinition.Properties["FormField"];
		IDictionary<string, IPFieldProperty> dictionary = IPFields.GenerateFieldListFromFieldXml(xmlFormFields);
		Hashtable hashtable = XmlUtil.InitXmlToHashtable(m_formData);
		if (dictionary == null || hashtable == null)
		{
			return;
		}
		foreach (string key in dictionary.Keys)
		{
			if (string.Compare(dictionary[key].FormType, "Initiation", StringComparison.OrdinalIgnoreCase) != 0 && hashtable.Contains(key))
			{
				m_metadata[key] = hashtable[key].ToString();
			}
		}
	}
}
