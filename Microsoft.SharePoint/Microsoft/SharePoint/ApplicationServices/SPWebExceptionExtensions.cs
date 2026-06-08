using System;
using System.Globalization;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200101A RID: 4122
	internal static class SPWebExceptionExtensions
	{
		// Token: 0x0600A6DE RID: 42718 RVA: 0x0043ADCC File Offset: 0x00438FCC
		public static string GetResponseTextCultureInvariant(this WebException self)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			self.ParseException(out text, out text2, out text3);
			if (string.IsNullOrEmpty(text))
			{
				return string.Format(CultureInfo.InvariantCulture, "Response Status:'{0}'", new object[] { self.Status });
			}
			return string.Format(CultureInfo.InvariantCulture, "Response Code:'{0}', Response Status:'{1}', Response Text:'{2}'", new object[] { text, text2, text3 });
		}

		// Token: 0x0600A6DF RID: 42719 RVA: 0x0043AE44 File Offset: 0x00439044
		public static string GetResponseStreamCultureInvariant(this WebException self)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			self.ParseException(out text, out text2, out text3);
			return text3;
		}

		// Token: 0x0600A6E0 RID: 42720 RVA: 0x0043AE64 File Offset: 0x00439064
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
			using (Stream responseStream = self.Response.GetResponseStream())
			{
				if (responseStream != null)
				{
					using (StreamReader streamReader = new StreamReader(responseStream))
					{
						responseText = streamReader.ReadToEnd();
					}
				}
			}
		}

		// Token: 0x04006067 RID: 24679
		private const string ResponseTextFormat = "Response Code:'{0}', Response Status:'{1}', Response Text:'{2}'";

		// Token: 0x04006068 RID: 24680
		private const string ResponseStatusFormat = "Response Status:'{0}'";
	}
}
