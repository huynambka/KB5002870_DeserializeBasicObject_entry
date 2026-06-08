using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB2 RID: 8114
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPUrlUtility
	{
		// Token: 0x06014024 RID: 81956 RVA: 0x007BEA64 File Offset: 0x007BCC64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPUrlUtility()
		{
		}

		// Token: 0x06014025 RID: 81957 RVA: 0x007BEA6C File Offset: 0x007BCC6C
		public static bool IsUrlFull(string url)
		{
			Uri uri;
			return Uri.TryCreate(url, UriKind.Absolute, out uri);
		}

		// Token: 0x06014026 RID: 81958 RVA: 0x007BEA84 File Offset: 0x007BCC84
		public static bool IsUrlRelative(string url)
		{
			Uri uri;
			return Uri.TryCreate(url, UriKind.Relative, out uri);
		}

		// Token: 0x06014027 RID: 81959 RVA: 0x007BEA9A File Offset: 0x007BCC9A
		public static bool IsProtocolAllowed(string fullOrRelativeUrl)
		{
			return SPUrlUtility.IsProtocolAllowed(fullOrRelativeUrl, true);
		}

		// Token: 0x17006062 RID: 24674
		// (get) Token: 0x06014028 RID: 81960 RVA: 0x007BEAA3 File Offset: 0x007BCCA3
		public static string[] AllowedProtocols
		{
			get
			{
				return SPUrlUtility.s_rgstrAllowedProtocols.Clone() as string[];
			}
		}

		// Token: 0x06014029 RID: 81961 RVA: 0x007BEAB4 File Offset: 0x007BCCB4
		public static bool IsProtocolAllowed(string fullOrRelativeUrl, bool allowRelativeUrl)
		{
			if (fullOrRelativeUrl == null || fullOrRelativeUrl.Length <= 0)
			{
				return allowRelativeUrl;
			}
			fullOrRelativeUrl = fullOrRelativeUrl.Split(new char[] { '?' })[0];
			int num = fullOrRelativeUrl.IndexOf(':');
			if (num == -1)
			{
				return allowRelativeUrl;
			}
			if (SPUrlUtility.s_rgstrAllowedProtocols == null)
			{
				return false;
			}
			fullOrRelativeUrl = fullOrRelativeUrl.ToLower(CultureInfo.InvariantCulture).TrimStart(new char[0]);
			foreach (string text in SPUrlUtility.s_rgstrAllowedProtocols)
			{
				if (fullOrRelativeUrl.StartsWith(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601402A RID: 81962 RVA: 0x007BEB50 File Offset: 0x007BCD50
		public static bool IsValidAbsoluteWebUrl(string url)
		{
			if (!SPUrlUtility.IsUrlFull(url))
			{
				return false;
			}
			Uri uri = new Uri(url);
			return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
		}

		// Token: 0x0601402B RID: 81963 RVA: 0x007BEB95 File Offset: 0x007BCD95
		[PoundPercentUnsafe("Use IsLegalCharInLeafName(char, bool), IsLegalCharInLeafName(SPWeb, char), IsLegalCharInFolderName(char, bool), IsLegalCharInFolderName(SPWeb, char), or IsLegalCharInWebUrl(char) instead", "dcdca491-a3eb-4fad-8a26-96a83697d1d8")]
		public static bool IsLegalCharInUrl(char character)
		{
			return SPUtilityInternal.IsLegalCharInUrl(character, false);
		}

		// Token: 0x0601402C RID: 81964 RVA: 0x007BEB9E File Offset: 0x007BCD9E
		public static bool IsLegalCharInLeafName(SPWeb web, char character)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUrlUtility.IsLegalCharInLeafName(character, web.IsPoundPercentLegalInStorePath);
		}

		// Token: 0x0601402D RID: 81965 RVA: 0x007BEBBA File Offset: 0x007BCDBA
		public static bool IsLegalCharInLeafName(char character, bool allowPoundPercent)
		{
			allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPUrlUtility.ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
			return SPUtilityInternal.IsLegalCharInUrl(character, false, allowPoundPercent);
		}

		// Token: 0x0601402E RID: 81966 RVA: 0x007BEBE0 File Offset: 0x007BCDE0
		public static bool IsLegalCharInFolderName(SPWeb web, char character)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUrlUtility.IsLegalCharInFolderName(character, web.IsPoundPercentLegalInStorePath);
		}

		// Token: 0x0601402F RID: 81967 RVA: 0x007BEBFC File Offset: 0x007BCDFC
		public static bool IsLegalCharInFolderName(char character, bool allowPoundPercent)
		{
			return SPUrlUtility.IsLegalCharInLeafName(character, allowPoundPercent);
		}

		// Token: 0x06014030 RID: 81968 RVA: 0x007BEC05 File Offset: 0x007BCE05
		public static bool IsLegalCharInWebUrl(char character)
		{
			return SPUtilityInternal.IsLegalCharInUrl(character, false, false);
		}

		// Token: 0x06014031 RID: 81969 RVA: 0x007BEC0F File Offset: 0x007BCE0F
		[PoundPercentUnsafe("Use IndexOfIllegalCharInUrlLeafName(string, bool) or IndexOfIllegalCharInUrlLeafName(SPWeb, string) instead", "d5ca8d2f-a3a5-4b02-aecc-5fed71506bd9")]
		public static int IndexOfIllegalCharInUrlLeafName(string strLeafName)
		{
			return SPUrlUtility.IndexOfIllegalCharInUrlLeafName(strLeafName, false);
		}

		// Token: 0x06014032 RID: 81970 RVA: 0x007BEC18 File Offset: 0x007BCE18
		public static int IndexOfIllegalCharInUrlLeafName(SPWeb web, string leafName)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUrlUtility.IndexOfIllegalCharInUrlLeafName(leafName, web.IsPoundPercentLegalInStorePath);
		}

		// Token: 0x06014033 RID: 81971 RVA: 0x007BEC34 File Offset: 0x007BCE34
		public static int IndexOfIllegalCharInUrlLeafName(string leafName, bool allowPoundPercent)
		{
			allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPUrlUtility.ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
			return SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(leafName, allowPoundPercent);
		}

		// Token: 0x06014034 RID: 81972 RVA: 0x007BEC59 File Offset: 0x007BCE59
		[PoundPercentUnsafe("Use IsLegalFileName(string name, bool, bool) or IsLegalFileName(SPWeb web, string name) or IsLegalFileNameForContextWeb(string) instead", "69cce4ed-c814-4931-9822-7d76845ac0df")]
		public static bool IsLegalFileName(string name)
		{
			return SPUrlUtility.IsLegalFileName(name, false, false);
		}

		// Token: 0x06014035 RID: 81973 RVA: 0x007BEC63 File Offset: 0x007BCE63
		public static bool IsLegalFileNameForContextWeb(string filename)
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				throw new InvalidOperationException();
			}
			return SPUrlUtility.IsLegalFileName(filename, false, SPContext.Current.Web.IsPoundPercentLegalInStorePath);
		}

		// Token: 0x06014036 RID: 81974 RVA: 0x007BEC94 File Offset: 0x007BCE94
		public static bool IsLegalFileName(SPWeb web, string name)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPUrlUtility.IsLegalFileName(name, false, web.IsPoundPercentLegalInStorePath);
		}

		// Token: 0x06014037 RID: 81975 RVA: 0x007BECB1 File Offset: 0x007BCEB1
		[PoundPercentUnsafe("Use IsLegalFileName(string, bool, bool) instead", "f888a6cf-889c-4cf1-b9d1-2669849dbb0c")]
		internal static bool IsLegalFileName(string name, bool fAllowSlash)
		{
			return SPUrlUtility.IsLegalFileName(name, fAllowSlash, false);
		}

		// Token: 0x06014038 RID: 81976 RVA: 0x007BECBC File Offset: 0x007BCEBC
		public static bool IsLegalFileName(string name, bool fAllowSlash, bool allowPoundPercent)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				return false;
			}
			allowPoundPercent = allowPoundPercent && SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(SPUrlUtility.ResourcePathKillSwitch, "11/15/2016", "SPUrlUtilityResourcePath");
			for (int i = 0; i < name.Length; i++)
			{
				if (!SPUtilityInternal.IsLegalCharInUrl(name[i], fAllowSlash, allowPoundPercent))
				{
					return false;
				}
				if (name[i] == '.' && i == name.Length - 1)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06014039 RID: 81977 RVA: 0x007BED3C File Offset: 0x007BCF3C
		public static bool AbsolutePathsEqual(Uri uriA, Uri uriB)
		{
			if (!uriA.IsAbsoluteUri || !uriB.IsAbsoluteUri)
			{
				return string.Equals(uriA.OriginalString, uriB.OriginalString, StringComparison.OrdinalIgnoreCase);
			}
			return string.Equals(uriA.Scheme, uriB.Scheme, StringComparison.OrdinalIgnoreCase) && uriA.Port == uriB.Port && string.Equals(uriA.Host, uriB.Host, StringComparison.OrdinalIgnoreCase) && string.Equals(SPHttpUtility.UrlPathDecode(uriA.AbsolutePath, true), SPHttpUtility.UrlPathDecode(uriB.AbsolutePath, true), StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601403A RID: 81978 RVA: 0x007BEDC2 File Offset: 0x007BCFC2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public static SPResourcePath CombineUrl(SPResourcePath baseUrlPath, SPResourcePath additionalNodes)
		{
			return SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(SPResourcePath.GetDecodedUrlOrDefault(baseUrlPath), SPResourcePath.GetDecodedUrlOrDefault(additionalNodes)));
		}

		// Token: 0x0601403B RID: 81979 RVA: 0x007BEDDC File Offset: 0x007BCFDC
		public static string CombineUrl(string baseUrlPath, string additionalNodes)
		{
			if (baseUrlPath == null)
			{
				return additionalNodes;
			}
			if (additionalNodes == null)
			{
				return additionalNodes;
			}
			if (baseUrlPath.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				if (additionalNodes.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					baseUrlPath = baseUrlPath.TrimEnd(new char[] { '/' });
				}
				return baseUrlPath + additionalNodes;
			}
			if (additionalNodes.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				return baseUrlPath + additionalNodes;
			}
			return baseUrlPath + "/" + additionalNodes;
		}

		// Token: 0x0601403C RID: 81980 RVA: 0x007BEE50 File Offset: 0x007BD050
		internal static string CombineUrl(params string[] segments)
		{
			if (segments == null || segments.Length == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(segments[0]);
			for (int i = 1; i < segments.Length; i++)
			{
				string text = SPUrlUtility.ExtractSegment(segments, i);
				string text2 = SPUrlUtility.ExtractSegment(segments, i - 1);
				bool flag = text.StartsWith("/", StringComparison.Ordinal);
				bool flag2 = text2.EndsWith("/", StringComparison.Ordinal);
				if (flag2 != flag)
				{
					stringBuilder.Append(text);
				}
				else if (flag)
				{
					stringBuilder.Append(text, 1, text.Length - 1);
				}
				else
				{
					stringBuilder.Append("/").Append(text);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601403D RID: 81981 RVA: 0x007BEEF0 File Offset: 0x007BD0F0
		internal static string UpdateQueryStringParemeter(string strUrl, string strKey, string strValue)
		{
			if (strUrl == null)
			{
				throw new ArgumentNullException("strUrl");
			}
			if (strKey == null)
			{
				throw new ArgumentNullException("strKey");
			}
			if (strValue == null)
			{
				throw new ArgumentNullException("strValue");
			}
			int num = strUrl.IndexOf('?');
			NameValueCollection nameValueCollection;
			StringBuilder stringBuilder;
			if (num < 0)
			{
				nameValueCollection = new NameValueCollection();
				stringBuilder = new StringBuilder(strUrl);
			}
			else
			{
				nameValueCollection = HttpUtility.ParseQueryString(strUrl.Substring(num + 1));
				stringBuilder = new StringBuilder(strUrl.Substring(0, num + 1));
			}
			nameValueCollection[strKey] = strValue;
			bool flag = false;
			foreach (object obj in nameValueCollection)
			{
				string text = (string)obj;
				if (flag)
				{
					stringBuilder.Append('&');
				}
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text, nameValueCollection[text]));
				flag = true;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601403E RID: 81982 RVA: 0x007BEFE0 File Offset: 0x007BD1E0
		private static string ExtractSegment(string[] segments, int index)
		{
			string text = segments[index];
			if (text == null)
			{
				text = "/";
			}
			else if (text.Equals("/", StringComparison.Ordinal))
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0400D1A6 RID: 53670
		private static readonly string[] s_rgstrAllowedProtocols = new string[]
		{
			"http://", "https://", "file://", "file:\\\\", "ftp://", "mailto:", "news:", "nntp:", "rtsp://", "tel:",
			"pnm://", "mms://"
		};

		// Token: 0x0400D1A7 RID: 53671
		private static readonly Guid ResourcePathKillSwitch = new Guid("69A8A46B-3F2D-4D2E-BECE-94DC76DCD93F");
	}
}
