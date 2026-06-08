using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C1 RID: 13761
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class AssociationGroupCollection : IEnumerable<AssociationGroup>, IEnumerable
	{
		// Token: 0x0601FFDA RID: 131034 RVA: 0x00B15C8C File Offset: 0x00B13E8C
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

		// Token: 0x0601FFDB RID: 131035 RVA: 0x00B15CDA File Offset: 0x00B13EDA
		public IEnumerator<AssociationGroup> GetEnumerator()
		{
			this.EnsureAssociationGroups();
			return this.associationGroups.GetEnumerator();
		}

		// Token: 0x0601FFDC RID: 131036 RVA: 0x00B15CED File Offset: 0x00B13EED
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<AssociationGroup>)this).GetEnumerator();
		}

		// Token: 0x0601FFDD RID: 131037 RVA: 0x00B15CF5 File Offset: 0x00B13EF5
		public AssociationGroup Create(string name, bool isCached)
		{
			return AssociationGroup.Create(name, isCached, this.entity, this.metadataCatalog);
		}

		// Token: 0x0601FFDE RID: 131038 RVA: 0x00B15D0C File Offset: 0x00B13F0C
		private void EnsureAssociationGroups()
		{
			this.associationGroups.Clear();
			AssociationGroupStruct[] associationGroupsForEntity = this.metadataCatalog.ServiceApplicationProxy.GetAssociationGroupsForEntity(this.entity.Id, this.entity.MetadataCatalog.PartitionId);
			foreach (AssociationGroupStruct associationGroupStruct in associationGroupsForEntity)
			{
				this.associationGroups.Add(new AssociationGroup(associationGroupStruct.Id, associationGroupStruct.Name, associationGroupStruct.IsCached, associationGroupStruct.ObjectVersion, associationGroupStruct.EntityId, this.metadataCatalog));
			}
		}

		// Token: 0x0401A3CA RID: 107466
		private Entity entity;

		// Token: 0x0401A3CB RID: 107467
		private IList<AssociationGroup> associationGroups = new List<AssociationGroup>(5);

		// Token: 0x0401A3CC RID: 107468
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
