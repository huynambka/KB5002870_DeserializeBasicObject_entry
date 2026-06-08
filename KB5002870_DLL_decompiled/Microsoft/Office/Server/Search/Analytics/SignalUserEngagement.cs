using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Usage;

namespace Microsoft.Office.Server.Search.Analytics;

internal class SignalUserEngagement
{
	private static readonly Dictionary<string, SignalLogSchema> LogSignals = new Dictionary<string, SignalLogSchema>
	{
		{
			"Tag",
			new SignalLogSchema
			{
				EngagementName = "Tag",
				Fields = new List<SignalLogField>
				{
					new SignalLogField
					{
						IsEngagementNameModifier = true,
						FieldType = SignalFieldType.ActionProperty,
						PropertyName = "TagAction"
					},
					new SignalLogField
					{
						LogFieldName = "TagName",
						FieldType = SignalFieldType.ActionProperty,
						PropertyName = "TagName",
						IsPII = true
					},
					new SignalLogField
					{
						LogFieldName = "Url",
						FieldType = SignalFieldType.ItemId,
						IsPII = true,
						TrimType = SignalFieldTrim.Right,
						TrimLength = 512
					}
				}
			}
		},
		{
			"Follow",
			new SignalLogSchema
			{
				EngagementName = "Tag",
				Fields = new List<SignalLogField>
				{
					new SignalLogField
					{
						IsEngagementNameModifier = true,
						FieldType = SignalFieldType.ActionProperty,
						PropertyName = "ActionVerb"
					},
					new SignalLogField
					{
						LogFieldName = "TagUrl",
						FieldType = SignalFieldType.ItemId,
						IsPII = true
					}
				}
			}
		}
	};

	internal static void LogSignalsUserEngagement(IList<AnalyticsSignal> signals)
	{
		try
		{
			IList<AnalyticsSignal> list = signals.Where((AnalyticsSignal signal) => LogSignals.ContainsKey(signal.Action.ActionType)).ToList();
			if (list.Count <= 0)
			{
				return;
			}
			foreach (AnalyticsSignal item in list)
			{
				LogSignalUserEngagement(item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6693511u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "LogSignalUserEngagement: Unable to log signal user engagement {0}", ex.ToString());
		}
	}

	internal static void LogSignalUserEngagement(AnalyticsSignal signal)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		try
		{
			SignalLogSchema signalLogSchema = LogSignals[signal.Action.ActionType];
			if (signalLogSchema == null)
			{
				return;
			}
			string text = signalLogSchema.EngagementName;
			SPUserEngagementBag val = new SPUserEngagementBag();
			if (signalLogSchema.Fields != null)
			{
				foreach (SignalLogField field in signalLogSchema.Fields)
				{
					if (field != null)
					{
						string fieldValue = GetFieldValue(field, signal);
						if (!string.IsNullOrWhiteSpace(field.LogFieldName))
						{
							SPUserEngagementBagExtensions.TryAdd(val, field.LogFieldName, (object)fieldValue, field.IsPII);
						}
						if (field.IsEngagementNameModifier)
						{
							text += fieldValue;
						}
					}
				}
			}
			SPUserEngagement.WriteLogWithPii(text, val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6693512u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Monitorable, "LogSignalUserEngagement: Unable to log signal {0} user engagement: {1}", signal.Action.ActionType, ex.ToString());
		}
	}

	private static string GetFieldValue(SignalLogField field, AnalyticsSignal signal)
	{
		string value = string.Empty;
		Dictionary<string, string> dictionary = null;
		switch (field.FieldType)
		{
		case SignalFieldType.ActorId:
			value = ((signal.Actor != null) ? signal.Actor.Id : string.Empty);
			break;
		case SignalFieldType.ActorProperty:
			dictionary = ((signal.Actor != null) ? signal.Actor.Properties : null);
			break;
		case SignalFieldType.ActionType:
			value = ((signal.Action != null) ? signal.Action.ActionType : string.Empty);
			break;
		case SignalFieldType.ActionUserTime:
		{
			string text;
			if (signal.Action != null)
			{
				_ = signal.Action.UserTime;
				text = signal.Action.UserTime.ToString();
			}
			else
			{
				text = string.Empty;
			}
			value = text;
			break;
		}
		case SignalFieldType.ActionExpireTime:
		{
			string text2;
			if (signal.Action != null)
			{
				_ = signal.Action.ExpireTime;
				text2 = signal.Action.ExpireTime.ToString();
			}
			else
			{
				text2 = string.Empty;
			}
			value = text2;
			break;
		}
		case SignalFieldType.ActionProperty:
			dictionary = ((signal.Action != null) ? signal.Action.Properties : null);
			break;
		case SignalFieldType.ItemId:
			value = ((signal.Item != null) ? signal.Item.Id : string.Empty);
			break;
		case SignalFieldType.ItemProperty:
			dictionary = ((signal.Item != null) ? signal.Item.Properties : null);
			break;
		case SignalFieldType.Source:
			value = signal.Source;
			break;
		default:
			throw new Exception($"Unknown field type {field.FieldType.ToString()}");
		}
		if (dictionary != null && !dictionary.TryGetValue(field.PropertyName, out value))
		{
			return string.Empty;
		}
		if (field.TrimType == SignalFieldTrim.Left && value != null && value.Length > field.TrimLength)
		{
			return value.Substring(0, field.TrimLength);
		}
		if (field.TrimType == SignalFieldTrim.Right && value != null && value.Length > field.TrimLength)
		{
			return value.Substring(value.Length - field.TrimLength, field.TrimLength);
		}
		return value;
	}
}
