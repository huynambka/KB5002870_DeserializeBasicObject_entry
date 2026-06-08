using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001034 RID: 4148
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPAllUsersClaimArguments : SPClaimArguments
	{
		// Token: 0x0600A7F8 RID: 43000 RVA: 0x0043FB23 File Offset: 0x0043DD23
		protected SPAllUsersClaimArguments(Uri context)
		{
			if (null == context)
			{
				throw new ArgumentNullException("context");
			}
			if (!context.IsAbsoluteUri)
			{
				throw new ArgumentException(null, "context");
			}
			this.m_Context = context;
		}

		// Token: 0x0600A7F9 RID: 43001 RVA: 0x0043FB5A File Offset: 0x0043DD5A
		public SPAllUsersClaimArguments(Uri context, bool authenticatedUsers)
			: this(context, authenticatedUsers, true)
		{
		}

		// Token: 0x0600A7FA RID: 43002 RVA: 0x0043FB65 File Offset: 0x0043DD65
		public SPAllUsersClaimArguments(Uri context, bool authenticatedUsers, bool includeShareByEmailGuestUsers)
			: this(context)
		{
			this.m_AuthenticatedUsers = authenticatedUsers;
			this.m_IncludeShareByEmailGuestUsers = includeShareByEmailGuestUsers;
		}

		// Token: 0x0600A7FB RID: 43003 RVA: 0x0043FB7C File Offset: 0x0043DD7C
		public SPAllUsersClaimArguments(Uri context, string identityProviderType)
			: this(context)
		{
			if (identityProviderType == null)
			{
				throw new ArgumentNullException("identityProviderType");
			}
			if (string.IsNullOrEmpty(identityProviderType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identityProviderType");
			}
			if (SPIdentityProviders.DoesIdentityProviderTypeRequireIdentifierstring(identityProviderType))
			{
				throw new ArgumentException(null, "identityProviderType");
			}
			this.m_IdentityProviderType = identityProviderType;
			this.m_AuthenticatedUsers = true;
			this.m_IncludeShareByEmailGuestUsers = true;
		}

		// Token: 0x0600A7FC RID: 43004 RVA: 0x0043FBEC File Offset: 0x0043DDEC
		public SPAllUsersClaimArguments(Uri context, string identityProviderType, string identifierProviderName)
			: this(context)
		{
			if (identityProviderType == null)
			{
				throw new ArgumentNullException("identityProviderType");
			}
			if (string.IsNullOrEmpty(identityProviderType))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identityProviderType");
			}
			if (SPIdentityProviders.DoesIdentityProviderTypeRequireIdentifierstring(identityProviderType))
			{
				if (identifierProviderName == null)
				{
					throw new ArgumentNullException("identifierProviderName");
				}
				if (string.IsNullOrEmpty(identityProviderType))
				{
					throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "identifierProviderName");
				}
			}
			else
			{
				identifierProviderName = null;
			}
			this.m_IdentityProviderType = identityProviderType;
			this.m_IdentityProviderName = identifierProviderName;
			this.m_AuthenticatedUsers = true;
			this.m_IncludeShareByEmailGuestUsers = true;
		}

		// Token: 0x170032FB RID: 13051
		// (get) Token: 0x0600A7FD RID: 43005 RVA: 0x0043FC89 File Offset: 0x0043DE89
		public bool AuthenticatedUsers
		{
			get
			{
				return this.m_AuthenticatedUsers;
			}
		}

		// Token: 0x170032FC RID: 13052
		// (get) Token: 0x0600A7FE RID: 43006 RVA: 0x0043FC91 File Offset: 0x0043DE91
		public Uri Context
		{
			get
			{
				return this.m_Context;
			}
		}

		// Token: 0x170032FD RID: 13053
		// (get) Token: 0x0600A7FF RID: 43007 RVA: 0x0043FC99 File Offset: 0x0043DE99
		public string IdentityProviderType
		{
			get
			{
				return this.m_IdentityProviderType;
			}
		}

		// Token: 0x170032FE RID: 13054
		// (get) Token: 0x0600A800 RID: 43008 RVA: 0x0043FCA1 File Offset: 0x0043DEA1
		public string IdentityProviderName
		{
			get
			{
				return this.m_IdentityProviderName;
			}
		}

		// Token: 0x170032FF RID: 13055
		// (get) Token: 0x0600A801 RID: 43009 RVA: 0x0043FCA9 File Offset: 0x0043DEA9
		public bool IncludeShareByEmailGuestUsers
		{
			get
			{
				return this.m_IncludeShareByEmailGuestUsers;
			}
		}

		// Token: 0x040060C1 RID: 24769
		private bool m_AuthenticatedUsers;

		// Token: 0x040060C2 RID: 24770
		private Uri m_Context;

		// Token: 0x040060C3 RID: 24771
		private string m_IdentityProviderType;

		// Token: 0x040060C4 RID: 24772
		private string m_IdentityProviderName;

		// Token: 0x040060C5 RID: 24773
		private bool m_IncludeShareByEmailGuestUsers;
	}
}
