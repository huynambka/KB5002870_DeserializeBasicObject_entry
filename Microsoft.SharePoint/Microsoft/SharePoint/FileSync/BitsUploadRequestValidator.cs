using System;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200340F RID: 13327
	internal class BitsUploadRequestValidator : SyncRequestValidator
	{
		// Token: 0x1700A07E RID: 41086
		// (get) Token: 0x0601F1F2 RID: 127474 RVA: 0x00AB4F66 File Offset: 0x00AB3166
		// (set) Token: 0x0601F1F3 RID: 127475 RVA: 0x00AB4F6E File Offset: 0x00AB316E
		private bool IsNewFile { get; set; }

		// Token: 0x0601F1F4 RID: 127476 RVA: 0x00AB4F77 File Offset: 0x00AB3177
		internal BitsUploadRequestValidator(bool isNewFile = false)
		{
			this.IsNewFile = isNewFile;
		}

		// Token: 0x0601F1F5 RID: 127477 RVA: 0x00AB4F88 File Offset: 0x00AB3188
		protected override bool IsRequestValid()
		{
			bool flag = this.IsBitsUploadRequestValid();
			if (flag)
			{
				base.StatusCode = HttpStatusCode.OK;
				return flag;
			}
			throw new ClientSyncBadRequestException(base.ErrorMessage);
		}

		// Token: 0x0601F1F6 RID: 127478 RVA: 0x00AB4FBC File Offset: 0x00AB31BC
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
				if (!base.RequestHeaders.ContainsKey(HeaderType.BITSSupportedProtocols) || (!this.IsNewFile && !base.RequestHeaders.ContainsKey(HeaderType.IfMatch)))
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
					string text = base.RequestHeaders[HeaderType.BITSSessionId];
					Guid guid;
					if (!Guid.TryParse(text, out guid))
					{
						base.ErrorMessage = "Invalid BITSSessionId header value";
						return false;
					}
					base.UploadInfo.BitsSessionId = guid;
				}
				this.GetFileSize();
			}
			else if (SyncUtils.Contains(base.RequestHeaders, HeaderType.BITSPacketType, "Fragment"))
			{
				base.UploadInfo.BitsOperation = BitsOperation.Fragment;
				if (!base.RequestHeaders.ContainsKey(HeaderType.BITSSessionId) || string.IsNullOrEmpty(base.RequestHeaders[HeaderType.BITSSessionId]))
				{
					base.ErrorMessage = "Missing BITSSessionId header.";
					return false;
				}
				string text2 = base.RequestHeaders[HeaderType.BITSSessionId];
				Guid guid2;
				if (!Guid.TryParse(text2, out guid2))
				{
					base.ErrorMessage = "Invalid BITSSessionId header value";
					return false;
				}
				base.UploadInfo.BitsSessionId = guid2;
				base.UploadInfo.IsDiffGram = base.RequestHeaders.ContainsKey(HeaderType.ContentType) && base.RequestHeaders[HeaderType.ContentType].Equals("application/Delta", StringComparison.OrdinalIgnoreCase);
				if (base.UploadInfo.IsDiffGram && base.RequestHeaders.ContainsKey(HeaderType.ContentLength))
				{
					string text3 = base.RequestHeaders[HeaderType.ContentLength];
					long num;
					long.TryParse(text3, out num);
					base.UploadInfo.ContentLength = num;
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
				string text4 = base.RequestHeaders[HeaderType.BITSSessionId];
				Guid guid3;
				if (!Guid.TryParse(text4, out guid3))
				{
					base.ErrorMessage = "Invalid BITSSessionId header value";
					return false;
				}
				base.UploadInfo.BitsSessionId = guid3;
			}
			base.UploadInfo.SyncScope = base.SyncScopeID;
			base.UploadInfo.IsNewFile = this.IsNewFile;
			if (base.UploadInfo.BitsOperation == BitsOperation.Fragment)
			{
				if (base.RequestPayload == null)
				{
					base.ErrorMessage = "Request payload is null.";
					return false;
				}
				if (!this.GetUploadRange())
				{
					base.ErrorMessage = "Get upload range failed.";
					return false;
				}
				base.UploadInfo.BitsFileStream = base.RequestPayload;
			}
			if (this.IsNewFile)
			{
				return this.GetNewFileUploadInfo();
			}
			return this.GetFileUpdateUploadInfo();
		}

		// Token: 0x0601F1F7 RID: 127479 RVA: 0x00AB5358 File Offset: 0x00AB3558
		private void GetFileSize()
		{
			string text = null;
			if (base.RequestHeaders.TryGetValue(HeaderType.XFileSize, out text) && !string.IsNullOrEmpty(text))
			{
				long num = 0L;
				if (long.TryParse(text, out num))
				{
					base.UploadInfo.FileSize = new long?(num);
					return;
				}
				ULS.SendTraceTag(19018950U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "BitsUploadRequestValidator.GetFileSize: Invalid file size {0}.", new object[] { text });
			}
		}

		// Token: 0x0601F1F8 RID: 127480 RVA: 0x00AB53C4 File Offset: 0x00AB35C4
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

		// Token: 0x0601F1F9 RID: 127481 RVA: 0x00AB54B0 File Offset: 0x00AB36B0
		private bool GetFileUpdateUploadInfo()
		{
			base.UploadInfo.FileId = SyncUtils.GetUriParameter(UriParameterType.ResourceId, base.UriParameters);
			if (string.IsNullOrWhiteSpace(base.UploadInfo.FileId))
			{
				base.ErrorMessage = "Missing UriParameter: ResourceId ";
				return false;
			}
			if (base.UploadInfo.BitsOperation != BitsOperation.CancelSession && !this.GetETag())
			{
				base.ErrorMessage = "Missing Header: ETag";
				return false;
			}
			return true;
		}

		// Token: 0x0601F1FA RID: 127482 RVA: 0x00AB5517 File Offset: 0x00AB3717
		private bool GetETag()
		{
			if (base.RequestHeaders.ContainsKey(HeaderType.IfMatch))
			{
				base.UploadInfo.FileETag = base.RequestHeaders[HeaderType.IfMatch];
				return !string.IsNullOrWhiteSpace(base.UploadInfo.FileETag);
			}
			return false;
		}

		// Token: 0x0601F1FB RID: 127483 RVA: 0x00AB5554 File Offset: 0x00AB3754
		private bool GetUploadRange()
		{
			if (!base.RequestHeaders.ContainsKey(HeaderType.ContentRange))
			{
				ULS.SendTraceTag(17184960U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: missing header");
				return false;
			}
			string text = base.RequestHeaders[HeaderType.ContentRange];
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(17184961U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: empty header");
				return false;
			}
			text = text.Trim();
			int num = text.IndexOf(' ');
			if (num < 0)
			{
				ULS.SendTraceTag(17184962U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: no space in trimmed header ({0})", new object[] { text });
				return false;
			}
			num++;
			int num2 = text.IndexOf('-');
			if (num2 < num)
			{
				ULS.SendTraceTag(17184963U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: no dash in trimmed header ({0})", new object[] { text });
				return false;
			}
			long num3 = 0L;
			if (!long.TryParse(text.Substring(num, num2 - num), out num3))
			{
				ULS.SendTraceTag(17184964U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: StartingByte can't be parsed as Int64 ({0})", new object[] { text });
				return false;
			}
			base.UploadInfo.StartingByte = num3;
			num = num2 + 1;
			num2 = text.IndexOf('/');
			if (!long.TryParse(text.Substring(num, num2 - num), out num3))
			{
				ULS.SendTraceTag(17184965U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: EndingByte can't be parsed as Int64 ({0})", new object[] { text });
				return false;
			}
			base.UploadInfo.EndingByte = num3;
			if (base.UploadInfo.EndingByte < base.UploadInfo.StartingByte)
			{
				ULS.SendTraceTag(17184966U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: EndingByte <= StartingByte ({0})", new object[] { text });
				return false;
			}
			num2++;
			if (!long.TryParse(text.Substring(num2), out num3))
			{
				ULS.SendTraceTag(17184967U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: TotalBytes can't be parsed as Int64 ({0})", new object[] { text });
				return false;
			}
			base.UploadInfo.TotalBytes = num3;
			if (base.UploadInfo.TotalBytes < base.UploadInfo.EndingByte)
			{
				ULS.SendTraceTag(17184968U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestValidator.GetUploadRange: TotalBytes < EndingByte ({0})", new object[] { text });
				return false;
			}
			return true;
		}
	}
}
