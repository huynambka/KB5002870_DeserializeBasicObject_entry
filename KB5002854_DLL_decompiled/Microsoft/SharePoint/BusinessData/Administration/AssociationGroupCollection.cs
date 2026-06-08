using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AssociationGroupCollection : IEnumerable<AssociationGroup>, IEnumerable
{
	private Entity entity;

	private IList<AssociationGroup> associationGroups = new List<AssociationGroup>(5);

	private AdministrationMetadataCatalog metadataCatalog;

	internal AssociationGroupCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		this.metadataCatalog = metadataCatalog;
		this.entity = entity;
		if (this.entity == null)
		{
			throw new ArgumentNullException("entity");
		}
	}

	public IEnumerator<AssociationGroup> GetEnumerator()
	{
		EnsureAssociationGroups();
		return associationGroups.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<AssociationGroup>)this).GetEnumerator();
	}

	public AssociationGroup Create(string name, bool isCached)
	{
		return AssociationGroup.Create(name, isCached, entity, metadataCatalog);
	}

	private void EnsureAssociationGroups()
	{
		associationGroups.Clear();
		AssociationGroupStruct[] associationGroupsForEntity = metadataCatalog.ServiceApplicationProxy.GetAssociationGroupsForEntity(entity.Id, entity.MetadataCatalog.PartitionId);
		AssociationGroupStruct[] array = associationGroupsForEntity;
		foreach (AssociationGroupStruct associationGroupStruct in array)
		{
			associationGroups.Add(new AssociationGroup(associationGroupStruct.Id, associationGroupStruct.Name, associationGroupStruct.IsCached, associationGroupStruct.ObjectVersion, associationGroupStruct.EntityId, metadataCatalog));
		}
	}
}
