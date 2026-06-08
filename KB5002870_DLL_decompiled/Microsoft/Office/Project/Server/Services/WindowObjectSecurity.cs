using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;

namespace Microsoft.Office.Project.Server.Services;

internal class WindowObjectSecurity : NativeObjectSecurity
{
	public override Type AccessRightType => typeof(WindowObjectRights);

	public override Type AccessRuleType => typeof(WindowObjectAccessRule);

	public override Type AuditRuleType => typeof(WindowObjectAuditRule);

	private static Exception _HandleErrorCode(int errorCode, string name, SafeHandle handle, object context)
	{
		return new Win32Exception(errorCode);
	}

	public WindowObjectSecurity(bool isContainer)
		: base(isContainer, ResourceType.WindowObject, _HandleErrorCode, null)
	{
	}

	public WindowObjectSecurity(bool isContainer, SafeHandle handle, AccessControlSections includeSections)
		: base(isContainer, ResourceType.WindowObject, handle, includeSections, _HandleErrorCode, null)
	{
	}

	public WindowObjectSecurity(bool isContainer, WindowObject windowObject, AccessControlSections includeSections)
		: base(isContainer, ResourceType.WindowObject, windowObject.Handle, includeSections, _HandleErrorCode, null)
	{
	}

	public WindowObjectSecurity(bool isContainer, string name, AccessControlSections includeSections)
		: base(isContainer, ResourceType.WindowObject, name, includeSections)
	{
	}

	public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
	{
		return new WindowObjectAccessRule(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, type);
	}

	public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
	{
		return new WindowObjectAuditRule(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, flags);
	}

	public void AddAccessRule(WindowObjectAccessRule rule)
	{
		AddAccessRule((AccessRule)rule);
	}

	public void AddAuditRule(WindowObjectAuditRule rule)
	{
		AddAuditRule((AuditRule)rule);
	}

	public bool RemoveAccessRule(WindowObjectAccessRule rule)
	{
		return RemoveAccessRule((AccessRule)rule);
	}

	public void RemoveAccessRuleAll(WindowObjectAccessRule rule)
	{
		RemoveAccessRuleAll((AccessRule)rule);
	}

	public void RemoveAccessRuleSpecific(WindowObjectAccessRule rule)
	{
		RemoveAccessRuleSpecific((AccessRule)rule);
	}

	public bool RemoveAuditRule(WindowObjectAuditRule rule)
	{
		return RemoveAuditRule((AuditRule)rule);
	}

	public void RemoveAuditRuleAll(WindowObjectAuditRule rule)
	{
		RemoveAuditRuleAll((AuditRule)rule);
	}

	public void RemoveAuditRuleSpecific(WindowObjectAuditRule rule)
	{
		RemoveAuditRuleSpecific((AuditRule)rule);
	}

	public void ResetAccessRule(WindowObjectAccessRule rule)
	{
		ResetAccessRule((AccessRule)rule);
	}

	public void SetAccessRule(WindowObjectAccessRule rule)
	{
		SetAccessRule((AccessRule)rule);
	}

	public void SetAuditRule(WindowObjectAuditRule rule)
	{
		SetAuditRule((AuditRule)rule);
	}

	internal AccessControlSections GetAccessControlSectionsFromChanges()
	{
		AccessControlSections accessControlSections = AccessControlSections.None;
		if (base.AccessRulesModified)
		{
			accessControlSections = AccessControlSections.Access;
		}
		if (base.AuditRulesModified)
		{
			accessControlSections |= AccessControlSections.Audit;
		}
		if (base.OwnerModified)
		{
			accessControlSections |= AccessControlSections.Owner;
		}
		if (base.GroupModified)
		{
			accessControlSections |= AccessControlSections.Group;
		}
		return accessControlSections;
	}

	internal void Persist(SafeWindowObjectHandle handle)
	{
		WriteLock();
		try
		{
			AccessControlSections accessControlSectionsFromChanges = GetAccessControlSectionsFromChanges();
			if (accessControlSectionsFromChanges != AccessControlSections.None)
			{
				Persist(handle, accessControlSectionsFromChanges);
				base.AccessRulesModified = false;
				base.AuditRulesModified = false;
				base.OwnerModified = false;
				base.GroupModified = false;
			}
		}
		finally
		{
			WriteUnlock();
		}
	}
}
