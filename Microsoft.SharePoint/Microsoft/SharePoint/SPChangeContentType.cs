using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012D8 RID: 4824
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeContentType", ServerTypeId = "{b50ef7a3-7f78-4afc-91ef-616591de9e4d}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeContentType : SPChange
	{
		// Token: 0x0600BE6F RID: 48751 RVA: 0x004D10F6 File Offset: 0x004CF2F6
		internal SPChangeContentType(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x1700391A RID: 14618
		// (get) Token: 0x0600BE70 RID: 48752 RVA: 0x004D1101 File Offset: 0x004CF301
		[ClientCallable]
		public Guid WebId
		{
			[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(NotSupportedException), Condition = "Thrown if the WebId in the SPChangeCollection's ChangeFields is null.")]
			get
			{
				return base.InternalWebId;
			}
		}

		// Token: 0x1700391B RID: 14619
		// (get) Token: 0x0600BE71 RID: 48753 RVA: 0x004D1109 File Offset: 0x004CF309
		[ClientCallableProperty(Name = "ContentTypeId")]
		public SPContentTypeId Id
		{
			get
			{
				return new SPContentTypeId((byte[])this.m_row[(int)((UIntPtr)9)]);
			}
		}

		// Token: 0x1700391C RID: 14620
		// (get) Token: 0x0600BE72 RID: 48754 RVA: 0x004D111F File Offset: 0x004CF31F
		internal Guid ListId
		{
			get
			{
				return base.InternalListId;
			}
		}
	}
}
