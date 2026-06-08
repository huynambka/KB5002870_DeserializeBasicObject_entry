using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class FreezableObject
{
	private bool isFrozen;

	public bool IsFrozen => isFrozen;

	internal FreezableObject()
	{
	}

	protected void RequireNotFrozen()
	{
		if (isFrozen)
		{
			throw new InvalidOperationException(Resources.GetString("FreezableObjectCannotBeModified"));
		}
	}

	internal virtual void OnFreezing()
	{
	}

	public void Freeze()
	{
		if (!isFrozen)
		{
			OnFreezing();
			isFrozen = true;
		}
	}
}
