using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D1 RID: 4817
	[ClientCallableType(Name = "ChangeFile", ServerTypeId = "{59dd36eb-9235-4dad-a8fd-26d3c11a6a18}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeFile : SPChange
	{
		// Token: 0x0600BE57 RID: 48727 RVA: 0x004D0EDA File Offset: 0x004CF0DA
		internal SPChangeFile(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003907 RID: 14599
		// (get) Token: 0x0600BE58 RID: 48728 RVA: 0x004D0EE5 File Offset: 0x004CF0E5
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x17003908 RID: 14600
		// (get) Token: 0x0600BE59 RID: 48729 RVA: 0x004D0EED File Offset: 0x004CF0ED
		[ClientCallable]
		public Guid UniqueId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the DocId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalUniqueId;
			}
		}

		// Token: 0x17003909 RID: 14601
		// (get) Token: 0x0600BE5A RID: 48730 RVA: 0x004D0EF5 File Offset: 0x004CF0F5
		public Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}

		// Token: 0x1700390A RID: 14602
		// (get) Token: 0x0600BE5B RID: 48731 RVA: 0x004D0EFD File Offset: 0x004CF0FD
		[PoundPercentUnsafe(ID = "1d367e99-1120-4921-861a-2ca988d2ce7e", AlternateNotImplemented = true)]
		internal string ServerRelativeUrl
		{
			get
			{
				return "/" + base.InternalUrl;
			}
		}
	}
}
