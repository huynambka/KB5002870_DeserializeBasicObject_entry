using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TransferTest : LayoutsPageBase
{
	private byte[] buffer = new byte[65536];

	private long MaxLength = 16106127360L;

	private static int s_MaxSleep = 500;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		HttpContext current = HttpContext.Current;
		string value = SPRequestParameterUtility.GetValue<string>(current.Request, "op", (SPRequestParameterSource)2);
		if (!"up".Equals(value, StringComparison.OrdinalIgnoreCase) && !"down".Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			current.Response.StatusCode = 400;
			current.Response.Write("Invalid operation specified; please specify '?op=up' or '?op=down'.");
		}
		else
		{
			long value2 = SPRequestParameterUtility.GetValue<long>(current.Request, "length", (SPRequestParameterSource)2);
			int value3 = SPRequestParameterUtility.GetValue<int>(current.Request, "sleep", (SPRequestParameterSource)2);
			if (value2 > MaxLength || value2 < 0)
			{
				current.Response.StatusCode = 400;
				current.Response.Write("Invalid length. Length must be set equal to a positive integer value less than " + MaxLength);
			}
			else if (value3 < 0 || value3 > s_MaxSleep)
			{
				current.Response.StatusCode = 400;
				current.Response.Write("Invalid sleep value passed. Sleep must be set equal to a positive integer value less than " + s_MaxSleep);
			}
			else if ("up".Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				long num = 0L;
				long num2 = 0L;
				ULS.SendTraceTag(36488072u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "Start reading from input stream");
				StringBuilder stringBuilder = new StringBuilder();
				Stopwatch stopwatch = Stopwatch.StartNew();
				long num3 = 0L;
				int num4 = 0;
				while ((num2 = current.Request.InputStream.Read(buffer, 0, buffer.Length)) > 0)
				{
					num4++;
					long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
					if (elapsedMilliseconds - num3 >= 10)
					{
						stringBuilder.AppendFormat("{0}:{1};", num4, elapsedMilliseconds - num3);
					}
					num3 = elapsedMilliseconds;
					num += num2;
				}
				ULS.SendTraceTag(36488073u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Files, (ULSTraceLevel)100, "Finished reading from input stream. Read times: {0}", new object[1] { stringBuilder.ToString() });
				if (num != value2)
				{
					current.Response.StatusCode = 400;
					current.Response.Write("Incorrect number of bytes read.  Bytes Uploaded: " + num + ". Requested Bytes: " + value2 + ".");
				}
				else
				{
					current.Response.StatusCode = 200;
				}
			}
			else
			{
				current.Request.Headers["Accept-Encoding"] = "identity";
				current.Response.StatusCode = 200;
				current.Response.ContentType = "application/octet-stream";
				current.Response.AppendHeader("Content-Disposition", "attachment; filename=\"TransferTest.bin\"");
				current.Response.AppendHeader("Cache-Control", "no-store, must-revalidate");
				current.Response.AppendHeader("Pragma", "no-cache");
				current.Response.AppendHeader("Expires", "0");
				using SimulatedStream simulatedStream = new SimulatedStream(value2, value3);
				current.Response.AppendHeader("Content-Length", value2.ToString("G", CultureInfo.InvariantCulture));
				SPUtility.WriteStreamToResponse((Stream)simulatedStream, current, 0L, value2);
				current.Items.Add("FAD", simulatedStream.TotalJunkArrayFillTimeMs);
			}
		}
		current.Response.Flush();
		current.Response.SuppressContent = true;
	}
}
