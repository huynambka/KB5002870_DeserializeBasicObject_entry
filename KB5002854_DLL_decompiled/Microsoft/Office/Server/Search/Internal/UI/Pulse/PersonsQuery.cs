using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal class PersonsQuery : PulseQuery
{
	internal PersonsQuery(SPSite site, QueryResultControl resultControl)
		: base(site, resultControl)
	{
		base.ManagedProperties = new string[13]
		{
			"AccountName", "Department", "DocId", "JobTitle", "OfficeGraphEnabled", "OfficeNumber", "PreferredName", "SipAddress", "UserName", "AadObjectId",
			"UserProfile_GUID", "WorkEmail", "WorkPhone"
		};
		base.QueryTemplate = "(*)";
		base.RowLimit = 100;
	}

	protected override string GetGraphQuery()
	{
		return $"actor(me,action:{1019})";
	}

	protected override string GetRankingModel()
	{
		return $"action:{1019},weight:1,edgeFunc:weight,mergeFunc:max";
	}
}
