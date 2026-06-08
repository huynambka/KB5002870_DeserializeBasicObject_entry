using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TurkishIFixup
{
	internal static readonly int LCID_Turkish = 1055;

	private static bool ExecuteTurkishFixup
	{
		get
		{
			if (SearchAdminUtils.ServerLanguageLCID != LCID_Turkish)
			{
				return false;
			}
			return true;
		}
	}

	internal static void FixupSSPDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchAdminDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchGathererDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchLinksDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchMetadataDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchAnalyticsReportingDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}

	internal static void FixupSearchSettingsDatabase(SqlSession session)
	{
		_ = ExecuteTurkishFixup;
	}
}
