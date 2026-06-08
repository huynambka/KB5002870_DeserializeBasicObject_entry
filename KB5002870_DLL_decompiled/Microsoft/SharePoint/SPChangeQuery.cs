using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ChangeQuery", ServerTypeId = "{887a7218-1232-4cfc-b78f-88d54e9d8ec7}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPChangeQuery
{
	internal int m_objectTypeMask;

	internal int m_changeTypeMaskSQL;

	private SPChangeToken m_changeTokenStart;

	private SPChangeToken m_changeTokenEnd;

	private long m_fetchLimit = 1000L;

	private int m_itemId;

	private string m_pathLike;

	private bool m_bLatestFirst;

	private bool m_bRecursiveAll;

	private bool m_readOnlyIntent;

	private bool m_ignoreStartTokenNotFoundError;

	internal SPList OptimizedSyncQueryList;

	internal bool IncludeInternalSecurityPolicyChanges { get; set; }

	[ClientCallable]
	[DefaultValue(1000)]
	public long FetchLimit
	{
		get
		{
			return m_fetchLimit;
		}
		set
		{
			if (value < 0 || value > 2000)
			{
				throw SPUtility.GetStandardArgumentException("FetchLimit");
			}
			if (value == 0)
			{
				m_fetchLimit = 1000L;
			}
			else
			{
				m_fetchLimit = value;
			}
		}
	}

	internal int ItemId
	{
		get
		{
			return m_itemId;
		}
		set
		{
			if (value < 0)
			{
				throw SPUtility.GetStandardArgumentException("ItemId");
			}
			m_itemId = value;
		}
	}

	internal SPListItem ListItem { get; set; }

	internal string PathLike
	{
		get
		{
			return m_pathLike;
		}
		set
		{
			m_pathLike = value;
		}
	}

	internal bool ReadOnlyIntent
	{
		get
		{
			return m_readOnlyIntent;
		}
		set
		{
			m_readOnlyIntent = value;
		}
	}

	[ClientCallable]
	public bool RequireSecurityTrim { get; set; }

	[ClientCallable]
	public bool LatestFirst
	{
		get
		{
			return m_bLatestFirst;
		}
		set
		{
			m_bLatestFirst = value;
		}
	}

	[ClientCallable]
	public bool RecursiveAll
	{
		get
		{
			return m_bRecursiveAll;
		}
		set
		{
			m_bRecursiveAll = value;
		}
	}

	[ClientCallable]
	public SPChangeToken ChangeTokenStart
	{
		get
		{
			return m_changeTokenStart;
		}
		set
		{
			m_changeTokenStart = value;
		}
	}

	[ClientCallable]
	public SPChangeToken ChangeTokenEnd
	{
		get
		{
			return m_changeTokenEnd;
		}
		set
		{
			m_changeTokenEnd = value;
		}
	}

	[ClientCallable]
	public bool Item
	{
		get
		{
			return (m_objectTypeMask & 1) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 1;
			}
			else
			{
				m_objectTypeMask &= -2;
			}
		}
	}

	[ClientCallable]
	public bool List
	{
		get
		{
			return (m_objectTypeMask & 2) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 2;
			}
			else
			{
				m_objectTypeMask &= -3;
			}
		}
	}

	[ClientCallable]
	public bool Web
	{
		get
		{
			return (m_objectTypeMask & 4) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 4;
			}
			else
			{
				m_objectTypeMask &= -5;
			}
		}
	}

	[ClientCallable]
	public bool Site
	{
		get
		{
			return (m_objectTypeMask & 8) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 8;
			}
			else
			{
				m_objectTypeMask &= -9;
			}
		}
	}

	[ClientCallable]
	public bool File
	{
		get
		{
			return (m_objectTypeMask & 0x10) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 16;
			}
			else
			{
				m_objectTypeMask &= -17;
			}
		}
	}

	[ClientCallable]
	public bool Folder
	{
		get
		{
			return (m_objectTypeMask & 0x20) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 32;
			}
			else
			{
				m_objectTypeMask &= -33;
			}
		}
	}

	[ClientCallable]
	public bool Alert
	{
		get
		{
			return (m_objectTypeMask & 0x40) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 64;
			}
			else
			{
				m_objectTypeMask &= -65;
			}
		}
	}

	[ClientCallable]
	public bool User
	{
		get
		{
			return (m_objectTypeMask & 0x80) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 128;
			}
			else
			{
				m_objectTypeMask &= -129;
			}
		}
	}

	[ClientCallable]
	public bool Group
	{
		get
		{
			return (m_objectTypeMask & 0x100) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 256;
			}
			else
			{
				m_objectTypeMask &= -257;
			}
		}
	}

	[ClientCallable]
	public bool ContentType
	{
		get
		{
			return (m_objectTypeMask & 0x200) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 512;
			}
			else
			{
				m_objectTypeMask &= -513;
			}
		}
	}

	[ClientCallable]
	public bool Field
	{
		get
		{
			return (m_objectTypeMask & 0x400) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 1024;
			}
			else
			{
				m_objectTypeMask &= -1025;
			}
		}
	}

	[ClientCallable]
	public bool SecurityPolicy
	{
		get
		{
			return (m_objectTypeMask & 0x800) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 2048;
			}
			else
			{
				m_objectTypeMask &= -2049;
			}
		}
	}

	[ClientCallable]
	public bool View
	{
		get
		{
			return (m_objectTypeMask & 0x1000) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 4096;
			}
			else
			{
				m_objectTypeMask &= -4097;
			}
		}
	}

	internal bool FileFragment
	{
		get
		{
			return (m_objectTypeMask & 0x2000) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 8192;
			}
			else
			{
				m_objectTypeMask &= -8193;
			}
		}
	}

	internal bool DeletedSite
	{
		get
		{
			return (m_objectTypeMask & 0x8000) != 0;
		}
		set
		{
			if (value)
			{
				m_objectTypeMask |= 32768;
			}
			else
			{
				m_objectTypeMask &= -32769;
			}
		}
	}

	[ClientCallable]
	public bool Add
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x1000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 4096;
			}
			else
			{
				m_changeTypeMaskSQL &= -4097;
			}
		}
	}

	internal bool ListContentTypeAdd
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeAdd, value);
		}
	}

	internal bool ListContentTypeDelete
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ListContentTypeDelete, value);
		}
	}

	[ClientCallable]
	public bool Update
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x2000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 8192;
			}
			else
			{
				m_changeTypeMaskSQL &= -8193;
			}
		}
	}

	[ClientCallable(Name = "DeleteObject")]
	public bool Delete
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x4000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 16384;
			}
			else
			{
				m_changeTypeMaskSQL &= -16385;
			}
		}
	}

	[ClientCallable]
	public bool Rename
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x8000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 32768;
			}
			else
			{
				m_changeTypeMaskSQL &= -32769;
			}
		}
	}

	[ClientCallable]
	public bool Move
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x4010000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 67174400;
			}
			else
			{
				m_changeTypeMaskSQL &= -67174401;
			}
		}
	}

	internal bool MoveInto
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.MoveInto);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.MoveInto, value);
		}
	}

	internal bool MoveAway
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.MoveAway);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.MoveAway, value);
		}
	}

	[ClientCallable]
	public bool Restore
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x20000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 131072;
			}
			else
			{
				m_changeTypeMaskSQL &= -131073;
			}
		}
	}

	internal bool ScopeAdd
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ScopeAdd);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ScopeAdd, value);
		}
	}

	internal bool ScopeDelete
	{
		get
		{
			return ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL.ScopeDelete);
		}
		set
		{
			SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL.ScopeDelete, value);
		}
	}

	[ClientCallable]
	public bool RoleDefinitionAdd
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x40000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 262144;
			}
			else
			{
				m_changeTypeMaskSQL &= -262145;
			}
		}
	}

	[ClientCallable]
	public bool RoleDefinitionDelete
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x800000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 8388608;
			}
			else
			{
				m_changeTypeMaskSQL &= -8388609;
			}
		}
	}

	[ClientCallable]
	public bool RoleDefinitionUpdate
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x1000000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 16777216;
			}
			else
			{
				m_changeTypeMaskSQL &= -16777217;
			}
		}
	}

	[ClientCallable]
	public bool RoleAssignmentAdd
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x80000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 524288;
			}
			else
			{
				m_changeTypeMaskSQL &= -524289;
			}
		}
	}

	[ClientCallable]
	public bool RoleAssignmentDelete
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x2000000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 33554432;
			}
			else
			{
				m_changeTypeMaskSQL &= -33554433;
			}
		}
	}

	[ClientCallable]
	public bool GroupMembershipAdd
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x200000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 2097152;
			}
			else
			{
				m_changeTypeMaskSQL &= -2097153;
			}
		}
	}

	[ClientCallable]
	public bool GroupMembershipDelete
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x400000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 4194304;
			}
			else
			{
				m_changeTypeMaskSQL &= -4194305;
			}
		}
	}

	[ClientCallable]
	public bool SystemUpdate
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x100000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 1048576;
			}
			else
			{
				m_changeTypeMaskSQL &= -1048577;
			}
		}
	}

	[ClientCallable]
	internal bool Activity
	{
		get
		{
			return ((ulong)m_changeTypeMaskSQL & 0xFFFFFFFF80000000uL) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= int.MinValue;
			}
			else
			{
				m_changeTypeMaskSQL &= int.MaxValue;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal bool Dirty
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x40000000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 1073741824;
			}
			else
			{
				m_changeTypeMaskSQL &= -1073741825;
			}
		}
	}

	[ClientCallable]
	public bool Navigation
	{
		get
		{
			return (m_changeTypeMaskSQL & 0x8000000) != 0;
		}
		set
		{
			if (value)
			{
				m_changeTypeMaskSQL |= 134217728;
			}
			else
			{
				m_changeTypeMaskSQL &= -134217729;
			}
		}
	}

	internal bool IgnoreStartTokenNotFoundError
	{
		get
		{
			return m_ignoreStartTokenNotFoundError;
		}
		set
		{
			m_ignoreStartTokenNotFoundError = value;
		}
	}

	internal bool TrackChangeTokenFromFuture { get; set; }

	internal bool IncludeSecurityChangesForRegularUser { get; set; }

	internal bool IncludeUserInfo { get; set; }

	public SPChangeQuery(bool AllChangeObjectTypes, bool AllChangeTypes)
	{
		if (AllChangeObjectTypes)
		{
			m_objectTypeMask = 65535;
		}
		else
		{
			m_objectTypeMask = 0;
		}
		if (AllChangeTypes)
		{
			m_changeTypeMaskSQL = -4096;
		}
		else
		{
			m_changeTypeMaskSQL = 0;
		}
		m_changeTokenStart = null;
		m_changeTokenEnd = null;
	}

	internal SPChangeQuery()
		: this(AllChangeObjectTypes: false, AllChangeTypes: false)
	{
	}

	private bool ChangeTypeExistsInMask(SPChangeCollection.SPChangeTypeSQL type)
	{
		return ((uint)m_changeTypeMaskSQL & (uint)type) != 0;
	}

	private void SetChangeTypeInMask(SPChangeCollection.SPChangeTypeSQL type, bool value)
	{
		if (value)
		{
			m_changeTypeMaskSQL |= (int)type;
		}
		else
		{
			m_changeTypeMaskSQL &= (int)(~type);
		}
	}

	internal void TurnOffAllSecurityChanges()
	{
		GroupMembershipAdd = false;
		GroupMembershipDelete = false;
		RoleAssignmentAdd = false;
		RoleAssignmentDelete = false;
		RoleDefinitionAdd = false;
		RoleDefinitionDelete = false;
		RoleDefinitionUpdate = false;
		ScopeAdd = false;
		ScopeDelete = false;
		SecurityPolicy = false;
		Group = false;
		User = false;
		IncludeInternalSecurityPolicyChanges = false;
	}
}
