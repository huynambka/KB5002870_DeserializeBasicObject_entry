using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal abstract class SyncRequestValidator : ISyncRequestValidator
{
	public HttpStatusCode StatusCode { get; set; }

	public string ClientErrorCode { get; private set; }

	public int MaxItemCount { get; private set; }

	public int ItemDepth { get; private set; }

	public int PageIndex { get; private set; }

	public int PageSize { get; private set; }

	public SyncView SyncViewType { get; private set; }

	public string SyncToken { get; private set; }

	public string SyncScopeID { get; private set; }

	public string ResourceID { get; private set; }

	public SyncChangeBatch SyncChanges { get; protected set; }

	public BitsUploadInfo UploadInfo { get; protected set; }

	public SyncSubscriptionCreationParameters SubscriptionCreateInfo { get; protected set; }

	public string ETagToMatch { get; protected set; }

	public bool IsDiffGram { get; protected set; }

	protected Dictionary<UriParameterType, string> UriParameters { get; set; }

	protected Dictionary<QueryStringType, string> QueryParameters { get; set; }

	protected Dictionary<HeaderType, string> RequestHeaders { get; set; }

	protected Stream RequestPayload { get; set; }

	protected KeyValuePair<string, string> ModifierIdentity { get; set; }

	protected string ErrorMessage { get; set; }

	public bool IsValid(SyncRequestContext requestContext)
	{
		StatusCode = HttpStatusCode.OK;
		MaxItemCount = 0;
		PageSize = 0;
		PageIndex = 0;
		string value = null;
		requestContext.QueryStrings.TryGetValue(QueryStringType.SyncToken, out value);
		SyncToken = value;
		ItemDepth = 0;
		UriParameters = requestContext.UriParameters;
		QueryParameters = requestContext.QueryStrings;
		SyncScopeID = SyncUtils.GetUriParameter(UriParameterType.ScopeId, UriParameters);
		ResourceID = SyncUtils.GetUriParameter(UriParameterType.ResourceId, UriParameters);
		RequestHeaders = requestContext.Headers;
		RequestPayload = requestContext.InputStream;
		SyncChanges = null;
		SyncViewType = FindSyncView(QueryParameters);
		UploadInfo = null;
		ErrorMessage = null;
		if (IsRequestValid())
		{
			if (requestContext.PolicySettings.IsClientUpgradeThroughUserAgentNeeded(requestContext.UserAgent))
			{
				StatusCode = HttpStatusCode.BadRequest;
				ClientErrorCode = "UserAgentBanned";
				return false;
			}
			return true;
		}
		return false;
	}

	private static SyncView FindSyncView(Dictionary<QueryStringType, string> collection)
	{
		if (!collection.ContainsKey(QueryStringType.View))
		{
			return SyncView.NotSet;
		}
		string a = collection[QueryStringType.View];
		if (string.Equals(a, "SkyDriveSync", StringComparison.OrdinalIgnoreCase))
		{
			return SyncView.SkyDriveSync;
		}
		if (string.Equals(a, "SkyDriveSyncQR5", StringComparison.OrdinalIgnoreCase))
		{
			return SyncView.SkyDriveSyncQR5;
		}
		return SyncView.NotSet;
	}

	protected abstract bool IsRequestValid();

	protected bool IsFilterChanges()
	{
		if (QueryParameters != null && QueryParameters.Count > 0 && SyncUtils.Contains(QueryParameters, QueryStringType.Filter, "Changes"))
		{
			return true;
		}
		ErrorMessage = "Invalid filter change query parameter.";
		return false;
	}

	protected bool IsInlineBlobsFalse()
	{
		if (QueryParameters == null || QueryParameters.Count == 0 || !QueryParameters.ContainsKey(QueryStringType.InlineBlobs) || SyncUtils.Contains(QueryParameters, QueryStringType.InlineBlobs, "False"))
		{
			return true;
		}
		ErrorMessage = "Invalid inline blobs query parameter.";
		return false;
	}

	protected bool IsMaxItemCount()
	{
		if (QueryParameters == null || QueryParameters.Count == 0 || !QueryParameters.ContainsKey(QueryStringType.MaxItemCount))
		{
			MaxItemCount = 200;
			return true;
		}
		string text = QueryParameters[QueryStringType.MaxItemCount];
		if (string.IsNullOrWhiteSpace(text))
		{
			return true;
		}
		int result = 0;
		if (!int.TryParse(text, out result) || result < 0)
		{
			ErrorMessage = "Invalid max item count query parameter.";
			return false;
		}
		MaxItemCount = result;
		return true;
	}

	protected void SetSyncToken()
	{
		if (QueryParameters != null && QueryParameters.Count != 0 && QueryParameters.ContainsKey(QueryStringType.SyncToken) && !string.IsNullOrWhiteSpace(QueryParameters[QueryStringType.SyncToken]))
		{
			SyncToken = QueryParameters[QueryStringType.SyncToken];
		}
	}

	protected bool IsWeb3sExpandQuotaState()
	{
		if (QueryParameters == null || QueryParameters.Count < 1 || !SyncUtils.Contains(QueryParameters, QueryStringType.Web3sExpand, "QuotaState"))
		{
			ErrorMessage = "No quota state query parameter.";
			return false;
		}
		if (!QueryParameters.ContainsKey(QueryStringType.View) && !string.Equals(QueryParameters[QueryStringType.View], "SkyDriveSync"))
		{
			ErrorMessage = "Missing or invalid sync view query parameter.";
			return false;
		}
		return true;
	}

	protected bool IsItemDepth()
	{
		if (QueryParameters == null || QueryParameters.Count == 0 || !QueryParameters.ContainsKey(QueryStringType.Depth))
		{
			return true;
		}
		string text = QueryParameters[QueryStringType.Depth];
		if (string.IsNullOrWhiteSpace(text))
		{
			return true;
		}
		int result = 0;
		if (!int.TryParse(text, out result))
		{
			ErrorMessage = "Invalid depth query parameter.";
			return false;
		}
		if (result < 0 || result > 1)
		{
			ErrorMessage = "Out-range depth query parameter.";
			return false;
		}
		ItemDepth = result;
		return true;
	}

	protected void GetItemWeb3sPaging()
	{
		int result = 0;
		int result2 = 0;
		if (QueryParameters == null || QueryParameters.Count == 0 || !QueryParameters.ContainsKey(QueryStringType.Web3sPaging))
		{
			PageIndex = 0;
			PageSize = 200;
			return;
		}
		string text = QueryParameters[QueryStringType.Web3sPaging];
		if (string.IsNullOrWhiteSpace(text))
		{
			PageIndex = 0;
			PageSize = 200;
			return;
		}
		string[] array = text.Split(',');
		if (int.TryParse(array[0], out result) && (array.Length <= 1 || int.TryParse(array[1], out result2)))
		{
			PageIndex = result;
			PageSize = result2;
		}
	}

	protected bool IsXSyncOptionsHierarchicalKnowledge()
	{
		if (RequestHeaders == null || RequestHeaders.Count == 0 || !RequestHeaders.ContainsKey(HeaderType.XSyncOptions) || SyncUtils.ContainsHeaderValue(RequestHeaders, HeaderType.XSyncOptions, "HierarchicalKnowledge"))
		{
			return true;
		}
		ErrorMessage = "Invalid XSyncOptions header.";
		return false;
	}

	protected bool IsSyncRequest()
	{
		bool flag = IsFilterChanges();
		bool flag2 = IsInlineBlobsFalse();
		bool flag3 = IsMaxItemCount();
		if (!flag || !flag2 || !flag3)
		{
			if (string.IsNullOrEmpty(ErrorMessage))
			{
				ULS.SendTraceTag(5572609u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRequestValidator.IsSyncRequest: unknown validation failure. IsFilterChanges:{0}; IsInlineBlobsFalse:{1}; IsMaxItemCount: {2}", flag, flag2, flag3);
				ErrorMessage = "IsSyncRequest: validation failed for unknown parse reason";
			}
			throw new ClientSyncBadRequestException(ErrorMessage);
		}
		SetSyncToken();
		if (!IsXSyncOptionsHierarchicalKnowledge())
		{
			StatusCode = HttpStatusCode.NotAcceptable;
			return false;
		}
		StatusCode = HttpStatusCode.OK;
		return true;
	}

	protected bool IsContentType(string contentType)
	{
		if (SyncUtils.ContainsHeaderValue(RequestHeaders, HeaderType.ContentType, contentType))
		{
			return true;
		}
		ErrorMessage = "Missing or invalid content type.";
		return false;
	}

	protected bool ContainsInvalidQueryString()
	{
		if ((QueryParameters.ContainsKey(QueryStringType.Filter) && !string.Equals(QueryParameters[QueryStringType.Filter], "Changes")) || (QueryParameters.ContainsKey(QueryStringType.InlineBlobs) && !string.Equals(QueryParameters[QueryStringType.InlineBlobs], "False")))
		{
			return true;
		}
		ErrorMessage = "Invalid query string.";
		return false;
	}

	protected bool IsXCustomIdentityHeader()
	{
		if (RequestHeaders == null || !RequestHeaders.ContainsKey(HeaderType.XCustomIdentity) || string.IsNullOrWhiteSpace(RequestHeaders[HeaderType.XCustomIdentity]))
		{
			ErrorMessage = "Missing XCustomIdentity header.";
			return false;
		}
		string[] array = RequestHeaders[HeaderType.XCustomIdentity].Split('=');
		if (array.Length < 2)
		{
			ErrorMessage = "Invalid XCustomIdentity header.";
			return false;
		}
		ModifierIdentity = new KeyValuePair<string, string>(array[0], array[1]);
		return true;
	}

	protected bool IsCrudRequest(out bool isMultipart)
	{
		isMultipart = IsContentType("multipart/related");
		if (!isMultipart)
		{
			if (!IsContentType("Application/Web3s+xml") && !IsContentType("application/Delta"))
			{
				return false;
			}
			ErrorMessage = null;
		}
		SetSyncToken();
		if (IsXCustomIdentityHeader())
		{
			return RequestPayload != null;
		}
		return false;
	}
}
