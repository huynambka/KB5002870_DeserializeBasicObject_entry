using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.SPUploadManagement;

internal class SPUpload
{
	private Uri endPointUri;

	private string userAgent;

	internal Uri EndPointUri
	{
		get
		{
			return endPointUri;
		}
		set
		{
			endPointUri = value;
		}
	}

	internal string UserAgent
	{
		get
		{
			return userAgent;
		}
		set
		{
			userAgent = value;
		}
	}

	internal SPUpload()
	{
		userAgent = "SharePointClientLogging";
	}

	internal bool SendUploadEngagementsToEndPoint(List<string> upLoadStrings)
	{
		if (EndPointUri == null)
		{
			return false;
		}
		bool result = true;
		int num = 0;
		string text = string.Empty;
		while (num < 3)
		{
			try
			{
				foreach (string upLoadString in upLoadStrings)
				{
					text = upLoadString;
					if (string.IsNullOrEmpty(text))
					{
						break;
					}
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(EndPointUri);
					httpWebRequest.Method = "POST";
					httpWebRequest.Timeout = 10000;
					byte[] bytes = Encoding.UTF8.GetBytes(text);
					httpWebRequest.ContentLength = bytes.Length;
					httpWebRequest.ContentType = "application/json";
					Version version = ((SPFarm.Local != null) ? SPFarm.Local.BuildVersion : null);
					httpWebRequest.UserAgent = string.Format(CultureInfo.InvariantCulture, "{0}/{1} (SharePointVersion = {2}; ProcessStartUTC = {3:yyyy-MM-ddTHH:mm:ssZ})", userAgent, GetType().Assembly.GetName().Version, version, DateTime.UtcNow);
					Stream requestStream = httpWebRequest.GetRequestStream();
					using (requestStream)
					{
						requestStream.Write(bytes, 0, bytes.Length);
						requestStream.Flush();
					}
					using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					if (httpWebResponse.StatusCode == HttpStatusCode.OK)
					{
						ULS.SendTraceTag(20553932u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Medium, "Successful uploading the client logs: {0}", text);
						continue;
					}
					throw new WebException("Failed to upload the client log");
				}
			}
			catch (WebException ex)
			{
				num++;
				ULS.SendExceptionTag(20553933u, ULSCat.msoulscat_WSS_ODL, ex, "Exception while uploading logs, retry count: {0}", num);
				if (num == 3)
				{
					ULS.SendExceptionTag(20553934u, ULSCat.msoulscat_WSS_ODL, ex, "Send client logs failed: {0}", text);
					result = false;
					break;
				}
				continue;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(20553935u, ULSCat.msoulscat_WSS_ODL, ex2, "Send client logs failed: {0}", text);
				result = false;
			}
			break;
		}
		return result;
	}
}
