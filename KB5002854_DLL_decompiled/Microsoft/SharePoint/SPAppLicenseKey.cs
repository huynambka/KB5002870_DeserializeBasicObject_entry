using System;

namespace Microsoft.SharePoint;

internal struct SPAppLicenseKey
{
	internal Guid productId;

	internal Guid deploymentId;

	internal string purchaserId;

	internal SPAppLicenseKey(Guid productId, Guid deploymentId, string purchaserId)
	{
		this.productId = productId;
		this.deploymentId = deploymentId;
		this.purchaserId = purchaserId;
	}

	public static bool operator ==(SPAppLicenseKey k1, SPAppLicenseKey k2)
	{
		if (object.ReferenceEquals(k1, null) ^ object.ReferenceEquals(k2, null))
		{
			return false;
		}
		if (object.ReferenceEquals(k1, null) && object.ReferenceEquals(k2, null))
		{
			return true;
		}
		if (k1.productId == k2.productId && k1.deploymentId == k2.deploymentId)
		{
			return k1.purchaserId == k2.purchaserId;
		}
		return false;
	}

	public static bool operator !=(SPAppLicenseKey k1, SPAppLicenseKey k2)
	{
		return !(k1 == k2);
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		if (productId == ((SPAppLicenseKey)obj).productId && deploymentId == ((SPAppLicenseKey)obj).deploymentId)
		{
			return purchaserId == ((SPAppLicenseKey)obj).purchaserId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
