using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035BD RID: 13757
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class AssociationCollection : IEnumerable<Association>, IEnumerable
	{
		// Token: 0x0601FFB6 RID: 130998 RVA: 0x00B1537C File Offset: 0x00B1357C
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

		// Token: 0x0601FFB7 RID: 130999 RVA: 0x00B15405 File Offset: 0x00B13605
		public IEnumerator<Association> GetEnumerator()
		{
			this.EnsureAssociations(this.entity, this.entityRole, this.activeOnly);
			return this.associations.GetEnumerator();
		}

		// Token: 0x0601FFB8 RID: 131000 RVA: 0x00B1542A File Offset: 0x00B1362A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Association>)this).GetEnumerator();
		}

		// Token: 0x0601FFB9 RID: 131001 RVA: 0x00B15434 File Offset: 0x00B13634
		private void EnsureAssociations(Entity entity2, byte entityRole2, bool activeOnly2)
		{
			this.associations.Clear();
			AssociationStruct[] associationsForEntityAndRole = this.metadataCatalog.ServiceApplicationProxy.GetAssociationsForEntityAndRole(entity2.Id, entityRole2, activeOnly2, this.metadataCatalog.PartitionId);
			foreach (AssociationStruct associationStruct in associationsForEntityAndRole)
			{
				this.associations.Add(new Association(associationStruct.Id, associationStruct.Name, associationStruct.IsCached, associationStruct.ObjectVersion, associationStruct.MethodId, associationStruct.ReturnTypeDescriptorId, associationStruct.MethodInstanceType, this.metadataCatalog));
			}
		}

		// Token: 0x0401A3BA RID: 107450
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A3BB RID: 107451
		private Entity entity;

		// Token: 0x0401A3BC RID: 107452
		private byte entityRole;

		// Token: 0x0401A3BD RID: 107453
		private bool activeOnly;

		// Token: 0x0401A3BE RID: 107454
		private IList<Association> associations = new List<Association>(5);
	}
}
