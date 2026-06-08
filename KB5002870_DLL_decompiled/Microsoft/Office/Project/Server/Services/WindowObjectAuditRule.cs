using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.Office.Project.Server.Services;

internal class WindowObjectAuditRule : AuditRule
{
	public WindowObjectRights WindowObjectRights => (WindowObjectRights)base.AccessMask;

	public WindowObjectAuditRule(IdentityReference identity, WindowObjectRights windowObjectRights, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		: base(identity, (int)windowObjectRights, isInherited: false, inheritanceFlags, propagationFlags, auditFlags)
	{
	}

	internal WindowObjectAuditRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags auditFlags)
		: base(identity, accessMask, isInherited, inheritanceFlags, propagationFlags, auditFlags)
	{
	}
}
