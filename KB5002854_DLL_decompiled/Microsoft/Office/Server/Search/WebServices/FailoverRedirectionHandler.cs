using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Ims.Http;

namespace Microsoft.Office.Server.Search.WebServices;

public class FailoverRedirectionHandler : RedirectionHandler
{
	private IFailoverState FailoverState;

	public FailoverRedirectionHandler(IFailoverState failoverState)
	{
		FailoverState = failoverState;
	}

	public FailoverRedirectionHandler(Guid ssaId)
	{
		FailoverState = new FailoverState(ssaId);
	}

	public override RedirectionInfo GetRedirectionInfo(Guid realm)
	{
		RedirectionInfo redirectionInfo = new RedirectionInfo();
		if (!FailoverState.IsPrimary())
		{
			ULS.SendTraceTag(36230730u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: This is not primary search farm. Returning location [{0}]", FailoverState.PrimaryLocation());
			redirectionInfo.IsRedirectionNeeded = true;
			redirectionInfo.Location = FailoverState.PrimaryLocation();
			redirectionInfo.RedirectionType = "PrimaryFarm";
			return redirectionInfo;
		}
		return redirectionInfo;
	}
}
