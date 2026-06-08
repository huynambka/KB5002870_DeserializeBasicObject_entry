using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.ApplicationPages;

public class WorkflowStartPage : WorkflowPageBase
{
	private string m_WorkflowInitiationUrl;

	protected SPWorkflowAssociation m_wfAssoc;

	private Guid m_TemplateId;

	private string m_AssociationName;

	private string WorkflowInitiationUrl
	{
		get
		{
			if (m_WorkflowInitiationUrl == null)
			{
				GenerateInitiationPageLink();
			}
			return m_WorkflowInitiationUrl;
		}
	}

	private void NavigateToInitiationPage()
	{
		SPUtility.Redirect(WorkflowInitiationUrl, (SPRedirectFlags)65, ((Control)(object)this).Context);
	}

	private void GetQueryStringMembers()
	{
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2);
		int? num = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "ID");
		Guid? guid2 = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)(object)this).Request, "TemplateID");
		if (guid2.HasValue)
		{
			m_TemplateId = guid2.Value;
		}
		m_AssociationName = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "AssociationName");
		if (guid.HasValue)
		{
			m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists[guid.Value];
			if (num.HasValue)
			{
				m_item = ((m_list == null) ? null : m_list.GetItemById(num.Value));
			}
		}
		if (m_item != null)
		{
			((SPSecurableObject)m_item).CheckPermissions((SPBasePermissions)4);
			m_item.EnsureWorkflowInformation();
		}
	}

	private SPWorkflowAssociation GetAssociationForRequest(SPWorkflowAssociationCollection associations)
	{
		associations.UpdateAssociationsToLatestVersion();
		SPWorkflowAssociation val = associations.GetAssociationByName(m_AssociationName, ((UnsecuredLayoutsPageBase)this).Web.Locale);
		if (val == null)
		{
			val = associations[m_TemplateId];
		}
		return val;
	}

	private void GetWorkflowAssociation()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (m_item != null)
		{
			SPContentTypeId contentTypeId = m_item.ContentTypeId;
			if (((SPContentTypeId)(ref contentTypeId)).IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				return;
			}
		}
		if (m_item != null && m_item.ContentType != null)
		{
			m_wfAssoc = GetAssociationForRequest(m_item.ContentType.WorkflowAssociations);
		}
		if (m_wfAssoc == null && m_list != null)
		{
			m_wfAssoc = GetAssociationForRequest(m_list.WorkflowAssociations);
		}
		else if (m_wfAssoc == null)
		{
			m_wfAssoc = GetAssociationForRequest(((UnsecuredLayoutsPageBase)this).Web.WorkflowAssociations);
		}
		if (m_wfAssoc != null && FCanStartWorkflow(m_wfAssoc))
		{
			if (m_TemplateId != m_wfAssoc.Id)
			{
				m_TemplateId = m_wfAssoc.Id;
			}
			if (m_AssociationName != m_wfAssoc.Name)
			{
				m_AssociationName = m_wfAssoc.Name;
			}
			flag = true;
		}
	}

	protected override bool FIsRunningWt(SPWorkflowAssociation wa)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPWorkflowCollection wc = new SPWorkflowCollection(m_item, (SPWorkflowState)2, (SPWorkflowState)0, 300, true);
		return FIsRunningWt(wa, wc);
	}

	private void GenerateInitiationPageLink()
	{
		if (m_wfAssoc == null || string.IsNullOrEmpty(m_wfAssoc.InstantiationUrl))
		{
			m_WorkflowInitiationUrl = null;
		}
		else
		{
			m_WorkflowInitiationUrl = GenerateBaseWorkflowLink(m_wfAssoc);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		GetQueryStringMembers();
		GetWorkflowAssociation();
		if (m_wfAssoc != null)
		{
			if (string.IsNullOrEmpty(m_wfAssoc.InstantiationUrl))
			{
				StartWorkflow(m_wfAssoc);
				if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
				{
					((LayoutsPageBase)this).SendResponseForPopUI();
				}
			}
			else
			{
				NavigateToInitiationPage();
			}
		}
		if (m_item != null)
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_item;
		}
		else
		{
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)((UnsecuredLayoutsPageBase)this).Web;
		}
	}

	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresMasterInfo = false;
		((LayoutsPageBase)this).OnPreInit(e);
	}
}
