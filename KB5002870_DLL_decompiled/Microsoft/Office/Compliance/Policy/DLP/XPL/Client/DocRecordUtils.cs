using System.Collections.Generic;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class DocRecordUtils
{
	private const string LogCategory = "DocRecordUtils";

	private static IClientLoggingService ULS = new ClientLoggingStub();

	public static string SerializeDocRecords(List<SPComplianceDocRecord> docRecords, IClientLoggingService logging = null)
	{
		//IL_0051: Expected O, but got Unknown
		//IL_00b9: Expected O, but got Unknown
		if (docRecords == null)
		{
			throw new DLPExpressLaneInvalidArgumentException("Input docRecords should not be null");
		}
		ULS = logging ?? ULS;
		string result = string.Empty;
		List<string> list = new List<string>();
		int num = 0;
		foreach (SPComplianceDocRecord docRecord in docRecords)
		{
			try
			{
				string item = JsonConvert.SerializeObject((object)docRecord);
				list.Add(item);
			}
			catch (JsonSerializationException ex)
			{
				JsonSerializationException ex2 = ex;
				ULS.SendTraceTag(17642066u, "DocRecordUtils", TraceEventType.Error, "Failed to serialize record {0}. Exception: {1}", (docRecord == null) ? "null" : docRecord.LogValue, ex2);
				num++;
			}
		}
		try
		{
			result = JsonConvert.SerializeObject((object)list);
		}
		catch (JsonSerializationException ex3)
		{
			JsonSerializationException ex4 = ex3;
			ULS.SendTraceTag(17642067u, "DocRecordUtils", TraceEventType.Critical, "Failed to serialize string array. Exception: {0}", ex4);
		}
		TraceEventType eventType = ((num == 0) ? TraceEventType.Verbose : TraceEventType.Error);
		int count = docRecords.Count;
		ULS.SendTraceTag(17642068u, "DocRecordUtils", eventType, "SerializeDocRecords: {0} out of {1} records were serialized successfully", count - num, count);
		return result;
	}

	public static IEnumerable<SPComplianceDocRecord> DeserializeDocRecords(string docRecordsJsonString, IClientLoggingService logging = null)
	{
		//IL_0027: Expected O, but got Unknown
		ULS = logging ?? ULS;
		if (string.IsNullOrEmpty(docRecordsJsonString))
		{
			return new List<SPComplianceDocRecord>();
		}
		List<string> list;
		try
		{
			list = JsonConvert.DeserializeObject<List<string>>(docRecordsJsonString);
		}
		catch (JsonSerializationException ex)
		{
			JsonSerializationException ex2 = ex;
			ULS.SendTraceTag(17642069u, "DocRecordUtils", TraceEventType.Critical, "Deserialize doc records json string {0} throw exception: {1}", docRecordsJsonString, ex2);
			return new List<SPComplianceDocRecord>();
		}
		if (list == null)
		{
			ULS.SendTraceTag(17642070u, "DocRecordUtils", TraceEventType.Warning, "Deserializing doc records json string return null");
			return new List<SPComplianceDocRecord>();
		}
		return DeserializeDocRecords(list, ULS);
	}

	public static IEnumerable<SPComplianceDocRecord> DeserializeDocRecords(IEnumerable<string> jsonStringCollection, IClientLoggingService logging)
	{
		//IL_0034: Expected O, but got Unknown
		List<SPComplianceDocRecord> list = new List<SPComplianceDocRecord>();
		int num = 0;
		int num2 = 0;
		foreach (string item2 in jsonStringCollection)
		{
			num2++;
			try
			{
				SPComplianceDocRecord item = JsonConvert.DeserializeObject<SPComplianceDocRecord>(item2);
				list.Add(item);
			}
			catch (JsonSerializationException ex)
			{
				JsonSerializationException ex2 = ex;
				ULS.SendTraceTag(17642071u, "DocRecordUtils", TraceEventType.Error, "Failed to deserialize record {0}. Exception: {1}", item2, ex2);
				num++;
			}
		}
		TraceEventType eventType = ((num == 0) ? TraceEventType.Verbose : TraceEventType.Error);
		ULS.SendTraceTag(17642072u, "DocRecordUtils", eventType, "DeserializeDocRecords: {0} out of {1} records were serialized successfully", num2 - num, num2);
		return list;
	}
}
