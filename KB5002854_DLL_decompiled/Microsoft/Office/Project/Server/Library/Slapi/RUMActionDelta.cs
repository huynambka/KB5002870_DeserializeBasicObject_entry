using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class RUMActionDelta : SPSimpleUsageEvent
{
	internal int Version;

	internal int Action;

	internal string CorrelationId;

	internal string LastSeenCorrelationId;

	internal string UserAgent;

	internal long BeginTime;

	internal int FirstChance;

	internal int NetworkDone;

	internal int ServerTime;

	internal int EUPL;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Version", Version);
			dictionary.Add("Action", Action);
			dictionary.Add("CorrelationId", CorrelationId);
			dictionary.Add("LastSeenCorrelationId", LastSeenCorrelationId);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("BeginTime", BeginTime);
			dictionary.Add("FirstChance", FirstChance);
			dictionary.Add("NetworkDone", NetworkDone);
			dictionary.Add("ServerTime", ServerTime);
			dictionary.Add("EUPL", EUPL);
			return dictionary;
		}
	}

	public RUMActionDelta(int pVersion, int pAction, string pCorrelationId, string pLastSeenCorrelationId, string pUserAgent, long pBeginTime, int pFirstChance, int pNetworkDone, int pServerTime, int pEUPL)
	{
		Version = pVersion;
		Action = pAction;
		CorrelationId = pCorrelationId;
		LastSeenCorrelationId = pLastSeenCorrelationId;
		UserAgent = pUserAgent;
		BeginTime = pBeginTime;
		FirstChance = pFirstChance;
		NetworkDone = pNetworkDone;
		ServerTime = pServerTime;
		EUPL = pEUPL;
	}

	internal RUMActionDelta()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("RUMActionDelta", PropertyDictionary);
	}

	public static void WriteLog(int pVersion, int pAction, string pCorrelationId, string pLastSeenCorrelationId, string pUserAgent, long pBeginTime, int pFirstChance, int pNetworkDone, int pServerTime, int pEUPL)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Version", pVersion);
		dictionary.Add("Action", pAction);
		dictionary.Add("CorrelationId", pCorrelationId);
		dictionary.Add("LastSeenCorrelationId", pLastSeenCorrelationId);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("BeginTime", pBeginTime);
		dictionary.Add("FirstChance", pFirstChance);
		dictionary.Add("NetworkDone", pNetworkDone);
		dictionary.Add("ServerTime", pServerTime);
		dictionary.Add("EUPL", pEUPL);
		SPSimpleUsageEventLog.WriteLog("RUMActionDelta", dictionary);
	}
}
