using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class EntityReferenceCollection : IEnumerable<EntityReference>, IEnumerable
{
	private Association association;

	private AdministrationMetadataCatalog metadataCatalog;

	private IList<EntityReference> entityReferences = new List<EntityReference>(5);

	internal EntityReferenceCollection(Association association, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		this.metadataCatalog = metadataCatalog;
		this.association = association;
	}

	public IEnumerator<EntityReference> GetEnumerator()
	{
		EnsureEntityReferences();
		return entityReferences.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<EntityReference>)this).GetEnumerator();
	}

	private void EnsureEntityReferences()
	{
		entityReferences.Clear();
		AssociationMemberStruct[] associationMembersInRole = metadataCatalog.ServiceApplicationProxy.GetAssociationMembersInRole(association.Id, 0, metadataCatalog.PartitionId);
		AssociationMemberStruct[] array = associationMembersInRole;
		foreach (AssociationMemberStruct associationMemberStruct in array)
		{
			if (associationMemberStruct.EntityId != 0)
			{
				entityReferences.Add(new EntityReference(associationMemberStruct.EntityId, metadataCatalog));
			}
			else
			{
				entityReferences.Add(new EntityReference(associationMemberStruct._EntityNamespace, associationMemberStruct._EntityName, metadataCatalog));
			}
		}
	}
}
