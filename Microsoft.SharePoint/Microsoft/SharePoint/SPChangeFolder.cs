using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D2 RID: 4818
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeFolder", ServerTypeId = "{3b97573d-cee5-446a-853d-57ea0acf8aa4}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeFolder : SPChange
	{
		// Token: 0x0600BE5C RID: 48732 RVA: 0x004D0F0F File Offset: 0x004CF10F
		internal SPChangeFolder(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x1700390B RID: 14603
		// (get) Token: 0x0600BE5D RID: 48733 RVA: 0x004D0F1A File Offset: 0x004CF11A
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x1700390C RID: 14604
		// (get) Token: 0x0600BE5E RID: 48734 RVA: 0x004D0F22 File Offset: 0x004CF122
		[ClientCallable]
		public Guid UniqueId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the DocId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalUniqueId;
			}
		}

		// Token: 0x1700390D RID: 14605
		// (get) Token: 0x0600BE5F RID: 48735 RVA: 0x004D0F2A File Offset: 0x004CF12A
		public Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x1700390E RID: 14606
		// (get) Token: 0x0600BE60 RID: 48736 RVA: 0x004D0F32 File Offset: 0x004CF132
		[PoundPercentUnsafe(ID = "0cee1ed6-ce9c-4498-a790-45daa9d4a6da", AlternateNotImplemented = true)]
		internal string ServerRelativeUrl
		{
			get
			{
				return "/" + base.InternalUrl;
			}
		}

		// Token: 0x1700390F RID: 14607
		// (get) Token: 0x0600BE61 RID: 48737 RVA: 0x004D0F44 File Offset: 0x004CF144
		internal Guid? Guid0
		{
			get
			{
				if (this.m_row[(int)((UIntPtr)7)] == null || this.m_row[(int)((UIntPtr)7)] is DBNull)
				{
					return null;
				}
				return new Guid?((Guid)this.m_row[(int)((UIntPtr)7)]);
			}
		}
	}
}
