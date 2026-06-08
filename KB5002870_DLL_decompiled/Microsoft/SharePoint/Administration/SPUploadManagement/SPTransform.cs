using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.SPUploadManagement;

internal class SPTransform
{
	private const int MaxJsonCharLength = 3072;

	private const string logTypeName = "UserEngagement";

	private const uint logTypeNumberId = 0u;

	private List<WsaData> uploadEngagements;

	private List<string> uploadStrings;

	private long startHandleTime;

	private string engagementName;

	private double duration;

	private string sourceOfEngagement;

	internal long StartHandleTime
	{
		set
		{
			startHandleTime = value;
		}
	}

	internal string EngagementName
	{
		set
		{
			engagementName = value;
		}
	}

	internal double Duration
	{
		set
		{
			duration = value;
		}
	}

	internal string SourceOfUploadEngagement
	{
		set
		{
			sourceOfEngagement = value;
		}
	}

	internal List<string> UploadStrings => uploadStrings;

	internal SPTransform()
	{
		uploadEngagements = new List<WsaData>();
		uploadStrings = new List<string>();
		startHandleTime = Ticks.GetTicks64();
		engagementName = "SharePointEngagement";
		duration = 10.0;
		sourceOfEngagement = "SharePointUserEngagement";
	}

	internal bool TransformUploadDictionariesToUserEngagements(List<Dictionary<string, object>> uploadPropertiesList)
	{
		ClearUploadEngagementsCache();
		bool result = false;
		try
		{
			WsaData wsaData = CreateNewWsaData();
			foreach (Dictionary<string, object> uploadProperties in uploadPropertiesList)
			{
				if (!CheckPropertiesLengthIfExceed(uploadProperties))
				{
					WsaStreamRow streamRow = new WsaStreamRow();
					bool flag = AddPropertiesToStreamRow(wsaData, ref streamRow, uploadProperties);
					bool flag2 = CheckIfReachMaxStreamRows(wsaData);
					if (flag || flag2)
					{
						WsaData item = wsaData;
						uploadEngagements.Add(item);
						wsaData = CreateNewWsaData();
					}
					AddStreamRowToStreamEntry(wsaData, 1234u, streamRow);
				}
			}
			uploadEngagements.Add(wsaData);
			foreach (WsaData uploadEngagement in uploadEngagements)
			{
				WsaData userEngagement = uploadEngagement;
				string uploadData = GetUploadData(userEngagement);
				uploadStrings.Add(uploadData);
			}
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20553924u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when transform error logs into the format of user engagement.");
		}
		return result;
	}

	internal WsaData CreateNewWsaData()
	{
		WsaData wsaData = new WsaData(startHandleTime);
		CreateStream(wsaData, 1234u, 1u);
		SetCorrelationId(wsaData);
		SetDatapoint(wsaData, 8048u, 1234u);
		SetDatapoint(wsaData, 7993u, 0u);
		SetDatapoint(wsaData, 60u, 0u);
		return wsaData;
	}

	internal void CreateStream(WsaData uploadEngagement, uint wsaStreamEntryId, uint width)
	{
		if (!uploadEngagement.DictWsaStreams.ContainsKey(wsaStreamEntryId))
		{
			WsaStreamEntry value = new WsaStreamEntry(wsaStreamEntryId, width);
			uploadEngagement.DictWsaStreams[wsaStreamEntryId] = value;
			uploadEngagement.NumStreamBytes += 12u;
		}
	}

