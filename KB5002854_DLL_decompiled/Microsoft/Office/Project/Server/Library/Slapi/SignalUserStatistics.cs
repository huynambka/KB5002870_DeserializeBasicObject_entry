using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SignalUserStatistics : SPSimpleUsageEvent
{
	internal int NumberOfUsers;

	internal int NumberOfSignals;

	internal int MaxSignalsPerUser;

	internal int MinSignalsPerUser;

	internal double AvgSignalsPerUser;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("NumberOfUsers", NumberOfUsers);
			dictionary.Add("NumberOfSignals", NumberOfSignals);
			dictionary.Add("MaxSignalsPerUser", MaxSignalsPerUser);
			dictionary.Add("MinSignalsPerUser", MinSignalsPerUser);
			dictionary.Add("AvgSignalsPerUser", AvgSignalsPerUser);
			return dictionary;
		}
	}

	public SignalUserStatistics(int pNumberOfUsers, int pNumberOfSignals, int pMaxSignalsPerUser, int pMinSignalsPerUser, double pAvgSignalsPerUser)
	{
		NumberOfUsers = pNumberOfUsers;
		NumberOfSignals = pNumberOfSignals;
		MaxSignalsPerUser = pMaxSignalsPerUser;
		MinSignalsPerUser = pMinSignalsPerUser;
		AvgSignalsPerUser = pAvgSignalsPerUser;
	}

	internal SignalUserStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SignalUserStatistics", PropertyDictionary);
	}

	public static void WriteLog(int pNumberOfUsers, int pNumberOfSignals, int pMaxSignalsPerUser, int pMinSignalsPerUser, double pAvgSignalsPerUser)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("NumberOfUsers", pNumberOfUsers);
		dictionary.Add("NumberOfSignals", pNumberOfSignals);
		dictionary.Add("MaxSignalsPerUser", pMaxSignalsPerUser);
		dictionary.Add("MinSignalsPerUser", pMinSignalsPerUser);
		dictionary.Add("AvgSignalsPerUser", pAvgSignalsPerUser);
		SPSimpleUsageEventLog.WriteLog("SignalUserStatistics", dictionary);
	}
}
