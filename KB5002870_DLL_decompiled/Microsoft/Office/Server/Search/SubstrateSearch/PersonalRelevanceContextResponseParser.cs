using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class PersonalRelevanceContextResponseParser : IResponseParser
{
	internal const string DocumentRankingContextPropertyName = "DocumentRankingContext";

	internal const string PeopleRankingContextPropertyName = "PeopleRankingContext";

	internal const string IsPartialPropertyName = "IsPartial";

	internal const string PersonalRelevanceStatusPropertyName = "PersonalRelevanceContextStatus";

	internal const string PersonalRelevanceFullStatusName = "Full";

	internal const string PersonalRelevancePartialStatusName = "Partial";

	internal const string PersonalRelevanceUnsupportedStatusName = "NotSupported";

	public ResultTableCollection MapResponse(JToken responseToken)
	{
		try
		{
			if (responseToken == null)
			{
				throw new ArgumentNullException("responseToken", "The response token cannot be null");
			}
			ResultTableCollection resultTableCollection = new ResultTableCollection();
			resultTableCollection.QueryId = Guid.Empty.ToString();
			ResultTableCollection resultTableCollection2 = resultTableCollection;
			string value = ((responseToken[(object)"DocumentRankingContext"] != null) ? Extensions.Value<string>((IEnumerable<JToken>)responseToken[(object)"DocumentRankingContext"]) : null);
			bool flag = false;
			bool flag2 = false;
			if (string.IsNullOrWhiteSpace(value))
			{
				flag = true;
				ULS.SendTraceTag(34919040u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Document DCL missing from 3s");
			}
			else
			{
				resultTableCollection2.Properties["DocumentRankingContext"] = value;
			}
			string value2 = ((responseToken[(object)"PeopleRankingContext"] != null) ? Extensions.Value<string>((IEnumerable<JToken>)responseToken[(object)"PeopleRankingContext"]) : null);
			if (string.IsNullOrWhiteSpace(value2))
			{
				flag2 = true;
				ULS.SendTraceTag(34919041u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "People DCL missing from 3s");
			}
			else
			{
				resultTableCollection2.Properties["PeopleRankingContext"] = value2;
			}
			if (!KillSwitchControl.SubstrateSearchPersonalRelevancePartialHandling)
			{
				if (flag2 || flag)
				{
					resultTableCollection2.Properties["IsPartial"] = true;
					resultTableCollection2.Properties["PersonalRelevanceContextStatus"] = "Partial";
				}
				else
				{
					resultTableCollection2.Properties["IsPartial"] = false;
					resultTableCollection2.Properties["PersonalRelevanceContextStatus"] = "Full";
				}
				if (flag2 && flag)
				{
					string text = "People & Document DCL's are null.";
					ULS.SendTraceTag(36266819u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, text);
					throw new NullPersonalRelevanceContextException(text);
				}
			}
			return resultTableCollection2;
		}
		catch (NullPersonalRelevanceContextException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(34919042u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Failed to read 3S response. : [{0}]", ex2.ToString());
			throw new ResponseMapperUnableToParseResponseException(ex2.Message, ex2);
		}
	}

	internal static ResultTableCollection GetNotSupportedResponseWithStatus()
	{
		ResultTableCollection resultTableCollection = new ResultTableCollection();
		resultTableCollection.QueryId = Guid.Empty.ToString();
		ResultTableCollection resultTableCollection2 = resultTableCollection;
		resultTableCollection2.Properties["IsPartial"] = true;
		resultTableCollection2.Properties["PersonalRelevanceContextStatus"] = "NotSupported";
		return resultTableCollection2;
	}
}
