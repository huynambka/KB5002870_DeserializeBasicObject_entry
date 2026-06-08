using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B2 RID: 946
	[DataContract]
	internal class SPJsonWebKeyMetadata
	{
		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06002D44 RID: 11588 RVA: 0x001F27E0 File Offset: 0x001F09E0
		// (set) Token: 0x06002D45 RID: 11589 RVA: 0x001F27E8 File Offset: 0x001F09E8
		[DataMember(Name = "kty", EmitDefaultValue = false)]
		public string KeyType { get; set; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06002D46 RID: 11590 RVA: 0x001F27F1 File Offset: 0x001F09F1
		// (set) Token: 0x06002D47 RID: 11591 RVA: 0x001F27F9 File Offset: 0x001F09F9
		[DataMember(Name = "use", EmitDefaultValue = false)]
		public string KeyUse { get; set; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002D48 RID: 11592 RVA: 0x001F2802 File Offset: 0x001F0A02
		// (set) Token: 0x06002D49 RID: 11593 RVA: 0x001F280A File Offset: 0x001F0A0A
		[DataMember(Name = "alg", EmitDefaultValue = false)]
		public string Algorithm { get; set; }

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x001F2813 File Offset: 0x001F0A13
		// (set) Token: 0x06002D4B RID: 11595 RVA: 0x001F281B File Offset: 0x001F0A1B
		[DataMember(Name = "kid", EmitDefaultValue = false)]
		public string KeyId { get; set; }

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002D4C RID: 11596 RVA: 0x001F2824 File Offset: 0x001F0A24
		// (set) Token: 0x06002D4D RID: 11597 RVA: 0x001F282C File Offset: 0x001F0A2C
		[DataMember(Name = "x5u", EmitDefaultValue = false)]
		public Uri X509CertificateUrl { get; set; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002D4E RID: 11598 RVA: 0x001F2835 File Offset: 0x001F0A35
		// (set) Token: 0x06002D4F RID: 11599 RVA: 0x001F283D File Offset: 0x001F0A3D
		[DataMember(Name = "x5t", EmitDefaultValue = false)]
		public string X509CertificateThumbprint { get; set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002D50 RID: 11600 RVA: 0x001F2846 File Offset: 0x001F0A46
		// (set) Token: 0x06002D51 RID: 11601 RVA: 0x001F284E File Offset: 0x001F0A4E
		[DataMember(Name = "x5c", EmitDefaultValue = false)]
		public string[] X509CertificateChain { get; set; }

		// Token: 0x06002D52 RID: 11602 RVA: 0x001F2858 File Offset: 0x001F0A58
		public SPJsonWebKeyUse ParseKeyUse()
		{
			SPJsonWebKeyUse spjsonWebKeyUse = SPJsonWebKeyUse.None;
			if (string.Equals(this.KeyUse, "sig", StringComparison.OrdinalIgnoreCase))
			{
				spjsonWebKeyUse = SPJsonWebKeyUse.Signature;
			}
			else if (string.Equals(this.KeyUse, "enc", StringComparison.OrdinalIgnoreCase))
			{
				spjsonWebKeyUse = SPJsonWebKeyUse.Encryption;
			}
			return spjsonWebKeyUse;
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x001F2894 File Offset: 0x001F0A94
		public SPJsonWebKeyType ParseKeyType()
		{
			SPJsonWebKeyType spjsonWebKeyType = SPJsonWebKeyType.None;
			if (string.Equals(this.KeyType, "EC", StringComparison.OrdinalIgnoreCase))
			{
				spjsonWebKeyType = SPJsonWebKeyType.EllipticCurve;
			}
			else if (string.Equals(this.KeyType, "RSA", StringComparison.OrdinalIgnoreCase))
			{
				spjsonWebKeyType = SPJsonWebKeyType.RSA;
			}
			else if (string.Equals(this.KeyType, "oct", StringComparison.OrdinalIgnoreCase))
			{
				spjsonWebKeyType = SPJsonWebKeyType.OctetSequence;
			}
			return spjsonWebKeyType;
		}
	}
}
