using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003642 RID: 13890
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class UnboundAssociationGroupAssociationReference : UnboundAssociationReference
	{
		// Token: 0x06020413 RID: 132115 RVA: 0x00B2D942 File Offset: 0x00B2BB42
		public UnboundAssociationGroupAssociationReference(string associationName, string associationEntityName, string associationEntityNamespace, bool isReverse)
			: base(associationName, new UnboundEntityReference(associationEntityNamespace, associationEntityName))
		{
			this.isReverse = isReverse;
		}

		// Token: 0x1700A514 RID: 42260
		// (get) Token: 0x06020414 RID: 132116 RVA: 0x00B2D95A File Offset: 0x00B2BB5A
		public bool IsReverse
		{
			get
			{
				return this.isReverse;
			}
		}

		// Token: 0x0401A57A RID: 107898
		private bool isReverse;
	}
}
