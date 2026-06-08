using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D3 RID: 4819
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeAlert", ServerTypeId = "{04f51ef5-013c-4e05-b23f-a9719e69a49a}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeAlert : SPChange
	{
		// Token: 0x0600BE62 RID: 48738 RVA: 0x004D0F89 File Offset: 0x004CF189
		internal SPChangeAlert(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003910 RID: 14608
		// (get) Token: 0x0600BE63 RID: 48739 RVA: 0x004D0F94 File Offset: 0x004CF194
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x17003911 RID: 14609
		// (get) Token: 0x0600BE64 RID: 48740 RVA: 0x004D0F9C File Offset: 0x004CF19C
		[ClientCallable(Name = "AlertId")]
		public Guid Id
		{
			get
			{
				return (Guid)this.m_row[(int)((UIntPtr)7)];
			}
		}

		// Token: 0x17003912 RID: 14610
		// (get) Token: 0x0600BE65 RID: 48741 RVA: 0x004D0FAC File Offset: 0x004CF1AC
		public Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}
	}
}
