using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.Office.Project.Server.Services;

internal class WindowObjectAccessRule : AccessRule
{
	public WindowObjectRights WindowObjectRights => (WindowObjectRights)base.AccessMask;

	public WindowObjectAccessRule(IdentityReference identity, WindowObjectRights windowObjectRights, InheritanceFlags inheritanceFlags, PropagationFlags propogationFlags, AccessControlType type)
		: this(identity, (int)windowObjectRights, isInherited: false, inheritanceFlags, propogationFlags, type)
	{
	}

	public WindowObjectAccessRule(string identity, WindowObjectRights windowObjectRights, InheritanceFlags inheritanceFlags, PropagationFlags propogationFlags, AccessControlType type)
		: this(new NTAccount(identity), (int)windowObjectRights, isInherited: false, inheritanceFlags, propogationFlags, type)
	{
	}

	internal WindowObjectAccessRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, type)
	{
	}
}
