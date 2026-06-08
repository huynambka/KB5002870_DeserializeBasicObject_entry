using System.Collections.Generic;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer : IEqualityComparer<SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord>
{
	public static ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer Instance = new ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer();

	private ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer()
	{
	}

	public bool Equals(SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord x, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord y)
	{
		if (x.WEB_ID.Equals(y.WEB_ID) && x.OWNER_SPGROUPID.Equals(y.OWNER_SPGROUPID) && x.MEMBER_SPGROUPID.Equals(y.MEMBER_SPGROUPID))
		{
			return x.VISITOR_SPGROUPID.Equals(y.VISITOR_SPGROUPID);
		}
		return false;
	}

	public int GetHashCode(SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord obj)
	{
		return obj.WEB_ID.GetHashCode() ^ (obj.OWNER_SPGROUPID ?? 0).GetHashCode() ^ (obj.MEMBER_SPGROUPID ?? 0).GetHashCode() ^ (obj.VISITOR_SPGROUPID ?? 0).GetHashCode();
	}
}
