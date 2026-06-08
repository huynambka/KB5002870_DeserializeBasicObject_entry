using System;

namespace Microsoft.SharePoint;

internal class SPNoCheckSecurableObject : SPSecurableObject
{
	internal override SPSecurableObjectImpl SecurableObjectImpl
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SPBasePermissions EffectiveBasePermissions => SPBasePermissions.FullMask;

	public override SPReusableAcl ReusableAcl
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SPSecurableObject FirstUniqueAncestorSecurableObject
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal override SPReusableAcl GetReusableAcl(bool requirePermissionCheck, bool useCache)
	{
		throw new NotImplementedException();
	}

	public override SPBasePermissions GetUserEffectivePermissions(string userName)
	{
		throw new NotImplementedException();
	}

	internal override SPBasePermissions GetUserEffectivePermissionsOptimized(SPUser user)
	{
		throw new NotImplementedException();
	}

	public override SPPermissionInfo GetUserEffectivePermissionInfo(string userName)
	{
		throw new NotImplementedException();
	}
}
