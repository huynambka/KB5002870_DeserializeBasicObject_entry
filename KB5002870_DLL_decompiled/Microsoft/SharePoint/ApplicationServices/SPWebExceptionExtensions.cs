using System;
using System.Globalization;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.ApplicationServices;

internal static class SPWebExceptionExtensions
{
	private const string ResponseTextFormat = "Response Code:'{0}', Response Status:'{1}', Response Text:'{2}'";

	private const string ResponseStatusFormat = "Response Status:'{0}'";

	public static string GetResponseTextCultureInvariant(this WebException self)
	{
		string responseCode = null;
		string responseStatus = null;
		string responseText = null;
		self.ParseException(out responseCode, out responseStatus, out responseText);
		if (string.IsNullOrEmpty(responseCode))
		{
			return string.Format(CultureInfo.InvariantCulture, "Response Status:'{0}'", new object[1] { self.Status });
		}
		return string.Format(CultureInfo.InvariantCulture, "Response Code:'{0}', Response Status:'{1}', Response Text:'{2}'", new object[3] { responseCode, responseStatus, responseText });
	}

	public static string GetResponseStreamCultureInvariant(this WebException self)
	{
		string responseCode = null;
		string responseStatus = null;
		string responseText = null;
		self.ParseException(out responseCode, out responseStatus, out responseText);
		return responseText;
	}

	private static void ParseException(this WebException self, out string responseCode, out string responseStatus, out string responseText)
	{
		responseCode = string.Empty;
		responseStatus = string.Empty;
		responseText = string.Empty;
		if (self == null)
		{
			throw new ArgumentNullException("self");
		}
		if (self.Response == null)
		{
			return;
		}
		if (WebExceptionStatus.ProtocolError != self.Status || !(self.Response is HttpWebResponse))
		{
			responseStatus = self.Status.ToString();
			return;
		}
		HttpWebResponse httpWebResponse = self.Response as HttpWebResponse;
		responseCode = httpWebResponse.StatusCode.ToString();
		responseStatus = httpWebResponse.StatusDescription;
		using Stream stream = self.Response.GetResponseStream();
		if (stream != null)
		{
			using (StreamReader streamReader = new StreamReader(stream))
			{
				responseText = streamReader.ReadToEnd();
				return;
			}
		}
	}
}
