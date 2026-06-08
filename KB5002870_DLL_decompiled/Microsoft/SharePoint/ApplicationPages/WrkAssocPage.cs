using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WrkAssocPage : LayoutsPageBase
{
	private SPList m_list;

	protected SPContentType m_ct;

	protected bool m_bContentTypeTemplate;

	protected string m_strQueryParams;

	protected Dictionary<Guid, int> m_workflowCounts;

	protected string m_workflowName;

	protected Guid m_taskListId;

	protected string m_taskListName;

	protected Guid m_historyListId;

	protected string m_historyListName;

	protected SPWorkflowTemplate m_baseTemplate;

	protected SPWorkflowAssociation m_assocTemplate;

	protected bool m_autoStartCreate;

	protected bool m_autoStartChange;

	protected bool m_allowManual;

	protected bool m_manualPermManageList;

	protected bool m_bLockItem;

	protected bool m_setDefault;

	protected bool m_bUpdateLists;

	protected bool m_bisDefault;

	protected string m_formData;

	protected virtual SPList List
	{
		get
		{
			if (m_list == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "List");
				if (!string.IsNullOrEmpty(value))
				{
					m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[new Guid(value)];
				}
			}
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			if (!m_bContentTypeTemplate)
			{
				if (List == null)
				{
					return (SPBasePermissions)1073741824;
				}
				return (SPBasePermissions)2048;
			}
			return (SPBasePermissions)262144;
		}
	}

	protected Guid EventSourceId
	{
		get
		{
			if (List != null)
			{
				return List.ID;
			}
			return ((UnsecuredLayoutsPageBase)this).Web.ID;
		}
	}

	protected string EventSource
	{
		get
		{
			string text = ((UnsecuredLayoutsPageBase)this).Web.Site.ID.ToString() + "/" + ((UnsecuredLayoutsPageBase)this).Web.ID.ToString();
			if (List != null)
			{
				text = text + "/" + List.ID.ToString();
			}
			return text;
		}
	}

	protected virtual void SetContentType()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ctype");
		if (!string.IsNullOrEmpty(value))
		{
			if (List != null)
			{
				m_ct = List.ContentTypes[new SPContentTypeId(value)];
			}
			else
			{
				m_ct = ((UnsecuredLayoutsPageBase)this).Web.ContentTypes[new SPContentTypeId(value)];
			}
		}
	}

	protected override void OnLoad(EventArgs ea)
	{
		((LayoutsPageBase)this).OnLoad(ea);
		string text = ((Page)this).Request.Params["WF4"];
		string value = ((Page)this).Request.Params["WorkflowName"];
		if ((string.IsNullOrEmpty(text) || text == "0") && ((UnsecuredLayoutsPageBase)this).Web.IsAppWeb && !string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(6034320u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Workflow, (ULSTraceLevel)50, "Trying to associate a legacy workflow inside an app web. WebID: {0}", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ID });
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "List");
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ctype");
		if (!string.IsNullOrEmpty(value3))
		{
			SetContentType();
			m_strQueryParams = "?ctype=" + value3;
			if (List != null)
			{
				m_strQueryParams = m_strQueryParams + "&List=" + value2;
			}
			else
			{
				m_bContentTypeTemplate = true;
			}
		}
		else if (List != null)
		{
			m_strQueryParams = "?List=" + value2;
		}
		if (List != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
		}
	}

	protected void AssociationOnLoad(EventArgs ea)
	{
		m_workflowName = ((Page)this).Request.Params["WorkflowName"];
		m_baseTemplate = ((UnsecuredLayoutsPageBase)this).Web.WorkflowTemplates[new Guid(((Page)this).Request.Params["WorkflowDefinition"])];
		m_assocTemplate = null;
		m_autoStartCreate = ((Page)this).Request.Params["AutoStartCreate"] == "ON";
		m_autoStartChange = ((Page)this).Request.Params["AutoStartChange"] == "ON";
		m_allowManual = ((Page)this).Request.Params["AllowManual"] == "ON";
		m_manualPermManageList = ((Page)this).Request.Params["ManualPermManageListRequired"] == "ON";
		m_bLockItem = ((Page)this).Request.Params["AllowEdits"] == "FALSE";
		m_setDefault = ((Page)this).Request.Params["SetDefault"] == "ON";
		m_bUpdateLists = ((Page)this).Request.Params["UpdateLists"] == "TRUE";
		SPWorkflowAssociationCollection val = null;
		val = ((m_ct != null) ? m_ct.WorkflowAssociations : ((List == null) ? ((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations : List.WorkflowAssociations));
		string text = ((Page)this).Request.Params["GuidAssoc"];
		m_bisDefault = false;
		if (!string.IsNullOrEmpty(text))
		{
			m_assocTemplate = val[new Guid(text)];
			if (List != null && List.DefaultContentApprovalWorkflowId == m_assocTemplate.Id)
			{
				m_bisDefault = true;
			}
		}
		CheckDupWfName(val);
		CheckHistoryAndTaskLists();
	}

	protected int CWorkflowsFromAssociation(SPWorkflowAssociation wa, bool fBatch)
	{
		if (!fBatch)
		{
			return ((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.CountWorkflows(wa);
		}
		if (m_workflowCounts == null)
		{
			if (m_ct != null)
			{
				m_workflowCounts = ((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.CountWorkflows(m_ct);
			}
			else if (List != null)
			{
				m_workflowCounts = ((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.CountWorkflows(List);
			}
			else
			{
				m_workflowCounts = ((UnsecuredLayoutsPageBase)this).Web.Site.WorkflowManager.CountWorkflows(((UnsecuredLayoutsPageBase)this).Web);
			}
		}
		if (!m_workflowCounts.TryGetValue(wa.Id, out var value))
		{
			return 0;
		}
		return value;
	}

	protected string GetLocString(string strName)
	{
		return (string)((TemplateControl)this).GetGlobalResourceObject("wss", strName);
	}

	protected string StrDupNameError()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected I4, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence1"));
		stringBuilder.Append("<br><br>");
		if (m_ct != null)
		{
			stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2ContentType"));
		}
		else if (List != null)
		{
			SPBaseType baseType = List.BaseType;
			switch (baseType - 1)
			{
			case 0:
				stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2DocLib"));
				break;
			case 2:
				stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2DiscBoard"));
				break;
			case 3:
				stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2Survey"));
				break;
			default:
				stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2List"));
				break;
			}
		}
		else
		{
			stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence2Site"));
		}
		stringBuilder.Append(" ");
		stringBuilder.Append(GetLocString("WrkAssoc_DupNameSentence3"));
		stringBuilder.Append("<br>");
		return stringBuilder.ToString();
	}

	protected void CheckDupWfName()
	{
		SPWorkflowAssociationCollection val = null;
		val = ((m_ct != null) ? m_ct.WorkflowAssociations : ((List == null) ? ((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations : List.WorkflowAssociations));
		CheckDupWfName(val);
	}

	protected void CheckDupWfName(SPWorkflowAssociationCollection wac)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (wac == null)
		{
			throw new ArgumentNullException("wac");
		}
		SPWorkflowAssociation associationByName = wac.GetAssociationByName(m_workflowName, ((UnsecuredLayoutsPageBase)this).Web.Locale);
		if (associationByName != null && (m_assocTemplate == null || m_assocTemplate.Id != associationByName.Id))
		{
			throw new SPException(StrDupNameError());
		}
	}

	protected void CheckHistoryAndTaskLists()
	{
		CheckHistoryAndTaskLists("TaskList");
	}

	protected void CheckHistoryAndTaskLists(string taskListKey)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (m_bContentTypeTemplate)
		{
			m_taskListName = ((Page)this).Request.Params[taskListKey];
			m_historyListName = ((Page)this).Request.Params["HistoryList"];
			return;
		}
		if (((Page)this).Request.Params[taskListKey][0] == 'z')
		{
			m_taskListId = Guid.Empty;
			m_taskListName = ((Page)this).Request.Params[taskListKey].Substring(1);
			SPList val = null;
			try
			{
				val = ((UnsecuredLayoutsPageBase)this).Web.Lists[m_taskListName];
			}
			catch (ArgumentException)
			{
			}
			if (val != null)
			{
				throw new SPException(GetLocString("WrkAssoc_DuplicateTaskListError"));
			}
		}
		else
		{
			m_taskListId = new Guid(((Page)this).Request.Params[taskListKey]);
		}
		if (((Page)this).Request.Params["HistoryList"][0] == 'z')
		{
			m_historyListId = Guid.Empty;
			m_historyListName = ((Page)this).Request.Params["HistoryList"].Substring(1);
			SPList val2 = null;
			try
			{
				val2 = ((UnsecuredLayoutsPageBase)this).Web.Lists[m_historyListName];
			}
			catch (ArgumentException)
			{
			}
			if (val2 != null)
			{
				throw new SPException(GetLocString("WrkAssoc_DuplicateHistoryListError"));
			}
		}
		else
		{
			m_historyListId = new Guid(((Page)this).Request.Params["HistoryList"]);
		}
	}

	protected void PreservePostbackParameters()
	{
		((Page)this).ClientScript.RegisterHiddenField("WorkflowDefinition", ((Page)this).Request.Params["WorkflowDefinition"]);
		((Page)this).ClientScript.RegisterHiddenField("GuidAssoc", ((Page)this).Request.Params["GuidAssoc"]);
		((Page)this).ClientScript.RegisterHiddenField("AutoStartCreate", ((Page)this).Request.Params["AutoStartCreate"]);
		((Page)this).ClientScript.RegisterHiddenField("AutoStartChange", ((Page)this).Request.Params["AutoStartChange"]);
		((Page)this).ClientScript.RegisterHiddenField("AllowManual", ((Page)this).Request.Params["AllowManual"]);
		((Page)this).ClientScript.RegisterHiddenField("ManualPermEditItemRequired", ((Page)this).Request.Params["ManualPermEditItemRequired"]);
		((Page)this).ClientScript.RegisterHiddenField("ManualPermManageListRequired", ((Page)this).Request.Params["ManualPermManageListRequired"]);
		((Page)this).ClientScript.RegisterHiddenField("AllowEdits", ((Page)this).Request.Params["AllowEdits"]);
		((Page)this).ClientScript.RegisterHiddenField("WorkflowName", ((Page)this).Request.Params["WorkflowName"]);
		((Page)this).ClientScript.RegisterHiddenField("WorkflowCategory", ((Page)this).Request.Params["WorkflowCategory"]);
		((Page)this).ClientScript.RegisterHiddenField("TaskList", ((Page)this).Request.Params["TaskList"]);
		((Page)this).ClientScript.RegisterHiddenField("HistoryList", ((Page)this).Request.Params["HistoryList"]);
		((Page)this).ClientScript.RegisterHiddenField("SetDefault", ((Page)this).Request.Params["SetDefault"]);
		((Page)this).ClientScript.RegisterHiddenField("UpdateLists", ((Page)this).Request.Params["UpdateLists"]);
		((Page)this).ClientScript.RegisterHiddenField("IsPostBack", "true");
	}

	protected void GetHistoryAndTaskLists(out SPList taskList, out SPList historyList)
	{
		GetHistoryAndTaskLists(out taskList, out historyList, (SPListTemplateType)107, null);
	}

	protected void GetHistoryAndTaskLists(out SPList taskList, out SPList historyList, SPListTemplateType taskListType, SPContentType taskContentType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (m_taskListId == Guid.Empty)
		{
			string text = string.Format(CultureInfo.InvariantCulture, GetLocString("AddWrkfl_TaskListDescPattern"), new object[1] { m_workflowName });
			m_taskListId = ((UnsecuredLayoutsPageBase)this).Web.Lists.Add(m_taskListName, text, taskListType);
		}
		if (m_historyListId == Guid.Empty)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, GetLocString("AddWrkfl_HistoryListDescPattern"), new object[1] { m_workflowName });
			m_historyListId = ((UnsecuredLayoutsPageBase)this).Web.Lists.Add(m_historyListName, text2, (SPListTemplateType)140);
		}
		taskList = ((UnsecuredLayoutsPageBase)this).Web.Lists[m_taskListId];
		historyList = ((UnsecuredLayoutsPageBase)this).Web.Lists[m_historyListId];
		if (taskContentType != null && taskList.ContentTypes[taskContentType.Name] == null)
		{
			taskList.ContentTypes.Add(taskContentType);
		}
	}

	protected void PerformAssociation()
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		SPList taskList = null;
		SPList historyList = null;
		if (!m_bContentTypeTemplate)
		{
			GetHistoryAndTaskLists(out taskList, out historyList);
		}
		bool flag;
		if (m_assocTemplate == null)
		{
			flag = true;
			if (m_bContentTypeTemplate)
			{
				m_assocTemplate = SPWorkflowAssociation.CreateWebContentTypeAssociation(m_baseTemplate, m_workflowName, m_taskListName, m_historyListName);
			}
			else if (List != null)
			{
				m_assocTemplate = SPWorkflowAssociation.CreateListAssociation(m_baseTemplate, m_workflowName, taskList, historyList);
			}
			else
			{
				m_assocTemplate = SPWorkflowAssociation.CreateWebAssociation(m_baseTemplate, m_workflowName, taskList, historyList);
			}
		}
		else
		{
			flag = false;
			m_assocTemplate.Name = m_workflowName;
			if (m_bContentTypeTemplate)
			{
				m_assocTemplate.TaskListTitle = m_taskListName;
				m_assocTemplate.HistoryListTitle = m_historyListName;
			}
			else
			{
				m_assocTemplate.SetTaskList(taskList);
				m_assocTemplate.SetHistoryList(historyList);
			}
		}
		m_assocTemplate.Name = m_workflowName;
		m_assocTemplate.LockItem = m_bLockItem;
		m_assocTemplate.AutoStartCreate = m_autoStartCreate;
		m_assocTemplate.AutoStartChange = m_autoStartChange;
		m_assocTemplate.AllowManual = m_allowManual;
		m_assocTemplate.ContentTypePushDown = m_bUpdateLists;
		if (m_assocTemplate.AllowManual)
		{
			SPBasePermissions val = (SPBasePermissions)0;
			if (m_manualPermManageList)
			{
				val = (SPBasePermissions)(val | ((List != null) ? 2048 : 1073741824));
			}
			m_assocTemplate.PermissionsManual = val;
		}
		if (m_formData != null)
		{
			m_assocTemplate.AssociationData = m_formData;
		}
		if (m_ct != null)
		{
			if (flag)
			{
				m_ct.WorkflowAssociations.Add(m_assocTemplate);
			}
			else
			{
				m_ct.WorkflowAssociations.Update(m_assocTemplate);
			}
			if (m_bUpdateLists)
			{
				m_ct.UpdateWorkflowAssociationsOnChildren(false);
			}
		}
		else if (List != null)
		{
			if (flag)
			{
				List.WorkflowAssociations.Add(m_assocTemplate);
			}
			else
			{
				List.WorkflowAssociations.Update(m_assocTemplate);
			}
			if (!List.EnableMinorVersions)
			{
				return;
			}
			if (List.DefaultContentApprovalWorkflowId != m_assocTemplate.Id && m_setDefault)
			{
				if (!List.EnableModeration)
				{
					List.EnableModeration = true;
					List.DraftVersionVisibility = (DraftVisibilityType)2;
				}
				List.DefaultContentApprovalWorkflowId = m_assocTemplate.Id;
				List.Update();
			}
			else if (List.DefaultContentApprovalWorkflowId == m_assocTemplate.Id && !m_setDefault)
			{
				List.DefaultContentApprovalWorkflowId = Guid.Empty;
				List.Update();
			}
		}
		else if (flag)
		{
			((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations.Add(m_assocTemplate);
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations.Update(m_assocTemplate);
		}
	}
}
