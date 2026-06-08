using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;

namespace Microsoft.SharePoint.FileSync;

internal class BitsUploadResponseBuilder : SyncResponseBuilderBase<BitsUploadResult>
{
	protected override HttpStatusCode GetHttpStatusCode(BitsUploadResult uploadResult)
	{
		HttpStatusCode result = HttpStatusCode.OK;
		switch (uploadResult.WriteStatus)
		{
		case WriteStatus.Success:
			if (uploadResult.BitsOperation == BitsOperation.CreateSession)
			{
				result = HttpStatusCode.Created;
			}
			break;
		case WriteStatus.AccessDenied:
			result = HttpStatusCode.Unauthorized;
			break;
		case WriteStatus.VersionNumberDoesNotMatch:
			result = ((!uploadResult.IsNewFile) ? HttpStatusCode.PreconditionFailed : HttpStatusCode.BadRequest);
			break;
		default:
			result = HttpStatusCode.BadRequest;
			break;
		}
		return result;
	}

	protected override string GetContentType()
	{
		return null;
	}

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
				nameValueCollection.Add("BITS-Expected-Content-Range", uploadResult.UploadStatus.NextExpectedRanges.First().ToString());
				if (uploadResult.UploadStatus.ExpectedFinalLength.HasValue)
				{
					nameValueCollection.Add("BITS-Expected-Final-Length", uploadResult.UploadStatus.ExpectedFinalLength.ToString());
				}
			}
			else
			{
				nameValueCollection.Add("BITS-Received-Content-Range", SyncUtils.ToString(uploadResult.BytesSaved));
			}
		}
		else
		{
			WriteStatusToXClientErrorCodeMapping.AddXClientErrorCodeForWriteStatus(uploadResult.WriteStatus, nameValueCollection);
		}
		return nameValueCollection;
	}

	protected override Stream GetResponseContentStream(BitsUploadResult uploadResult)
	{
		if (uploadResult.PerformanceTrace == null)
		{
			return null;
		}
		Stream result = null;
		if (uploadResult.PerformanceTrace != null)
		{
			DiagnosticsXmlBuilder diagnosticsXmlBuilder = new DiagnosticsXmlBuilder();
			result = diagnosticsXmlBuilder.BuildXmlStream(uploadResult.PerformanceTrace);
		}
		return result;
	}
}
