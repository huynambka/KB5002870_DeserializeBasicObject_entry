using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Http;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public class QueryClaimsContext
{
	[DataMember]
	public string SpoClaims;

	[DataMember]
	public string Groups;

	public List<Claim> ExtractClaims()
	{
		if (string.IsNullOrEmpty(SpoClaims))
		{
			return new List<Claim>();
		}
		List<Claim> list = new List<Claim>();
		List<string> list2 = (from claim in SpoClaims.Split(' ')
			where !string.IsNullOrEmpty(claim)
			select claim).ToList();
		foreach (string item in list2)
		{
			list.Add(FastDecodeUtils.DecodeClaim(item));
		}
		return list;
	}

	public List<string> GetGroupObjectIds()
	{
		try
		{
			List<string> list = (from s in Groups.Split(',')
				where !string.IsNullOrWhiteSpace(s)
				select s).ToList();
			ULS.SendTraceTag(35780121u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Found {0} group ids", list.Count);
			List<string> list2 = list.Where(IsValidGuid).ToList();
			int num = list.Count - list2.Count;
			if (num != 0)
			{
				ULS.SendTraceTag(35780122u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Ignoring {0} invalid group ids", num);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(35780123u, ULSCat.msoulscat_SEARCH_Query, ex, "Failed deserializing Groups: {0}", Groups);
		}
		return new List<string>();
	}

	private static bool IsValidGuid(string guid)
	{
		Guid result;
		return Guid.TryParse(guid, out result);
	}
}
