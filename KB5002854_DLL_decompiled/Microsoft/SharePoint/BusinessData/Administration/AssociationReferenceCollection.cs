using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AssociationReferenceCollection : IEnumerable<AssociationGroupAssociationReference>, IEnumerable
{
	private AssociationGroup associationGroup;

	private AdministrationMetadataCatalog metadataCatalog;

	private IList<AssociationGroupAssociationReference> associationReferences = new List<AssociationGroupAssociationReference>(5);

	internal AssociationReferenceCollection(AssociationGroup associationGroup, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if (associationGroup == null)
		{
			throw new ArgumentNullException("associationGroup");
		}
		this.metadataCatalog = metadataCatalog;
		this.associationGroup = associationGroup;
	}

	public IEnumerator<AssociationGroupAssociationReference> GetEnumerator()
	{
		EnsureAssociationReferences();
		return associationReferences.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<AssociationGroupAssociationReference>)this).GetEnumerator();
	}

	public AssociationReference Create(string associationName, EntityReference entityReference, bool isReverse)
	{
		if (string.IsNullOrEmpty(associationName))
		{
			throw new ArgumentNullException("associationName");
		}
		if (entityReference == null)
		{
			throw new ArgumentNullException("entityReference");
		}
		return associationGroup.AddAssociationReference(associationName, entityReference.Name, entityReference.Namespace, isReverse);
	}

	private void EnsureAssociationReferences()
	{
		associationReferences.Clear();
		AssociationReferenceStruct[] associationReferencesForAssociationGroup = metadataCatalog.ServiceApplicationProxy.GetAssociationReferencesForAssociationGroup(associationGroup.Id, metadataCatalog.PartitionId);
		AssociationReferenceStruct[] array = associationReferencesForAssociationGroup;
		foreach (AssociationReferenceStruct refStruct in array)
		{
			associationReferences.Add(new AssociationGroupAssociationReference(refStruct, metadataCatalog));
		}
	}
}
