using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035C2 RID: 13762
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class AssociationReferenceCollection : IEnumerable<AssociationGroupAssociationReference>, IEnumerable
	{
		// Token: 0x0601FFDF RID: 131039 RVA: 0x00B15D98 File Offset: 0x00B13F98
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

		// Token: 0x0601FFE0 RID: 131040 RVA: 0x00B15DD6 File Offset: 0x00B13FD6
		public IEnumerator<AssociationGroupAssociationReference> GetEnumerator()
		{
			this.EnsureAssociationReferences();
			return this.associationReferences.GetEnumerator();
		}

		// Token: 0x0601FFE1 RID: 131041 RVA: 0x00B15DE9 File Offset: 0x00B13FE9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<AssociationGroupAssociationReference>)this).GetEnumerator();
		}

		// Token: 0x0601FFE2 RID: 131042 RVA: 0x00B15DF1 File Offset: 0x00B13FF1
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
			return this.associationGroup.AddAssociationReference(associationName, entityReference.Name, entityReference.Namespace, isReverse);
		}

		// Token: 0x0601FFE3 RID: 131043 RVA: 0x00B15E30 File Offset: 0x00B14030
		private void EnsureAssociationReferences()
		{
			this.associationReferences.Clear();
			AssociationReferenceStruct[] associationReferencesForAssociationGroup = this.metadataCatalog.ServiceApplicationProxy.GetAssociationReferencesForAssociationGroup(this.associationGroup.Id, this.metadataCatalog.PartitionId);
			foreach (AssociationReferenceStruct associationReferenceStruct in associationReferencesForAssociationGroup)
			{
				this.associationReferences.Add(new AssociationGroupAssociationReference(associationReferenceStruct, this.metadataCatalog));
			}
		}

		// Token: 0x0401A3CD RID: 107469
		private AssociationGroup associationGroup;

		// Token: 0x0401A3CE RID: 107470
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A3CF RID: 107471
		private IList<AssociationGroupAssociationReference> associationReferences = new List<AssociationGroupAssociationReference>(5);
	}
}
