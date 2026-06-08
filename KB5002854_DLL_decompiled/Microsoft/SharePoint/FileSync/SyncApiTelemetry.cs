using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncApiTelemetry : BaseTelemetryDataPoint
{
	public enum TelemetryRequestType
	{
		NoneNotSupported,
		RootFolderRootFolderInfo,
		RootFolderFullSync,
		RootFolderIncSync,
		RootFolderUnknownSync,
		RootFolderChangeBatch,
		RootFolderChangeBatchCreate,
		RootFolderChangeBatchUpdate,
		RootFolderChangeBatchDelete,
		RootFolderChangeBatchDeleteIfEmpty,
		RootFolderChangeBatchNotSet,
		RootFolderChangeBatchUpdateRename,
		RootFolderChangeBatchUpdateMove,
		RootFolderChangeBatchUpdateBitsCommit,
		RootFolderChangeBatchUpdateLastModifiedTime,
		RootFolderChangeBatchNone,
		RootFolderNotSupported,
		NotSupportedNone,
		NotSupportedNotSupported,
		SPFileSyncSPFileSync,
		SPFileSyncNotSupported,
		SyncSyncScope,
		SyncNotSupported,
		PolicyPolicy,
		PolicyNotSupported,
		ItemsItems,
		ItemsBitsUpload,
		ItemsItemResource,
		ItemsNotSupported,
		ItemResourceNone,
		ItemResourceBitsUpload,
		ItemResourceNotSupported,
		SubscriptionNone,
		SubscriptionSubscriptionPost,
		SubscriptionNotSupported,
		SubscriptionIdSubscriptionGet,
		SubscriptionIdSubscriptionDelete,
		SubscriptionIdNotSupported,
		StatsStats,
		StatsNotSupported,
		TelemetryTelemetry,
		TelemetryNotSupported
	}

	public enum PerfCounterStatusType
	{
		Success,
		Fail
	}

	public static Dictionary<TelemetryRequestType, PCID[]> PerfCounters = new Dictionary<TelemetryRequestType, PCID[]>
	{
		{
			TelemetryRequestType.NoneNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_None_NotSupported_Success,
				PCID.SPFileSync_None_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderRootFolderInfo,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_RootFolderInfo_Success,
				PCID.SPFileSync_RootFolder_RootFolderInfo_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderFullSync,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_FullSync_Success,
				PCID.SPFileSync_RootFolder_FullSync_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderIncSync,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_IncSync_Success,
				PCID.SPFileSync_RootFolder_IncSync_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderUnknownSync,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_UnknownSync_Success,
				PCID.SPFileSync_RootFolder_UnknownSync_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatch,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchCreate,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_Create_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_Create_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchUpdate,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_Update_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_Update_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchDelete,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_Delete_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_Delete_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchDeleteIfEmpty,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_DeleteIfEmpty_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchNotSet,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_NotSet_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_NotSet_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchUpdateRename,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateRename_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateRename_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchUpdateMove,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateMove_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateMove_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchUpdateBitsCommit,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateBitsCommit_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchUpdateLastModifiedTime,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_UpdateLastModifiedTime_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderChangeBatchNone,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_ChangeBatch_None_Success,
				PCID.SPFileSync_RootFolder_ChangeBatch_None_Fail
			}
		},
		{
			TelemetryRequestType.RootFolderNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_RootFolder_NotSupported_Success,
				PCID.SPFileSync_RootFolder_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.NotSupportedNone,
			new PCID[2]
			{
				PCID.SPFileSync_NotSupported_None_Success,
				PCID.SPFileSync_NotSupported_None_Fail
			}
		},
		{
			TelemetryRequestType.NotSupportedNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_NotSupported_NotSupported_Success,
				PCID.SPFileSync_NotSupported_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.SPFileSyncSPFileSync,
			new PCID[2]
			{
				PCID.SPFileSync_SPFileSync_SPFileSync_Success,
				PCID.SPFileSync_SPFileSync_SPFileSync_Fail
			}
		},
		{
			TelemetryRequestType.SPFileSyncNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_SPFileSync_NotSupported_Success,
				PCID.SPFileSync_SPFileSync_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.SyncSyncScope,
			new PCID[2]
			{
				PCID.SPFileSync_Sync_SyncScope_Success,
				PCID.SPFileSync_Sync_SyncScope_Fail
			}
		},
		{
			TelemetryRequestType.SyncNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Sync_NotSupported_Success,
				PCID.SPFileSync_Sync_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.PolicyPolicy,
			new PCID[2]
			{
				PCID.SPFileSync_Policy_Policy_Success,
				PCID.SPFileSync_Policy_Policy_Fail
			}
		},
		{
			TelemetryRequestType.PolicyNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Policy_NotSupported_Success,
				PCID.SPFileSync_Policy_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.ItemsItems,
			new PCID[2]
			{
				PCID.SPFileSync_Items_Items_Success,
				PCID.SPFileSync_Items_Items_Fail
			}
		},
		{
			TelemetryRequestType.ItemsItemResource,
			new PCID[2]
			{
				PCID.SPFileSync_Items_ItemResource_Success,
				PCID.SPFileSync_Items_ItemResource_Fail
			}
		},
		{
			TelemetryRequestType.ItemsBitsUpload,
			new PCID[2]
			{
				PCID.SPFileSync_Items_BitsUpload_Success,
				PCID.SPFileSync_Items_BitsUpload_Fail
			}
		},
		{
			TelemetryRequestType.ItemsNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Items_NotSupported_Success,
				PCID.SPFileSync_Items_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.ItemResourceNone,
			new PCID[2]
			{
				PCID.SPFileSync_ItemResource_None_Success,
				PCID.SPFileSync_ItemResource_None_Fail
			}
		},
		{
			TelemetryRequestType.ItemResourceBitsUpload,
			new PCID[2]
			{
				PCID.SPFileSync_ItemResource_BitsUpload_Success,
				PCID.SPFileSync_ItemResource_BitsUpload_Fail
			}
		},
		{
			TelemetryRequestType.ItemResourceNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_ItemResource_NotSupported_Success,
				PCID.SPFileSync_ItemResource_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionNone,
			new PCID[2]
			{
				PCID.SPFileSync_Subscription_None_Success,
				PCID.SPFileSync_Subscription_None_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionSubscriptionPost,
			new PCID[2]
			{
				PCID.SPFileSync_Subscription_SubscriptionPost_Success,
				PCID.SPFileSync_Subscription_SubscriptionPost_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Subscription_NotSupported_Success,
				PCID.SPFileSync_Subscription_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionIdSubscriptionGet,
			new PCID[2]
			{
				PCID.SPFileSync_SubscriptionId_SubscriptionGet_Success,
				PCID.SPFileSync_SubscriptionId_SubscriptionGet_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionIdSubscriptionDelete,
			new PCID[2]
			{
				PCID.SPFileSync_SubscriptionId_SubscriptionDelete_Success,
				PCID.SPFileSync_SubscriptionId_SubscriptionDelete_Fail
			}
		},
		{
			TelemetryRequestType.SubscriptionIdNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_SubscriptionId_NotSupported_Success,
				PCID.SPFileSync_SubscriptionId_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.StatsStats,
			new PCID[2]
			{
				PCID.SPFileSync_Stats_Stats_Success,
				PCID.SPFileSync_Stats_Stats_Fail
			}
		},
		{
			TelemetryRequestType.StatsNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Stats_NotSupported_Success,
				PCID.SPFileSync_Stats_NotSupported_Fail
			}
		},
		{
			TelemetryRequestType.TelemetryTelemetry,
			new PCID[2]
			{
				PCID.SPFileSync_Telemetry_Telemetry_Success,
				PCID.SPFileSync_Telemetry_Telemetry_Fail
			}
		},
		{
			TelemetryRequestType.TelemetryNotSupported,
			new PCID[2]
			{
				PCID.SPFileSync_Telemetry_NotSupported_Success,
				PCID.SPFileSync_Telemetry_NotSupported_Fail
			}
		}
	};

	private Dictionary<ApiDataPoint, string> DataPoint;

	private ChangeBatchTelemetryItems TelementryChangeBatchItems;

	protected override string DataPointName => "SyncApiTelemetry";

	private EndpointType EndpointType { get; set; }

	private RequestType RequestType { get; set; }

	private HttpStatusCode HttpStatusCode { get; set; }

	private int ChangeBatchCount { get; set; }

	public SyncApiTelemetry()
	{
		DataPoint = new Dictionary<ApiDataPoint, string>();
		TelementryChangeBatchItems = new ChangeBatchTelemetryItems();
		InitializeDataPointValues();
	}

	private void InitializeDataPointValues()
	{
		foreach (ApiDataPoint value in Enum.GetValues(typeof(ApiDataPoint)))
		{
			DataPoint[value] = "";
		}
	}

	private string TargetType(int WebTemplateId, int ListTemplateId)
	{
		string empty = string.Empty;
		return string.Format(CultureInfo.InvariantCulture, "{0}#{1}", new object[2]
		{
			SyncUtils.ToString(WebTemplateId),
			SyncUtils.ToString(ListTemplateId)
		});
	}

	private string CrudUpdateOperation(CrudUpdateType CrudUpdateType)
	{
		if (CrudUpdateType == CrudUpdateType.None)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateBitsCommit))
		{
			empty = CrudUpdateType.UpdateBitsCommit.ToString();
			stringBuilder.Append(empty);
		}
		if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateMove))
		{
			empty = ((stringBuilder.Length > 0) ? ("+" + CrudUpdateType.UpdateMove) : CrudUpdateType.UpdateMove.ToString());
			stringBuilder.Append(empty);
		}
		if (CrudUpdateType.HasFlag(CrudUpdateType.UpdateRename))
		{
			empty = ((stringBuilder.Length > 0) ? ("+" + CrudUpdateType.UpdateRename) : CrudUpdateType.UpdateRename.ToString());
			stringBuilder.Append(empty);
		}
		return stringBuilder.ToString();
	}

	private static string ResultsSummary(HttpStatusCode HttpStatusCode)
	{
		string text = "Failed";
		switch (HttpStatusCode)
		{
		case HttpStatusCode.OK:
		case HttpStatusCode.Created:
		case HttpStatusCode.NotModified:
			return "Success";
		default:
			return "Failed";
		}
	}

	private void DoPostProcessing()
	{
		DataPoint[ApiDataPoint.Result] = ResultsSummary(HttpStatusCode);
		DataPoint[ApiDataPoint.UserName] = TelemetryHelper.UserName();
	}

	private string BuildTelemetryLogEntry(List<ApiDataPoint> ApiTelemetrySchemaFields, ChangeBatchTelemetryItem ChangeBatchTelemetryItem)
	{
		string text = BuildTelemetryLogEntry(ApiTelemetrySchemaFields);
		List<ApiDataPoint> list = ChangeBatchTelemetryItem.DataPoint.Keys.ToList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ApiDataPoint item in list)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(item.ToString());
			stringBuilder.Append(":");
			stringBuilder.Append(ChangeBatchTelemetryItem.DataPoint[item]);
			stringBuilder.Append("]");
		}
		return text + stringBuilder.ToString();
	}

	private string BuildTelemetryLogEntry(IDataPointSchema DataPointSchema)
	{
		return BuildTelemetryLogEntry(DataPointSchema.GetSchema());
	}

	private string BuildTelemetryLogEntry(List<ApiDataPoint> ApiTelemetrySchemaFields)
	{
		string value = DataPointName + ":";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		foreach (ApiDataPoint ApiTelemetrySchemaField in ApiTelemetrySchemaFields)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(ApiTelemetrySchemaField.ToString());
			stringBuilder.Append(":");
			stringBuilder.Append(DataPoint[ApiTelemetrySchemaField]);
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	private string ReadHeaderValues(ApiDataPoint[] dataPoints)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = "";
		for (int i = 0; i < dataPoints.Length; i++)
		{
			if (DataPoint.TryGetValue(dataPoints[i], out value) && !string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.AppendFormat("{0}:{1};", i, value);
			}
		}
		return stringBuilder.ToString();
	}

	private Tuple<string, string> GetRequestUsageData()
	{
		string text = "";
		string text2 = "";
		switch (RequestType)
		{
		case RequestType.FullSync:
		case RequestType.IncSync:
		case RequestType.UnknownSync:
			text = ReadHeaderValues(new ApiDataPoint[2]
			{
				ApiDataPoint.RequestType,
				ApiDataPoint.SyncVerificationRequest
			});
			text2 = ReadHeaderValues(new ApiDataPoint[6]
			{
				ApiDataPoint.ExceptionSyncError,
				ApiDataPoint.SyncNumItems,
				ApiDataPoint.SyncNumFiles,
				ApiDataPoint.SyncNumFolders,
				ApiDataPoint.SyncNumIsDeleted,
				ApiDataPoint.EmitFlatRecords
			});
			break;
		case RequestType.ChangeBatch:
			text = ReadHeaderValues(new ApiDataPoint[11]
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
			text2 = ReadHeaderValues(new ApiDataPoint[6]
			{
				ApiDataPoint.ExceptionSyncError,
				ApiDataPoint.CbBitsCommitCnt,
				ApiDataPoint.CbMoveCnt,
				ApiDataPoint.CbRenameCnt,
				ApiDataPoint.CbIsDeletedCnt,
				ApiDataPoint.CrudWriteStatus
			});
			break;
		case RequestType.BitsUpload:
			text = ReadHeaderValues(new ApiDataPoint[5]
			{
				ApiDataPoint.RequestType,
				ApiDataPoint.SyncVerificationRequest,
				ApiDataPoint.BITSOperation,
				ApiDataPoint.BITSTotalBytes,
				ApiDataPoint.BITSInternalIsNewFile
			});
			text2 = ReadHeaderValues(new ApiDataPoint[2]
			{
				ApiDataPoint.ExceptionSyncError,
				ApiDataPoint.BITSInternalWriteStatus
			});
			break;
		default:
			text = ReadHeaderValues(new ApiDataPoint[2]
			{
				ApiDataPoint.RequestType,
				ApiDataPoint.SyncVerificationRequest
			});
			text2 = ReadHeaderValues(new ApiDataPoint[1] { ApiDataPoint.ExceptionSyncError });
			break;
		}
		return new Tuple<string, string>(text, text2);
	}

	public string WhoAmI()
	{
		string empty = string.Empty;
		empty = DataPoint[ApiDataPoint.CrudUpateOperation];
		if (!string.IsNullOrEmpty(empty))
		{
			return empty;
		}
		empty = DataPoint[ApiDataPoint.CrudWriteMode];
		if (!string.IsNullOrEmpty(empty))
		{
			return empty;
		}
		empty = DataPoint[ApiDataPoint.RequestType];
		if (!string.IsNullOrEmpty(empty))
		{
			return empty;
		}
		empty = DataPoint[ApiDataPoint.EndpointType];
		if (!string.IsNullOrEmpty(empty))
		{
			return empty;
		}
		return "None";
	}

	public void AddRequestType(RequestType requestType)
	{
		RequestType = requestType;
		DataPoint[ApiDataPoint.RequestType] = requestType.ToString();
	}

	public void AddRequestInfo(EndpointType endpointType, SyncRequestContext syncRequestContext)
	{
		EndpointType = endpointType;
		DataPoint[ApiDataPoint.EndpointType] = endpointType.ToString();
		DataPoint[ApiDataPoint.Path] = HttpContext.Current.Request.Path;
		DataPoint[ApiDataPoint.UserName] = TelemetryHelper.UserName();
		if (syncRequestContext != null)
		{
			DataPoint[ApiDataPoint.HttpMethod] = syncRequestContext.HttpMethod.ToString();
			DataPoint[ApiDataPoint.ReqHdrTransactionID] = TelemetryHelper.GetHeaderValue(HeaderType.XRequestStatus, syncRequestContext.Headers);
			DataPoint[ApiDataPoint.ReqHdrSyncOptions] = TelemetryHelper.GetHeaderValue(HeaderType.XSyncOptions, syncRequestContext.Headers);
			DataPoint[ApiDataPoint.ReqHrdBITSPacketType] = TelemetryHelper.GetHeaderValue(HeaderType.BITSPacketType, syncRequestContext.Headers);
			DataPoint[ApiDataPoint.ReqHrdBITSSupportedProtocols] = TelemetryHelper.GetHeaderValue(HeaderType.BITSSupportedProtocols, syncRequestContext.Headers);
			DataPoint[ApiDataPoint.ReqQryStrMaxItemCount] = TelemetryHelper.GetQueryStringValue(QueryStringType.MaxItemCount, syncRequestContext.QueryStrings);
			DataPoint[ApiDataPoint.ReqQryStrWeb3sPaging] = TelemetryHelper.GetQueryStringValue(QueryStringType.Web3sPaging, syncRequestContext.QueryStrings);
			DataPoint[ApiDataPoint.ReqQryStrDepth] = TelemetryHelper.GetQueryStringValue(QueryStringType.Depth, syncRequestContext.QueryStrings);
			DataPoint[ApiDataPoint.ScopeID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ScopeId, syncRequestContext.UriParameters);
			DataPoint[ApiDataPoint.ParentResourceID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ParentResourceId, syncRequestContext.UriParameters);
			DataPoint[ApiDataPoint.ResourceID] = TelemetryHelper.GetUriParameterValue(UriParameterType.ResourceId, syncRequestContext.UriParameters);
			if (!SPUtility.DisableRequestUsageFileSyncLog)
			{
				string headerValue = TelemetryHelper.GetHeaderValue(HeaderType.RequestApplication, syncRequestContext.Headers);
				DataPoint[ApiDataPoint.SyncVerificationRequest] = (!string.IsNullOrWhiteSpace(headerValue) && headerValue.IndexOf("SyncVerification", StringComparison.OrdinalIgnoreCase) > 0).ToString();
			}
		}
	}

	public void AddResponseInfo(SyncResponseContext syncResponseContext)
	{
		if (syncResponseContext != null)
		{
			HttpStatusCode = syncResponseContext.StatusCode;
			DataPoint[ApiDataPoint.ResponseCode] = SyncUtils.ToString((int)syncResponseContext.StatusCode) + " (" + syncResponseContext.StatusCode.ToString() + ")";
			DataPoint[ApiDataPoint.RspHdrSyncStatus] = TelemetryHelper.GetHeaderValue("X-SyncStatus", syncResponseContext.Headers);
			DataPoint[ApiDataPoint.RspHdrHasMoreData] = TelemetryHelper.GetHeaderValue("X-HasMoreData", syncResponseContext.Headers);
			DataPoint[ApiDataPoint.RspHrdBITSPacketType] = TelemetryHelper.GetHeaderValue("BITS-Packet-Type", syncResponseContext.Headers);
			DataPoint[ApiDataPoint.RspHrdBITSSupportedProtocols] = TelemetryHelper.GetHeaderValue("BITS-Supported-Protocols", syncResponseContext.Headers);
			DataPoint[ApiDataPoint.RspHrdClientErrorCode] = TelemetryHelper.GetHeaderValue("X-ClientErrorCode", syncResponseContext.Headers);
			if (!SPUtility.DisableRequestUsageFileSyncLog)
			{
				DataPoint[ApiDataPoint.EmitFlatRecords] = TelemetryHelper.GetHeaderValue("X-ResponseStructure", syncResponseContext.Headers);
			}
		}
	}

	public void AddSyncResponse(SyncQueryResults SyncQueryResults)
	{
		if (SyncQueryResults == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (SyncRecord SyncQueryResult in SyncQueryResults)
		{
			if (SyncQueryResult.ItemType == SyncItemType.Document)
			{
				num++;
			}
			else if (SyncQueryResult.ItemType == SyncItemType.Folder)
			{
				num2++;
			}
			if (SyncQueryResult.IsDeleted)
			{
				num3++;
			}
		}
		DataPoint[ApiDataPoint.SyncNumItems] = SyncUtils.ToString(SyncQueryResults.Count);
		DataPoint[ApiDataPoint.SyncNumFiles] = SyncUtils.ToString(num);
		DataPoint[ApiDataPoint.SyncNumFolders] = SyncUtils.ToString(num2);
		DataPoint[ApiDataPoint.SyncNumIsDeleted] = SyncUtils.ToString(num3);
	}

	public void AddCrudRequest(SyncChangeBatch SyncChanges)
	{
		if (SyncChanges == null)
		{
			return;
		}
		ChangeBatchCount = SyncChanges.Count;
		DataPoint[ApiDataPoint.CrudBatchCount] = SyncUtils.ToString(SyncChanges.Count);
		if (SyncChanges.Count == 1)
		{
			foreach (SyncChange SyncChange in SyncChanges)
			{
				DataPoint[ApiDataPoint.CrudItemType] = SyncChange.ItemType.ToString();
				DataPoint[ApiDataPoint.CrudWriteMode] = SyncChange.WriteMode.ToString();
				DataPoint[ApiDataPoint.ParentResourceID] = SyncChange.ParentResourceID;
				DataPoint[ApiDataPoint.ResourceID] = SyncChange.ResourceID;
				DataPoint[ApiDataPoint.CrudFragmentID] = SyncChange.FragmentSessionID.ToString();
				DataPoint[ApiDataPoint.inETag] = SyncChange.ETag;
				DataPoint[ApiDataPoint.DateCreatedOnClient] = SyncUtils.ToString(SyncChange.DateCreatedOnClient);
				DataPoint[ApiDataPoint.DateModifiedOnClient] = SyncUtils.ToString(SyncChange.DateModifiedOnClient);
				if (SyncChange.IsFileCopyChange)
				{
					DataPoint[ApiDataPoint.SourceResourceId] = SyncChange.DefaultStream.SourceSegment.SourceResourceId;
					DataPoint[ApiDataPoint.SourceETag] = SyncChange.DefaultStream.SourceSegment.SourceETag;
					DataPoint[ApiDataPoint.SegmentLength] = SyncChange.DefaultStream.SourceSegment.Length.ToString();
				}
			}
			return;
		}
		if (SyncChanges.Count <= 1)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		foreach (SyncChange SyncChange2 in SyncChanges)
		{
			switch (SyncChange2.ItemType)
			{
			case SyncItemType.Document:
				num2++;
				break;
			case SyncItemType.Folder:
				num++;
				break;
			}
			switch (SyncChange2.WriteMode)
			{
			case WriteMode.Create:
				num3++;
				break;
			case WriteMode.Delete:
				num4++;
				break;
			case WriteMode.DeleteIfEmpty:
				num5++;
				break;
			}
			if (SyncChange2.IsFileCopyChange)
			{
				num6++;
			}
		}
		DataPoint[ApiDataPoint.CbDocumentCnt] = SyncUtils.ToString(num2);
		DataPoint[ApiDataPoint.CbFolderCnt] = SyncUtils.ToString(num);
		DataPoint[ApiDataPoint.CbCreateCnt] = SyncUtils.ToString(num3);
		DataPoint[ApiDataPoint.CbDeleteCnt] = SyncUtils.ToString(num4);
		DataPoint[ApiDataPoint.CbDeleteIfEmptyCnt] = SyncUtils.ToString(num5);
		DataPoint[ApiDataPoint.CbFileCopyCnt] = SyncUtils.ToString(num6);
	}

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
				foreach (SyncChange responseDatum in responseData)
				{
					DataPoint[ApiDataPoint.CrudUpateOperation] = CrudUpdateOperation(responseDatum.CrudUpdateType);
					DataPoint[ApiDataPoint.CrudIsDeleted] = responseDatum.IsDeleted.ToString();
					DataPoint[ApiDataPoint.CrudWriteStatus] = responseDatum.WriteStatus.ToString();
					DataPoint[ApiDataPoint.CrudBITSBytesCommitted] = SyncUtils.ToString(responseDatum.BytesCommitted);
					if (responseDatum.ContainsField(SyncRecordField.DateCreated))
					{
						DataPoint[ApiDataPoint.DateCreated] = SyncUtils.ToString((DateTime)responseDatum[SyncRecordField.DateCreated]);
					}
					if (responseDatum.ContainsField(SyncRecordField.DateModified))
					{
						DataPoint[ApiDataPoint.DateModified] = SyncUtils.ToString((DateTime)responseDatum[SyncRecordField.DateModified]);
					}
				}
				return;
			}
			if (responseData.Count <= 1)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			string empty = string.Empty;
			int num5 = 0;
			Guid guid = Guid.NewGuid();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (SyncChange responseDatum2 in responseData)
			{
				num5++;
				ChangeBatchTelemetryItem changeBatchTelemetryItem = new ChangeBatchTelemetryItem();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudInternalItemIdx] = SyncUtils.ToString(num5);
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CbInternalID] = guid.ToString("D");
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudItemType] = responseDatum2.ItemType.ToString();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudWriteMode] = responseDatum2.WriteMode.ToString();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.ParentResourceID] = responseDatum2.ParentResourceID;
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.ResourceID] = responseDatum2.ResourceID;
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudFragmentID] = responseDatum2.FragmentSessionID.ToString();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudUpateOperation] = CrudUpdateOperation(responseDatum2.CrudUpdateType);
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudIsDeleted] = responseDatum2.IsDeleted.ToString();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudWriteStatus] = responseDatum2.WriteStatus.ToString();
				changeBatchTelemetryItem.DataPoint[ApiDataPoint.CrudBITSBytesCommitted] = SyncUtils.ToString(responseDatum2.BytesCommitted);
				TelementryChangeBatchItems.AddItem(changeBatchTelemetryItem);
				if (responseDatum2.IsDeleted)
				{
					num++;
				}
				if (responseDatum2.CrudUpdateType != CrudUpdateType.None)
				{
					if ((responseDatum2.CrudUpdateType & CrudUpdateType.UpdateBitsCommit) != CrudUpdateType.None)
					{
						num2++;
					}
					if ((responseDatum2.CrudUpdateType & CrudUpdateType.UpdateMove) != CrudUpdateType.None)
					{
						num3++;
					}
					if ((responseDatum2.CrudUpdateType & CrudUpdateType.UpdateRename) != CrudUpdateType.None)
					{
						num4++;
					}
				}
				int value = 0;
				string key = responseDatum2.WriteStatus.ToString();
				dictionary.TryGetValue(key, out value);
				value = (dictionary[key] = value + 1);
			}
			List<string> list = dictionary.Select((KeyValuePair<string, int> result) => result.Key + "(" + result.Value + ")").ToList();
			list.Sort();
			empty = string.Join(",", list);
			DataPoint[ApiDataPoint.CbBitsCommitCnt] = SyncUtils.ToString(num2);
			DataPoint[ApiDataPoint.CbMoveCnt] = SyncUtils.ToString(num3);
			DataPoint[ApiDataPoint.CbRenameCnt] = SyncUtils.ToString(num4);
			DataPoint[ApiDataPoint.CbIsDeletedCnt] = SyncUtils.ToString(num);
			DataPoint[ApiDataPoint.CbInternalID] = guid.ToString("D");
			DataPoint[ApiDataPoint.CbWriteStatusList] = empty;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4485206u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncApiTelemetry.AddCrudResponse: Failed to add crud response: ", ex);
		}
	}

	public void AddSyncContext(SyncContext responseData)
	{
		if (responseData != null)
		{
			DataPoint[ApiDataPoint.TargetLib] = TargetType(responseData.WebTemplateId, responseData.ListTemplateId);
		}
	}

	public void AddBitsUploadInfo(BitsUploadInfo BitsUploadInfo)
	{
		if (BitsUploadInfo != null)
		{
			DataPoint[ApiDataPoint.BITSOperation] = BitsUploadInfo.BitsOperation.ToString();
			DataPoint[ApiDataPoint.ParentResourceID] = BitsUploadInfo.ParentFolderId;
			DataPoint[ApiDataPoint.ResourceID] = BitsUploadInfo.FileId;
			DataPoint[ApiDataPoint.BITSTotalBytes] = SyncUtils.ToString(BitsUploadInfo.TotalBytes);
			DataPoint[ApiDataPoint.BITSInternalIsNewFile] = BitsUploadInfo.IsNewFile.ToString();
		}
	}

	public void AddBitsUploadResult(BitsUploadResult BitsUploadResult)
	{
		if (BitsUploadResult != null)
		{
			DataPoint[ApiDataPoint.RspHrdBITSSessionId] = BitsUploadResult.BitsSessionId.ToString();
			DataPoint[ApiDataPoint.RspHrdBITSSupportedProtocols] = BitsUploadResult.BitsSupportedProtocol;
			DataPoint[ApiDataPoint.BITSInternalWriteStatus] = BitsUploadResult.WriteStatus.ToString();
			DataPoint[ApiDataPoint.RspHrdBITSReceivedContentRange] = SyncUtils.ToString(BitsUploadResult.BytesSaved);
		}
	}

	public void AddException(string ExceptionTypeString)
	{
		AddException(ExceptionTypeString, 0, HttpStatusCode.InternalServerError);
	}

	public void AddException(string ExceptionTypeString, int SyncError, HttpStatusCode StatusCode)
	{
		HttpStatusCode = StatusCode;
		DataPoint[ApiDataPoint.ResponseCode] = StatusCode.ToString();
		DataPoint[ApiDataPoint.Exception] = ExceptionTypeString;
		DataPoint[ApiDataPoint.ExceptionSyncError] = SyncUtils.ToString(SyncError);
	}

	public override void WriteDataPointToLog()
	{
		bool flag = true;
		string text = DataPoint[ApiDataPoint.CrudUpateOperation];
		string text2 = DataPoint[ApiDataPoint.CrudWriteMode];
		string crudMetadata = ((!string.IsNullOrEmpty(text)) ? text : text2);
		DoPostProcessing();
		bool flag2 = (DataPoint[ApiDataPoint.Result].Equals("Success") ? true : false);
		string value = DataPoint[ApiDataPoint.BITSInternalWriteStatus];
		if (!string.IsNullOrEmpty(value))
		{
			flag = (DataPoint[ApiDataPoint.BITSInternalWriteStatus].Equals("Success") ? true : false);
		}
		string empty = string.Empty;
		IDataPointSchema dataPointSchema = new DefaultDataPointSchema();
		switch (EndpointType)
		{
		case EndpointType.RootFolder:
			if (!RequestWriteDataPointToLog())
			{
				IDataPointSchema dataPointSchema4 = new DefaultRootFolderDataPointSchema();
				empty = BuildTelemetryLogEntry(dataPointSchema4);
				ULS.SendTraceTag(4485207u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			}
			break;
		case EndpointType.NotSupported:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485208u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.SPFileSync:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485209u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.Sync:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485210u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.Policy:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485211u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.Items:
			if (!RequestWriteDataPointToLog())
			{
				IDataPointSchema dataPointSchema3 = new ItemsDataPointSchema();
				empty = BuildTelemetryLogEntry(dataPointSchema3);
				ULS.SendTraceTag(4485212u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			}
			break;
		case EndpointType.ItemResource:
			if (!RequestWriteDataPointToLog())
			{
				IDataPointSchema dataPointSchema2 = new ItemsDataPointSchema();
				empty = BuildTelemetryLogEntry(dataPointSchema2);
				ULS.SendTraceTag(4485213u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			}
			break;
		case EndpointType.Subscription:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485214u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.SubscriptionId:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485215u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.Stats:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485216u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		case EndpointType.Telemetry:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485217u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			break;
		default:
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485218u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			ULS.SendTraceTag(4485219u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "None EndPointType: {0}", EndpointType);
			break;
		}
		if (flag2 && flag)
		{
			ProcessReqTypePerfCounter(EndpointType, RequestType, crudMetadata, PerfCounterStatusType.Success);
			ULS.PerfmonIncrement(PCID.SPFileSync_Success, 1L);
		}
		else
		{
			ProcessReqTypePerfCounter(EndpointType, RequestType, crudMetadata, PerfCounterStatusType.Fail);
			ULS.PerfmonIncrement(PCID.SPFileSync_Fail, 1L);
		}
	}

	public void WriteDataPointToHttpContext()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			Tuple<string, string> requestUsageData = GetRequestUsageData();
			current.Items["FileSyncRequestData"] = requestUsageData.Item1;
			current.Items["FileSyncResponseData"] = requestUsageData.Item2;
		}
	}

	private void ProcessReqTypePerfCounter(EndpointType endpointType, RequestType RequestType, string crudMetadata, PerfCounterStatusType statusType)
	{
		if (string.IsNullOrEmpty(crudMetadata))
		{
			ULS.PerfmonIncrement(TelemetryHelper.PerfCounter(endpointType, endpointType.ToString() + RequestType, statusType), 1L);
			return;
		}
		string[] array = crudMetadata.Split('+');
		string[] array2 = array;
		foreach (string text in array2)
		{
			ULS.PerfmonIncrement(TelemetryHelper.PerfCounter(endpointType, endpointType.ToString() + RequestType.ToString() + text, statusType), 1L);
		}
	}

	private bool RequestWriteDataPointToLog()
	{
		string empty = string.Empty;
		switch (RequestType)
		{
		case RequestType.ChangeBatch:
			return CrudWriteDataPointToLog();
		case RequestType.FullSync:
		case RequestType.IncSync:
		{
			IDataPointSchema dataPointSchema2 = new SyncDataPointSchema();
			empty = BuildTelemetryLogEntry(dataPointSchema2);
			ULS.SendTraceTag(4485248u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			return true;
		}
		case RequestType.BitsUpload:
		{
			IDataPointSchema dataPointSchema = new BitsDataPointSchema();
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485249u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			return true;
		}
		default:
			return false;
		}
	}

	private bool CrudWriteDataPointToLog()
	{
		string empty = string.Empty;
		if (ChangeBatchCount == 1)
		{
			IDataPointSchema dataPointSchema = new CrudDataPointSchema();
			empty = BuildTelemetryLogEntry(dataPointSchema);
			ULS.SendTraceTag(4485250u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			return true;
		}
		if (ChangeBatchCount > 1)
		{
			IDataPointSchema dataPointSchema2 = new ChangeBatchSummaryDataPointSchema();
			empty = BuildTelemetryLogEntry(dataPointSchema2);
			ULS.SendTraceTag(4485251u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			foreach (ChangeBatchTelemetryItem item in TelementryChangeBatchItems.GetNextItem())
			{
				IDataPointSchema dataPointSchema3 = new ChangeBatchItemHeaderDataPointSchema();
				empty = BuildTelemetryLogEntry(dataPointSchema3.GetSchema(), item);
				ULS.SendTraceTag(4485252u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, empty);
			}
			return true;
		}
		return false;
	}
}
