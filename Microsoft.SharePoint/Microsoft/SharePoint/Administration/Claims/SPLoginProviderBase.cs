using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B5D RID: 7005
	[Guid("3F7E3481-64A3-4610-A94F-8DBD66385217")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPLoginProviderBase : SPTrustedProviderBase
	{
		// Token: 0x0601169C RID: 71324 RVA: 0x006C7AF6 File Offset: 0x006C5CF6
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal SPLoginProviderBase()
		{
		}

		// Token: 0x0601169D RID: 71325 RVA: 0x006C7AFE File Offset: 0x006C5CFE
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, bool isLocalIssuer)
			: base(parent, name, description, isLocalIssuer)
		{
		}

		// Token: 0x0601169E RID: 71326 RVA: 0x006C7B0B File Offset: 0x006C5D0B
		internal SPLoginProviderBase(SPPersistedObject parent, string name, string description)
			: base(parent, name, description)
		{
		}

		// Token: 0x0601169F RID: 71327 RVA: 0x006C7B16 File Offset: 0x006C5D16
		internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, Uri metadataEndPoint)
			: base(parent, name, description, metadataEndPoint)
		{
		}

		// Token: 0x060116A0 RID: 71328 RVA: 0x006C7B23 File Offset: 0x006C5D23
		internal SPLoginProviderBase(SPPersistedObject parent, string name, string description, X509Certificate2 certificate)
			: base(parent, name, description, certificate)
		{
		}

		// Token: 0x1700550C RID: 21772
		// (get) Token: 0x060116A1 RID: 71329 RVA: 0x006C7B30 File Offset: 0x006C5D30
		public SPTrustedClaimTypeInformation IdentityClaimTypeInformation
		{
			get
			{
				return this.m_ClaimInformation.IdentityClaimTypeInformation;
			}
		}

		// Token: 0x1700550D RID: 21773
		// (get) Token: 0x060116A2 RID: 71330 RVA: 0x006C7B3D File Offset: 0x006C5D3D
		internal virtual SPClaimProvider ClaimProvider
		{
			get
			{
				this.m_ClaimProvider = new SPTrustedClaimProvider(this.Name, this.m_ClaimInformation);
				return this.m_ClaimProvider;
			}
		}

		// Token: 0x1700550E RID: 21774
		// (get) Token: 0x060116A3 RID: 71331 RVA: 0x006C7B5C File Offset: 0x006C5D5C
		// (set) Token: 0x060116A4 RID: 71332 RVA: 0x006C7B64 File Offset: 0x006C5D64
		internal SPTrustedClaimInformation ClaimInformation
		{
			get
			{
				return this.m_ClaimInformation;
			}
			set
			{
				this.m_ClaimInformation = value;
			}
		}

		// Token: 0x060116A5 RID: 71333 RVA: 0x006C7B6D File Offset: 0x006C5D6D
		public SPTrustedClaimTypeInformation GetClaimTypeInformationFromInputClaimType(string inputClaimType)
		{
			return this.ClaimInformation.GetClaimTypeInformationFromInputClaimType(inputClaimType);
		}

		// Token: 0x060116A6 RID: 71334 RVA: 0x006C7B7B File Offset: 0x006C5D7B
		public void AddClaimTypeInformation(SPTrustedClaimTypeInformation claimType)
		{
			this.ClaimInformation.AddClaimTypeInformation(claimType);
		}

		// Token: 0x060116A7 RID: 71335 RVA: 0x006C7B89 File Offset: 0x006C5D89
		public SPTrustedClaimTypeInformation GetClaimTypeInformationFromMappedClaimType(string mappedClaimType)
		{
			return this.ClaimInformation.GetClaimTypeInformationFromMappedClaimType(mappedClaimType);
		}

		// Token: 0x060116A8 RID: 71336 RVA: 0x006C7B97 File Offset: 0x006C5D97
		public void RemoveClaimTypeInformation(string inputClaimType)
		{
			this.ClaimInformation.RemoveClaimTypeInformation(inputClaimType);
		}

		// Token: 0x0400B78B RID: 46987
		[Persisted]
		private SPTrustedClaimInformation m_ClaimInformation;

		// Token: 0x0400B78C RID: 46988
		private SPTrustedClaimProvider m_ClaimProvider;
	}
}
