using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AssociationCollection : IEnumerable<Association>, IEnumerable
{
	private AdministrationMetadataCatalog metadataCatalog;

	private Entity entity;

	private byte entityRole;

	private bool activeOnly;

	private IList<Association> associations = new List<Association>(5);

	internal AssociationCollection(Entity entity, byte entityRole, bool activeOnly, AdministrationMetadataCatalog metadataCatalog)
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
		this.entityRole = entityRole;
		if (this.entityRole != 1 && this.entityRole != 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AssociationCollection_EntityRoleNotValid"), "entityRole");
		}
		this.activeOnly = activeOnly;
	}

	public IEnumerator<Association> GetEnumerator()
	{
		EnsureAssociations(entity, entityRole, activeOnly);
		return associations.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Association>)this).GetEnumerator();
	}

	private void EnsureAssociations(Entity entity2, byte entityRole2, bool activeOnly2)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		associations.Clear();
		AssociationStruct[] associationsForEntityAndRole = metadataCatalog.ServiceApplicationProxy.GetAssociationsForEntityAndRole(entity2.Id, entityRole2, activeOnly2, metadataCatalog.PartitionId);
		AssociationStruct[] array = associationsForEntityAndRole;
		foreach (AssociationStruct associationStruct in array)
		{
			associations.Add(new Association(associationStruct.Id, associationStruct.Name, associationStruct.IsCached, associationStruct.ObjectVersion, associationStruct.MethodId, associationStruct.ReturnTypeDescriptorId, associationStruct.MethodInstanceType, metadataCatalog));
		}
	}
}
