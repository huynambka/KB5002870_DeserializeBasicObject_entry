using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkflowPage : WorkflowPageBase
{
	private const string ShowAll = "ShowAll";

	private const string ShowLimit = "ShowLimit";

	private const int DefaultShowLimit = 300;

	protected bool m_fShowStart;

	protected bool m_fShowStatus;

	protected ArrayList m_alwaStart;

	protected bool m_fDocCheckedOut;

	protected bool m_overrideCheckOut;

	protected bool m_fOnlyMyWorkflows;

	protected ArrayList m_alwfRunning;

	protected ArrayList m_alwfCompleted;

	protected Literal m_litPageDesc;

	protected Literal m_litNoStartWorkflows;

	protected PlaceHolder Actions;

	protected Literal m_litNoCompletedWorkflows;

	protected Literal m_litNoRunningWorkflows;

	protected Literal m_litWorkflowRunningStatusSection;

	protected Literal m_litWorkflowCompletedStatusSection;

	private SPWorkflowCollection m_wcActive;

	private SPWorkflowCollection m_wcInactive;

	protected string ItemName
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			if (m_item == null)
			{
				return ((UnsecuredLayoutsPageBase)this).Web.Title;
			}
			if ((int)m_list.BaseType == 1)
			{
				return Path.GetFileNameWithoutExtension((string)((SPItem)m_item)["FileLeafRef"]);
			}
			return m_item.Name;
		}
	}

	protected string MyWorkflowsUrl
	{
		get
		{
			string resourceKey = (m_fOnlyMyWorkflows ? "Workflow_ShowAllWorkflows" : "Workflow_ShowMyWorkflows");
			int num = (m_fOnlyMyWorkflows ? 1 : 0);
			string text = SPAlternateUrl.ContextUri.Query;
			bool flag = string.IsNullOrEmpty(SPAlternateUrl.ContextUri.Query);
			string text2 = "ShowAll=";
			bool flag2 = !flag && text.IndexOf(text2) != -1;
			StringBuilder stringBuilder = new StringBuilder();
			if (flag)
			{
				text += "?";
			}
			else if (!flag2)
			{
				text += "&";
			}
			text = ((!flag2) ? (text + text2 + num) : text.Replace(text2 + SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowAll"), text2 + num));
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(SPHttpUtility.UrlPathEncode(text, true));
			stringBuilder.Append("\" >");
			stringBuilder.Append(SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", resourceKey)));
			stringBuilder.Append("</a>");
			return stringBuilder.ToString();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected O, but got Unknown
		SPUtility.EnsureAuthentication(((UnsecuredLayoutsPageBase)this).Web);
		((LayoutsPageBase)this).OnLoad(e);
		string text = "Workflow_PageDescription";
		string text2 = "Workflow_NoRunningWorkflows";
		string text3 = "Workflow_NoCompletedWorkflows";
		string text4 = "Workflow_RunningStatusSectionTitle";
		string text5 = "Workflow_CompletedStatusSectionTitle";
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List");
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ID");
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowStart");
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowStatus");
		string value3 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowAll");
		m_fShowStart = value == null || value != "0";
		m_fShowStatus = value2 == null || value2 != "0";
		m_list = (guid.HasValue ? ((UnsecuredLayoutsPageBase)this).Web.Lists[guid.Value] : null);
		m_item = ((m_list == null || !num.HasValue) ? null : m_list.GetItemById(num.Value));
		int num2 = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ShowLimit") ?? 300;
		if (m_item != null)
		{
			((SPSecurableObject)m_item).CheckPermissions((SPBasePermissions)4);
			m_item.EnsureWorkflowInformation();
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_item;
			m_wcActive = new SPWorkflowCollection(m_item, (SPWorkflowState)2, (SPWorkflowState)0, num2, true);
			m_wcInactive = new SPWorkflowCollection(m_item, (SPWorkflowState)4095, (SPWorkflowState)2, num2, true);
			m_fOnlyMyWorkflows = !string.IsNullOrEmpty(value3) && value3 != "1";
		}
		else if (m_list == null)
		{
			m_wcActive = new SPWorkflowCollection(((UnsecuredLayoutsPageBase)this).Web, (SPWorkflowState)2, (SPWorkflowState)0, num2, true);
			m_wcInactive = new SPWorkflowCollection(((UnsecuredLayoutsPageBase)this).Web, (SPWorkflowState)4095, (SPWorkflowState)2, num2, true);
			text += "Site";
			text3 += "Site";
			text2 += "Site";
			Actions.Visible = false;
			m_fOnlyMyWorkflows = string.IsNullOrEmpty(value3) || value3 != "1";
		}
		if (!m_fShowStart)
		{
			text += "Status";
		}
		else if (!m_fShowStatus)
		{
			text += "Start";
		}
		if (m_fOnlyMyWorkflows)
		{
			text4 += "Self";
			text5 += "Self";
		}
		m_litPageDesc.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text));
		m_litNoRunningWorkflows.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text2));
		m_litNoCompletedWorkflows.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text3));
		m_litWorkflowRunningStatusSection.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text4));
		m_litWorkflowCompletedStatusSection.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text5));
		if (m_fShowStart)
		{
			ConstructStartArray();
		}
		if (((Page)(object)this).IsPostBack)
		{
			int value4 = SPRequestParameterUtility.GetValue<int?>(((Page)(object)this).Request, "iwaStart", (SPRequestParameterSource)1).Value;
			if (value4 >= 0)
			{
				StartWorkflow((SPWorkflowAssociation)m_alwaStart[value4]);
			}
		}
		else if (m_fShowStatus)
		{
			ConstructStatusArrays();
		}
	}

	protected string StatusUrl(SPWorkflow wf)
	{
		string text = wf.ParentAssociation.StatusUrl + "?";
		if (m_list != null)
		{
			text = text + "List=" + SPHttpUtility.UrlKeyValueEncode(m_list.ID) + "&";
		}
		text = text + "WorkflowInstanceID=" + SPHttpUtility.UrlKeyValueEncode(wf.InstanceId.ToString("B").ToUpper());
		return ((UnsecuredLayoutsPageBase)this).Web.GetServerRelativeUrlFromUrl(text);
	}

	protected string StrStatus(SPWorkflow wf)
	{
		return wf.GetIStatusAsHtml();
	}

	private void ConstructStartArray()
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		string text = "Workflow_NoWorkflowsToStart";
		SPFile val = ((m_item == null) ? null : m_item.File);
		SPCheckOutType val2 = (SPCheckOutType)((val == null) ? 2 : ((int)val.CheckOutType));
		SPLockType val3 = (SPLockType)((val == null) ? 2 : ((int)val.LockType));
		bool flag = (int)val3 != 2;
		m_fDocCheckedOut = !flag && (int)val2 != 2;
		if (m_fDocCheckedOut)
		{
			try
			{
				SPUser checkedOutByUser = val.CheckedOutByUser;
				flag = checkedOutByUser == null || (((SPMember)checkedOutByUser).ID != ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID && ((SPMember)checkedOutByUser).ID != 1073741823);
				m_overrideCheckOut = checkedOutByUser != null && ((SPMember)checkedOutByUser).ID == 1073741823;
			}
			catch
			{
				flag = true;
			}
		}
		m_alwaStart = new ArrayList();
		bool flag2 = false;
		if (m_item != null)
		{
			SPContentTypeId contentTypeId = m_item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				goto IL_0286;
			}
		}
		if (m_list != null)
		{
			m_list.WorkflowAssociations.UpdateAssociationsToLatestVersion();
			foreach (SPWorkflowAssociation item in (SPBaseCollection)m_list.WorkflowAssociations)
			{
				SPWorkflowAssociation val4 = item;
				if (FCanStartWorkflow(val4))
				{
					flag2 = true;
					if (flag)
					{
						break;
					}
					m_alwaStart.Add(val4);
				}
			}
		}
		if ((!flag || !flag2) && m_item != null)
		{
			SPContentType contentType = m_item.ContentType;
			if (contentType != null)
			{
				contentType.WorkflowAssociations.UpdateAssociationsToLatestVersion();
				foreach (SPWorkflowAssociation item2 in (SPBaseCollection)contentType.WorkflowAssociations)
				{
					SPWorkflowAssociation val5 = item2;
					if (FCanStartWorkflow(val5))
					{
						flag2 = true;
						if (flag)
						{
							break;
						}
						m_alwaStart.Add(val5);
					}
				}
			}
		}
		if (m_item == null && m_list == null)
		{
			text += "Site";
			((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations.UpdateAssociationsToLatestVersion();
			foreach (SPWorkflowAssociation item3 in (SPBaseCollection)((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations)
			{
				SPWorkflowAssociation val6 = item3;
				if (FCanStartWorkflow(val6))
				{
					flag2 = true;
					m_alwaStart.Add(val6);
				}
			}
		}
		goto IL_0286;
		IL_0286:
		if (!flag2)
		{
			m_litNoStartWorkflows.Text = SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", text));
		}
		else if (flag)
		{
			m_litNoStartWorkflows.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("WorkflowCantStartFileBeingEdited", new object[0]));
		}
		else if (m_alwaStart.Count > 1)
		{
			m_alwaStart.Sort(m_alwaStart[0] as IComparer);
		}
	}

	private void ConstructStatusArrays()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		m_alwfRunning = new ArrayList();
		m_alwfCompleted = new ArrayList();
		foreach (SPWorkflow item in (SPBaseCollection)m_wcActive)
		{
			SPWorkflow val = item;
			if (!m_fOnlyMyWorkflows || val.Author == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				m_alwfRunning.Add(val);
			}
		}
		foreach (SPWorkflow item2 in (SPBaseCollection)m_wcInactive)
		{
			SPWorkflow val2 = item2;
			if (!m_fOnlyMyWorkflows || val2.Author == ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID)
			{
				m_alwfCompleted.Add(val2);
			}
		}
		SPWorkflowCreatedDateComparer comparer = new SPWorkflowCreatedDateComparer(false);
		SPWorkflowModifiedDateComparer comparer2 = new SPWorkflowModifiedDateComparer(false);
		m_alwfRunning.Sort((IComparer)comparer);
		m_alwfCompleted.Sort((IComparer)comparer2);
	}

	protected override bool FIsRunningWt(SPWorkflowAssociation wa)
	{
		return FIsRunningWt(wa, m_wcActive);
	}

	protected string GenerateStartWorkflowLink(SPWorkflowAssociation wa)
	{
		if (!m_fDocCheckedOut || m_overrideCheckOut)
		{
			if (string.IsNullOrEmpty(wa.InstantiationUrl))
			{
				return null;
			}
			return GenerateBaseWorkflowLink(wa);
		}
		return "javascript:HandleCheckinBeforeStartWorkflow();";
	}

	protected void AddLink(object sender, AddLinkEventArgs e)
	{
		HyperLink link = e.Link;
		if (link != null && m_list != null)
		{
			link.NavigateUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(link.NavigateUrl, "List", m_list.ID.ToString("B").ToUpper());
		}
	}

	protected string WorkflowDisplayName(SPWorkflowAssociation wa)
	{
		return ((UnsecuredLayoutsPageBase)this).GetResourceString("WorkflowAssociationDisplayFormat", new object[1] { wa.Name });
	}
}
