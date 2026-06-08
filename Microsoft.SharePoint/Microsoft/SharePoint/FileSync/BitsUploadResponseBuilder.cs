using System;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200341D RID: 13341
	internal class BitsUploadResponseBuilder : SyncResponseBuilderBase<BitsUploadResult>
	{
		// Token: 0x0601F22D RID: 127533 RVA: 0x00AB5E2C File Offset: 0x00AB402C
		protected override HttpStatusCode GetHttpStatusCode(BitsUploadResult uploadResult)
		{
			HttpStatusCode httpStatusCode = HttpStatusCode.OK;
			WriteStatus writeStatus = uploadResult.WriteStatus;
			switch (writeStatus)
			{
			case WriteStatus.Success:
				if (uploadResult.BitsOperation == BitsOperation.CreateSession)
				{
					httpStatusCode = HttpStatusCode.Created;
				}
				break;
			case WriteStatus.AccessDenied:
				httpStatusCode = HttpStatusCode.Unauthorized;
				break;
			default:
				if (writeStatus != WriteStatus.VersionNumberDoesNotMatch)
				{
					httpStatusCode = HttpStatusCode.BadRequest;
				}
				else if (uploadResult.IsNewFile)
				{
					httpStatusCode = HttpStatusCode.BadRequest;
				}
				else
				{
					httpStatusCode = HttpStatusCode.PreconditionFailed;
				}
				break;
			}
			return httpStatusCode;
		}

		// Token: 0x0601F22E RID: 127534 RVA: 0x00AB5E93 File Offset: 0x00AB4093
		protected override string GetContentType()
		{
			return null;
		}

		// Token: 0x0601F22F RID: 127535 RVA: 0x00AB5E98 File Offset: 0x00AB4098
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, BitsUploadResult uploadResult)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("BITS-Packet-Type", "Ack");
			nameValueCollection.Add("BITS-Session-Id", uploadResult.BitsSessionId.ToString());
			if (!string.IsNullOrEmpty(uploadResult.ResourceId))
			{
				nameValueCollection.Add("X-ResourceID", uploadResult.ResourceId);
			}
			if (!string.IsNullOrEmpty(uploadResult.ETag))
			{
				nameValueCollection.Add("ETag", uploadResult.ETag);
			}
			if (uploadResult.WriteStatus == WriteStatus.Success)
			{
				if (uploadResult.BitsOperation == BitsOperation.CreateSession)
				{
					nameValueCollection.Add("BITS-Supported-Protocols", uploadResult.BitsSupportedProtocol);
					nameValueCollection.Add("Accept-Encoding", "Identity");
				}
				else if (uploadResult.BitsOperation == BitsOperation.EnsureSession || uploadResult.BitsOperation == BitsOperation.QuerySession)
				{
					nameValueCollection.Add("BITS-Supported-Protocols", uploadResult.BitsSupportedProtocol);
					nameValueCollection.Add("Accept-Encoding", "Identity");
					nameValueCollection.Add("BITS-Expiration-DateTime", uploadResult.UploadStatus.ExpirationDateTime.ToUniversalTime().ToString("o"));
					nameValueCollection.Add("BITS-Expected-Content-Range", uploadResult.UploadStatus.NextExpectedRanges.First<SPBITSSession.Range>().ToString());
					if (uploadResult.UploadStatus.ExpectedFinalLength != null)
					{
						nameValueCollection.Add("BITS-Expected-Final-Length", uploadResult.UploadStatus.ExpectedFinalLength.ToString());
					}
				}
				else
				{
					nameValueCollection.Add("BITS-Received-Content-Range", SyncUtils.ToString(uploadResult.BytesSaved, "D"));
				}
			}
			else
			{
				WriteStatusToXClientErrorCodeMapping.AddXClientErrorCodeForWriteStatus(uploadResult.WriteStatus, nameValueCollection);
			}
			return nameValueCollection;
		}

		// Token: 0x0601F230 RID: 127536 RVA: 0x00AB6038 File Offset: 0x00AB4238
		protected override Stream GetResponseContentStream(BitsUploadResult uploadResult)
		{
			if (uploadResult.PerformanceTrace == null)
			{
				return null;
			}
			Stream stream = null;
			if (uploadResult.PerformanceTrace != null)
			{
				DiagnosticsXmlBuilder diagnosticsXmlBuilder = new DiagnosticsXmlBuilder();
				stream = diagnosticsXmlBuilder.BuildXmlStream(uploadResult.PerformanceTrace);
			}
			return stream;
		}
	}
}
