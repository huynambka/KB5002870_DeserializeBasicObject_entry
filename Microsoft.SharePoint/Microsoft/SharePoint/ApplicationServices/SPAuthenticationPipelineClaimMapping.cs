using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FFE RID: 4094
	[Guid("8E29F184-C592-49B7-9F1C-0AF01D60A7A1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	public sealed class SPAuthenticationPipelineClaimMapping : SPPersistedObject
	{
		// Token: 0x0600A61B RID: 42523 RVA: 0x004388AB File Offset: 0x00436AAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPAuthenticationPipelineClaimMapping()
		{
		}

		// Token: 0x0600A61C RID: 42524 RVA: 0x004388B3 File Offset: 0x00436AB3
		internal SPAuthenticationPipelineClaimMapping(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x17003278 RID: 12920
		// (get) Token: 0x0600A61D RID: 42525 RVA: 0x004388BD File Offset: 0x00436ABD
		// (set) Token: 0x0600A61E RID: 42526 RVA: 0x004388C5 File Offset: 0x00436AC5
		public string InternalClaimType
		{
			get
			{
				return this.m_InternalClaimType;
			}
			private set
			{
				this.m_InternalClaimType = value;
			}
		}

		// Token: 0x17003279 RID: 12921
		// (get) Token: 0x0600A61F RID: 42527 RVA: 0x004388CE File Offset: 0x00436ACE
		// (set) Token: 0x0600A620 RID: 42528 RVA: 0x004388D6 File Offset: 0x00436AD6
		public string ExternalClaimType
		{
			get
			{
				return this.m_ExternalClaimType;
			}
			private set
			{
				this.m_ExternalClaimType = value;
			}
		}

		// Token: 0x1700327A RID: 12922
		// (get) Token: 0x0600A621 RID: 42529 RVA: 0x004388DF File Offset: 0x00436ADF
		// (set) Token: 0x0600A622 RID: 42530 RVA: 0x004388E7 File Offset: 0x00436AE7
		public string InternalClaimValue
		{
			get
			{
				return this.m_InternalClaimValue;
			}
			private set
			{
				this.m_InternalClaimValue = value;
			}
		}

		// Token: 0x1700327B RID: 12923
		// (get) Token: 0x0600A623 RID: 42531 RVA: 0x004388F0 File Offset: 0x00436AF0
		// (set) Token: 0x0600A624 RID: 42532 RVA: 0x004388F8 File Offset: 0x00436AF8
		public string ExternalClaimValue
		{
			get
			{
				return this.m_ExternalClaimValue;
			}
			private set
			{
				this.m_ExternalClaimValue = value;
			}
		}

		// Token: 0x1700327C RID: 12924
		// (get) Token: 0x0600A625 RID: 42533 RVA: 0x00438901 File Offset: 0x00436B01
		// (set) Token: 0x0600A626 RID: 42534 RVA: 0x00438909 File Offset: 0x00436B09
		private bool IsInternalClaimTypeSet
		{
			get
			{
				return this.m_IsInternalClaimTypeSet;
			}
			set
			{
				this.m_IsInternalClaimTypeSet = value;
			}
		}

		// Token: 0x1700327D RID: 12925
		// (get) Token: 0x0600A627 RID: 42535 RVA: 0x00438912 File Offset: 0x00436B12
		// (set) Token: 0x0600A628 RID: 42536 RVA: 0x0043891A File Offset: 0x00436B1A
		private bool IsInternalClaimValueSet
		{
			get
			{
				return this.m_IsInternalClaimValueSet;
			}
			set
			{
				this.m_IsInternalClaimValueSet = value;
			}
		}

		// Token: 0x1700327E RID: 12926
		// (get) Token: 0x0600A629 RID: 42537 RVA: 0x00438923 File Offset: 0x00436B23
		// (set) Token: 0x0600A62A RID: 42538 RVA: 0x0043892B File Offset: 0x00436B2B
		private bool IsExternalClaimTypeSet
		{
			get
			{
				return this.m_IsExternalClaimTypeSet;
			}
			set
			{
				this.m_IsExternalClaimTypeSet = value;
			}
		}

		// Token: 0x1700327F RID: 12927
		// (get) Token: 0x0600A62B RID: 42539 RVA: 0x00438934 File Offset: 0x00436B34
		// (set) Token: 0x0600A62C RID: 42540 RVA: 0x0043893C File Offset: 0x00436B3C
		private bool IsExternalClaimValueSet
		{
			get
			{
				return this.m_IsExternalClaimValueSet;
			}
			set
			{
				this.m_IsExternalClaimValueSet = value;
			}
		}

		// Token: 0x0600A62D RID: 42541 RVA: 0x00438945 File Offset: 0x00436B45
		internal void SetInternalClaimTypeValue(string internalClaimType)
		{
			this.InternalClaimType = internalClaimType;
			this.IsInternalClaimTypeSet = true;
		}

		// Token: 0x0600A62E RID: 42542 RVA: 0x00438955 File Offset: 0x00436B55
		internal void SetInternalClaimValueValue(string internalClaimValue)
		{
			this.InternalClaimValue = internalClaimValue;
			this.IsInternalClaimValueSet = true;
		}

		// Token: 0x0600A62F RID: 42543 RVA: 0x00438965 File Offset: 0x00436B65
		internal void SetExternalClaimTypeValue(string externalClaimType)
		{
			this.ExternalClaimType = externalClaimType;
			this.IsExternalClaimTypeSet = true;
		}

		// Token: 0x0600A630 RID: 42544 RVA: 0x00438975 File Offset: 0x00436B75
		internal void SetExternalClaimValueValue(string externalClaimValue)
		{
			this.ExternalClaimValue = externalClaimValue;
			this.IsExternalClaimValueSet = true;
		}

		// Token: 0x0600A631 RID: 42545 RVA: 0x00438988 File Offset: 0x00436B88
		internal bool IsClaimTransformationToInternalApplicable(Claim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return (!this.IsExternalClaimTypeSet || SPClaimTypes.Equals(this.ExternalClaimType, claim.ClaimType)) && (!this.IsExternalClaimValueSet || string.Equals(this.ExternalClaimValue, claim.Value, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0600A632 RID: 42546 RVA: 0x004389E0 File Offset: 0x00436BE0
		internal bool IsClaimTransformationToExternalApplicable(Claim claim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			return (!this.IsInternalClaimTypeSet || SPClaimTypes.Equals(this.InternalClaimType, claim.ClaimType)) && (!this.IsInternalClaimValueSet || string.Equals(this.InternalClaimValue, claim.Value, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0600A633 RID: 42547 RVA: 0x00438A38 File Offset: 0x00436C38
		internal bool TryClaimTransformationToInternal(Claim claim, out Claim newClaim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			newClaim = null;
			if (!this.IsClaimTransformationToInternalApplicable(claim))
			{
				return false;
			}
			string text = claim.ClaimType;
			string text2 = claim.Value;
			if (this.IsInternalClaimTypeSet)
			{
				text = this.InternalClaimType;
			}
			if (this.IsInternalClaimValueSet)
			{
				text2 = this.InternalClaimValue;
			}
			newClaim = new Claim(text, text2, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
			return true;
		}

		// Token: 0x0600A634 RID: 42548 RVA: 0x00438AAC File Offset: 0x00436CAC
		internal bool TryClaimTransformationToExternal(Claim claim, out Claim newClaim)
		{
			if (claim == null)
			{
				throw new ArgumentNullException("claim");
			}
			newClaim = null;
			if (!this.IsClaimTransformationToExternalApplicable(claim))
			{
				return false;
			}
			string text = claim.ClaimType;
			string text2 = claim.Value;
			if (this.IsExternalClaimTypeSet)
			{
				text = this.ExternalClaimType;
			}
			if (this.IsExternalClaimValueSet)
			{
				text2 = this.ExternalClaimValue;
			}
			newClaim = new Claim(text, text2, claim.ValueType, claim.Issuer, claim.OriginalIssuer);
			return true;
		}

		// Token: 0x04005FD9 RID: 24537
		[Persisted]
		private string m_InternalClaimType;

		// Token: 0x04005FDA RID: 24538
		[Persisted]
		private string m_ExternalClaimType;

		// Token: 0x04005FDB RID: 24539
		[Persisted]
		private string m_InternalClaimValue;

		// Token: 0x04005FDC RID: 24540
		[Persisted]
		private string m_ExternalClaimValue;

		// Token: 0x04005FDD RID: 24541
		[Persisted]
		private bool m_IsInternalClaimTypeSet;

		// Token: 0x04005FDE RID: 24542
		[Persisted]
		private bool m_IsExternalClaimTypeSet;

		// Token: 0x04005FDF RID: 24543
		[Persisted]
		private bool m_IsInternalClaimValueSet;

		// Token: 0x04005FE0 RID: 24544
		[Persisted]
		private bool m_IsExternalClaimValueSet;
	}
}
