using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035CC RID: 13772
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class EntityReferenceCollection : IEnumerable<EntityReference>, IEnumerable
	{
		// Token: 0x06020065 RID: 131173 RVA: 0x00B18357 File Offset: 0x00B16557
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

		// Token: 0x06020066 RID: 131174 RVA: 0x00B18395 File Offset: 0x00B16595
		public IEnumerator<EntityReference> GetEnumerator()
		{
			this.EnsureEntityReferences();
			return this.entityReferences.GetEnumerator();
		}

		// Token: 0x06020067 RID: 131175 RVA: 0x00B183A8 File Offset: 0x00B165A8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<EntityReference>)this).GetEnumerator();
		}

		// Token: 0x06020068 RID: 131176 RVA: 0x00B183B0 File Offset: 0x00B165B0
		private void EnsureEntityReferences()
		{
			this.entityReferences.Clear();
			AssociationMemberStruct[] associationMembersInRole = this.metadataCatalog.ServiceApplicationProxy.GetAssociationMembersInRole(this.association.Id, 0, this.metadataCatalog.PartitionId);
			foreach (AssociationMemberStruct associationMemberStruct in associationMembersInRole)
			{
				if (associationMemberStruct.EntityId != 0U)
				{
					this.entityReferences.Add(new EntityReference(associationMemberStruct.EntityId, this.metadataCatalog));
				}
				else
				{
					this.entityReferences.Add(new EntityReference(associationMemberStruct._EntityNamespace, associationMemberStruct._EntityName, this.metadataCatalog));
				}
			}
		}

		// Token: 0x0401A3FC RID: 107516
		private Association association;

		// Token: 0x0401A3FD RID: 107517
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A3FE RID: 107518
		private IList<EntityReference> entityReferences = new List<EntityReference>(5);
	}
}
