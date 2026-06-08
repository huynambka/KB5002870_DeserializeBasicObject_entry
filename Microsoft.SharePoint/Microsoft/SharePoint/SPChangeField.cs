using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D9 RID: 4825
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeField", ServerTypeId = "{8d687151-6601-4ad0-9e94-91448e3e2749}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeField : SPChange
	{
		// Token: 0x0600BE73 RID: 48755 RVA: 0x004D1127 File Offset: 0x004CF327
		internal SPChangeField(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x1700391D RID: 14621
		// (get) Token: 0x0600BE74 RID: 48756 RVA: 0x004D1132 File Offset: 0x004CF332
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x1700391E RID: 14622
		// (get) Token: 0x0600BE75 RID: 48757 RVA: 0x004D113C File Offset: 0x004CF33C
		[ClientCallable(Name = "FieldId")]
		public Guid Id
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the ContentTypeId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				object obj = this.m_row[(int)((UIntPtr)9)];
				if (obj is DBNull)
				{
					throw new NotSupportedException();
				}
				return new Guid((byte[])obj);
			}
		}

		// Token: 0x1700391F RID: 14623
		// (get) Token: 0x0600BE76 RID: 48758 RVA: 0x004D116D File Offset: 0x004CF36D
		internal Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}
	}
}
