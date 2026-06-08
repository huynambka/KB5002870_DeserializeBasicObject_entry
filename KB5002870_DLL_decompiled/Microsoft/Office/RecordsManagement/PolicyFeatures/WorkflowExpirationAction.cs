using System;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

internal class WorkflowExpirationAction : BaseExpirationAction
{
	protected Guid wkflTemplateGuid;

	public WorkflowExpirationAction(string workflowId)
	{
		wkflTemplateGuid = new Guid(workflowId);
	}

	protected override ExpirationPostActions RunExpirationWithPostActions(SPListItem item, XmlNode parametersData, DateTime expireDate)
	{
		SPSite site = item.Web.Site;
		SPWorkflowAssociation val = FindWorkflowAssociation(item);
		if (val == null)
		{
			throw new InvalidOperationException("The workflow with id=" + wkflTemplateGuid.ToString() + " is no longer available.");
		}
		RunWorkflow(site, item, val, val.AssociationData);
		return BaseExpirationAction.GetDefaultExpirationPostActions(item);
	}

	protected virtual SPWorkflowAssociation FindWorkflowAssociation(SPListItem item)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		SPList parentList = item.ParentList;
		SPContentType contentType = item.ContentType;
		SPWorkflowAssociation val = null;
		foreach (SPWorkflowAssociation item2 in (SPBaseCollection)parentList.WorkflowAssociations)
		{
			SPWorkflowAssociation val2 = item2;
			if (val2.Id == wkflTemplateGuid)
			{
				val = val2;
				break;
			}
		}
		if (val == null)
		{
			foreach (SPWorkflowAssociation item3 in (SPBaseCollection)contentType.WorkflowAssociations)
			{
				SPWorkflowAssociation val3 = item3;
				if (val3.ParentAssociationId == wkflTemplateGuid)
				{
					val = val3;
					break;
				}
			}
		}
		return val;
	}

	protected virtual void RunWorkflow(SPSite site, SPListItem item, SPWorkflowAssociation wtExpire, string eventData)
	{
		SPWorkflowManager workflowManager = site.WorkflowManager;
		workflowManager.StartWorkflow((object)item, wtExpire, eventData, (SPWorkflowRunOptions)6);
	}
}
