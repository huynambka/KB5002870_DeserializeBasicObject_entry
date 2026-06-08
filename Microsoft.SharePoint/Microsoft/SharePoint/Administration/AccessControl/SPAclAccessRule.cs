using System;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200070B RID: 1803
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAclAccessRule<TRightsEnum> : SPAccessRule where TRightsEnum : struct
	{
		// Token: 0x06004647 RID: 17991 RVA: 0x0022C9A0 File Offset: 0x0022ABA0
		internal SPAclAccessRule(SPAce<TRightsEnum> ace)
		{
			if (ace == null)
			{
				throw new ArgumentNullException("ace");
			}
			if (0UL != (ulong)((object)ace.DenyRightsMask))
			{
				throw new NotSupportedException();
			}
			this.m_Name = ace.PrincipalName;
			this.m_Description = ace.DisplayName;
			this.m_HasIdData = true;
			this.m_BinaryId = ace.BinaryId;
			this.m_BinaryIdType = ace.BinaryIdType;
			this.m_AllowedRights = ace.GrantRightsMask;
		}

		// Token: 0x06004648 RID: 17992 RVA: 0x0022CA1E File Offset: 0x0022AC1E
		internal SPAclAccessRule(string principalName, TRightsEnum allowedRights)
		{
			if (principalName == null)
			{
				throw new ArgumentNullException("principalName");
			}
			this.m_Name = principalName;
			this.m_AllowedRights = allowedRights;
		}

		// Token: 0x06004649 RID: 17993 RVA: 0x0022CA42 File Offset: 0x0022AC42
		public SPAclAccessRule(SPClaim claim, TRightsEnum allowedRights)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			this.m_Name = SPClaimEncodingManager.EncodeClaim(claim);
			this.m_AllowedRights = allowedRights;
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x0022CA6C File Offset: 0x0022AC6C
		public SPAclAccessRule(IdentityReference identityReference, TRightsEnum allowedRights)
		{
			if (null == identityReference)
			{
				throw new ArgumentNullException("identityReference");
			}
			NTAccount ntaccount = (NTAccount)identityReference.Translate(typeof(NTAccount));
			SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
			this.m_Name = ntaccount.Value;
			this.m_BinaryId = new byte[securityIdentifier.BinaryLength];
			securityIdentifier.GetBinaryForm(this.m_BinaryId, 0);
			this.m_BinaryIdType = SPIdentifierType.SecurityIdentifier;
			this.m_AllowedRights = allowedRights;
		}

		// Token: 0x1700133F RID: 4927
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x0022CAF7 File Offset: 0x0022ACF7
		public override string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17001340 RID: 4928
		// (get) Token: 0x0600464C RID: 17996 RVA: 0x0022CAFF File Offset: 0x0022ACFF
		public override string Description
		{
			get
			{
				if (this.m_Description != null)
				{
					return this.m_Description;
				}
				return this.m_Name;
			}
		}

		// Token: 0x17001341 RID: 4929
		// (get) Token: 0x0600464D RID: 17997 RVA: 0x0022CB16 File Offset: 0x0022AD16
		public TRightsEnum AllowedRights
		{
			get
			{
				return this.m_AllowedRights;
			}
		}

		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x0600464E RID: 17998 RVA: 0x0022CB1E File Offset: 0x0022AD1E
		public override SPObjectRights AllowedObjectRights
		{
			get
			{
				return new SPAclRights<TRightsEnum>(this.m_AllowedRights);
			}
		}

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x0600464F RID: 17999 RVA: 0x0022CB2B File Offset: 0x0022AD2B
		internal string PrincipalName
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x06004650 RID: 18000 RVA: 0x0022CB33 File Offset: 0x0022AD33
		internal TRightsEnum GrantRightsMask
		{
			get
			{
				return this.m_AllowedRights;
			}
		}

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x06004651 RID: 18001 RVA: 0x0022CB3C File Offset: 0x0022AD3C
		internal TRightsEnum DenyRightsMask
		{
			get
			{
				return default(TRightsEnum);
			}
		}

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x06004652 RID: 18002 RVA: 0x0022CB52 File Offset: 0x0022AD52
		internal bool HasIdData
		{
			get
			{
				return this.m_HasIdData;
			}
		}

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x06004653 RID: 18003 RVA: 0x0022CB5A File Offset: 0x0022AD5A
		internal byte[] BinaryId
		{
			get
			{
				return this.m_BinaryId;
			}
		}

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x06004654 RID: 18004 RVA: 0x0022CB62 File Offset: 0x0022AD62
		internal SPIdentifierType BinaryIdType
		{
			get
			{
				return this.m_BinaryIdType;
			}
		}

		// Token: 0x04002C8A RID: 11402
		private string m_Name;

		// Token: 0x04002C8B RID: 11403
		private string m_Description;

		// Token: 0x04002C8C RID: 11404
		private bool m_HasIdData;

		// Token: 0x04002C8D RID: 11405
		private byte[] m_BinaryId;

		// Token: 0x04002C8E RID: 11406
		private SPIdentifierType m_BinaryIdType;

		// Token: 0x04002C8F RID: 11407
		private TRightsEnum m_AllowedRights;
	}
}
