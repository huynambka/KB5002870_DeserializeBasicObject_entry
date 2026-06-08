using System.Collections.Generic;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPGroupMembersEqualityComparer : IEqualityComparer<SecurityDalBase.SPGroupMembersUdtRecord>
{
	public static SPGroupMembersEqualityComparer Instance = new SPGroupMembersEqualityComparer();

	private SPGroupMembersEqualityComparer()
	{
	}

	public bool Equals(SecurityDalBase.SPGroupMembersUdtRecord x, SecurityDalBase.SPGroupMembersUdtRecord y)
	{
		if (x.WSEC_GRP_SPGROUPID == y.WSEC_GRP_SPGROUPID)
		{
			return x.ENCODED_CLAIM == y.ENCODED_CLAIM;
		}
		return false;
	}

	public int GetHashCode(SecurityDalBase.SPGroupMembersUdtRecord obj)
	{
		return obj.WSEC_GRP_SPGROUPID.GetHashCode() ^ obj.ENCODED_CLAIM.GetHashCode();
	}
}
