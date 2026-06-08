using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.SPUploadManagement
{
	// Token: 0x020002C2 RID: 706
	internal class SPTransform
	{
		// Token: 0x0600231E RID: 8990 RVA: 0x001E7770 File Offset: 0x001E5970
		internal SPTransform()
		{
			this.uploadEngagements = new List<WsaData>();
			this.uploadStrings = new List<string>();
			this.startHandleTime = Ticks.GetTicks64();
			this.engagementName = "SharePointEngagement";
			this.duration = 10.0;
			this.sourceOfEngagement = "SharePointUserEngagement";
		}

		// Token: 0x170008AA RID: 2218
		// (set) Token: 0x0600231F RID: 8991 RVA: 0x001E77C9 File Offset: 0x001E59C9
		internal long StartHandleTime
		{
			set
			{
				this.startHandleTime = value;
			}
		}

		// Token: 0x170008AB RID: 2219
		// (set) Token: 0x06002320 RID: 8992 RVA: 0x001E77D2 File Offset: 0x001E59D2
		internal string EngagementName
		{
			set
			{
				this.engagementName = value;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (set) Token: 0x06002321 RID: 8993 RVA: 0x001E77DB File Offset: 0x001E59DB
		internal double Duration
		{
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x001E77E4 File Offset: 0x001E59E4
		internal string SourceOfUploadEngagement
		{
			set
			{
				this.sourceOfEngagement = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x001E77ED File Offset: 0x001E59ED
		internal List<string> UploadStrings
		{
			get
			{
				return this.uploadStrings;
			}
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x001E77F8 File Offset: 0x001E59F8
		internal bool TransformUploadDictionariesToUserEngagements(List<Dictionary<string, object>> uploadPropertiesList)
		{
			this.ClearUploadEngagementsCache();
			bool flag = false;
			try
			{
				WsaData wsaData = this.CreateNewWsaData();
				foreach (Dictionary<string, object> dictionary in uploadPropertiesList)
				{
					if (!this.CheckPropertiesLengthIfExceed(dictionary))
					{
						WsaStreamRow wsaStreamRow = new WsaStreamRow(new object[0]);
						bool flag2 = this.AddPropertiesToStreamRow(wsaData, ref wsaStreamRow, dictionary);
						bool flag3 = this.CheckIfReachMaxStreamRows(wsaData);
						if (flag2 || flag3)
						{
							WsaData wsaData2 = wsaData;
							this.uploadEngagements.Add(wsaData2);
							wsaData = this.CreateNewWsaData();
						}
						this.AddStreamRowToStreamEntry(wsaData, 1234U, wsaStreamRow);
					}
				}
				this.uploadEngagements.Add(wsaData);
				foreach (WsaData wsaData3 in this.uploadEngagements)
				{
					WsaData wsaData4 = wsaData3;
					string uploadData = this.GetUploadData(wsaData4);
					this.uploadStrings.Add(uploadData);
				}
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20553924U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when transform error logs into the format of user engagement.", new object[0]);
			}
			return flag;
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x001E7940 File Offset: 0x001E5B40
		internal WsaData CreateNewWsaData()
		{
			WsaData wsaData = new WsaData(this.startHandleTime);
			this.CreateStream(wsaData, 1234U, 1U);
			this.SetCorrelationId(wsaData);
			this.SetDatapoint(wsaData, 8048U, 1234U);
			this.SetDatapoint(wsaData, 7993U, 0U);
			this.SetDatapoint(wsaData, 60U, 0U);
			return wsaData;
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x001E7998 File Offset: 0x001E5B98
		internal void CreateStream(WsaData uploadEngagement, uint wsaStreamEntryId, uint width)
		{
			if (!uploadEngagement.DictWsaStreams.ContainsKey(wsaStreamEntryId))
			{
				WsaStreamEntry wsaStreamEntry = new WsaStreamEntry(wsaStreamEntryId, width);
				uploadEngagement.DictWsaStreams[wsaStreamEntryId] = wsaStreamEntry;
				uploadEngagement.NumStreamBytes += 12U;
			}
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x001E79D8 File Offset: 0x001E5BD8
		internal void SetCorrelationId(WsaData uploadEngagement)
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (uploadEngagement != null)
			{
				uploadEngagement.CorrelationId = guid.ToString("D");
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x001E7A00 File Offset: 0x001E5C00
		internal void SetDatapoint(WsaData uploadEngagement, uint datapointId, uint datapointValue)
		{
			if (datapointId < 1U || datapointId > 2147483647U)
			{
				return;
			}
			WsaDatapoint wsaDatapoint;
			uploadEngagement.DictWsaSatapoints.TryGetValue(datapointId, out wsaDatapoint);
			if (wsaDatapoint == null)
			{
				WsaDatapoint wsaDatapoint2 = new WsaDatapoint(datapointId, datapointValue);
				uploadEngagement.DictWsaSatapoints[datapointId] = wsaDatapoint2;
				uploadEngagement.NumStreamBytes += 12U;
				return;
			}
			wsaDatapoint.Val = datapointValue;
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x001E7A58 File Offset: 0x001E5C58
		internal void SetValuesProperty(object[] values, string propertyString)
		{
			values[(int)((UIntPtr)0)] = "V1";
			values[(int)((UIntPtr)1)] = "UserEngagement";
			uint num = 2U;
			values[(int)((UIntPtr)(num++))] = "EngagementName";
			values[(int)((UIntPtr)(num++))] = this.engagementName;
			values[(int)((UIntPtr)(num++))] = "Properties";
			values[(int)((UIntPtr)(num++))] = propertyString;
			values[(int)((UIntPtr)(num++))] = "Duration";
			values[(int)((UIntPtr)(num++))] = this.duration;
			values[(int)((UIntPtr)(num++))] = "LogType";
			values[(int)((UIntPtr)(num++))] = 0U;
			values[(int)((UIntPtr)(num++))] = "ClientTime";
			values[(int)((UIntPtr)(num++))] = Ticks.GetUnixTimestampInMs();
			values[(int)((UIntPtr)(num++))] = "Source";
			values[(int)((UIntPtr)(num++))] = this.sourceOfEngagement;
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x001E7B20 File Offset: 0x001E5D20
		internal bool AddPropertiesToStreamRow(WsaData uploadEngagement, ref WsaStreamRow streamRow, Dictionary<string, object> properties)
		{
			bool flag = false;
			try
			{
				object[] array = new object[14];
				Serializer serializer = new Serializer();
				string text = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
				string lengthCompliantJsonString = this.GetLengthCompliantJsonString(text);
				this.SetValuesProperty(array, lengthCompliantJsonString);
				WsaStreamRow wsaStreamRow = new WsaStreamRow(array);
				uint totalBytesForRow = this.GetTotalBytesForRow(wsaStreamRow);
				streamRow = wsaStreamRow;
				if (this.CheckIfReachMaxSize(uploadEngagement, totalBytesForRow))
				{
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20553925U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when trying to add properties to a stream row.", new object[0]);
			}
			return flag;
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x001E7BB8 File Offset: 0x001E5DB8
		internal void AddStreamRowToStreamEntry(WsaData uploadEngagement, uint streamId, WsaStreamRow wsaStreamRow)
		{
			try
			{
				WsaStreamEntry wsaStreamEntry;
				uploadEngagement.DictWsaStreams.TryGetValue(streamId, out wsaStreamEntry);
				if (wsaStreamEntry != null)
				{
					wsaStreamEntry.Rows.Add(wsaStreamRow);
					uploadEngagement.NumStreamBytes += this.GetTotalBytesForRow(wsaStreamRow);
				}
				else
				{
					ULS.SendTraceTag(20553926U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Current engagement not initialized");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20553927U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when adding the log row to stream", new object[0]);
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x001E7C40 File Offset: 0x001E5E40
		internal uint GetTotalBytesForRow(WsaStreamRow row)
		{
			uint num = 4U;
			foreach (object obj in row.Vals)
			{
				if (obj == null)
				{
					num += 8U;
				}
				else
				{
					num += (uint)(obj.ToString().Length * 2);
				}
			}
			return num + (uint)((row.Vals.Length - 1) * 6);
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x001E7C94 File Offset: 0x001E5E94
		internal bool CheckIfReachMaxSize(WsaData uploadEngagement, uint newStreamBytes)
		{
			uint num = uploadEngagement.NumStreamBytes + newStreamBytes;
			if (num >= 65536U)
			{
				ULS.SendTraceTag(20553928U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Current engagement's size will exceed the max size. Need to create a new engagement.");
			}
			return num >= 65536U;
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x001E7CE0 File Offset: 0x001E5EE0
		internal bool CheckIfReachMaxStreamRows(WsaData uploadEngagement)
		{
			uint num = (uint)uploadEngagement.WsaStreams.Sum<WsaStreamEntry>((WsaStreamEntry stream) => stream.Rows.Count);
			if (num >= 1000U)
			{
				ULS.SendTraceTag(20553929U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Stream Rows count exceed the max size. Need to create a new engagement.");
			}
			return num >= 1000U;
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x001E7D40 File Offset: 0x001E5F40
		internal bool CheckPropertiesLengthIfExceed(Dictionary<string, object> properties)
		{
			Serializer serializer = new Serializer();
			string text = ((properties == null) ? string.Empty : serializer.SerializeToJson(properties));
			int length = text.Length;
			if (length > 3072)
			{
				ULS.SendTraceTag(20553930U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Single log's length exceed the max value!");
			}
			return length > 3072;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x001E7D94 File Offset: 0x001E5F94
		internal string GetLengthCompliantJsonString(string serialized)
		{
			int length = serialized.Length;
			if (length <= 3072)
			{
				return serialized;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "Size of custom properties is {0} and exceeds {1} characters", new object[] { length, 3072 });
			serialized = new JavaScriptSerializer().Serialize(new Dictionary<string, object>
			{
				{ "ERROR", text },
				{
					"TruncatedData",
					serialized.Substring(0, 3072)
				}
			});
			return serialized;
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x001E7E24 File Offset: 0x001E6024
		internal string GetUploadData(WsaData userEngagement)
		{
			if (userEngagement == null)
			{
				return string.Empty;
			}
			uint num = (uint)userEngagement.WsaStreams.Sum<WsaStreamEntry>((WsaStreamEntry stream) => stream.Rows.Count);
			if (num == 0U)
			{
				return string.Empty;
			}
			try
			{
				this.SetDatapoint(userEngagement, 7993U, num);
				userEngagement.EndTime = Ticks.GetTicks64();
				Stream stream2 = null;
				try
				{
					stream2 = new MemoryStream();
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(WsaData));
					dataContractJsonSerializer.WriteObject(stream2, userEngagement);
					stream2.Position = 0L;
					using (StreamReader streamReader = new StreamReader(stream2))
					{
						stream2 = null;
						return streamReader.ReadToEnd();
					}
				}
				finally
				{
					if (stream2 != null)
					{
						stream2.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20553931U, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when serialize the logs to upload", new object[0]);
			}
			return string.Empty;
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x001E7F24 File Offset: 0x001E6124
		internal void ClearUploadEngagementsCache()
		{
			this.uploadEngagements.Clear();
			this.uploadStrings.Clear();
		}

		// Token: 0x04001781 RID: 6017
		private const int MaxJsonCharLength = 3072;

		// Token: 0x04001782 RID: 6018
		private const string logTypeName = "UserEngagement";

		// Token: 0x04001783 RID: 6019
		private const uint logTypeNumberId = 0U;

		// Token: 0x04001784 RID: 6020
		private List<WsaData> uploadEngagements;

		// Token: 0x04001785 RID: 6021
		private List<string> uploadStrings;

		// Token: 0x04001786 RID: 6022
		private long startHandleTime;

		// Token: 0x04001787 RID: 6023
		private string engagementName;

		// Token: 0x04001788 RID: 6024
		private double duration;

		// Token: 0x04001789 RID: 6025
		private string sourceOfEngagement;
	}
}
