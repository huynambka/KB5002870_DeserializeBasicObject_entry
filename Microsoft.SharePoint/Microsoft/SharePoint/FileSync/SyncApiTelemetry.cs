using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033D4 RID: 13268
	internal class SyncApiTelemetry : BaseTelemetryDataPoint
	{
		// Token: 0x17009FFE RID: 40958
		// (get) Token: 0x0601F050 RID: 127056 RVA: 0x00AAD7F8 File Offset: 0x00AAB9F8
		protected override string DataPointName
		{
			get
			{
				return "SyncApiTelemetry";
			}
		}

		// Token: 0x17009FFF RID: 40959
		// (get) Token: 0x0601F051 RID: 127057 RVA: 0x00AAD7FF File Offset: 0x00AAB9FF
		// (set) Token: 0x0601F052 RID: 127058 RVA: 0x00AAD807 File Offset: 0x00AABA07
		private EndpointType EndpointType { get; set; }

		// Token: 0x1700A000 RID: 40960
		// (get) Token: 0x0601F053 RID: 127059 RVA: 0x00AAD810 File Offset: 0x00AABA10
		// (set) Token: 0x0601F054 RID: 127060 RVA: 0x00AAD818 File Offset: 0x00AABA18
		private RequestType RequestType { get; set; }

		// Token: 0x1700A001 RID: 40961
		// (get) Token: 0x0601F055 RID: 127061 RVA: 0x00AAD821 File Offset: 0x00AABA21
		// (set) Token: 0x0601F056 RID: 127062 RVA: 0x00AAD829 File Offset: 0x00AABA29
		private HttpStatusCode HttpStatusCode { get; set; }

		// Token: 0x1700A002 RID: 40962
		// (get) Token: 0x0601F057 RID: 127063 RVA: 0x00AAD832 File Offset: 0x00AABA32
		// (set) Token: 0x0601F058 RID: 127064 RVA: 0x00AAD83A File Offset: 0x00AABA3A
		private int ChangeBatchCount { get; set; }

		// Token: 0x0601F059 RID: 127065 RVA: 0x00AAD843 File Offset: 0x00AABA43
		public SyncApiTelemetry()
		{
			this.DataPoint = new Dictionary<ApiDataPoint, string>();
			this.TelementryChangeBatchItems = new ChangeBatchTelemetryItems();
			this.InitializeDataPointValues();
		}

		// Token: 0x0601F05A RID: 127066 RVA: 0x00AAD868 File Offset: 0x00AABA68
		private void InitializeDataPointValues()
		{
			foreach (object obj in Enum.GetValues(typeof(ApiDataPoint)))
			{
				ApiDataPoint apiDataPoint = (ApiDataPoint)obj;
				this.DataPoint[apiDataPoint] = "";
			}
		}

		// Token: 0x0601F05B RID: 127067 RVA: 0x00AAD8D4 File Offset: 0x00AABAD4
		private string TargetType(int WebTemplateId, int ListTemplateId)
		{
			string empty = string.Empty;
			return string.Format(CultureInfo.InvariantCulture, "{0}#{1}", new object[]
			{
				SyncUtils.ToString(WebTemplateId, "D"),
				SyncUtils.ToString(ListTemplateId, "D")
			});
		}

		// Token: 0x0601F05C RID: 127068 RVA: 0x00AAD91C File Offset: 0x00AABB1C
		private string CrudUpdateOperation(CrudUpdateType CrudUpdateType)
		{
			if (CrudUpdateType == CrudUpdateType.None)
			{
				return string.Empty;
			}
			string text = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
			{
				text = CrudUpdateType.UpdateBitsCommit.ToString();
				stringBuilder.Append(text);
			}
			if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove))
			{
				text = ((stringBuilder.Length > 0) ? ("+" + CrudUpdateType.UpdateMove.ToString()) : CrudUpdateType.UpdateMove.ToString());
				stringBuilder.Append(text);
			}
			if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename))
			{
				text = ((stringBuilder.Length > 0) ? ("+" + CrudUpdateType.UpdateRename.ToString()) : CrudUpdateType.UpdateRename.ToString());
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601F05D RID: 127069 RVA: 0x00AAD9FC File Offset: 0x00AABBFC
		private static string ResultsSummary(HttpStatusCode HttpStatusCode)
		{
			switch (HttpStatusCode)
			{
			case HttpStatusCode.OK:
			case HttpStatusCode.Created:
				break;
			default:
				if (HttpStatusCode != HttpStatusCode.NotModified)
				{
					return "Failed";
				}
				break;
			}
			return "Success";
		}

		// Token: 0x0601F05E RID: 127070 RVA: 0x00AADA3C File Offset: 0x00AABC3C
		private void DoPostProcessing()
		{
			this.DataPoint[ApiDataPoint.Result] = SyncApiTelemetry.ResultsSummary(this.HttpStatusCode);
			this.DataPoint[ApiDataPoint.UserName] = TelemetryHelper.UserName();
		}

		// Token: 0x0601F05F RID: 127071 RVA: 0x00AADA68 File Offset: 0x00AABC68
		private string BuildTelemetryLogEntry(List<ApiDataPoint> ApiTelemetrySchemaFields, ChangeBatchTelemetryItem ChangeBatchTelemetryItem)
		{
			string text = this.BuildTelemetryLogEntry(ApiTelemetrySchemaFields);
			List<ApiDataPoint> list = ChangeBatchTelemetryItem.DataPoint.Keys.ToList<ApiDataPoint>();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (ApiDataPoint apiDataPoint in list)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(apiDataPoint.ToString());
				stringBuilder.Append(":");
				stringBuilder.Append(ChangeBatchTelemetryItem.DataPoint[apiDataPoint]);
				stringBuilder.Append("]");
			}
			return text + stringBuilder.ToString();
		}

		// Token: 0x0601F060 RID: 127072 RVA: 0x00AADB28 File Offset: 0x00AABD28
		private string BuildTelemetryLogEntry(IDataPointSchema DataPointSchema)
		{
			return this.BuildTelemetryLogEntry(DataPointSchema.GetSchema());
		}

		// Token: 0x0601F061 RID: 127073 RVA: 0x00AADB38 File Offset: 0x00AABD38
		private string BuildTelemetryLogEntry(List<ApiDataPoint> ApiTelemetrySchemaFields)
		{
			string text = this.DataPointName + ":";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(text);
			foreach (ApiDataPoint apiDataPoint in ApiTelemetrySchemaFields)
			{
				stringBuilder.Append("[");
				stringBuilder.Append(apiDataPoint.ToString());
				stringBuilder.Append(":");
				stringBuilder.Append(this.DataPoint[apiDataPoint]);
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601F062 RID: 127074 RVA: 0x00AADBF0 File Offset: 0x00AABDF0
		private string ReadHeaderValues(ApiDataPoint[] dataPoints)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			for (int i = 0; i < dataPoints.Length; i++)
			{
				if (this.DataPoint.TryGetValue(dataPoints[i], out text) && !string.IsNullOrWhiteSpace(text))
				{
					stringBuilder.AppendFormat("{0}:{1};", i, text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601F063 RID: 127075 RVA: 0x00AADC4C File Offset: 0x00AABE4C
		private Tuple<string, string> GetRequestUsageData()
		{
			string text;
			string text2;
			switch (this.RequestType)
			{
			case RequestType.BitsUpload:
				text = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.RequestType,
					ApiDataPoint.SyncVerificationRequest,
					ApiDataPoint.BITSOperation,
					ApiDataPoint.BITSTotalBytes,
					ApiDataPoint.BITSInternalIsNewFile
				});
				text2 = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.ExceptionSyncError,
					ApiDataPoint.BITSInternalWriteStatus
				});
				break;
			case RequestType.ChangeBatch:
				text = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.RequestType,
					ApiDataPoint.SyncVerificationRequest,
					ApiDataPoint.CrudItemType,
					ApiDataPoint.CrudWriteMode,
					ApiDataPoint.CrudBatchCount,
					ApiDataPoint.CbDocumentCnt,
					ApiDataPoint.CbFolderCnt,
					ApiDataPoint.CbCreateCnt,
					ApiDataPoint.CbDeleteCnt,
					ApiDataPoint.CbDeleteIfEmptyCnt,
					ApiDataPoint.CbFileCopyCnt
				});
				text2 = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.ExceptionSyncError,
					ApiDataPoint.CbBitsCommitCnt,
					ApiDataPoint.CbMoveCnt,
					ApiDataPoint.CbRenameCnt,
					ApiDataPoint.CbIsDeletedCnt,
					ApiDataPoint.CrudWriteStatus
				});
				break;
			case RequestType.FullSync:
			case RequestType.IncSync:
			case RequestType.UnknownSync:
				text = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.RequestType,
					ApiDataPoint.SyncVerificationRequest
				});
				text2 = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.ExceptionSyncError,
					ApiDataPoint.SyncNumItems,
					ApiDataPoint.SyncNumFiles,
					ApiDataPoint.SyncNumFolders,
					ApiDataPoint.SyncNumIsDeleted,
					ApiDataPoint.EmitFlatRecords
				});
				break;
			default:
				text = this.ReadHeaderValues(new ApiDataPoint[]
				{
					ApiDataPoint.RequestType,
					ApiDataPoint.SyncVerificationRequest
				});
				text2 = this.ReadHeaderValues(new ApiDataPoint[] { ApiDataPoint.ExceptionSyncError });
				break;
			}
			return new Tuple<string, string>(text, text2);
		}

		// Token: 0x0601F064 RID: 127076 RVA: 0x00AADDF8 File Offset: 0x00AABFF8
		public string WhoAmI()
		{
			string text = string.Empty;
			text = this.DataPoint[ApiDataPoint.CrudUpateOperation];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			text = this.DataPoint[ApiDataPoint.CrudWriteMode];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			text = this.DataPoint[ApiDataPoint.RequestType];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			text = this.DataPoint[ApiDataPoint.EndpointType];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return "None";
		}

		// Token: 0x0601F065 RID: 127077 RVA: 0x00AADE6E File Offset: 0x00AAC06E
		public void AddRequestType(RequestType requestType)
		{
			this.RequestType = requestType;
			this.DataPoint[ApiDataPoint.RequestType] = requestType.ToString();
		}

		// Token: 0x0601F066 RID: 127078 RVA: 0x00AADE90 File Offset: 0x00AAC090
		public void AddRequestInfo(EndpointType endpointType, SyncRequestContext syncRequestContext)
		{
			this.EndpointType = endpointType;
			this.DataPoint[ApiDataPoint.EndpointType] = endpointType.ToString();
			this.DataPoint[ApiDataPoint.Path] = HttpContext.Current.Request.Path;
			this.DataPoint[ApiDataPoint.UserName] = TelemetryHelper.UserName();
			if (syncRequestContext != null)
			{
				this.DataPoint[ApiDataPoint.HttpMethod] = syncRequestContext.HttpMethod.ToString();
				this.DataPoint[ApiDataPoint.ReqHdrTransactionID] = TelemetryHelper.GetHeaderValue(HeaderType.XRequestStatus, syncRequestContext.Headers);
				this.DataPoint[ApiDataPoint.ReqHdrSyncOptions] = TelemetryHelper.GetHeaderValue(HeaderType.XSyncOptions, syncRequestContext.Headers);
				this.DataPoint[ApiDataPoint.ReqHrdBITSPacketType] = TelemetryHelper.GetHeaderValue(HeaderType.BITSPacketType, syncRequestContext.Headers);
				this.DataPoint[ApiDataPoint.ReqHrdBITSSupportedProtocols] = TelemetryHelper.GetHeaderValue(HeaderType.BITSSupportedProtocols, syncRequestContext.Headers);
				this.DataPoint[ApiDataPoint.ReqQryStrMaxItemCount] = TelemetryHelper.GetQueryStringValue(QueryStringType.MaxItemCount, syncRequestContext.QueryStrings);
				this.DataPoint[ApiDataPoint.ReqQryStrWeb3sPaging] = TelemetryHelper.GetQueryStringValue(QueryStringType.Web3sPaging, syncRequestContext.QueryStrings);
				this.DataPoint[ApiDataPoint.ReqQryStrDepth] = TelemetryHelper.GetQueryStringValue(QueryStringType.Depth, syncRequestContext.QueryStrings);
				this.DataPoint[ApiDataPoint.ScopeID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ScopeId, syncRequestContext.UriParameters);
				this.DataPoint[ApiDataPoint.ParentResourceID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ParentResourceId, syncRequestContext.UriParameters);
				this.DataPoint[ApiDataPoint.ResourceID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ResourceId, syncRequestContext.UriParameters);
				if (!SPUtility.DisableRequestUsageFileSyncLog)
				{
					string headerValue = TelemetryHelper.GetHeaderValue(HeaderType.RequestApplication, syncRequestContext.Headers);
					this.DataPoint[ApiDataPoint.SyncVerificationRequest] = (!string.IsNullOrWhiteSpace(headerValue) && headerValue.IndexOf("SyncVerification", StringComparison.OrdinalIgnoreCase) > 0).ToString();
				}
			}
		}

		// Token: 0x0601F067 RID: 127079 RVA: 0x00AAE04C File Offset: 0x00AAC24C
		public void AddResponseInfo(SyncResponseContext syncResponseContext)
		{
			if (syncResponseContext != null)
			{
				this.HttpStatusCode = syncResponseContext.StatusCode;
				this.DataPoint[ApiDataPoint.ResponseCode] = SyncUtils.ToString((int)syncResponseContext.StatusCode, "D") + " (" + syncResponseContext.StatusCode.ToString() + ")";
				this.DataPoint[ApiDataPoint.RspHdrSyncStatus] = TelemetryHelper.GetHeaderValue("X-SyncStatus", syncResponseContext.Headers);
				this.DataPoint[ApiDataPoint.RspHdrHasMoreData] = TelemetryHelper.GetHeaderValue("X-HasMoreData", syncResponseContext.Headers);
				this.DataPoint[ApiDataPoint.RspHrdBITSPacketType] = TelemetryHelper.GetHeaderValue("BITS-Packet-Type", syncResponseContext.Headers);
				this.DataPoint[ApiDataPoint.RspHrdBITSSupportedProtocols] = TelemetryHelper.GetHeaderValue("BITS-Supported-Protocols", syncResponseContext.Headers);
				this.DataPoint[ApiDataPoint.RspHrdClientErrorCode] = TelemetryHelper.GetHeaderValue("X-ClientErrorCode", syncResponseContext.Headers);
				if (!SPUtility.DisableRequestUsageFileSyncLog)
				{
					this.DataPoint[ApiDataPoint.EmitFlatRecords] = TelemetryHelper.GetHeaderValue("X-ResponseStructure", syncResponseContext.Headers);
				}
			}
		}

		// Token: 0x0601F068 RID: 127080 RVA: 0x00AAE15C File Offset: 0x00AAC35C
		public void AddSyncResponse(SyncQueryResults SyncQueryResults)
		{
			if (SyncQueryResults == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (SyncRecordBase syncRecordBase in SyncQueryResults)
			{
				SyncRecord syncRecord = (SyncRecord)syncRecordBase;
				if (syncRecord.ItemType == SyncItemType.Document)
				{
					num++;
				}
				else if (syncRecord.ItemType == SyncItemType.Folder)
				{
					num2++;
				}
				if (syncRecord.IsDeleted)
				{
					num3++;
				}
			}
			this.DataPoint[ApiDataPoint.SyncNumItems] = SyncUtils.ToString(SyncQueryResults.Count, "D");
			this.DataPoint[ApiDataPoint.SyncNumFiles] = SyncUtils.ToString(num, "D");
			this.DataPoint[ApiDataPoint.SyncNumFolders] = SyncUtils.ToString(num2, "D");
			this.DataPoint[ApiDataPoint.SyncNumIsDeleted] = SyncUtils.ToString(num3, "D");
		}

		// Token: 0x0601F069 RID: 127081 RVA: 0x00AAE240 File Offset: 0x00AAC440
		public void AddCrudRequest(SyncChangeBatch SyncChanges)
		{
			if (SyncChanges == null)
			{
				return;
			}
			this.ChangeBatchCount = SyncChanges.Count;
			this.DataPoint[ApiDataPoint.CrudBatchCount] = SyncUtils.ToString(SyncChanges.Count, "D");
			if (SyncChanges.Count == 1)
			{
				using (IEnumerator<SyncRecordBase> enumerator = SyncChanges.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SyncRecordBase syncRecordBase = enumerator.Current;
						SyncChange syncChange = (SyncChange)syncRecordBase;
						this.DataPoint[ApiDataPoint.CrudItemType] = syncChange.ItemType.ToString();
						this.DataPoint[ApiDataPoint.CrudWriteMode] = syncChange.WriteMode.ToString();
						this.DataPoint[ApiDataPoint.ParentResourceID] = syncChange.ParentResourceID;
						this.DataPoint[ApiDataPoint.ResourceID] = syncChange.ResourceID;
						this.DataPoint[ApiDataPoint.CrudFragmentID] = syncChange.FragmentSessionID.ToString();
						this.DataPoint[ApiDataPoint.inETag] = syncChange.ETag;
						this.DataPoint[ApiDataPoint.DateCreatedOnClient] = SyncUtils.ToString(syncChange.DateCreatedOnClient, "O");
						this.DataPoint[ApiDataPoint.DateModifiedOnClient] = SyncUtils.ToString(syncChange.DateModifiedOnClient, "O");
						if (syncChange.IsFileCopyChange)
						{
							this.DataPoint[ApiDataPoint.SourceResourceId] = syncChange.DefaultStream.SourceSegment.SourceResourceId;
							this.DataPoint[ApiDataPoint.SourceETag] = syncChange.DefaultStream.SourceSegment.SourceETag;
							this.DataPoint[ApiDataPoint.SegmentLength] = syncChange.DefaultStream.SourceSegment.Length.ToString();
						}
					}
					return;
				}
			}
			if (SyncChanges.Count > 1)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				foreach (SyncRecordBase syncRecordBase2 in SyncChanges)
				{
					SyncChange syncChange2 = (SyncChange)syncRecordBase2;
					switch (syncChange2.ItemType)
					{
					case SyncItemType.Document:
						num2++;
						break;
					case SyncItemType.Folder:
						num++;
						break;
					}
					switch (syncChange2.WriteMode)
					{
					case WriteMode.Delete:
						num4++;
						break;
					case WriteMode.DeleteIfEmpty:
						num5++;
						break;
					case WriteMode.Create:
						num3++;
						break;
					}
					if (syncChange2.IsFileCopyChange)
					{
						num6++;
					}
				}
				this.DataPoint[ApiDataPoint.CbDocumentCnt] = SyncUtils.ToString(num2, "D");
				this.DataPoint[ApiDataPoint.CbFolderCnt] = SyncUtils.ToString(num, "D");
				this.DataPoint[ApiDataPoint.CbCreateCnt] = SyncUtils.ToString(num3, "D");
				this.DataPoint[ApiDataPoint.CbDeleteCnt] = SyncUtils.ToString(num4, "D");
				this.DataPoint[ApiDataPoint.CbDeleteIfEmptyCnt] = SyncUtils.ToString(num5, "D");
				this.DataPoint[ApiDataPoint.CbFileCopyCnt] = SyncUtils.ToString(num6, "D");
			}
		}

		// Token: 0x0601F06A RID: 127082 RVA: 0x00AAE5B4 File Offset: 0x00AAC7B4
		public void AddCrudResponse(SyncRecordCollection responseData)
		{
			if (responseData == null)
			{
				return;
			}
			try
			{
				if (responseData.Count == 1)
				{
					using (IEnumerator<SyncRecordBase> enumerator = responseData.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							SyncRecordBase syncRecordBase = enumerator.Current;
							SyncChange syncChange = (SyncChange)syncRecordBase;
							this.DataPoint[ApiDataPoint.CrudUpateOperation] = this.CrudUpdateOperation(syncChange.CrudUpdateType);
							this.DataPoint[ApiDataPoint.CrudIsDeleted] = syncChange.IsDeleted.ToString();
							this.DataPoint[ApiDataPoint.CrudWriteStatus] = syncChange.WriteStatus.ToString();
							this.DataPoint[ApiDataPoint.CrudBITSBytesCommitted] = SyncUtils.ToString(syncChange.BytesCommitted, "D");
							if (syncChange.ContainsField(SyncRecordField.DateCreated))
							{
								this.DataPoint[ApiDataPoint.DateCreated] = SyncUtils.ToString((DateTime)syncChange[SyncRecordField.DateCreated], "O");
							}
							if (syncChange.ContainsField(SyncRecordField.DateModified))
							{
								this.DataPoint[ApiDataPoint.DateModified] = SyncUtils.ToString((DateTime)syncChange[SyncRecordField.DateModified], "O");
							}
						}
						goto IL_0401;
					}
				}
				if (responseData.Count > 1)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					string text = string.Empty;
					int num5 = 0;
					Guid guid = Guid.NewGuid();
					Dictionary<string, int> dictionary = new Dictionary<string, int>();
					foreach (SyncRecordBase syncRecordBase2 in responseData)
					{
						SyncChange syncChange2 = (SyncChange)syncRecordBase2;
						num5++;
						ChangeBatchTelemetryItem changeBatchTelemetryItem = new ChangeBatchTelemetryItem();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudInternalItemIdx] = SyncUtils.ToString(num5, "D");
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CbInternalID] = guid.ToString("D");
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudItemType] = syncChange2.ItemType.ToString();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudWriteMode] = syncChange2.WriteMode.ToString();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.ParentResourceID] = syncChange2.ParentResourceID;
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.ResourceID] = syncChange2.ResourceID;
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudFragmentID] = syncChange2.FragmentSessionID.ToString();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudUpateOperation] = this.CrudUpdateOperation(syncChange2.CrudUpdateType);
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudIsDeleted] = syncChange2.IsDeleted.ToString();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudWriteStatus] = syncChange2.WriteStatus.ToString();
						changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudBITSBytesCommitted] = SyncUtils.ToString(syncChange2.BytesCommitted, "D");
						this.TelementryChangeBatchItems.AddItem(changeBatchTelemetryItem);
						if (syncChange2.IsDeleted)
						{
							num++;
						}
						if (syncChange2.CrudUpdateType != CrudUpdateType.None)
						{
							if ((syncChange2.CrudUpdateType & CrudUpdateType.UpdateBitsCommit) != CrudUpdateType.None)
							{
								num2++;
							}
							if ((syncChange2.CrudUpdateType & CrudUpdateType.UpdateMove) != CrudUpdateType.None)
							{
								num3++;
							}
							if ((syncChange2.CrudUpdateType & CrudUpdateType.UpdateRename) != CrudUpdateType.None)
							{
								num4++;
							}
						}
						int num6 = 0;
						string text2 = syncChange2.WriteStatus.ToString();
						dictionary.TryGetValue(text2, out num6);
						num6 = (dictionary[text2] = num6 + 1);
					}
					List<string> list = dictionary.Select<KeyValuePair<string, int>, string>((KeyValuePair<string, int> result) => string.Concat(new object[] { result.Key, "(", result.Value, ")" })).ToList<string>();
					list.Sort();
					text = string.Join(",", list);
					this.DataPoint[ApiDataPoint.CbBitsCommitCnt] = SyncUtils.ToString(num2, "D");
					this.DataPoint[ApiDataPoint.CbMoveCnt] = SyncUtils.ToString(num3, "D");
					this.DataPoint[ApiDataPoint.CbRenameCnt] = SyncUtils.ToString(num4, "D");
					this.DataPoint[ApiDataPoint.CbIsDeletedCnt] = SyncUtils.ToString(num, "D");
					this.DataPoint[ApiDataPoint.CbInternalID] = guid.ToString("D");
					this.DataPoint[ApiDataPoint.CbWriteStatusList] = text;
				}
				IL_0401:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4485206U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncApiTelemetry.AddCrudResponse: Failed to add crud response: ", new object[] { ex });
			}
		}

		// Token: 0x0601F06B RID: 127083 RVA: 0x00AAEA3C File Offset: 0x00AACC3C
		public void AddSyncContext(SyncContext responseData)
		{
			if (responseData == null)
			{
				return;
			}
			this.DataPoint[ApiDataPoint.TargetLib] = this.TargetType(responseData.WebTemplateId, responseData.ListTemplateId);
		}

		// Token: 0x0601F06C RID: 127084 RVA: 0x00AAEA60 File Offset: 0x00AACC60
		public void AddBitsUploadInfo(BitsUploadInfo BitsUploadInfo)
		{
			if (BitsUploadInfo != null)
			{
				this.DataPoint[ApiDataPoint.BITSOperation] = BitsUploadInfo.BitsOperation.ToString();
				this.DataPoint[ApiDataPoint.ParentResourceID] = BitsUploadInfo.ParentFolderId;
				this.DataPoint[ApiDataPoint.ResourceID] = BitsUploadInfo.FileId;
				this.DataPoint[ApiDataPoint.BITSTotalBytes] = SyncUtils.ToString(BitsUploadInfo.TotalBytes, "D");
				this.DataPoint[ApiDataPoint.BITSInternalIsNewFile] = BitsUploadInfo.IsNewFile.ToString();
			}
		}

		// Token: 0x0601F06D RID: 127085 RVA: 0x00AAEAEC File Offset: 0x00AACCEC
		public void AddBitsUploadResult(BitsUploadResult BitsUploadResult)
		{
			if (BitsUploadResult != null)
			{
				this.DataPoint[ApiDataPoint.RspHrdBITSSessionId] = BitsUploadResult.BitsSessionId.ToString();
				this.DataPoint[ApiDataPoint.RspHrdBITSSupportedProtocols] = BitsUploadResult.BitsSupportedProtocol;
				this.DataPoint[ApiDataPoint.BITSInternalWriteStatus] = BitsUploadResult.WriteStatus.ToString();
				this.DataPoint[ApiDataPoint.RspHrdBITSReceivedContentRange] = SyncUtils.ToString(BitsUploadResult.BytesSaved, "D");
			}
		}

		// Token: 0x0601F06E RID: 127086 RVA: 0x00AAEB6A File Offset: 0x00AACD6A
		public void AddException(string ExceptionTypeString)
		{
			this.AddException(ExceptionTypeString, 0, HttpStatusCode.InternalServerError);
		}

		// Token: 0x0601F06F RID: 127087 RVA: 0x00AAEB7C File Offset: 0x00AACD7C
		public void AddException(string ExceptionTypeString, int SyncError, HttpStatusCode StatusCode)
		{
			this.HttpStatusCode = StatusCode;
			this.DataPoint[ApiDataPoint.ResponseCode] = StatusCode.ToString();
			this.DataPoint[ApiDataPoint.Exception] = ExceptionTypeString;
			this.DataPoint[ApiDataPoint.ExceptionSyncError] = SyncUtils.ToString(SyncError, "D");
		}

		// Token: 0x0601F070 RID: 127088 RVA: 0x00AAEBD0 File Offset: 0x00AACDD0
		public override void WriteDataPointToLog()
		{
			bool flag = true;
			string text = this.DataPoint[ApiDataPoint.CrudUpateOperation];
			string text2 = this.DataPoint[ApiDataPoint.CrudWriteMode];
			string text3 = ((!string.IsNullOrEmpty(text)) ? text : text2);
			this.DoPostProcessing();
			bool flag2 = this.DataPoint[ApiDataPoint.Result].Equals("Success");
			string text4 = this.DataPoint[ApiDataPoint.BITSInternalWriteStatus];
			if (!string.IsNullOrEmpty(text4))
			{
				flag = this.DataPoint[ApiDataPoint.BITSInternalWriteStatus].Equals("Success");
			}
			string text5 = string.Empty;
			IDataPointSchema dataPointSchema = new DefaultDataPointSchema();
			switch (this.EndpointType)
			{
			case EndpointType.NotSupported:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485208U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.SPFileSync:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485209U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.Sync:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485210U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.Policy:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485211U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.RootFolder:
				if (!this.RequestWriteDataPointToLog())
				{
					IDataPointSchema dataPointSchema2 = new DefaultRootFolderDataPointSchema();
					text5 = this.BuildTelemetryLogEntry(dataPointSchema2);
					ULS.SendTraceTag(4485207U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				}
				break;
			case EndpointType.Items:
				if (!this.RequestWriteDataPointToLog())
				{
					IDataPointSchema dataPointSchema3 = new ItemsDataPointSchema();
					text5 = this.BuildTelemetryLogEntry(dataPointSchema3);
					ULS.SendTraceTag(4485212U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				}
				break;
			case EndpointType.ItemResource:
				if (!this.RequestWriteDataPointToLog())
				{
					IDataPointSchema dataPointSchema4 = new ItemsDataPointSchema();
					text5 = this.BuildTelemetryLogEntry(dataPointSchema4);
					ULS.SendTraceTag(4485213U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				}
				break;
			case EndpointType.Subscription:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485214U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.SubscriptionId:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485215U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.Stats:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485216U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			case EndpointType.Telemetry:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485217U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				break;
			default:
				text5 = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485218U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text5);
				ULS.SendTraceTag(4485219U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "None EndPointType: {0}", new object[] { this.EndpointType });
				break;
			}
			if (flag2 && flag)
			{
				this.ProcessReqTypePerfCounter(this.EndpointType, this.RequestType, text3, SyncApiTelemetry.PerfCounterStatusType.Success);
				ULS.PerfmonIncrement(PCID.SPFileSync_Success, 1L);
				return;
			}
			this.ProcessReqTypePerfCounter(this.EndpointType, this.RequestType, text3, SyncApiTelemetry.PerfCounterStatusType.Fail);
			ULS.PerfmonIncrement(PCID.SPFileSync_Fail, 1L);
		}

		// Token: 0x0601F071 RID: 127089 RVA: 0x00AAEEF0 File Offset: 0x00AAD0F0
		public void WriteDataPointToHttpContext()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				Tuple<string, string> requestUsageData = this.GetRequestUsageData();
				httpContext.Items["FileSyncRequestData"] = requestUsageData.Item1;
				httpContext.Items["FileSyncResponseData"] = requestUsageData.Item2;
			}
		}

		// Token: 0x0601F072 RID: 127090 RVA: 0x00AAEF3C File Offset: 0x00AAD13C
		private void ProcessReqTypePerfCounter(EndpointType endpointType, RequestType RequestType, string crudMetadata, SyncApiTelemetry.PerfCounterStatusType statusType)
		{
			if (string.IsNullOrEmpty(crudMetadata))
			{
				ULS.PerfmonIncrement(TelemetryHelper.PerfCounter(endpointType, endpointType.ToString() + RequestType.ToString(), statusType), 1L);
				return;
			}
			string[] array = crudMetadata.Split(new char[] { '+' });
			foreach (string text in array)
			{
				ULS.PerfmonIncrement(TelemetryHelper.PerfCounter(endpointType, endpointType.ToString() + RequestType.ToString() + text, statusType), 1L);
			}
		}

		// Token: 0x0601F073 RID: 127091 RVA: 0x00AAEFD4 File Offset: 0x00AAD1D4
		private bool RequestWriteDataPointToLog()
		{
			string text = string.Empty;
			switch (this.RequestType)
			{
			case RequestType.BitsUpload:
			{
				IDataPointSchema dataPointSchema = new BitsDataPointSchema();
				text = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485249U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
				return true;
			}
			case RequestType.ChangeBatch:
				return this.CrudWriteDataPointToLog();
			case RequestType.FullSync:
			case RequestType.IncSync:
			{
				IDataPointSchema dataPointSchema2 = new SyncDataPointSchema();
				text = this.BuildTelemetryLogEntry(dataPointSchema2);
				ULS.SendTraceTag(4485248U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
				return true;
			}
			default:
				return false;
			}
		}

		// Token: 0x0601F074 RID: 127092 RVA: 0x00AAF058 File Offset: 0x00AAD258
		private bool CrudWriteDataPointToLog()
		{
			string text = string.Empty;
			if (this.ChangeBatchCount == 1)
			{
				IDataPointSchema dataPointSchema = new CrudDataPointSchema();
				text = this.BuildTelemetryLogEntry(dataPointSchema);
				ULS.SendTraceTag(4485250U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
				return true;
			}
			if (this.ChangeBatchCount > 1)
			{
				IDataPointSchema dataPointSchema2 = new ChangeBatchSummaryDataPointSchema();
				text = this.BuildTelemetryLogEntry(dataPointSchema2);
				ULS.SendTraceTag(4485251U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
				foreach (ChangeBatchTelemetryItem changeBatchTelemetryItem in this.TelementryChangeBatchItems.GetNextItem())
				{
					IDataPointSchema dataPointSchema3 = new ChangeBatchItemHeaderDataPointSchema();
					text = this.BuildTelemetryLogEntry(dataPointSchema3.GetSchema(), changeBatchTelemetryItem);
					ULS.SendTraceTag(4485252U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, text);
				}
				return true;
			}
			return false;
		}

		// Token: 0x04019964 RID: 104804
		public static Dictionary<SyncApiTelemetry.TelemetryRequestType, PCID[]> PerfCounters = new Dictionary<SyncApiTelemetry.TelemetryRequestType, PCID[]>
		{
			{
				SyncApiTelemetry.TelemetryRequestType.NoneNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_None_NotSupported_Success,
					PCID.SPFileSync_None_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderRootFolderInfo,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_RootFolderInfo_Success,
					PCID.SPFileSync_RootFolder_RootFolderInfo_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderFullSync,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_FullSync_Success,
					PCID.SPFileSync_RootFolder_FullSync_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderIncSync,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_IncSync_Success,
					PCID.SPFileSync_RootFolder_IncSync_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderUnknownSync,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_UnknownSync_Success,
					PCID.SPFileSync_RootFolder_UnknownSync_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatch,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchCreate,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_Create_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_Create_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchUpdate,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_Update_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_Update_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchDelete,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_Delete_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_Delete_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchDeleteIfEmpty,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchNotSet,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_NotSet_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_NotSet_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchUpdateRename,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchUpdateMove,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchUpdateBitsCommit,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchUpdateLastModifiedTime,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderChangeBatchNone,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_ChangeBatch_None_Success,
					PCID.SPFileSync_RootFolder_ChangeBatch_None_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.RootFolderNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_RootFolder_NotSupported_Success,
					PCID.SPFileSync_RootFolder_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.NotSupportedNone,
				new PCID[]
				{
					PCID.SPFileSync_NotSupported_None_Success,
					PCID.SPFileSync_NotSupported_None_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.NotSupportedNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_NotSupported_NotSupported_Success,
					PCID.SPFileSync_NotSupported_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SPFileSyncSPFileSync,
				new PCID[]
				{
					PCID.SPFileSync_SPFileSync_SPFileSync_Success,
					PCID.SPFileSync_SPFileSync_SPFileSync_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SPFileSyncNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_SPFileSync_NotSupported_Success,
					PCID.SPFileSync_SPFileSync_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SyncSyncScope,
				new PCID[]
				{
					PCID.SPFileSync_Sync_SyncScope_Success,
					PCID.SPFileSync_Sync_SyncScope_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SyncNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Sync_NotSupported_Success,
					PCID.SPFileSync_Sync_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.PolicyPolicy,
				new PCID[]
				{
					PCID.SPFileSync_Policy_Policy_Success,
					PCID.SPFileSync_Policy_Policy_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.PolicyNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Policy_NotSupported_Success,
					PCID.SPFileSync_Policy_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemsItems,
				new PCID[]
				{
					PCID.SPFileSync_Items_Items_Success,
					PCID.SPFileSync_Items_Items_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemsItemResource,
				new PCID[]
				{
					PCID.SPFileSync_Items_ItemResource_Success,
					PCID.SPFileSync_Items_ItemResource_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemsBitsUpload,
				new PCID[]
				{
					PCID.SPFileSync_Items_BitsUpload_Success,
					PCID.SPFileSync_Items_BitsUpload_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemsNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Items_NotSupported_Success,
					PCID.SPFileSync_Items_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemResourceNone,
				new PCID[]
				{
					PCID.SPFileSync_ItemResource_None_Success,
					PCID.SPFileSync_ItemResource_None_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemResourceBitsUpload,
				new PCID[]
				{
					PCID.SPFileSync_ItemResource_BitsUpload_Success,
					PCID.SPFileSync_ItemResource_BitsUpload_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.ItemResourceNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_ItemResource_NotSupported_Success,
					PCID.SPFileSync_ItemResource_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionNone,
				new PCID[]
				{
					PCID.SPFileSync_Subscription_None_Success,
					PCID.SPFileSync_Subscription_None_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionSubscriptionPost,
				new PCID[]
				{
					PCID.SPFileSync_Subscription_SubscriptionPost_Success,
					PCID.SPFileSync_Subscription_SubscriptionPost_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Subscription_NotSupported_Success,
					PCID.SPFileSync_Subscription_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionIdSubscriptionGet,
				new PCID[]
				{
					PCID.SPFileSync_SubscriptionId_SubscriptionGet_Success,
					PCID.SPFileSync_SubscriptionId_SubscriptionGet_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionIdSubscriptionDelete,
				new PCID[]
				{
					PCID.SPFileSync_SubscriptionId_SubscriptionDelete_Success,
					PCID.SPFileSync_SubscriptionId_SubscriptionDelete_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.SubscriptionIdNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_SubscriptionId_NotSupported_Success,
					PCID.SPFileSync_SubscriptionId_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.StatsStats,
				new PCID[]
				{
					PCID.SPFileSync_Stats_Stats_Success,
					PCID.SPFileSync_Stats_Stats_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.StatsNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Stats_NotSupported_Success,
					PCID.SPFileSync_Stats_NotSupported_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.TelemetryTelemetry,
				new PCID[]
				{
					PCID.SPFileSync_Telemetry_Telemetry_Success,
					PCID.SPFileSync_Telemetry_Telemetry_Fail
				}
			},
			{
				SyncApiTelemetry.TelemetryRequestType.TelemetryNotSupported,
				new PCID[]
				{
					PCID.SPFileSync_Telemetry_NotSupported_Success,
					PCID.SPFileSync_Telemetry_NotSupported_Fail
				}
			}
		};

		// Token: 0x04019965 RID: 104805
		private Dictionary<ApiDataPoint, string> DataPoint;

		// Token: 0x04019966 RID: 104806
		private ChangeBatchTelemetryItems TelementryChangeBatchItems;

		// Token: 0x020033D5 RID: 13269
		public enum TelemetryRequestType
		{
			// Token: 0x0401996D RID: 104813
			NoneNotSupported,
			// Token: 0x0401996E RID: 104814
			RootFolderRootFolderInfo,
			// Token: 0x0401996F RID: 104815
			RootFolderFullSync,
			// Token: 0x04019970 RID: 104816
			RootFolderIncSync,
			// Token: 0x04019971 RID: 104817
			RootFolderUnknownSync,
			// Token: 0x04019972 RID: 104818
			RootFolderChangeBatch,
			// Token: 0x04019973 RID: 104819
			RootFolderChangeBatchCreate,
			// Token: 0x04019974 RID: 104820
			RootFolderChangeBatchUpdate,
			// Token: 0x04019975 RID: 104821
			RootFolderChangeBatchDelete,
			// Token: 0x04019976 RID: 104822
			RootFolderChangeBatchDeleteIfEmpty,
			// Token: 0x04019977 RID: 104823
			RootFolderChangeBatchNotSet,
			// Token: 0x04019978 RID: 104824
			RootFolderChangeBatchUpdateRename,
			// Token: 0x04019979 RID: 104825
			RootFolderChangeBatchUpdateMove,
			// Token: 0x0401997A RID: 104826
			RootFolderChangeBatchUpdateBitsCommit,
			// Token: 0x0401997B RID: 104827
			RootFolderChangeBatchUpdateLastModifiedTime,
			// Token: 0x0401997C RID: 104828
			RootFolderChangeBatchNone,
			// Token: 0x0401997D RID: 104829
			RootFolderNotSupported,
			// Token: 0x0401997E RID: 104830
			NotSupportedNone,
			// Token: 0x0401997F RID: 104831
			NotSupportedNotSupported,
			// Token: 0x04019980 RID: 104832
			SPFileSyncSPFileSync,
			// Token: 0x04019981 RID: 104833
			SPFileSyncNotSupported,
			// Token: 0x04019982 RID: 104834
			SyncSyncScope,
			// Token: 0x04019983 RID: 104835
			SyncNotSupported,
			// Token: 0x04019984 RID: 104836
			PolicyPolicy,
			// Token: 0x04019985 RID: 104837
			PolicyNotSupported,
			// Token: 0x04019986 RID: 104838
			ItemsItems,
			// Token: 0x04019987 RID: 104839
			ItemsBitsUpload,
			// Token: 0x04019988 RID: 104840
			ItemsItemResource,
			// Token: 0x04019989 RID: 104841
			ItemsNotSupported,
			// Token: 0x0401998A RID: 104842
			ItemResourceNone,
			// Token: 0x0401998B RID: 104843
			ItemResourceBitsUpload,
			// Token: 0x0401998C RID: 104844
			ItemResourceNotSupported,
			// Token: 0x0401998D RID: 104845
			SubscriptionNone,
			// Token: 0x0401998E RID: 104846
			SubscriptionSubscriptionPost,
			// Token: 0x0401998F RID: 104847
			SubscriptionNotSupported,
			// Token: 0x04019990 RID: 104848
			SubscriptionIdSubscriptionGet,
			// Token: 0x04019991 RID: 104849
			SubscriptionIdSubscriptionDelete,
			// Token: 0x04019992 RID: 104850
			SubscriptionIdNotSupported,
			// Token: 0x04019993 RID: 104851
			StatsStats,
			// Token: 0x04019994 RID: 104852
			StatsNotSupported,
			// Token: 0x04019995 RID: 104853
			TelemetryTelemetry,
			// Token: 0x04019996 RID: 104854
			TelemetryNotSupported
		}

		// Token: 0x020033D6 RID: 13270
		public enum PerfCounterStatusType
		{
			// Token: 0x04019998 RID: 104856
			Success,
			// Token: 0x04019999 RID: 104857
			Fail
		}
	}
}
