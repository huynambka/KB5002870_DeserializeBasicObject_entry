using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class CPerms
{
	public enum PG
	{
		pgInvalid = -1,
		pgList,
		pgSite,
		pgPersonal,
		pgEndOfList,
		pgDontShow
	}

	public struct PME
	{
		public SPBasePermissions spt;

		public PG pg;

		public string strName;

		public PME(SPBasePermissions sptIn, PG pgIn, string strNameIn)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			spt = sptIn;
			pg = pgIn;
			strName = strNameIn;
		}
	}

	public struct PermNameDescMap
	{
		private SPBasePermissions basePerm;

		private string permName;

		private string permDesc;

		public SPBasePermissions BasePerm => basePerm;

		public string PermName => permName;

		public string PermDesc => permDesc;

		public PermNameDescMap(SPBasePermissions sptIn, string strNameRes, string strDescRes)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			basePerm = sptIn;
			permName = strNameRes;
			permDesc = strDescRes;
		}
	}

	public static string[] vrgstrCategory = new string[3] { "ListRights", "SiteRights", "PersonalRights" };

	public static uint[,] vrgpmedep = new uint[33, 33]
	{
		{
			1u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u, 0u, 1u,
			0u, 1u, 1u, 1u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 1u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 1u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 1u, 1u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u, 0u, 1u,
			0u, 1u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			1u, 1u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 1u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 1u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 1u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 1u, 0u, 0u, 0u, 1u, 0u, 1u,
			1u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u, 0u, 1u,
			0u, 1u, 1u, 1u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 1u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 1u, 1u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 1u, 1u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u, 1u,
			0u, 0u, 0u, 0u, 0u, 0u, 1u, 1u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 1u,
			1u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 1u, 0u
		},
		{
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u, 0u,
			0u, 0u, 0u, 0u, 0u, 1u, 0u, 0u, 0u, 0u,
			0u, 1u, 1u
		}
	};

	public static PME[] vrgpme = new PME[33]
	{
		new PME((SPBasePermissions)33554432, PG.pgSite, "ManagePermissions"),
		new PME((SPBasePermissions)2097152, PG.pgSite, "ViewUsageData"),
		new PME((SPBasePermissions)8388608, PG.pgSite, "ManageSubwebs"),
		new PME((SPBasePermissions)1073741824, PG.pgSite, "ManageWeb"),
		new PME((SPBasePermissions)262144, PG.pgSite, "WriteWebPages"),
		new PME((SPBasePermissions)2048, PG.pgList, "ManageLists"),
		new PME((SPBasePermissions)524288, PG.pgSite, "ThemeWeb"),
		new PME((SPBasePermissions)1048576, PG.pgSite, "LinkStyleSheet"),
		new PME((SPBasePermissions)256, PG.pgList, "BreakCheckout"),
		new PME((SPBasePermissions)512, PG.pgPersonal, "ManagePersonalViews"),
		new PME((SPBasePermissions)268435456, PG.pgPersonal, "AddDelPrivateWebParts"),
		new PME((SPBasePermissions)536870912, PG.pgPersonal, "UpdatePersonalWebParts"),
		new PME((SPBasePermissions)2, PG.pgList, "InsertListItems"),
		new PME((SPBasePermissions)4, PG.pgList, "EditListItems"),
		new PME((SPBasePermissions)8, PG.pgList, "DeleteListItems"),
		new PME((SPBasePermissions)16777216, PG.pgSite, "CreatePersonalGroups"),
		new PME((SPBasePermissions)67108864, PG.pgSite, "BrowseDirectories"),
		new PME((SPBasePermissions)1, PG.pgList, "ViewListItems"),
		new PME((SPBasePermissions)4194304, PG.pgSite, "CreateSscSite"),
		new PME((SPBasePermissions)131072, PG.pgSite, "ViewPages"),
		new PME((SPBasePermissions)16, PG.pgList, "ApproveItems"),
		new PME((SPBasePermissions)4611686018427387904L, PG.pgSite, "EnumeratePermissions"),
		new PME((SPBasePermissions)32, PG.pgList, "OpenItems"),
		new PME((SPBasePermissions)64, PG.pgList, "ViewVersions"),
		new PME((SPBasePermissions)128, PG.pgList, "DeleteVersions"),
		new PME((SPBasePermissions)134217728, PG.pgSite, "BrowseUserInfo"),
		new PME((SPBasePermissions)549755813888L, PG.pgList, "CreateAlerts"),
		new PME((SPBasePermissions)274877906944L, PG.pgSite, "ManageAlerts"),
		new PME((SPBasePermissions)4096, PG.pgList, "ViewFormPages"),
		new PME((SPBasePermissions)137438953472L, PG.pgSite, "UseRemoteAPIs"),
		new PME((SPBasePermissions)68719476736L, PG.pgSite, "UseClientIntegration"),
		new PME((SPBasePermissions)65536, PG.pgSite, "OpenWeb"),
		new PME((SPBasePermissions)1099511627776L, PG.pgSite, "EditMyUserInfo")
	};

	public static PermNameDescMap[] permNameDesc = new PermNameDescMap[33]
	{
		new PermNameDescMap((SPBasePermissions)33554432, "perms_STR_MANAGE_PERMISSIONS_DISPLAY", "perms_STR_MANAGE_PERMISSIONS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)2097152, "perms_STR_VIEW_USAGE_DATA_DISPLAY", "perms_STR_VIEW_USAGE_DATA_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)8388608, "perms_STR_MANAGE_SUBWEBS_DISPLAY", "perms_STR_MANAGE_SUBWEBS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)1073741824, "perms_STR_MANAGE_WEB_DISPLAY", "perms_STR_MANAGE_WEB_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)262144, "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DISPLAY", "perms_STR_ADD_AND_CUSTOMIZE_PAGES_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)2048, "perms_STR_MANAGE_LISTS_DISPLAY", "perms_STR_MANAGE_LISTS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)524288, "perms_STR_APPLY_THEMES_AND_BORDERS_DISPLAY", "perms_STR_APPLY_THEMES_AND_BORDERS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)1048576, "perms_STR_APPLY_STYLE_SHEETS_DISPLAY", "perms_STR_APPLY_STYLE_SHEETS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)256, "perms_STR_CANCEL_CHECK_OUT_DISPLAY", "perms_STR_CANCEL_CHECK_OUT_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)512, "perms_STR_MANAGE_PERSONAL_VIEWS_DISPLAY", "perms_STR_MANAGE_PERSONAL_VIEWS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)268435456, "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DISPLAY", "perms_STR_ADD_REM_PRIVATE_WEBPARTS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)536870912, "perms_STR_UPDATE_PERSONAL_WEBPARTS_DISPLAY", "perms_STR_UPDATE_PERSONAL_WEBPARTS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)2, "perms_STR_ADD_ITEMS_DISPLAY", "perms_STR_ADD_ITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)4, "perms_STR_EDIT_ITEMS_DISPLAY", "perms_STR_EDIT_ITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)8, "perms_STR_DELETE_ITEMS_DISPLAY", "perms_STR_DELETE_ITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)16777216, "perms_STR_MANAGE_GROUPS_DISPLAY", "perms_STR_MANAGE_GROUPS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)67108864, "perms_STR_BROWSE_DIRECTORIES_DISPLAY", "perms_STR_BROWSE_DIRECTORIES_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)1, "perms_STR_VIEW_ITEMS_DISPLAY", "perms_STR_VIEW_ITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)4194304, "perms_STR_CREATE_A_SITE_DISPLAY", "perms_STR_CREATE_A_SITE_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)131072, "perms_STR_VIEW_PAGES_DISPLAY", "perms_STR_VIEW_PAGES_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)16, "perms_STR_APPROVE_ITEMS_DISPLAY", "perms_STR_APPROVE_ITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)4611686018427387904L, "perms_STR_ENUMERATE_PERMISSIONS_DISPLAY", "perms_STR_ENUMERATE_PERMISSIONS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)32, "perms_STR_OPENITEMS_DISPLAY", "perms_STR_OPENITEMS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)64, "perms_STR_VIEWVERSIONS_DISPLAY", "perms_STR_VIEWVERSIONS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)128, "perms_STR_DELETEVERSIONS_DISPLAY", "perms_STR_DELETEVERSIONS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)134217728, "perms_STR_BROWSEUSERINFO_DISPLAY", "perms_STR_BROWSEUSERINFO_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)549755813888L, "perms_STR_CREATEALERTS_DISPLAY", "perms_STR_CREATEALERTS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)274877906944L, "perms_STR_MANAGEALERTS_DISPLAY", "perms_STR_MANAGEALERTS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)4096, "perms_STR_VIEW_FORM_PAGES_DISPLAY", "perms_STR_VIEW_FORM_PAGES_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)137438953472L, "perms_STR_USE_REMOTEAPIS_DISPLAY", "perms_STR_USE_REMOTEAPIS_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)68719476736L, "perms_STR_USE_CLIENT_INTEGRATION_DISPLAY", "perms_STR_USE_CLIENT_INTEGRATION_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)65536, "perms_STR_OPENWEB_DISPLAY", "perms_STR_OPENWEB_DESCRIPTION"),
		new PermNameDescMap((SPBasePermissions)1099511627776L, "perms_STR_EDIT_MY_USERINFO_DISPLAY", "perms_STR_EDIT_MY_USERINFO_DESCRIPTION")
	};

	private bool m_fDisabled;

	private ulong m_lPageMask = 9223372036854775807uL;

	private bool m_bShowSscRight;

	private ulong m_lPermsMask;

	private bool m_fShowCategories = true;

	public string Disabled
	{
		get
		{
			if (m_fDisabled)
			{
				return " Disabled";
			}
			return string.Empty;
		}
	}

	public bool DisableControl
	{
		set
		{
			m_fDisabled = value;
		}
	}

	public bool ShowSscRight
	{
		set
		{
			m_bShowSscRight = value;
		}
	}

	public ulong PageMask64
	{
		get
		{
			return m_lPageMask;
		}
		set
		{
			m_lPageMask = value;
		}
	}

	public ulong PermsMask64
	{
		get
		{
			return m_lPermsMask;
		}
		set
		{
			m_lPermsMask = value;
		}
	}

	public bool ShowCategories
	{
		get
		{
			return m_fShowCategories;
		}
		set
		{
			m_fShowCategories = value;
		}
	}

	public bool IsRightVisible(SPBasePermissions perm)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I8
		if ((long)perm == 4194304)
		{
			return m_bShowSscRight;
		}
		return true;
	}

	public string CategoryHeading(PG pgIn)
	{
		string result = "";
		if (pgIn >= PG.pgList && pgIn <= PG.pgPersonal)
		{
			result = SPResource.GetString(vrgstrCategory[(int)pgIn], new object[0]);
		}
		return result;
	}

	public void RightsDependencyScript(Page page)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (uint num = 0u; num < vrgpme.GetLength(0); num++)
		{
			stringBuilder.Append("\n if(checkbox_value== '");
			stringBuilder.Append(vrgpme[num].strName);
			stringBuilder.Append("')\n {\n if (b_value)\n { \n");
			for (uint num2 = 0u; num2 < vrgpme.GetLength(0); num2++)
			{
				if (vrgpmedep[num, num2] == 1)
				{
					stringBuilder.Append("addDep('" + SPHttpUtility.EcmaScriptStringLiteralEncode(vrgpme[num2].strName) + "');\n");
				}
			}
			stringBuilder.Append("}\n else \n {\n");
			for (uint num3 = 0u; num3 < vrgpme.GetLength(0); num3++)
			{
				if (vrgpmedep[num3, num] == 1)
				{
					stringBuilder.Append("remDep('" + SPHttpUtility.EcmaScriptStringLiteralEncode(vrgpme[num3].strName) + "');\n");
				}
			}
			stringBuilder.Append("} \n }\n");
		}
		SPHttpUtility.WriteNoEncode((object)stringBuilder.ToString(), page);
	}

	public void RightsPairDependencyScript(bool invert, Page page)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = (invert ? "1" : "0");
		for (uint num = 0u; num < vrgpme.GetLength(0); num++)
		{
			stringBuilder.Append("\n if(checkbox_value== '");
			stringBuilder.Append(vrgpme[num].strName);
			if (!invert)
			{
				stringBuilder.Append("')\n {\n if (b_value)\n { \n");
			}
			else
			{
				stringBuilder.Append("')\n {\n if (!b_value)\n { \n");
			}
			for (uint num2 = 0u; num2 < vrgpme.GetLength(0); num2++)
			{
				if (num2 != num && vrgpmedep[num, num2] == 1)
				{
					stringBuilder.Append("setDep(" + text + ",0,type,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(vrgpme[num2].strName) + "');\n");
				}
			}
			stringBuilder.Append("}\n else \n {\n");
			for (uint num3 = 0u; num3 < vrgpme.GetLength(0); num3++)
			{
				if (num3 != num && vrgpmedep[num3, num] == 1)
				{
					stringBuilder.Append("setDep(" + text + ", 1,type,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(vrgpme[num3].strName) + "');\n");
				}
			}
			stringBuilder.Append("} \n }\n");
		}
		SPHttpUtility.WriteNoEncode((object)stringBuilder.ToString(), page);
	}
}
