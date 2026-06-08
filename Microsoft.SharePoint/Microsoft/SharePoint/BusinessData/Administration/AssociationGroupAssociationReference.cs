using System;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C0 RID: 13760
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class AssociationGroupAssociationReference : AssociationReference
	{
		// Token: 0x0601FFCF RID: 131023 RVA: 0x00B15AA8 File Offset: 0x00B13CA8
		internal AssociationGroupAssociationReference(AssociationReferenceStruct refStruct, AdministrationMetadataCatalog catalog)
			: base(refStruct._AssociationName, new EntityReference(refStruct._EntityNamespace, refStruct._EntityName, catalog), catalog)
		{
			this.isReverse = refStruct.IsReverse;
			this.id = refStruct.Id;
			this.associationGroupId = refStruct.AssociationGroupId;
			this.associationGroupObjectVersion = refStruct.AssociationGroupObjectVersion;
		}

		// Token: 0x0601FFD0 RID: 131024 RVA: 0x00B15B04 File Offset: 0x00B13D04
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
			this.id = associationGroupAssociationReferenceId;
			this.associationGroupId = associationGroupId;
			this.associationGroupObjectVersion = associationGroupObjectVersion;
		}

		// Token: 0x1700A435 RID: 42037
		// (get) Token: 0x0601FFD1 RID: 131025 RVA: 0x00B15B65 File Offset: 0x00B13D65
		internal uint Id
		{
			get
			{
				return this.id;
			}
		}

		// Token: 0x1700A436 RID: 42038
		// (get) Token: 0x0601FFD2 RID: 131026 RVA: 0x00B15B6D File Offset: 0x00B13D6D
		internal uint AssociationGroupId
		{
			get
			{
				return this.associationGroupId;
			}
		}

		// Token: 0x1700A437 RID: 42039
		// (get) Token: 0x0601FFD3 RID: 131027 RVA: 0x00B15B75 File Offset: 0x00B13D75
		internal int AssociationGroupObjectVersion
		{
			get
			{
				return this.associationGroupObjectVersion;
			}
		}

		// Token: 0x1700A438 RID: 42040
		// (get) Token: 0x0601FFD4 RID: 131028 RVA: 0x00B15B7D File Offset: 0x00B13D7D
		public bool IsReverse
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
				}
				return this.isReverse;
			}
		}

		// Token: 0x1700A439 RID: 42041
		// (get) Token: 0x0601FFD5 RID: 131029 RVA: 0x00B15BA2 File Offset: 0x00B13DA2
		public override string Name
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
				}
				return base.Name;
			}
		}

		// Token: 0x1700A43A RID: 42042
		// (get) Token: 0x0601FFD6 RID: 131030 RVA: 0x00B15BC7 File Offset: 0x00B13DC7
		public override EntityReference EntityReference
		{
			get
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
				}
				return base.EntityReference;
			}
		}

		// Token: 0x0601FFD7 RID: 131031 RVA: 0x00B15BEC File Offset: 0x00B13DEC
		public override Association TryGetAssociation()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			return base.TryGetAssociation();
		}

		// Token: 0x0601FFD8 RID: 131032 RVA: 0x00B15C11 File Offset: 0x00B13E11
		public override Association GetAssociation()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			return base.GetAssociation();
		}

		// Token: 0x0601FFD9 RID: 131033 RVA: 0x00B15C38 File Offset: 0x00B13E38
		public void Delete()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(AssociationGroupAssociationReference).FullName);
			}
			AssociationReferenceStruct associationReferenceStruct = new AssociationReferenceStruct(this);
			base.Catalog.ServiceApplicationProxy.DeleteAssociationReferenceFromAssociationGroup(associationReferenceStruct, base.Catalog.PartitionId);
			this.disposed = true;
		}

		// Token: 0x0401A3C5 RID: 107461
		private bool isReverse;

		// Token: 0x0401A3C6 RID: 107462
		private uint id;

		// Token: 0x0401A3C7 RID: 107463
		private bool disposed;

		// Token: 0x0401A3C8 RID: 107464
		private uint associationGroupId;

		// Token: 0x0401A3C9 RID: 107465
		private int associationGroupObjectVersion;
	}
}
