using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPContentDatabaseOrphanRemedyData
{
	private SPContentDatabaseTestResultRemedy m_remedyAction;

	private static Guid s_ksImprovedExistenceCheck = new Guid("5F532F44-B40B-42B7-9994-0858BB76A52F");

	internal SPContentDatabaseTestResultRemedy RemedyAction
	{
		get
		{
			return m_remedyAction;
		}
		set
		{
			m_remedyAction = value;
		}
	}

	internal Guid DatabaseId { get; set; }

	internal Guid SiteId { get; set; }

	internal Guid SiteIdOther { get; set; }

	internal string Path { get; set; }

	internal int HoursSinceRowAdded { get; set; }

	internal bool OkToRemedy => HoursSinceRowAdded > 24;

	private bool EnableImprovedExistenceCheck()
	{
		return !SPKillSwitch.IsActivated(s_ksImprovedExistenceCheck, "03/14/2017", "SNAP_ImprovedOrphanDetection");
	}

	internal bool ConfirmOrphanDeleteStatus(Guid dbIdCurrent, SPLog log)
	{
		if (SiteIdOther == Guid.Empty)
		{
			return false;
		}
		if (EnableImprovedExistenceCheck() && CheckSiteExists(dbIdCurrent, log))
		{
			return false;
		}
		bool result = false;
		try
		{
			using (SPSite sPSite = new SPSite(SiteIdOther, SPUserToken.SystemAccount))
			{
				SPSite.InvalidateCacheEntry(new Uri(sPSite.Url), sPSite.ID);
			}
			using SPSite sPSite2 = new SPSite(SiteIdOther, SPUserToken.SystemAccount);
			_ = sPSite2.Flags;
			if (SiteIdOther != SiteId)
			{
				result = true;
			}
			else if (sPSite2.ContentDatabase.Id != dbIdCurrent)
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			log?.ErrorTag(6066386u, string.Format(CultureInfo.InvariantCulture, "Exception while verifying other site existence. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[3]
			{
				SiteIdOther.ToString(),
				Path,
				ex.ToString()
			}));
		}
		return result;
	}

	internal bool CheckSiteExists(Guid dbIdCurrent, SPLog log)
	{
		bool result = false;
		try
		{
			using (SPSite sPSite = new SPSite(SiteId, SPUserToken.SystemAccount))
			{
				SPSite.InvalidateCacheEntry(new Uri(sPSite.Url), sPSite.ID);
			}
			using SPSite sPSite2 = new SPSite(SiteId, SPUserToken.SystemAccount);
			SPSite.BitField flags = sPSite2.Flags;
			if (flags != SPSite.BitField.Invalid && sPSite2.ContentDatabaseId == dbIdCurrent)
			{
				result = true;
			}
		}
		catch (FileNotFoundException)
		{
		}
		catch (DirectoryNotFoundException)
		{
		}
		catch (Exception ex3)
		{
			result = true;
			log?.ErrorTag(24991520u, string.Format(CultureInfo.InvariantCulture, "Unexpected exception while verifying orphan site existence. Site: (Id = [{0}], Url = [{1}]) Exception: {2}", new object[3]
			{
				SiteIdOther.ToString(),
				Path,
				ex3.ToString()
			}));
		}
		log?.DebugTag(24991521u, string.Format(CultureInfo.InvariantCulture, "Site was flagged as an orphan. Verifying Site: (Id = [{0}], Url = [{1}]) Exists: {2}", new object[3]
		{
			SiteId.ToString(),
			Path,
			result.ToString()
		}));
		return result;
	}
}
