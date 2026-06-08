using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeSecurityPolicy : SPChange
{
	[Flags]
	internal enum Flags
	{
		None = 0,
		Migration = 1
	}

	internal Guid? ListId
	{
		get
		{
			Guid? result = null;
			try
			{
				result = base.InternalListId;
				return result;
			}
			catch (NotSupportedException)
			{
			}
			return result;
		}
	}

	internal Guid? WebId
	{
		get
		{
			Guid? result = null;
			try
			{
				result = base.InternalWebId;
				return result;
			}
			catch (NotSupportedException)
			{
			}
			return result;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.DebugOnly)]
	internal SPBasePermissions? PermMaskDiff
	{
		get
		{
			object obj = m_row[8];
			object obj2 = m_row[14];
			if (obj is int && obj2 is int)
			{
				return (SPBasePermissions)(4294967296L * (long)(uint)(int)obj2 + (uint)(int)obj);
			}
			return null;
		}
	}

	internal SPChangeSecurityPolicy(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
