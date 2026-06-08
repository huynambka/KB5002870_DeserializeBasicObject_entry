using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012DC RID: 4828
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeView", ServerTypeId = "{865f3490-f526-4452-88e2-6e33357bae50}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeView : SPChange
	{
		// Token: 0x0600BE7B RID: 48763 RVA: 0x004D124A File Offset: 0x004CF44A
		internal SPChangeView(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003923 RID: 14627
		// (get) Token: 0x0600BE7C RID: 48764 RVA: 0x004D1255 File Offset: 0x004CF455
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x17003924 RID: 14628
		// (get) Token: 0x0600BE7D RID: 48765 RVA: 0x004D125D File Offset: 0x004CF45D
		[ClientCallable]
		public Guid ListId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ListId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x17003925 RID: 14629
		// (get) Token: 0x0600BE7E RID: 48766 RVA: 0x004D1265 File Offset: 0x004CF465
		[ClientCallable(Name = "ViewId")]
		public Guid Id
		{
			get
			{
				return (Guid)this.m_row[(int)((UIntPtr)7)];
			}
		}
	}
}
