using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class FailoverState : IFailoverState
{
	private readonly Guid ssaId;

	private SearchServiceApplication Ssa
	{
		get
		{
			SearchService service = SearchService.Service;
			SearchServiceApplication val = null;
			if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
			{
				val = SearchServiceApplication.GetApplication(ssaId);
			}
			else
			{
				ULS.SendTraceTag(34927875u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SearchService.Service was null");
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				string text = "SearchServiceApplication not found when initializing failover state";
				ULS.SendTraceTag(34927876u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			return val;
		}
	}

	public FailoverState(Guid ssaId)
	{
		this.ssaId = ssaId;
	}

	public bool IsPrimary()
	{
		return Ssa.RunsOnPrimaryFarm;
	}

	public string PrimaryLocation()
	{
		return Ssa.PrimaryFarmLocation;
	}
}
