using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012CE RID: 4814
	[ClientCallableType(Name = "ChangeWeb", ServerTypeId = "{e7fa8647-bde1-474c-93b1-1ef9ce5cf02c}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeWeb : SPChange
	{
		// Token: 0x0600BE46 RID: 48710 RVA: 0x004D0BFC File Offset: 0x004CEDFC
		internal SPChangeWeb(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x170038F8 RID: 14584
		// (get) Token: 0x0600BE47 RID: 48711 RVA: 0x004D0C07 File Offset: 0x004CEE07
		[ClientCallable(Name = "WebId")]
		public Guid Id
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x170038F9 RID: 14585
		// (get) Token: 0x0600BE48 RID: 48712 RVA: 0x004D0C0F File Offset: 0x004CEE0F
		internal Guid RootFolderId
		{
			get
			{
				return base.InternalUniqueId;
			}
		}
	}
}
