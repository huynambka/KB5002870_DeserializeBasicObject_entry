using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B1 RID: 14513
	internal struct SPAppLicenseKey
	{
		// Token: 0x06021A34 RID: 137780 RVA: 0x00BBC178 File Offset: 0x00BBA378
		internal SPAppLicenseKey(Guid productId, Guid deploymentId, string purchaserId)
		{
			this.productId = productId;
			this.deploymentId = deploymentId;
			this.purchaserId = purchaserId;
		}

		// Token: 0x06021A35 RID: 137781 RVA: 0x00BBC190 File Offset: 0x00BBA390
		public static bool operator ==(SPAppLicenseKey k1, SPAppLicenseKey k2)
		{
			return !(object.ReferenceEquals(k1, null) ^ object.ReferenceEquals(k2, null)) && ((object.ReferenceEquals(k1, null) && object.ReferenceEquals(k2, null)) || (k1.productId == k2.productId && k1.deploymentId == k2.deploymentId && k1.purchaserId == k2.purchaserId));
		}

		// Token: 0x06021A36 RID: 137782 RVA: 0x00BBC217 File Offset: 0x00BBA417
		public static bool operator !=(SPAppLicenseKey k1, SPAppLicenseKey k2)
		{
			return !(k1 == k2);
		}

		// Token: 0x06021A37 RID: 137783 RVA: 0x00BBC224 File Offset: 0x00BBA424
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && (this.productId == ((SPAppLicenseKey)obj).productId && this.deploymentId == ((SPAppLicenseKey)obj).deploymentId) && this.purchaserId == ((SPAppLicenseKey)obj).purchaserId;
		}

		// Token: 0x06021A38 RID: 137784 RVA: 0x00BBC29B File Offset: 0x00BBA49B
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0401B108 RID: 110856
		internal Guid productId;

		// Token: 0x0401B109 RID: 110857
		internal Guid deploymentId;

		// Token: 0x0401B10A RID: 110858
		internal string purchaserId;
	}
}
