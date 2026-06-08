using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251E RID: 9502
	[SubsetCallableType]
	internal class SPReadOnlyWorkflowAssociationCollection : SPWorkflowAssociationCollection
	{
		// Token: 0x06017533 RID: 95539 RVA: 0x008E87F0 File Offset: 0x008E69F0
		public SPReadOnlyWorkflowAssociationCollection(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentWeb = web;
			this.m_parentSite = this.m_parentWeb.Site;
			base.InitFromArrData(0U, 0U, null);
		}

		// Token: 0x06017534 RID: 95540 RVA: 0x008E8822 File Offset: 0x008E6A22
		public SPReadOnlyWorkflowAssociationCollection(SPWeb web, SPWorkflowAssociationCollection oldColl)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_parentWeb = web;
			this.m_parentSite = this.m_parentWeb.Site;
			base.InitFromArrData(23U, oldColl.dwCount, oldColl.arrData);
		}

		// Token: 0x06017535 RID: 95541 RVA: 0x008E885F File Offset: 0x008E6A5F
		public override SPWorkflowAssociation Add(SPWorkflowAssociation workflowAssociation)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
		}

		// Token: 0x06017536 RID: 95542 RVA: 0x008E8876 File Offset: 0x008E6A76
		public override void Update(SPWorkflowAssociation workflowAssociation)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
		}

		// Token: 0x06017537 RID: 95543 RVA: 0x008E888D File Offset: 0x008E6A8D
		public override void Remove(Guid associationId)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection", new object[0]));
		}

		// Token: 0x17006F80 RID: 28544
		// (get) Token: 0x06017538 RID: 95544 RVA: 0x008E88A4 File Offset: 0x008E6AA4
		internal override SPWorkflowAssociationCollectionType CollectionType
		{
			get
			{
				return SPWorkflowAssociationCollectionType.Web;
			}
		}

		// Token: 0x06017539 RID: 95545 RVA: 0x008E88A7 File Offset: 0x008E6AA7
		internal override void GetAssociation(Guid associationIdToFetch, out uint pdwColCount, out uint pdwRowCount, out object pvarAssociation)
		{
			base.GetAssociationCore(associationIdToFetch, out pdwColCount, out pdwRowCount, out pvarAssociation);
		}

		// Token: 0x0601753A RID: 95546 RVA: 0x008E88B4 File Offset: 0x008E6AB4
		internal override void GetWorkflowAssociations(SPWorkflowAssociationCollection workflowAssociations, out uint pdwColCount, out uint pdwRowCount, out object pvarAssociations)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17006F81 RID: 28545
		public override SPWorkflowAssociation this[Guid associationId]
		{
			get
			{
				SPWorkflowAssociation spworkflowAssociation = base[associationId];
				if (spworkflowAssociation == null && associationId != Guid.Empty)
				{
					if (this.m_templateDict == null)
					{
						this.m_templateDict = new HybridDictionary();
					}
					spworkflowAssociation = new SPWorkflowAssociation(this, associationId);
					this.m_templateDict.Add(associationId, spworkflowAssociation);
				}
				return spworkflowAssociation;
			}
		}
	}
}
