using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

internal class QosSessionProcessor
{
	public static HashSet<QosPillarName> GetPillars(QosSession session)
	{
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		HashSet<QosPillarName> hashSet = new HashSet<QosPillarName>();
		switch (session.DataSource)
		{
		case "Browser":
			hashSet.Add((QosPillarName)4);
			if (bool.Parse(session.IsCollabSession))
			{
				hashSet.Add((QosPillarName)0);
			}
			break;
		case "WordDocumentSession":
			if (Config.GetValue("SavePillarIsEnabled", defaultValue: true) && (session.GetBoolDimensionOrFalse(WordSaveDimension.DidSessionEverSaveWacChanges) || session.GetBoolDimensionOrFalse("dataLoss")))
			{
				hashSet.Add((QosPillarName)5);
			}
			break;
		case "WordLoad":
			if (Config.GetValue("LoadPillarIsEnabled", defaultValue: true))
			{
				hashSet.Add((QosPillarName)3);
			}
			break;
		}
		return hashSet;
	}

	public static Dictionary<QosPillarName, QosPillarState> GetPillarState(HashSet<QosPillarName> sessionPillars, List<QosErrorWithCount> errors)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Invalid comparison between Unknown and I4
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<QosPillarName, QosPillarState> dictionary = new Dictionary<QosPillarName, QosPillarState>();
		foreach (QosPillarName sessionPillar in sessionPillars)
		{
			dictionary.Add(sessionPillar, new QosPillarState());
		}
		if (errors != null)
		{
			foreach (QosErrorWithCount error in errors)
			{
				foreach (QosPillar pillar in error.Error.Pillars)
				{
					QosPillarName pillarName = pillar.PillarName;
					if (sessionPillars.Contains(pillarName))
					{
						dictionary[pillarName].Errors.Add(error.Error);
						if (error.Error.IncludedInOverallFailureRateForAlerting)
						{
							if (error.Error.CauseIsInternalToWac)
							{
								dictionary[pillarName].InternalToWAC = true;
							}
							else
							{
								dictionary[pillarName].ExternalToWAC = true;
							}
						}
						continue;
					}
					if ((int)pillarName == 1)
					{
						QosPillarState value = null;
						if (!dictionary.TryGetValue(pillarName, out value))
						{
							value = new QosPillarState();
							dictionary.Add(pillarName, value);
						}
						value.Errors.Add(error.Error);
						continue;
					}
					pillarName = (QosPillarName)2;
					QosPillarState value2 = null;
					if (!dictionary.TryGetValue(pillarName, out value2))
					{
						value2 = new QosPillarState();
						dictionary.Add(pillarName, value2);
					}
					value2.Errors.Add(error.Error);
				}
			}
		}
		return dictionary;
	}

	public static List<QosErrorWithCount> GetErrorMetadata(IReadOnlyDictionary<string, int> errors)
	{
		List<QosErrorWithCount> list = new List<QosErrorWithCount>();
		if (errors != null)
		{
			foreach (KeyValuePair<string, int> error in errors)
			{
				string key = error.Key;
				if (!string.IsNullOrEmpty(key))
				{
					QosErrorWithCount qosErrorWithCount = new QosErrorWithCount(QosErrorClassification.Instance.GetErrorById(key));
					qosErrorWithCount.Count = error.Value;
					list.Add(qosErrorWithCount);
				}
			}
		}
		return list;
	}
}