	internal void SetCorrelationId(WsaData uploadEngagement)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (uploadEngagement != null)
		{
			uploadEngagement.CorrelationId = guid.ToString("D");
		}
	}

	internal void SetDatapoint(WsaData uploadEngagement, uint datapointId, uint datapointValue)
	{
		if (datapointId >= 1 && datapointId <= int.MaxValue)
		{
			uploadEngagement.DictWsaSatapoints.TryGetValue(datapointId, out var value);
			if (value == null)
			{
				WsaDatapoint value2 = new WsaDatapoint(datapointId, datapointValue);
				uploadEngagement.DictWsaSatapoints[datapointId] = value2;
				uploadEngagement.NumStreamBytes += 12u;
			}
			else
			{
				value.Val = datapointValue;
			}
		}
	}

	internal void SetValuesProperty(object[] values, string propertyString)
	{
		values[0] = "V1";
		values[1] = "UserEngagement";
		uint num = 2u;
		values[num++] = "EngagementName";
		values[num++] = engagementName;
		values[num++] = "Properties";
		values[num++] = propertyString;
		values[num++] = "Duration";
		values[num++] = duration;
		values[num++] = "LogType";
		values[num++] = 0u;
		values[num++] = "ClientTime";
		values[num++] = Ticks.GetUnixTimestampInMs();
		values[num++] = "Source";
		values[num++] = sourceOfEngagement;
	}

	internal bool AddPropertiesToStreamRow(WsaData uploadEngagement, ref WsaStreamRow streamRow, Dictionary<string, object> properties)
	{
		bool result = false;
		try
		{
			object[] values = new object[14];
			Serializer serializer = new Serializer();
			string serialized = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
			string lengthCompliantJsonString = GetLengthCompliantJsonString(serialized);
			SetValuesProperty(values, lengthCompliantJsonString);
			WsaStreamRow wsaStreamRow = new WsaStreamRow(values);
			uint totalBytesForRow = GetTotalBytesForRow(wsaStreamRow);
			streamRow = wsaStreamRow;
			if (CheckIfReachMaxSize(uploadEngagement, totalBytesForRow))
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20553925u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when trying to add properties to a stream row.");
		}
		return result;
	}

	internal void AddStreamRowToStreamEntry(WsaData uploadEngagement, uint streamId, WsaStreamRow wsaStreamRow)
	{
		try
		{
			uploadEngagement.DictWsaStreams.TryGetValue(streamId, out var value);
			if (value != null)
			{
				value.Rows.Add(wsaStreamRow);
				uploadEngagement.NumStreamBytes += GetTotalBytesForRow(wsaStreamRow);
			}
			else
			{
				ULS.SendTraceTag(20553926u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Current engagement not initialized");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20553927u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when adding the log row to stream");
		}
	}

	internal uint GetTotalBytesForRow(WsaStreamRow row)
	{
		uint num = 4u;
		object[] vals = row.Vals;
		foreach (object obj in vals)
		{
			num = ((obj != null) ? (num + (uint)(obj.ToString().Length * 2)) : (num + 8));
		}
		return num + (uint)((row.Vals.Length - 1) * 6);
	}

	internal bool CheckIfReachMaxSize(WsaData uploadEngagement, uint newStreamBytes)
	{
		uint num = uploadEngagement.NumStreamBytes + newStreamBytes;
		if (num >= 65536)
		{
			ULS.SendTraceTag(20553928u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Current engagement's size will exceed the max size. Need to create a new engagement.");
		}
		return num >= 65536;
	}

	internal bool CheckIfReachMaxStreamRows(WsaData uploadEngagement)
	{
		uint num = (uint)uploadEngagement.WsaStreams.Sum((WsaStreamEntry stream) => stream.Rows.Count);
		if (num >= 1000)
		{
			ULS.SendTraceTag(20553929u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Stream Rows count exceed the max size. Need to create a new engagement.");
		}
		return num >= 1000;
	}

	internal bool CheckPropertiesLengthIfExceed(Dictionary<string, object> properties)
	{
		Serializer serializer = new Serializer();
		string text = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
		int length = text.Length;
		if (length > 3072)
		{
			ULS.SendTraceTag(20553930u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Single log's length exceed the max value!");
		}
		return length > 3072;
	}

	internal string GetLengthCompliantJsonString(string serialized)
	{
		int length = serialized.Length;
		if (length <= 3072)
		{
			return serialized;
		}
		string value = string.Format(CultureInfo.InvariantCulture, "Size of custom properties is {0} and exceeds {1} characters", new object[2] { length, 3072 });
		serialized = new JavaScriptSerializer().Serialize(new Dictionary<string, object>
		{
			{ "ERROR", value },
			{
				"TruncatedData",
				serialized.Substring(0, 3072)
			}
		});
		return serialized;
	}

	internal string GetUploadData(WsaData userEngagement)
	{
		if (userEngagement == null)
		{
			return string.Empty;
		}
		uint num = (uint)userEngagement.WsaStreams.Sum((WsaStreamEntry wsaStreamEntry) => wsaStreamEntry.Rows.Count);
		if (num == 0)
		{
			return string.Empty;
		}
		try
		{
			SetDatapoint(userEngagement, 7993u, num);
			userEngagement.EndTime = Ticks.GetTicks64();
			Stream stream = null;
			try
			{
				stream = new MemoryStream();
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(WsaData));
				dataContractJsonSerializer.WriteObject(stream, userEngagement);
				stream.Position = 0L;
				using StreamReader streamReader = new StreamReader(stream);
				stream = null;
				return streamReader.ReadToEnd();
			}
			finally
			{
				stream?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20553931u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when serialize the logs to upload");
		}
		return string.Empty;
	}

	internal void ClearUploadEngagementsCache()
	{
		uploadEngagements.Clear();
		uploadStrings.Clear();
	}
}
