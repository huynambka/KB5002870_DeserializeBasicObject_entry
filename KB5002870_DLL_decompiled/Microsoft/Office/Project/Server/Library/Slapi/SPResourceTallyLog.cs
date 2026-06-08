using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SPResourceTallyLog : SPSimpleUsageEvent
{
	internal string ResourceTallyType;

	internal string Identity;

	internal string ResourceKind;

	internal int LogLimitMilliseconds;

	internal int ThresholdMilliseconds;

	internal int LocalTallyValue;

	internal int NonLocalTallyValue;

	internal int FarmTallyValue;

	internal string TallyEvent;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ResourceTallyType", ResourceTallyType);
			dictionary.Add("Identity", Identity);
			dictionary.Add("ResourceKind", ResourceKind);
			dictionary.Add("LogLimitMilliseconds", LogLimitMilliseconds);
			dictionary.Add("ThresholdMilliseconds", ThresholdMilliseconds);
			dictionary.Add("LocalTallyValue", LocalTallyValue);
			dictionary.Add("NonLocalTallyValue", NonLocalTallyValue);
			dictionary.Add("FarmTallyValue", FarmTallyValue);
			dictionary.Add("TallyEvent", TallyEvent);
			return dictionary;
		}
	}

	public SPResourceTallyLog(string pResourceTallyType, string pIdentity, string pResourceKind, int pLogLimitMilliseconds, int pThresholdMilliseconds, int pLocalTallyValue, int pNonLocalTallyValue, int pFarmTallyValue, string pTallyEvent)
	{
		ResourceTallyType = pResourceTallyType;
		Identity = pIdentity;
		ResourceKind = pResourceKind;
		LogLimitMilliseconds = pLogLimitMilliseconds;
		ThresholdMilliseconds = pThresholdMilliseconds;
		LocalTallyValue = pLocalTallyValue;
		NonLocalTallyValue = pNonLocalTallyValue;
		FarmTallyValue = pFarmTallyValue;
		TallyEvent = pTallyEvent;
	}

	internal SPResourceTallyLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPResourceTallyLog", PropertyDictionary);
	}

	public static void WriteLog(string pResourceTallyType, string pIdentity, string pResourceKind, int pLogLimitMilliseconds, int pThresholdMilliseconds, int pLocalTallyValue, int pNonLocalTallyValue, int pFarmTallyValue, string pTallyEvent)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ResourceTallyType", pResourceTallyType);
		dictionary.Add("Identity", pIdentity);
		dictionary.Add("ResourceKind", pResourceKind);
		dictionary.Add("LogLimitMilliseconds", pLogLimitMilliseconds);
		dictionary.Add("ThresholdMilliseconds", pThresholdMilliseconds);
		dictionary.Add("LocalTallyValue", pLocalTallyValue);
		dictionary.Add("NonLocalTallyValue", pNonLocalTallyValue);
		dictionary.Add("FarmTallyValue", pFarmTallyValue);
		dictionary.Add("TallyEvent", pTallyEvent);
		SPSimpleUsageEventLog.WriteLog("SPResourceTallyLog", dictionary);
	}
}
