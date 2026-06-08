using System;
using System.Reflection;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SubsetCallableType]
internal class SPListWorkflowAssociationCollection : SPWorkflowAssociationCollection
{
	private SPList m_parentList;

	public override SPList ParentList => m_parentList;

	internal override SPWorkflowAssociationCollectionType CollectionType => SPWorkflowAssociationCollectionType.List;

	public SPListWorkflowAssociationCollection(SPList parentList)
	{
		if (parentList == null)
		{
			throw new ArgumentNullException();
		}
		m_parentList = parentList;
		m_parentWeb = m_parentList.ParentWeb;
		m_parentSite = m_parentWeb.Site;
	}

	public SPListWorkflowAssociationCollection(SPList parentList, SPWorkflowAssociationCollection oldColl)
	{
		if (parentList == null)
		{
			throw new ArgumentNullException();
		}
		m_parentList = parentList;
		m_parentWeb = m_parentList.ParentWeb;
		m_parentSite = m_parentWeb.Site;
		InitFromArrData(23u, oldColl.dwCount, oldColl.arrData);
	}

	public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
	{
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException("workflowAssociation");
		}
		if (string.IsNullOrEmpty(workflowAssociation.Name))
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid"));
		}
		workflowAssociation.ParentCollection = this;
		if (!workflowAssociation.BaseTemplate.NoTaskList && string.IsNullOrEmpty(workflowAssociation.TaskListTitle) && workflowAssociation.TaskListId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid"));
		}
		if (!workflowAssociation.BaseTemplate.NoHistoryList && string.IsNullOrEmpty(workflowAssociation.HistoryListTitle) && workflowAssociation.HistoryListId == Guid.Empty)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationInvalid"));
		}
		if (!workflowAssociation.BaseTemplate.NoTaskList && workflowAssociation.TaskListId != Guid.Empty && base.ParentWeb.Lists.GetListById(workflowAssociation.TaskListId, bThrowException: false) == null)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
		}
		if (!workflowAssociation.BaseTemplate.NoHistoryList && workflowAssociation.HistoryListId != Guid.Empty && base.ParentWeb.Lists.GetListById(workflowAssociation.HistoryListId, bThrowException: false) == null)
		{
			throw new ArgumentException(SPResource.GetString("WorkflowAssociationListNotInWeb"));
		}
		if (ParentList == null)
		{
			throw new ArgumentNullException();
		}
		if (ParentList.HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("Add", GetType());
		}
		if (GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
		{
			throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", workflowAssociation.Name));
		}
		if ((workflowAssociation.AutoStartCreate || workflowAssociation.AutoStartChange) && string.IsNullOrEmpty(workflowAssociation.InternalNameStatusField))
		{
			workflowAssociation.InternalNameStatusField = ParentList.CreateWorkflowStatusColumn(workflowAssociation);
		}
		try
		{
			AddCore(workflowAssociation, workflowAssociation.Id, ParentList, forceUtilityListCreation: true);
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONOTHERLISTS);
		}
		catch
		{
			ParentList.DeleteWorkflowStatusColumn(workflowAssociation);
			throw;
		}
		return this[workflowAssociation.Id];
	}

	public override void Update(SPWorkflowAssociation workflowAssociation)
	{
		if (ParentList == null)
		{
			throw new ArgumentNullException();
		}
		if (ParentList.HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("Update", GetType());
		}
		SPSecurity.SetListInHttpContext(HttpContext.Current, ParentList.InternalName);
		try
		{
			SPField sPField = null;
			if (!string.IsNullOrEmpty(workflowAssociation.InternalNameStatusField))
			{
				sPField = ParentList.Fields.GetFieldByInternalName(workflowAssociation.InternalNameStatusField);
			}
			if (sPField != null && sPField.Title != workflowAssociation.Name)
			{
				sPField.Title = workflowAssociation.Name;
				sPField.Update();
			}
		}
		catch (ArgumentException)
		{
		}
		UpdateCore(workflowAssociation.Id, workflowAssociation, ParentList);
	}

	public override void Remove(Guid associationId)
	{
		if (base.ParentWeb == null)
		{
			throw new ArgumentNullException();
		}
		if (ParentList == null)
		{
			throw new ArgumentNullException();
		}
		if (ParentList.HasExternalDataSource)
		{
			SPExternalList.ThrowNotSupportedExceptionForMethod("Remove", GetType());
		}
		ULS.SendTraceTag(4264598u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPListWorkflowAssociationCollection.Remove: Removing workflow status column from list {0} on site {1} for workflow association {2}", ParentList.ID, base.ParentWeb.ID, associationId);
		ParentList.DeleteWorkflowStatusColumn(this[associationId]);
		SPSecurity.SetListInHttpContext(HttpContext.Current, ParentList.InternalName);
		ULS.SendTraceTag(4264599u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPListWorkflowAssociationCollection.Remove: Removing workflow association {0} from list {1} on site {2}", associationId, ParentList.ID, base.ParentWeb.ID);
		SPRequest request = base.ParentWeb.Request;
		request.DeleteWorkflowAssociation(base.ParentWeb.Url, associationId);
		base.ParentWeb.Lists.SetListsStateAsDirty();
		MakeDirty();
	}

	internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
	{
		if (ParentList == null)
		{
			throw new ArgumentNullException();
		}
		if (ParentList.HasExternalDataSource)
		{
			columnCount = 0u;
			rowCount = 0u;
			variantAssociation = null;
		}
		else
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, ParentList.InternalName);
			GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
		}
	}

	internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint columnCount, out uint rowCount, out object variantAssociations)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantAssociations = null;
		try
		{
			SPWeb parentWeb = base.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPList parentList = ParentList;
			if (parentList == null)
			{
				throw new ArgumentNullException();
			}
			if (!parentList.HasExternalDataSource)
			{
				SPRequest request = parentWeb.Request;
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				request.GetListWorkflowAssociationsAsSafeArray(parentWeb.Url, parentList.ID, out columnCount, out rowCount, out variantAssociations);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926050099u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0}", ex.Message);
		}
	}
}
