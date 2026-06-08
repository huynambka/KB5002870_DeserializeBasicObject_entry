using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C1B RID: 11291
	internal static class ULSSanitizer
	{
		// Token: 0x0601B3D4 RID: 111572 RVA: 0x0095BF4C File Offset: 0x0095A14C
		public static string SanitizeValidAbsoluteUriString(string input)
		{
			string text;
			if (!ULSSanitizer.TrySanitizeAbsoluteUriString(input, out text))
			{
				text = "<urisanitizationfailed>";
				ULS.SendTraceTag(19181705U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize valid absolute URI string");
			}
			return text;
		}

		// Token: 0x0601B3D5 RID: 111573 RVA: 0x0095BF80 File Offset: 0x0095A180
		public static bool TrySanitizeAbsoluteUriString(string input, out string result)
		{
			Uri uri;
			if (string.IsNullOrWhiteSpace(input) || !Uri.TryCreate(input, UriKind.Absolute, out uri))
			{
				result = "<urisanitizationfailed>";
				return false;
			}
			uri = ULSSanitizer.SanitizeAbsoluteUri(uri);
			if (uri == null)
			{
				result = "<urisanitizationfailed>";
				return false;
			}
			result = uri.ToString();
			return true;
		}

		// Token: 0x0601B3D6 RID: 111574 RVA: 0x0095BFCC File Offset: 0x0095A1CC
		public static Uri SanitizeAbsoluteUri(Uri uri)
		{
			Uri uri2;
			try
			{
				if (!SPKillSwitch.IsActivated(ULSSanitizer.AdditionalScrubbedQueryStringValuesKillSwitch, "8/17/2017", "Add new scrubbed query string values"))
				{
					if (uri == null || string.IsNullOrEmpty(uri.Query))
					{
						uri2 = uri;
					}
					else
					{
						UriBuilder uriBuilder = new UriBuilder(uri);
						NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
						bool flag = false;
						foreach (string text in ULSSanitizer.KeysToSanitize)
						{
							bool flag2 = false;
							foreach (string text2 in nameValueCollection.AllKeys)
							{
								if (string.Equals(text2, text, StringComparison.InvariantCultureIgnoreCase))
								{
									nameValueCollection.Remove(text2);
									ULS.SendTraceTag(24446921U, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Sanitizing {0} field from uri", new object[] { text });
									flag2 = true;
									flag = true;
									break;
								}
							}
							if (flag2)
							{
								nameValueCollection.Add(string.Format("<scrubbed{0}>", text), "...");
							}
						}
						if (!flag)
						{
							uri2 = uri;
						}
						else
						{
							uriBuilder.Query = nameValueCollection.ToString();
							uri2 = uriBuilder.Uri;
						}
					}
				}
				else if (uri == null || string.IsNullOrEmpty(uri.Query) || uri.Query.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == -1)
				{
					uri2 = uri;
				}
				else
				{
					UriBuilder uriBuilder2 = new UriBuilder(uri);
					NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(uri.Query);
					bool flag3 = false;
					foreach (string text3 in nameValueCollection2.AllKeys)
					{
						if (text3.Length == "guestaccesstoken".Length && text3.IndexOf("guestaccesstoken", StringComparison.OrdinalIgnoreCase) == 0)
						{
							nameValueCollection2.Remove(text3);
							flag3 = true;
						}
					}
					if (!flag3)
					{
						uri2 = uri;
					}
					else
					{
						nameValueCollection2.Add("<scrubbedaccesstoken>", "...");
						uriBuilder2.Query = nameValueCollection2.ToString();
						uri2 = uriBuilder2.Uri;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19181706U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize absolute URI - was it a relative URI? {0} - {1}", new object[]
				{
					ex.GetType(),
					ex.StackTrace
				});
				uri2 = null;
			}
			return uri2;
		}

		// Token: 0x0601B3D7 RID: 111575 RVA: 0x0095C21C File Offset: 0x0095A41C
		public static string UriForLogging(string uri)
		{
			Uri uri2 = null;
			if (string.IsNullOrWhiteSpace(uri))
			{
				return string.Empty;
			}
			if (!Uri.TryCreate(uri, UriKind.RelativeOrAbsolute, out uri2))
			{
				ULS.SendTraceTag(41787393U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize URI string because it's not a valid URI.");
				return "<urisanitizationfailed>";
			}
			uri2 = ULSSanitizer.SanitizeUri(uri2);
			if (null == uri2)
			{
				return "<urisanitizationfailed>";
			}
			return uri2.ToString();
		}

		// Token: 0x0601B3D8 RID: 111576 RVA: 0x0095C27C File Offset: 0x0095A47C
		public static Uri SanitizeUri(Uri uri)
		{
			Uri uri2;
			try
			{
				if (uri == null)
				{
					uri2 = uri;
				}
				else if (!uri.IsAbsoluteUri)
				{
					Uri uri3 = new Uri("https://localhost/");
					Uri uri4 = new Uri(uri3, uri);
					Uri uri5 = ULSSanitizer.SanitizeAbsoluteUri(uri4);
					string text = uri.ToString();
					string components = uri5.GetComponents(UriComponents.Path | UriComponents.Query | UriComponents.Fragment, UriFormat.SafeUnescaped);
					if (text[0] == '/')
					{
						uri2 = new Uri(components, UriKind.Relative);
					}
					else
					{
						uri2 = new Uri(components.Substring(1), UriKind.Relative);
					}
				}
				else
				{
					uri2 = ULSSanitizer.SanitizeAbsoluteUri(uri);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(38081744U, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Failed to sanitize URI {0} - {1}", new object[]
				{
					ex.GetType(),
					ex.StackTrace
				});
				uri2 = null;
			}
			return uri2;
		}

		// Token: 0x04011EB0 RID: 73392
		private const string SanitizedValue = "...";

		// Token: 0x04011EB1 RID: 73393
		private const string SanitizedKeyFormatString = "<scrubbed{0}>";

		// Token: 0x04011EB2 RID: 73394
		private const string SanitizationFailedMessage = "<urisanitizationfailed>";

		// Token: 0x04011EB3 RID: 73395
		private const string GuestAccessTokenKey = "guestaccesstoken";

		// Token: 0x04011EB4 RID: 73396
		private const string SanitizedGuestAccessTokenKey = "<scrubbedaccesstoken>";

		// Token: 0x04011EB5 RID: 73397
		private const string SanitizedGuestAccessTokenValue = "...";

		// Token: 0x04011EB6 RID: 73398
		private static readonly Guid AdditionalScrubbedQueryStringValuesKillSwitch = new Guid("cb05ef5e-fd50-4162-8232-4249f433ae45");

		// Token: 0x04011EB7 RID: 73399
		private static readonly string[] KeysToSanitize = new string[] { "guestaccesstoken", "access_token", "prooftoken", "tempauth", "share" };
	}
}
