using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

public sealed class PcsSessionData
{
	public Guid SiteUid { get; private set; }

	public Guid UserUid { get; private set; }

	public Guid ProjectUid { get; private set; }

	public Guid TrackingUid { get; private set; }

	public PcsSessionData(Guid siteUid, Guid projectUid, Guid userUid, Guid trackingUid)
	{
		SiteUid = siteUid;
		ProjectUid = projectUid;
		UserUid = userUid;
		TrackingUid = trackingUid;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is PcsSessionData pcsSessionData))
		{
			return false;
		}
		if (SiteUid == pcsSessionData.SiteUid && ProjectUid == pcsSessionData.ProjectUid && UserUid == pcsSessionData.UserUid)
		{
			return TrackingUid == pcsSessionData.TrackingUid;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return SiteUid.GetHashCode() ^ ProjectUid.GetHashCode() ^ UserUid.GetHashCode() ^ TrackingUid.GetHashCode();
	}
}
