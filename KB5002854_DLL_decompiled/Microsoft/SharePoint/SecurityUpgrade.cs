using System.Globalization;

namespace Microsoft.SharePoint;

internal class SecurityUpgrade
{
	public enum RolesV2
	{
		ROLE_GUEST = 1073741825,
		ROLE_READER,
		ROLE_CONTRIB,
		ROLE_DESIGNER,
		ROLE_ADMIN
	}

	public enum RolesV3
	{
		ROLE_GUEST = 1073741825,
		ROLE_READER,
		ROLE_CONTRIB,
		ROLE_DESIGNER,
		ROLE_ADMIN
	}

	public enum RolesV5
	{
		ROLE_GUEST = 1073741825,
		ROLE_READER,
		ROLE_CONTRIB,
		ROLE_EDITOR,
		ROLE_DESIGNER,
		ROLE_ADMIN
	}

	public struct RoleDef3
	{
		public int m_id;

		public string m_strTitle;

		public string m_strDesc;

		public ulong m_perm;

		public ulong m_permDeny;

		public bool m_hidden;

		public int m_order;

		public int m_type;

		public int m_idmap2;

		public RoleDef3(int id, string sTitle, string sDesc, ulong perm, ulong permDeny, bool hidden, int roleOrder, int type, int idmap2)
		{
			m_id = id;
			m_strTitle = sTitle;
			m_strDesc = sDesc;
			m_perm = perm;
			m_permDeny = permDeny;
			m_hidden = hidden;
			m_order = roleOrder;
			m_type = type;
			m_idmap2 = idmap2;
		}
	}

	public struct RoleDef2
	{
		public int m_id;

		public uint m_perm;

		public int m_idmap3;

		public RoleDef2(int id, uint perm, int idmap3)
		{
			m_id = id;
			m_perm = perm;
			m_idmap3 = idmap3;
		}
	}

	public static RoleDef3[] WebRoleDefV5 = new RoleDef3[6]
	{
		new RoleDef3(1073741825, "GuestTitle_V2UPGRADE", "GuestDesc_V2UPGRADE", 206292717568uL, 0uL, hidden: true, 0, 1, 1073741825),
		new RoleDef3(1073741826, "ReaderTitle_V2UPGRADE", "ReaderDesc_V2UPGRADE", 756052856929uL, 0uL, hidden: false, 0, 2, 1073741826),
		new RoleDef3(1073741827, "ContributorTitle_V2UPGRADE", "ContributorDescs_V2UPGRADE", 1856436900591uL, 0uL, hidden: false, 0, 3, 1073741827),
		new RoleDef3(1073741828, "EditorTitle", "EditorDescs", 1856436902639uL, 0uL, hidden: false, 0, 4, 1073741827),
		new RoleDef3(1073741829, "DesignerTitle_V2UPGRADE", "DesignerDesc_V2UPGRADE", 1856438737919uL, 0uL, hidden: false, 0, 5, 1073741828),
		new RoleDef3(1073741830, "AdminTitle_V2UPGRADE", "AdminDesc_V2UPGRADE", 9223372036854775807uL, 0uL, hidden: false, 0, 6, 1073741829)
	};

	public static RoleDef3[] WebRoleDefV3 = new RoleDef3[5]
	{
		new RoleDef3(1073741825, "GuestTitle_V2UPGRADE", "GuestDesc_V2UPGRADE", 206292717568uL, 0uL, hidden: true, 0, 1, 1073741825),
		new RoleDef3(1073741826, "ReaderTitle_V2UPGRADE", "ReaderDesc_V2UPGRADE", 756052856929uL, 0uL, hidden: false, 0, 2, 1073741826),
		new RoleDef3(1073741827, "ContributorTitle_V2UPGRADE", "ContributorDescs_V2UPGRADE", 1856436900591uL, 0uL, hidden: false, 0, 3, 1073741827),
		new RoleDef3(1073741828, "DesignerTitle_V2UPGRADE", "DesignerDesc_V2UPGRADE", 1856438737919uL, 0uL, hidden: false, 0, 4, 1073741828),
		new RoleDef3(1073741829, "AdminTitle_V2UPGRADE", "AdminDesc_V2UPGRADE", 9223372036854775807uL, 0uL, hidden: false, 0, 5, 1073741829)
	};

	public static RoleDef2[] WebRoleDefV2 = new RoleDef2[5]
	{
		new RoleDef2(1073741825, 134283264u, 1073741825),
		new RoleDef2(1073741826, 138608641u, 1073741826),
		new RoleDef2(1073741827, 1027801615u, 1073741827),
		new RoleDef2(1073741828, 1029638927u, 1073741828),
		new RoleDef2(1073741829, uint.MaxValue, 1073741829)
	};

	public static RoleDef2[] WebRoleDefV2_GalleryList = new RoleDef2[5]
	{
		new RoleDef2(1073741825, 134283264u, 1073741825),
		new RoleDef2(1073741826, 138608641u, 1073741826),
		new RoleDef2(1073741827, 134283265u, 1073741827),
		new RoleDef2(1073741828, 1029638927u, 1073741828),
		new RoleDef2(1073741829, uint.MaxValue, 1073741829)
	};

