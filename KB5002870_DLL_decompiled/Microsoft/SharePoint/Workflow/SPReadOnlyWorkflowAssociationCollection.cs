using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[SubsetCallableType]
internal class SPReadOnlyWorkflowAssociationCollection : SPWorkflowAssociationCollection
{
	internal override SPWorkflowAssociationCollectionType CollectionType => SPWorkflowAssociationCollectionType.Web;

	public override SPWorkflowAssociation this[Guid associationId]
	{
		get
		{
			SPWorkflowAssociation sPWorkflowAssociation = base[associationId];
			if (sPWorkflowAssociation == null && associationId != Guid.Empty)
			{
				if (m_templateDict == null)
				{
					m_templateDict = new HybridDictionary();
				}
				sPWorkflowAssociation = new SPWorkflowAssociation(this, associationId);
				m_templateDict.Add(associationId, sPWorkflowAssociation);
			}
			return sPWorkflowAssociation;
		}
	}

	public SPReadOnlyWorkflowAssociationCollection(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		m_parentWeb = web;
		m_parentSite = m_parentWeb.Site;
		InitFromArrData(0u, 0u, null);
	}

	public SPReadOnlyWorkflowAssociationCollection(SPWeb web, SPWorkflowAssociationCollection oldColl)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		m_parentWeb = web;
		m_parentSite = m_parentWeb.Site;
		InitFromArrData(23u, oldColl.dwCount, oldColl.arrData);
	}

	public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
	{
		throw new SPException(SPResource.GetString("CannotModifyCollection"));
	}

	public override void Update(SPWorkflowAssociation workflowAssociation)
	{
		throw new SPException(SPResource.GetString("CannotModifyCollection"));
	}

	public override void Remove(Guid associationId)
	{
		throw new SPException(SPResource.GetString("CannotModifyCollection"));
	}

	internal override void GetAssociation(Guid associationIdToFetch, out uint pdwColCount, out uint pdwRowCount, out object pvarAssociation)
	{
		GetAssociationCore(associationIdToFetch, out pdwColCount, out pdwRowCount, out pvarAssociation);
	}

	internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint pdwColCount, out uint pdwRowCount, out object pvarAssociations)
	{
		throw new NotImplementedException();
	}
}
