using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DownloadStream : LayoutsPageBase
{
	private const int CompositeIdLength = 34;

	private const int CompositeIdPrefixLength = 2;

	private static readonly Regex ItemStreamIdentifierPattern = new Regex("^((?<streamName>content)|(content)_(?<partition>preview)_(?<streamName>[A-Za-z0-9][A-Za-z0-9\\-]{0,10})\\.(?<segment>\\d{1,6})\\.(?<index>\\d{1,5}))$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	protected override void OnLoad(EventArgs e)
	{
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.SharePointIdsStart, "DownloadStream.aspx"))
		{
			if (((Page)this).Request.QueryString["drive"] != null)
			{
				DownloadStreamByCompositeId();
			}
			else
			{
				DownloadStreamByFilePath();
			}
		}
	}

	private void DownloadStreamByCompositeId()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		string text = ((Page)this).Request.QueryString["drive"];
		string text2 = ((Page)this).Request.QueryString["item"];
		string text3 = ((Page)this).Request.QueryString["stream"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
		{
			((Page)this).Response.StatusCode = 422;
			((Page)this).Response.Write("Invalid query strings.");
			return;
		}
		SPWeb val2;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetDriveById, "Decode composite id and get web"))
		{
			DecodeCompositeId(text, out var siteId, out var webId, out var _);
			SPSite val = new SPSite(siteId);
			val2 = val.OpenWeb(webId);
		}
		SPFile file;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetItemById, "Decode doc id and get file"))
		{
			Guid guid = DecodeDocId(text2, Guid.Empty, Guid.Empty);
			file = val2.GetFile(guid);
		}
		SPFileLevel value = (SPFileLevel)1;
		GetExtendedGuidFromStreamName(text3, out var streamGuid, out var streamIndex);
		Stream stream;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetStreamContent, "Get stream"))
		{
			stream = file.GetStream((SPFileLevel?)value, "/preview/", streamGuid, streamIndex);
		}
		((Page)this).Response.StatusCode = 200;
		((Page)this).Response.ContentType = "application/octet-stream";
		((Page)this).Response.AppendHeader("Content-Length", stream.Length.ToString("G", CultureInfo.InvariantCulture));
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.StreamCopy, "Write stream to response"))
		{
			WriteStreamToResponse(stream, 0L, stream.Length);
		}
	}

	private void DownloadStreamByFilePath()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		string text = ((Page)this).Request.QueryString["file"];
		string text2 = ((Page)this).Request.QueryString["stream"];
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
		{
			((Page)this).Response.StatusCode = 422;
			((Page)this).Response.Write("Invalid parameters.");
			return;
		}
		SPWeb web;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetDriveById, "Get web"))
		{
			web = ((UnsecuredLayoutsPageBase)this).Web;
		}
		SPFile file;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetItemById, "Get file"))
		{
			file = web.GetFile(text);
		}
		SPFileLevel value = (SPFileLevel)1;
		GetExtendedGuidFromStreamName(text2, out var streamGuid, out var streamIndex);
		Stream stream;
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.Fsv2GetStreamContent, "Get stream"))
		{
			stream = file.GetStream((SPFileLevel?)value, "/preview/", streamGuid, streamIndex);
		}
		((Page)this).Response.StatusCode = 200;
		((Page)this).Response.ContentType = "application/octet-stream";
		((Page)this).Response.AppendHeader("Content-Length", stream.Length.ToString("G", CultureInfo.InvariantCulture));
		using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.StreamCopy, "Write stream to response"))
		{
			WriteStreamToResponse(stream, 0L, stream.Length);
		}
	}

	private void WriteStreamToResponse(Stream strm, long offset, long length)
	{
		Stream outputStream = ((Page)this).Response.OutputStream;
		((Page)this).Response.BufferOutput = ((Page)this).Request.QueryString["bo"] == "1";
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		long num = 0L;
		strm.Position = offset;
		using (ReusableBuffer reusableBuffer = new ReusableBuffer())
		{
			byte[] buffer = reusableBuffer.Buffer;
			int val = (int.TryParse(((Page)this).Request.QueryString["bs"], out val) ? Math.Min(buffer.Length, val) : buffer.Length);
			while (length > 0)
			{
				int num2;
				using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.ResponseTransmission, "Read from cobalt"))
				{
					stopwatch.Start();
					num2 = strm.Read(buffer, 0, Math.Min(val, (int)length));
					stopwatch.Stop();
				}
				if (num2 > 0 && ((Page)this).Response.IsClientConnected)
				{
					using (ComponentTracer.CreateWithDescriptionFormat(ComponentId.ResponseTransmission, "Write to network"))
					{
						stopwatch2.Start();
						outputStream.Write(buffer, 0, num2);
						stopwatch2.Stop();
					}
					num += num2;
					length -= num2;
					continue;
				}
				break;
			}
		}
		((Page)this).Response.Flush();
		ULS.SendTraceTag(23344656u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "WriteStreamToResponse: write-{0}ms, read-{1}ms", new object[2] { stopwatch2.ElapsedMilliseconds, stopwatch.ElapsedMilliseconds });
	}

	private static void GetExtendedGuidFromStreamName(string fullName, out Guid streamGuid, out uint streamIndex)
	{
		streamGuid = Guid.Empty;
		streamIndex = 0u;
		Match match = ItemStreamIdentifierPattern.Match(fullName);
		if (match.Success)
		{
			string value = match.Groups["streamName"].Value;
			if (value.Equals("content", StringComparison.OrdinalIgnoreCase))
			{
				streamGuid = Guid.Empty;
				streamIndex = 0u;
				return;
			}
			int segment = int.Parse(match.Groups["segment"].Value);
			streamIndex = uint.Parse(match.Groups["index"].Value);
			if (TransformStringToGuid(value, segment, out streamGuid))
			{
				return;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The stream name is not a valid stream name: {0}", new object[1] { fullName }), "fullName");
	}

	private static bool TransformStringToGuid(string name, int segment, out Guid guid)
	{
		guid = Guid.Empty;
		if (name.Equals("0", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		byte[] array = guid.ToByteArray();
		byte[] bytes = Encoding.ASCII.GetBytes(name);
		if (bytes.Length > 11)
		{
			return false;
		}
		array[0] = byte.MaxValue;
		Buffer.BlockCopy(bytes, 0, array, 1, bytes.Length);
		byte[] bytes2 = BitConverter.GetBytes(segment);
		Buffer.BlockCopy(bytes2, 0, array, 12, bytes2.Length);
		guid = new Guid(array);
		return true;
	}

	private static Guid DecodeDocId(string id, Guid expectedSiteId, Guid expectedWebId)
	{
		string text = id.Substring(2, 32);
		byte[] source = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
		return new Guid(source.Skip(4).Take(16).ToArray());
	}

	private static void DecodeCompositeId(string id, out Guid siteId, out Guid webId, out Guid docLibId)
	{
		byte[] src = SPHttpUtility.FromBase64UrlEncodeString(id.Substring("b!".Length));
		byte[] array = new byte[16];
		Buffer.BlockCopy(src, 0, array, 0, 16);
		siteId = new Guid(array);
		Buffer.BlockCopy(src, 16, array, 0, 16);
		webId = new Guid(array);
		Buffer.BlockCopy(src, 32, array, 0, 16);
		docLibId = new Guid(array);
	}
}