	public static RoleDef2[] ListRoleDefV2 = new RoleDef2[4]
	{
		new RoleDef2(1073741826, 134283265u, 1073741826),
		new RoleDef2(1073741827, 134283791u, 1073741827),
		new RoleDef2(1073741828, 134285839u, 1073741828),
		new RoleDef2(1073741829, 134286863u, 1073741829)
	};

	public static RoleDef2[] ListRoleDefV2_DocLib = new RoleDef2[4]
	{
		new RoleDef2(1073741826, 134283265u, 1073741826),
		new RoleDef2(1073741827, 134283791u, 1073741827),
		new RoleDef2(1073741828, 134286095u, 1073741828),
		new RoleDef2(1073741829, 134287119u, 1073741829)
	};

	public static SPBasePermissions ConvertSPRightsToSPBasePermissions(SPRights perm, bool bDontRevoke)
	{
		ulong num = (ulong)perm;
		num &= 0x7FFFFFFFFFFFFFFFL;
		if (perm != SPRights.FullMask && !bDontRevoke)
		{
			num &= 0xFFFFFFFFFFFFFBFFuL;
			num &= 0xFFFFFFFFFEFFFFFFuL;
			num &= 0xFFFFFFFEFFFFFFFFuL;
		}
		if ((perm & SPRights.OpenWeb) != SPRights.EmptyMask)
		{
			num |= 0x1000;
			num |= 0x2000000000L;
			num |= 0x1000000000L;
		}
		if ((perm & SPRights.ViewListItems) != SPRights.EmptyMask)
		{
			num |= 0x20;
			num |= 0x40;
			num |= 0x8000000000L;
		}
		if ((perm & SPRights.EditListItems) != SPRights.EmptyMask)
		{
			num |= 0x10000000000L;
		}
		if ((perm & SPRights.DeleteListItems) != SPRights.EmptyMask)
		{
			num |= 0x80;
		}
		if ((perm & SPRights.ViewPages) != SPRights.EmptyMask)
		{
			num |= 0x2000000000L;
			num |= 0x1000000000L;
		}
		if ((perm & SPRights.ManageLists) != SPRights.EmptyMask)
		{
			num |= 0x10;
		}
		if ((perm & SPRights.ManageRoles) != SPRights.EmptyMask)
		{
			num |= 0x4000000000000000L;
		}
		if ((perm & SPRights.ManageWeb) != SPRights.EmptyMask)
		{
			num |= 0x4000000000L;
		}
		return (SPBasePermissions)num;
	}

	public static int IdRoleMatchFromV2(RoleDef2[] rgRoleDef2, uint iPerm)
	{
		for (int i = 0; i < rgRoleDef2.Length; i++)
		{
			if (iPerm == rgRoleDef2[i].m_perm)
			{
				return rgRoleDef2[i].m_idmap3;
			}
		}
		return -1;
	}

	public static int IdWebRoleMatchFromV2(RoleDef2[] rgRoleDef2, int pid, uint iPerm)
	{
		for (int i = 0; i < rgRoleDef2.Length; i++)
		{
			if (pid == rgRoleDef2[i].m_id && iPerm == rgRoleDef2[i].m_perm)
			{
				return rgRoleDef2[i].m_idmap3;
			}
		}
		return -1;
	}

	public static int IdRoleMatch(uint iPerm, bool bList, bool bDocLib)
	{
		RoleDef2[] rgRoleDef = ((!bList) ? WebRoleDefV2 : (bDocLib ? ListRoleDefV2_DocLib : ListRoleDefV2));
		return IdRoleMatchFromV2(rgRoleDef, iPerm);
	}

	public static bool IsBuiltInRole(int id)
	{
		if (id >= 1073741825)
		{
			return id <= 1073741830;
		}
		return false;
	}

	public static bool IsBuiltInRoleV2(int id)
	{
		if (id >= 1073741825)
		{
			return id <= 1073741829;
		}
		return false;
	}

	public static string RoleTitle(int pid, int iLanguage)
	{
		CultureInfo culture = new CultureInfo(iLanguage);
		for (int i = 0; i < WebRoleDefV5.Length; i++)
		{
			if (WebRoleDefV5[i].m_idmap2 == pid)
			{
				return SPResource.GetString(culture, WebRoleDefV5[i].m_strTitle);
			}
		}
		return null;
	}

	public static string RoleDescription(int pid, int iLanguage)
	{
		CultureInfo culture = new CultureInfo(iLanguage);
		for (int i = 0; i < WebRoleDefV5.Length; i++)
		{
			if (WebRoleDefV5[i].m_idmap2 == pid)
			{
				return SPResource.GetString(culture, WebRoleDefV5[i].m_strDesc);
			}
		}
		return null;
	}

	public static int RoleType(int pid)
	{
		for (int i = 0; i < WebRoleDefV5.Length; i++)
		{
			if (WebRoleDefV5[i].m_idmap2 == pid)
			{
				return WebRoleDefV5[i].m_type;
			}
		}
		return 0;
	}

	public static int RoleId(int pid)
	{
		for (int i = 0; i < WebRoleDefV5.Length; i++)
		{
			if (WebRoleDefV5[i].m_idmap2 == pid)
			{
				return WebRoleDefV5[i].m_id;
			}
		}
		return 0;
	}
}
