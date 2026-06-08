using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001AFC RID: 6908
	public sealed class SPIdentityProofToken : SecurityToken
	{
		// Token: 0x060112F5 RID: 70389 RVA: 0x006AA840 File Offset: 0x006A8A40
		internal SPIdentityProofToken(SecurityToken identityToken, SecurityToken proofToken)
		{
			this.m_IdentityToken = identityToken;
			this.m_ProofToken = proofToken;
			this.m_Id = identityToken.Id;
			this.m_ValidFrom = this.Minimum(identityToken.ValidFrom, proofToken.ValidFrom);
			this.m_ValidTo = this.Minimum(identityToken.ValidTo, proofToken.ValidTo);
		}

		// Token: 0x17005418 RID: 21528
		// (get) Token: 0x060112F6 RID: 70390 RVA: 0x006AA89D File Offset: 0x006A8A9D
		public override string Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17005419 RID: 21529
		// (get) Token: 0x060112F7 RID: 70391 RVA: 0x006AA8A5 File Offset: 0x006A8AA5
		internal SecurityToken IdentityToken
		{
			get
			{
				return this.m_IdentityToken;
			}
		}

		// Token: 0x1700541A RID: 21530
		// (get) Token: 0x060112F8 RID: 70392 RVA: 0x006AA8AD File Offset: 0x006A8AAD
		internal SecurityToken ProofToken
		{
			get
			{
				return this.m_ProofToken;
			}
		}

		// Token: 0x1700541B RID: 21531
		// (get) Token: 0x060112F9 RID: 70393 RVA: 0x006AA8B5 File Offset: 0x006A8AB5
		public override ReadOnlyCollection<SecurityKey> SecurityKeys
		{
			get
			{
				return new ReadOnlyCollection<SecurityKey>(new List<SecurityKey>());
			}
		}

		// Token: 0x1700541C RID: 21532
		// (get) Token: 0x060112FA RID: 70394 RVA: 0x006AA8C1 File Offset: 0x006A8AC1
		public override DateTime ValidFrom
		{
			get
			{
				return this.m_ValidFrom;
			}
		}

		// Token: 0x1700541D RID: 21533
		// (get) Token: 0x060112FB RID: 70395 RVA: 0x006AA8C9 File Offset: 0x006A8AC9
		public override DateTime ValidTo
		{
			get
			{
				return this.m_ValidTo;
			}
		}

		// Token: 0x060112FC RID: 70396 RVA: 0x006AA8D1 File Offset: 0x006A8AD1
		private DateTime Minimum(DateTime dateTime1, DateTime dateTime2)
		{
			if (dateTime1 < dateTime2)
			{
				return dateTime1;
			}
			return dateTime2;
		}

		// Token: 0x0400B688 RID: 46728
		private SecurityToken m_IdentityToken;

		// Token: 0x0400B689 RID: 46729
		private SecurityToken m_ProofToken;

		// Token: 0x0400B68A RID: 46730
		private string m_Id;

		// Token: 0x0400B68B RID: 46731
		private DateTime m_ValidFrom;

		// Token: 0x0400B68C RID: 46732
		private DateTime m_ValidTo;
	}
}
