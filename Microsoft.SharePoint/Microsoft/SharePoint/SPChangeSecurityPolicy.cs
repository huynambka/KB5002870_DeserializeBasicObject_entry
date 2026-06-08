using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012DA RID: 4826
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPChangeSecurityPolicy : SPChange
	{
		// Token: 0x0600BE77 RID: 48759 RVA: 0x004D1175 File Offset: 0x004CF375
		internal SPChangeSecurityPolicy(SPChangeCollection changes, ArrayList rows, int rowIndex)
			: base(changes, rows, rowIndex)
		{
		}

		// Token: 0x17003920 RID: 14624
		// (get) Token: 0x0600BE78 RID: 48760 RVA: 0x004D1180 File Offset: 0x004CF380
		internal Guid? ListId
		{
			get
			{
				Guid? guid = null;
				try
				{
					guid = new Guid?(base.InternalListId);
				}
				catch (NotSupportedException)
				{
				}
				return guid;
			}
		}

		// Token: 0x17003921 RID: 14625
		// (get) Token: 0x0600BE79 RID: 48761 RVA: 0x004D11B8 File Offset: 0x004CF3B8
		internal Guid? WebId
		{
			get
			{
				Guid? guid = null;
				try
				{
					guid = new Guid?(base.InternalWebId);
				}
				catch (NotSupportedException)
				{
				}
				return guid;
			}
		}

		// Token: 0x17003922 RID: 14626
		// (get) Token: 0x0600BE7A RID: 48762 RVA: 0x004D11F0 File Offset: 0x004CF3F0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
		internal SPBasePermissions? PermMaskDiff
		{
			get
			{
				object obj = this.m_row[(int)((UIntPtr)8)];
				object obj2 = this.m_row[(int)((UIntPtr)14)];
				if (obj is int && obj2 is int)
				{
					return new SPBasePermissions?((SPBasePermissions)4294967296UL * (SPBasePermissions)((int)obj2) + (ulong)((int)obj));
				}
				return null;
			}
		}

		// Token: 0x020012DB RID: 4827
		[Flags]
		internal enum Flags
		{
			// Token: 0x04007019 RID: 28697
			None = 0,
			// Token: 0x0400701A RID: 28698
			Migration = 1
		}
	}
}
