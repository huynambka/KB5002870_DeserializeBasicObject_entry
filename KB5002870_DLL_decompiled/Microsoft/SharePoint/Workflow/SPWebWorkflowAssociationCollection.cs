using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
internal class SPWebWorkflowAssociationCollection : SPWorkflowAssociationCollection
{
	internal override SPWorkflowAssociationCollectionType CollectionType => SPWorkflowAssociationCollectionType.Web;

	public SPWebWorkflowAssociationCollection(SPWeb parentWeb)
	{
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		m_parentWeb = parentWeb;
		m_parentSite = m_parentWeb.Site;
	}

	public SPWebWorkflowAssociationCollection(SPWeb parentWeb, SPWorkflowAssociationCollection oldColl)
	{
		if (parentWeb == null)
		{
			throw new ArgumentNullException();
		}
		m_parentWeb = parentWeb;
		m_parentSite = m_parentWeb.Site;
		InitFromArrData(23u, oldColl.dwCount, oldColl.arrData);
	}

	public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
	{
		if (workflowAssociation == null)
		{
			throw new ArgumentNullException("workflowAssociation");
		}
		if (base.ParentWeb == null)
		{
			throw new ArgumentNullException();
		}
		if (GetAssociationByName(workflowAssociation.Name, base.ParentWeb.Locale) != null)
		{
			throw new ArgumentException(SPResource.GetString("DuplicateWorkflowNameDetected", workflowAssociation.Name));
		}
		workflowAssociation.ParentCollection = this;
		try
		{
			AddCore(workflowAssociation, workflowAssociation.Id, null, forceUtilityListCreation: true);
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWONSITE);
		}
		catch
		{
			throw;
		}
		return this[workflowAssociation.Id];
	}

	public override void Update(SPWorkflowAssociation workflowAssociation)
	{
		UpdateCore(workflowAssociation.Id, workflowAssociation, null);
	}

	public override void Remove(Guid associationId)
	{
		if (base.ParentWeb == null)
		{
			throw new ArgumentNullException();
		}
		ULS.SendTraceTag(4264601u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWebWorkflowAssociationCollection.Remove: Removing workflow association {0} from site {1}", associationId, base.ParentWeb.ID);
		SPRequest request = base.ParentWeb.Request;
		request.DeleteWorkflowAssociation(base.ParentWeb.Url, associationId);
		MakeDirty();
	}

	internal override void GetAssociation(Guid associationIdToFetch, out uint columnCount, out uint rowCount, out object variantAssociation)
	{
		if (ParentList == null)
		{
			throw new ArgumentNullException();
		}
		GetAssociationCore(associationIdToFetch, out columnCount, out rowCount, out variantAssociation);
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
			SPRequest request = parentWeb.Request;
			request.GetSiteWorkflowAssociationsAsSafeArray(parentWeb.Url, out columnCount, out rowCount, out variantAssociations);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1919839348u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, ex.Message);
		}
	}
}
