using System;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x0200172D RID: 5933
	internal class SecurityUpgrade
	{
		// Token: 0x0600F561 RID: 62817 RVA: 0x005FDCF4 File Offset: 0x005FBEF4
		public static SPBasePermissions ConvertSPRightsToSPBasePermissions(SPRights perm, bool bDontRevoke)
		{
			ulong num = (ulong)((long)perm);
			num &= 9223372036854775807UL;
			if (perm != SPRights.FullMask && !bDontRevoke)
			{
				num &= 18446744073709550591UL;
				num &= 18446744073692774399UL;
				num &= 18446744069414584319UL;
			}
			if ((perm & SPRights.OpenWeb) != SPRights.EmptyMask)
			{
				num |= 4096UL;
				num |= 137438953472UL;
				num |= 68719476736UL;
			}
			if ((perm & SPRights.ViewListItems) != SPRights.EmptyMask)
			{
				num |= 32UL;
				num |= 64UL;
				num |= 549755813888UL;
			}
			if ((perm & SPRights.EditListItems) != SPRights.EmptyMask)
			{
				num |= 1099511627776UL;
			}
			if ((perm & SPRights.DeleteListItems) != SPRights.EmptyMask)
			{
				num |= 128UL;
			}
			if ((perm & SPRights.ViewPages) != SPRights.EmptyMask)
			{
				num |= 137438953472UL;
				num |= 68719476736UL;
			}
			if ((perm & SPRights.ManageLists) != SPRights.EmptyMask)
			{
				num |= 16UL;
			}
			if ((perm & SPRights.ManageRoles) != SPRights.EmptyMask)
			{
				num |= 4611686018427387904UL;
			}
			if ((perm & SPRights.ManageWeb) != SPRights.EmptyMask)
			{
				num |= 274877906944UL;
			}
			return (SPBasePermissions)num;
		}

		// Token: 0x0600F562 RID: 62818 RVA: 0x005FDDF8 File Offset: 0x005FBFF8
		public static int IdRoleMatchFromV2(SecurityUpgrade.RoleDef2[] rgRoleDef2, uint iPerm)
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

		// Token: 0x0600F563 RID: 62819 RVA: 0x005FDE30 File Offset: 0x005FC030
		public static int IdWebRoleMatchFromV2(SecurityUpgrade.RoleDef2[] rgRoleDef2, int pid, uint iPerm)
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

		// Token: 0x0600F564 RID: 62820 RVA: 0x005FDE78 File Offset: 0x005FC078
		public static int IdRoleMatch(uint iPerm, bool bList, bool bDocLib)
		{
			SecurityUpgrade.RoleDef2[] array = ((!bList) ? SecurityUpgrade.WebRoleDefV2 : (bDocLib ? SecurityUpgrade.ListRoleDefV2_DocLib : SecurityUpgrade.ListRoleDefV2));
			return SecurityUpgrade.IdRoleMatchFromV2(array, iPerm);
		}

		// Token: 0x0600F565 RID: 62821 RVA: 0x005FDEA6 File Offset: 0x005FC0A6
		public static bool IsBuiltInRole(int id)
		{
			return id >= 1073741825 && id <= 1073741830;
		}

		// Token: 0x0600F566 RID: 62822 RVA: 0x005FDEBD File Offset: 0x005FC0BD
		public static bool IsBuiltInRoleV2(int id)
		{
			return id >= 1073741825 && id <= 1073741829;
		}

		// Token: 0x0600F567 RID: 62823 RVA: 0x005FDED4 File Offset: 0x005FC0D4
		public static string RoleTitle(int pid, int iLanguage)
		{
			CultureInfo cultureInfo = new CultureInfo(iLanguage);
			for (int i = 0; i < SecurityUpgrade.WebRoleDefV5.Length; i++)
			{
				if (SecurityUpgrade.WebRoleDefV5[i].m_idmap2 == pid)
				{
					return SPResource.GetString(cultureInfo, SecurityUpgrade.WebRoleDefV5[i].m_strTitle, new object[0]);
				}
			}
			return null;
		}

		// Token: 0x0600F568 RID: 62824 RVA: 0x005FDF2C File Offset: 0x005FC12C
		public static string RoleDescription(int pid, int iLanguage)
		{
			CultureInfo cultureInfo = new CultureInfo(iLanguage);
			for (int i = 0; i < SecurityUpgrade.WebRoleDefV5.Length; i++)
			{
				if (SecurityUpgrade.WebRoleDefV5[i].m_idmap2 == pid)
				{
					return SPResource.GetString(cultureInfo, SecurityUpgrade.WebRoleDefV5[i].m_strDesc, new object[0]);
				}
			}
			return null;
		}

		// Token: 0x0600F569 RID: 62825 RVA: 0x005FDF84 File Offset: 0x005FC184
		public static int RoleType(int pid)
		{
			for (int i = 0; i < SecurityUpgrade.WebRoleDefV5.Length; i++)
			{
				if (SecurityUpgrade.WebRoleDefV5[i].m_idmap2 == pid)
				{
					return SecurityUpgrade.WebRoleDefV5[i].m_type;
				}
			}
			return 0;
		}

		// Token: 0x0600F56A RID: 62826 RVA: 0x005FDFC8 File Offset: 0x005FC1C8
		public static int RoleId(int pid)
		{
			for (int i = 0; i < SecurityUpgrade.WebRoleDefV5.Length; i++)
			{
				if (SecurityUpgrade.WebRoleDefV5[i].m_idmap2 == pid)
				{
					return SecurityUpgrade.WebRoleDefV5[i].m_id;
				}
			}
			return 0;
		}

		// Token: 0x0400984E RID: 38990
		public static SecurityUpgrade.RoleDef3[] WebRoleDefV5 = new SecurityUpgrade.RoleDef3[]
		{
			new SecurityUpgrade.RoleDef3(1073741825, "GuestTitle_V2UPGRADE", "GuestDesc_V2UPGRADE", 206292717568UL, 0UL, true, 0, 1, 1073741825),
			new SecurityUpgrade.RoleDef3(1073741826, "ReaderTitle_V2UPGRADE", "ReaderDesc_V2UPGRADE", 756052856929UL, 0UL, false, 0, 2, 1073741826),
			new SecurityUpgrade.RoleDef3(1073741827, "ContributorTitle_V2UPGRADE", "ContributorDescs_V2UPGRADE", 1856436900591UL, 0UL, false, 0, 3, 1073741827),
			new SecurityUpgrade.RoleDef3(1073741828, "EditorTitle", "EditorDescs", 1856436902639UL, 0UL, false, 0, 4, 1073741827),
			new SecurityUpgrade.RoleDef3(1073741829, "DesignerTitle_V2UPGRADE", "DesignerDesc_V2UPGRADE", 1856438737919UL, 0UL, false, 0, 5, 1073741828),
			new SecurityUpgrade.RoleDef3(1073741830, "AdminTitle_V2UPGRADE", "AdminDesc_V2UPGRADE", 9223372036854775807UL, 0UL, false, 0, 6, 1073741829)
		};

		// Token: 0x0400984F RID: 38991
		public static SecurityUpgrade.RoleDef3[] WebRoleDefV3 = new SecurityUpgrade.RoleDef3[]
		{
			new SecurityUpgrade.RoleDef3(1073741825, "GuestTitle_V2UPGRADE", "GuestDesc_V2UPGRADE", 206292717568UL, 0UL, true, 0, 1, 1073741825),
			new SecurityUpgrade.RoleDef3(1073741826, "ReaderTitle_V2UPGRADE", "ReaderDesc_V2UPGRADE", 756052856929UL, 0UL, false, 0, 2, 1073741826),
			new SecurityUpgrade.RoleDef3(1073741827, "ContributorTitle_V2UPGRADE", "ContributorDescs_V2UPGRADE", 1856436900591UL, 0UL, false, 0, 3, 1073741827),
			new SecurityUpgrade.RoleDef3(1073741828, "DesignerTitle_V2UPGRADE", "DesignerDesc_V2UPGRADE", 1856438737919UL, 0UL, false, 0, 4, 1073741828),
			new SecurityUpgrade.RoleDef3(1073741829, "AdminTitle_V2UPGRADE", "AdminDesc_V2UPGRADE", 9223372036854775807UL, 0UL, false, 0, 5, 1073741829)
		};

		// Token: 0x04009850 RID: 38992
		public static SecurityUpgrade.RoleDef2[] WebRoleDefV2 = new SecurityUpgrade.RoleDef2[]
		{
			new SecurityUpgrade.RoleDef2(1073741825, 134283264U, 1073741825),
			new SecurityUpgrade.RoleDef2(1073741826, 138608641U, 1073741826),
			new SecurityUpgrade.RoleDef2(1073741827, 1027801615U, 1073741827),
			new SecurityUpgrade.RoleDef2(1073741828, 1029638927U, 1073741828),
			new SecurityUpgrade.RoleDef2(1073741829, uint.MaxValue, 1073741829)
		};

		// Token: 0x04009851 RID: 38993
		public static SecurityUpgrade.RoleDef2[] WebRoleDefV2_GalleryList = new SecurityUpgrade.RoleDef2[]
		{
			new SecurityUpgrade.RoleDef2(1073741825, 134283264U, 1073741825),
			new SecurityUpgrade.RoleDef2(1073741826, 138608641U, 1073741826),
			new SecurityUpgrade.RoleDef2(1073741827, 134283265U, 1073741827),
			new SecurityUpgrade.RoleDef2(1073741828, 1029638927U, 1073741828),
			new SecurityUpgrade.RoleDef2(1073741829, uint.MaxValue, 1073741829)
		};

		// Token: 0x04009852 RID: 38994
		public static SecurityUpgrade.RoleDef2[] ListRoleDefV2 = new SecurityUpgrade.RoleDef2[]
		{
			new SecurityUpgrade.RoleDef2(1073741826, 134283265U, 1073741826),
			new SecurityUpgrade.RoleDef2(1073741827, 134283791U, 1073741827),
			new SecurityUpgrade.RoleDef2(1073741828, 134285839U, 1073741828),
			new SecurityUpgrade.RoleDef2(1073741829, 134286863U, 1073741829)
		};

		// Token: 0x04009853 RID: 38995
		public static SecurityUpgrade.RoleDef2[] ListRoleDefV2_DocLib = new SecurityUpgrade.RoleDef2[]
		{
			new SecurityUpgrade.RoleDef2(1073741826, 134283265U, 1073741826),
			new SecurityUpgrade.RoleDef2(1073741827, 134283791U, 1073741827),
			new SecurityUpgrade.RoleDef2(1073741828, 134286095U, 1073741828),
			new SecurityUpgrade.RoleDef2(1073741829, 134287119U, 1073741829)
		};

		// Token: 0x0200172E RID: 5934
		public enum RolesV2
		{
			// Token: 0x04009855 RID: 38997
			ROLE_GUEST = 1073741825,
			// Token: 0x04009856 RID: 38998
			ROLE_READER,
			// Token: 0x04009857 RID: 38999
			ROLE_CONTRIB,
			// Token: 0x04009858 RID: 39000
			ROLE_DESIGNER,
			// Token: 0x04009859 RID: 39001
			ROLE_ADMIN
		}

		// Token: 0x0200172F RID: 5935
		public enum RolesV3
		{
			// Token: 0x0400985B RID: 39003
			ROLE_GUEST = 1073741825,
			// Token: 0x0400985C RID: 39004
			ROLE_READER,
			// Token: 0x0400985D RID: 39005
			ROLE_CONTRIB,
			// Token: 0x0400985E RID: 39006
			ROLE_DESIGNER,
			// Token: 0x0400985F RID: 39007
			ROLE_ADMIN
		}

		// Token: 0x02001730 RID: 5936
		public enum RolesV5
		{
			// Token: 0x04009861 RID: 39009
			ROLE_GUEST = 1073741825,
			// Token: 0x04009862 RID: 39010
			ROLE_READER,
			// Token: 0x04009863 RID: 39011
			ROLE_CONTRIB,
			// Token: 0x04009864 RID: 39012
			ROLE_EDITOR,
			// Token: 0x04009865 RID: 39013
			ROLE_DESIGNER,
			// Token: 0x04009866 RID: 39014
			ROLE_ADMIN
		}

		// Token: 0x02001731 RID: 5937
		public struct RoleDef3
		{
			// Token: 0x0600F56D RID: 62829 RVA: 0x005FE4E4 File Offset: 0x005FC6E4
			public RoleDef3(int id, string sTitle, string sDesc, ulong perm, ulong permDeny, bool hidden, int roleOrder, int type, int idmap2)
			{
				this.m_id = id;
				this.m_strTitle = sTitle;
				this.m_strDesc = sDesc;
				this.m_perm = perm;
				this.m_permDeny = permDeny;
				this.m_hidden = hidden;
				this.m_order = roleOrder;
				this.m_type = type;
				this.m_idmap2 = idmap2;
			}

			// Token: 0x04009867 RID: 39015
			public int m_id;

			// Token: 0x04009868 RID: 39016
			public string m_strTitle;

			// Token: 0x04009869 RID: 39017
			public string m_strDesc;

			// Token: 0x0400986A RID: 39018
			public ulong m_perm;

			// Token: 0x0400986B RID: 39019
			public ulong m_permDeny;

			// Token: 0x0400986C RID: 39020
			public bool m_hidden;

			// Token: 0x0400986D RID: 39021
			public int m_order;

			// Token: 0x0400986E RID: 39022
			public int m_type;

			// Token: 0x0400986F RID: 39023
			public int m_idmap2;
		}

		// Token: 0x02001732 RID: 5938
		public struct RoleDef2
		{
			// Token: 0x0600F56E RID: 62830 RVA: 0x005FE536 File Offset: 0x005FC736
			public RoleDef2(int id, uint perm, int idmap3)
			{
				this.m_id = id;
				this.m_perm = perm;
				this.m_idmap3 = idmap3;
			}

			// Token: 0x04009870 RID: 39024
			public int m_id;

			// Token: 0x04009871 RID: 39025
			public uint m_perm;

			// Token: 0x04009872 RID: 39026
			public int m_idmap3;
		}
	}
}
