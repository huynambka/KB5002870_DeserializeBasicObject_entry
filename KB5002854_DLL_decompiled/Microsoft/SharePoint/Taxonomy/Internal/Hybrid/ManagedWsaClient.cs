using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

internal class ManagedWsaClient
{
	private WsaData wsaData;

	private readonly Uri endPointUrl;

	private uint numStreamBytes;

	private bool isDataAvailableForUpload;

	internal ManagedWsaClient(Uri endPointUrl)
	{
		this.endPointUrl = endPointUrl;
		InitManagedWsaClient();
	}

	internal void InitManagedWsaClient()
	{
		numStreamBytes = 0u;
		isDataAvailableForUpload = false;
		wsaData = new WsaData();
		CreateStream(1234u, 1u);
		SetCorrelationId(ULS.CorrelationGetVisibleID());
	}

	protected void CreateStream(uint wsaStreamEntryId, uint width)
	{
		checked
		{
			if (!wsaData.DictWsaStreams.ContainsKey(wsaStreamEntryId))
			{
				WsaStreamEntry value = new WsaStreamEntry(wsaStreamEntryId, width);
				wsaData.DictWsaStreams[wsaStreamEntryId] = value;
				numStreamBytes += 12u;
			}
		}
	}

	protected void AddToStream(uint streamId, params object[] values)
	{
		checked
		{
			try
			{
				WsaStreamRow wsaStreamRow = new WsaStreamRow(values);
				if (IsMaxSizeReachedCheck())
				{
					ULS.SendTraceTag(19179601u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Reached maxed size when adding the log row to stream");
					return;
				}
				isDataAvailableForUpload = true;
				SetDatapoint(8048u, streamId);
				wsaData.DictWsaStreams.TryGetValue(streamId, out var value);
				if (value != null)
				{
					uint num = (uint)wsaData.WsaStreams.Sum((WsaStreamEntry stream) => stream.Rows.Count);
					if (num < 1000)
					{
						value.Rows.Add(wsaStreamRow);
						numStreamBytes += GetTotalBytesForRow(wsaStreamRow);
						SetDatapoint(7993u, num + 1);
					}
					else
					{
						ULS.SendTraceTag(19179602u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "MAX_ROWS_IN_STREAM exceeded for stream ID: {0}", streamId);
					}
				}
				else
				{
					ULS.SendTraceTag(19179603u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "WsaClient not initialized");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19179604u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Unexpected exception when adding the log row to stream");
			}
		}
	}

	protected static uint GetTotalBytesForRow(WsaStreamRow row)
	{
		uint num = 4u;
		object[] vals = row.Vals;
		checked
		{
			foreach (object obj in vals)
			{
				num = ((obj != null) ? (num + (uint)obj.ToString().Length * 2) : (num + 8));
			}
			return num + (uint)(row.Vals.Length - 1) * 6;
		}
	}

	protected void SetDatapoint(uint datapointId, uint datapointValue)
	{
		if (datapointId >= 1 && datapointId <= int.MaxValue)
		{
			wsaData.DictWsaSatapoints.TryGetValue(datapointId, out var value);
			if (value == null)
			{
				WsaDatapoint value2 = new WsaDatapoint(datapointId, datapointValue);
				wsaData.DictWsaSatapoints[datapointId] = value2;
			}
			else
			{
				value.Val = datapointValue;
			}
		}
	}

	protected string GetUploadData()
	{
		if (wsaData == null)
		{
			return string.Empty;
		}
		if (checked((uint)wsaData.WsaStreams.Sum((WsaStreamEntry wsaStreamEntry) => wsaStreamEntry.Rows.Count)) == 0)
		{
			return string.Empty;
		}
		try
		{
			if (isDataAvailableForUpload)
			{
				SetDatapoint(60u, 0u);
				wsaData.EndTime = Ticks.GetTicks64();
				Stream stream = null;
				try
				{
					stream = new MemoryStream();
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(WsaData));
					dataContractJsonSerializer.WriteObject(stream, wsaData);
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
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(19179605u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Unexpected exception when serialize the logs to upload");
		}
		return string.Empty;
	}

	protected bool IsMaxSizeReachedCheck()
	{
		checked
		{
			long num = unchecked((long)wsaData.WsaDatapoints.Length) * 12L + numStreamBytes;
			if (num >= 65536)
			{
				SendLogs();
				num = unchecked((long)wsaData.WsaDatapoints.Length) * 12L + numStreamBytes;
				return num >= 65536;
			}
			return false;
		}
	}

	internal void SetCorrelationId(Guid correlationId)
	{
		if (wsaData != null)
		{
			wsaData.CorrelationId = correlationId.ToString("D");
		}
	}

	internal void WriteLog(string eventName, Dictionary<string, object> dictProperties)
	{
		CommonUtilities.ConfirmNotNull(wsaData, "wsaData");
		checked
		{
			object[] array = new object[unchecked((long)checked(dictProperties.Count * 2)) + 2L];
			array[0] = "V1";
			array[1] = eventName;
			uint num = 2u;
			foreach (KeyValuePair<string, object> dictProperty in dictProperties)
			{
				array[num++] = dictProperty.Key;
				array[num++] = dictProperty.Value;
			}
			AddToStream(1234u, array);
		}
	}

	internal void SendLogs()
	{
		int num = 0;
		string text = string.Empty;
		while (num < 3)
		{
			try
			{
				text = GetUploadData();
				if (!string.IsNullOrEmpty(text))
				{
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(endPointUrl);
					httpWebRequest.Method = "POST";
					httpWebRequest.Timeout = 10000;
					byte[] bytes = Encoding.UTF8.GetBytes(text);
					httpWebRequest.ContentLength = bytes.Length;
					httpWebRequest.ContentType = "application/json";
					Version version = (((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null) ? SPFarm.Local.BuildVersion : null);
					httpWebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, "SharePointHybridTaxonomyClientLogging/{0} (SharePointVersion = {1}; ProcessStartUTC = {2:yyyy-MM-ddTHH:mm:ssZ})", new object[3]
					{
						GetType().Assembly.GetName().Version,
						version,
						DateTime.UtcNow
					});
					Stream requestStream = httpWebRequest.GetRequestStream();
					using (requestStream)
					{
						requestStream.Write(bytes, 0, bytes.Length);
						requestStream.Flush();
					}
					using (httpWebRequest.GetResponse())
					{
					}
					ULS.SendTraceTag(19179606u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Successful uploaded the client logs: {0}", text);
				}
			}
			catch (Exception ex)
			{
				num = checked(num + 1);
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					ULS.SendExceptionTag(19179607u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "Exception while uploading logs, retry count: {0}", num);
				}
				if (ex2 == null || num == 3)
				{
					ULS.SendExceptionTag(19179608u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Send client logs failed: {0}", text);
					break;
				}
				continue;
			}
			break;
		}
		InitManagedWsaClient();
	}
}
