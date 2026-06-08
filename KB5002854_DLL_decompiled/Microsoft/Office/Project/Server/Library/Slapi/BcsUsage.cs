using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class BcsUsage : SPSimpleUsageEvent
{
	internal string BcsRequestName;

	internal string BcsSystem;

	internal string BcsMethod;

	internal string BcsLobsystemId;

	internal string BcsEntityId;

	internal int BcsEntityCount;

	internal string BcsReservedFieldOne;

	internal string BcsReservedFieldTwo;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("BcsRequestName", BcsRequestName);
			dictionary.Add("BcsSystem", BcsSystem);
			dictionary.Add("BcsMethod", BcsMethod);
			dictionary.Add("BcsLobsystemId", BcsLobsystemId);
			dictionary.Add("BcsEntityId", BcsEntityId);
			dictionary.Add("BcsEntityCount", BcsEntityCount);
			dictionary.Add("BcsReservedFieldOne", BcsReservedFieldOne);
			dictionary.Add("BcsReservedFieldTwo", BcsReservedFieldTwo);
			return dictionary;
		}
	}

	public BcsUsage(string pBcsRequestName, string pBcsSystem, string pBcsMethod, string pBcsLobsystemId, string pBcsEntityId, int pBcsEntityCount, string pBcsReservedFieldOne, string pBcsReservedFieldTwo)
	{
		BcsRequestName = pBcsRequestName;
		BcsSystem = pBcsSystem;
		BcsMethod = pBcsMethod;
		BcsLobsystemId = pBcsLobsystemId;
		BcsEntityId = pBcsEntityId;
		BcsEntityCount = pBcsEntityCount;
		BcsReservedFieldOne = pBcsReservedFieldOne;
		BcsReservedFieldTwo = pBcsReservedFieldTwo;
	}

	internal BcsUsage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("BcsUsage", PropertyDictionary);
	}

	public static void WriteLog(string pBcsRequestName, string pBcsSystem, string pBcsMethod, string pBcsLobsystemId, string pBcsEntityId, int pBcsEntityCount, string pBcsReservedFieldOne, string pBcsReservedFieldTwo)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("BcsRequestName", pBcsRequestName);
		dictionary.Add("BcsSystem", pBcsSystem);
		dictionary.Add("BcsMethod", pBcsMethod);
		dictionary.Add("BcsLobsystemId", pBcsLobsystemId);
		dictionary.Add("BcsEntityId", pBcsEntityId);
		dictionary.Add("BcsEntityCount", pBcsEntityCount);
		dictionary.Add("BcsReservedFieldOne", pBcsReservedFieldOne);
		dictionary.Add("BcsReservedFieldTwo", pBcsReservedFieldTwo);
		SPSimpleUsageEventLog.WriteLog("BcsUsage", dictionary);
	}
}
