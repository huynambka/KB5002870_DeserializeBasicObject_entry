using System;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AssociationGroupAssociationReference : AssociationReference
{
	private bool isReverse;

	private uint id;

	private bool disposed;

	private uint associationGroupId;

	private int associationGroupObjectVersion;

	internal uint Id => id;

	internal uint AssociationGroupId => associationGroupId;

	internal int AssociationGroupObjectVersion => associationGroupObjectVersion;

	public bool IsReverse
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			return isReverse;
		}
	}

	public override string Name
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			return base.Name;
		}
	}

	public override EntityReference EntityReference
	{
		get
		{
			if (disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			return base.EntityReference;
		}
	}

	internal AssociationGroupAssociationReference(AssociationReferenceStruct refStruct, AdministrationMetadataCatalog catalog)
		: base(refStruct._AssociationName, new EntityReference(refStruct._EntityNamespace, refStruct._EntityName, catalog), catalog)
	{
		isReverse = refStruct.IsReverse;
		id = refStruct.Id;
		associationGroupId = refStruct.AssociationGroupId;
		associationGroupObjectVersion = refStruct.AssociationGroupObjectVersion;
	}

	internal AssociationGroupAssociationReference(string associationGroupAssociationName, EntityReference associationGroupAssociationEntityReference, bool isReverse, uint associationGroupAssociationReferenceId, uint associationGroupId, int associationGroupObjectVersion, AdministrationMetadataCatalog catalog)
		: base(associationGroupAssociationName, associationGroupAssociationEntityReference, catalog)
	{
		if (associationGroupAssociationName == null)
		{
			throw new ArgumentNullException("identifierName");
		}
		if (associationGroupAssociationEntityReference == null)
		{
			throw new ArgumentNullException("identifierEntityReference");
		}
		if (catalog == null)
		{
			throw new ArgumentNullException("catalog");
		}
		this.isReverse = isReverse;
		id = associationGroupAssociationReferenceId;
		this.associationGroupId = associationGroupId;
		this.associationGroupObjectVersion = associationGroupObjectVersion;
	}

	public override Association TryGetAssociation()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
		}
		return base.TryGetAssociation();
	}

	public override Association GetAssociation()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
		}
		return base.GetAssociation();
	}

	public void Delete()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
		}
		AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(this);
		base.Catalog.ServiceApplicationProxy.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, base.Catalog.PartitionId);
		disposed = true;
	}
}
