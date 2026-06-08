using System;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class BitsUploadRequestValidator : SyncRequestValidator
{
	private bool IsNewFile { get; set; }

	internal BitsUploadRequestValidator(bool isNewFile = false)
	{
		IsNewFile = isNewFile;
	}

	protected override bool IsRequestValid()
	{
		bool flag = IsBitsUploadRequestValid();
		if (flag)
		{
			base.StatusCode = HttpStatusCode.OK;
			return flag;
		}
		throw new ClientSyncBadRequestException(base.ErrorMessage);
	}

	private bool IsBitsUploadRequestValid()
	{
		base.UploadInfo = new BitsUploadInfo();
		if (base.RequestHeaders == null || base.RequestHeaders.Count < 1 || !base.RequestHeaders.ContainsKey(HeaderType.BITSPacketType))
		{
			base.ErrorMessage = "Missing BITSPacketType header.";
			return false;
		}
		if (SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Create-Session") || SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Ensure-Session"))
		{
			if (SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Create-Session"))
			{
				base.UploadInfo.BitsOperation = BitsOperation.CreateSession;
			}
			else
			{
				base.UploadInfo.BitsOperation = BitsOperation.EnsureSession;
			}
			if (!base.RequestHeaders.ContainsKey(HeaderType.BITSSupportedProtocols) || (!IsNewFile && !base.RequestHeaders.ContainsKey(HeaderType.IfMatch)))
			{
				base.ErrorMessage = "Missing required headers.";
				return false;
			}
			base.UploadInfo.BitsSupportedProtocol = base.RequestHeaders[HeaderType.BITSSupportedProtocols];
			if (string.IsNullOrWhiteSpace(base.UploadInfo.BitsSupportedProtocol))
			{
				base.ErrorMessage = "Missing BITSSupportedProtocls header.";
				return false;
			}
			if (base.RequestHeaders.ContainsKey(HeaderType.BITSSessionId))
			{
				string input = base.RequestHeaders[HeaderType.BITSSessionId];
				if (!Guid.TryParse(input, out var result))
				{
					base.ErrorMessage = "Invalid BITSSessionId header value";
					return false;
				}
				base.UploadInfo.BitsSessionId = result;
			}
			GetFileSize();
		}
		else if (SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Fragment"))
		{
			base.UploadInfo.BitsOperation = BitsOperation.Fragment;
			if (!base.RequestHeaders.ContainsKey(HeaderType.BITSSessionId) || string.IsNullOrEmpty(base.RequestHeaders[HeaderType.BITSSessionId]))
			{
				base.ErrorMessage = "Missing BITSSessionId header.";
				return false;
			}
			string input2 = base.RequestHeaders[HeaderType.BITSSessionId];
			if (!Guid.TryParse(input2, out var result2))
			{
				base.ErrorMessage = "Invalid BITSSessionId header value";
				return false;
			}
			base.UploadInfo.BitsSessionId = result2;
			base.UploadInfo.IsDiffGram = base.RequestHeaders.ContainsKey(HeaderType.ContentType) && base.RequestHeaders[HeaderType.ContentType].Equals("application/Delta", StringComparison.OrdinalIgnoreCase);
			if (base.UploadInfo.IsDiffGram && base.RequestHeaders.ContainsKey(HeaderType.ContentLength))
			{
				string s = base.RequestHeaders[HeaderType.ContentLength];
				long.TryParse(s, out var result3);
				base.UploadInfo.ContentLength = result3;
			}
		}
		else
		{
			if (!SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Cancel-Session") && !SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Query-Session"))
			{
				base.ErrorMessage = "Missing required headers.";
				return false;
			}
			base.UploadInfo.BitsOperation = (SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Cancel-Session") ? BitsOperation.CancelSession : BitsOperation.QuerySession);
			if (!base.RequestHeaders.ContainsKey(HeaderType.BITSSessionId) || string.IsNullOrEmpty(base.RequestHeaders[HeaderType.BITSSessionId]))
			{
				base.ErrorMessage = "Missing BITSSessionId header.";
				return false;
			}
			string input3 = base.RequestHeaders[HeaderType.BITSSessionId];
			if (!Guid.TryParse(input3, out var result4))
			{
				base.ErrorMessage = "Invalid BITSSessionId header value";
				return false;
			}
			base.UploadInfo.BitsSessionId = result4;
		}
		base.UploadInfo.SyncScope = base.SyncScopeID;
		base.UploadInfo.IsNewFile = IsNewFile;
		if (base.UploadInfo.BitsOperation == BitsOperation.Fragment)
		{
			if (base.RequestPayload == null)
			{
				base.ErrorMessage = "Request payload is null.";
				return false;
			}
			if (!GetUploadRange())
			{
				base.ErrorMessage = "Get upload range failed.";
				return false;
			}
			base.UploadInfo.BitsFileStream = base.RequestPayload;
		}
		if (IsNewFile)
		{
			return GetNewFileUploadInfo();
		}
		return GetFileUpdateUploadInfo();
	}

	private void GetFileSize()
	{
		string value = null;
		if (base.RequestHeaders.TryGetValue(HeaderType.XFileSize, out value) && !string.IsNullOrEmpty(value))
		{
			long result = 0L;
			if (long.TryParse(value, out result))
			{
				base.UploadInfo.FileSize = result;
				return;
			}
			ULS.SendTraceTag(19018950u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUploadRequestValidator.GetFileSize: Invalid file size {0}.", value);
		}
	}

	private bool GetNewFileUploadInfo()
	{
		if (base.QueryParameters != null && base.QueryParameters.Count > 0 && base.QueryParameters.ContainsKey(QueryStringType.ResourceName))
		{
			base.UploadInfo.Filename = SPResourcePath.FromDecodedUrl(base.QueryParameters[QueryStringType.ResourceName]);
			if (string.IsNullOrWhiteSpace(SPResourcePath.GetDecodedUrlOrDefault(base.UploadInfo.Filename)))
			{
				base.ErrorMessage = "Invalid file name in ResourceName query parameter.";
				return false;
			}
		}
		else
		{
			base.UploadInfo.Filename = SPResourcePath.FromDecodedUrl(SyncUtils.GetUriParameter(UriParameterType.ResourceName, base.UriParameters));
			if (string.IsNullOrWhiteSpace(SPResourcePath.GetDecodedUrlOrDefault(base.UploadInfo.Filename)))
			{
				base.ErrorMessage = "Missing UriParameter: ResourceName ";
				return false;
			}
		}
		base.UploadInfo.ParentFolderId = SyncUtils.GetUriParameter(UriParameterType.ParentResourceId, base.UriParameters);
		if (string.IsNullOrWhiteSpace(base.UploadInfo.ParentFolderId))
		{
			base.ErrorMessage = "Missing UriParameter: ParentResourceId ";
			return false;
		}
		return true;
	}

	private bool GetFileUpdateUploadInfo()
	{
		base.UploadInfo.FileId = SyncUtils.GetUriParameter(UriParameterType.ResourceId, base.UriParameters);
		if (string.IsNullOrWhiteSpace(base.UploadInfo.FileId))
		{
			base.ErrorMessage = "Missing UriParameter: ResourceId ";
			return false;
		}
		if (base.UploadInfo.BitsOperation != BitsOperation.CancelSession && !GetETag())
		{
			base.ErrorMessage = "Missing Header: ETag";
			return false;
		}
		return true;
	}

	private bool GetETag()
	{
		if (base.RequestHeaders.ContainsKey(HeaderType.IfMatch))
		{
			base.UploadInfo.FileETag = base.RequestHeaders[HeaderType.IfMatch];
			return !string.IsNullOrWhiteSpace(base.UploadInfo.FileETag);
		}
		return false;
	}

	private bool GetUploadRange()
	{
		if (!base.RequestHeaders.ContainsKey(HeaderType.ContentRange))
		{
			ULS.SendTraceTag(17184960u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: missing header");
			return false;
		}
		string text = base.RequestHeaders[HeaderType.ContentRange];
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(17184961u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: empty header");
			return false;
		}
		text = text.Trim();
		int num = text.IndexOf(' ');
		if (num < 0)
		{
			ULS.SendTraceTag(17184962u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: no space in trimmed header ({0})", text);
			return false;
		}
		num++;
		int num2 = text.IndexOf('-');
		if (num2 < num)
		{
			ULS.SendTraceTag(17184963u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: no dash in trimmed header ({0})", text);
			return false;
		}
		long result = 0L;
		if (!long.TryParse(text.Substring(num, num2 - num), out result))
		{
			ULS.SendTraceTag(17184964u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: StartingByte can't be parsed as Int64 ({0})", text);
			return false;
		}
		base.UploadInfo.StartingByte = result;
		num = num2 + 1;
		num2 = text.IndexOf('/');
		if (!long.TryParse(text.Substring(num, num2 - num), out result))
		{
			ULS.SendTraceTag(17184965u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: EndingByte can't be parsed as Int64 ({0})", text);
			return false;
		}
		base.UploadInfo.EndingByte = result;
		if (base.UploadInfo.EndingByte < base.UploadInfo.StartingByte)
		{
			ULS.SendTraceTag(17184966u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: EndingByte <= StartingByte ({0})", text);
			return false;
		}
		num2++;
		if (!long.TryParse(text.Substring(num2), out result))
		{
			ULS.SendTraceTag(17184967u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: TotalBytes can't be parsed as Int64 ({0})", text);
			return false;
		}
		base.UploadInfo.TotalBytes = result;
		if (base.UploadInfo.TotalBytes < base.UploadInfo.EndingByte)
		{
			ULS.SendTraceTag(17184968u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: TotalBytes < EndingByte ({0})", text);
			return false;
		}
		return true;
	}
}
