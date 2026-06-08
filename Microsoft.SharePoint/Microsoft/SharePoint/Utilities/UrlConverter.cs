using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038DD RID: 14557
	internal static class UrlConverter
	{
		// Token: 0x06021B75 RID: 138101 RVA: 0x00BBF1DD File Offset: 0x00BBD3DD
		public static string ConvertHostToAscii(string host)
		{
			return UrlConverter.ConvertHostToAscii(host, false);
		}

		// Token: 0x06021B76 RID: 138102 RVA: 0x00BBF1E8 File Offset: 0x00BBD3E8
		public static string ConvertHostToAscii(string host, bool returnHostOnFailure)
		{
			string text = (returnHostOnFailure ? host : null);
			if (!string.IsNullOrEmpty(host))
			{
				try
				{
					text = UrlConverter.Mapping.GetAscii(host);
				}
				catch (ArgumentException)
				{
					text = (returnHostOnFailure ? host : null);
				}
			}
			return text;
		}

		// Token: 0x06021B77 RID: 138103 RVA: 0x00BBF230 File Offset: 0x00BBD430
		public static string ConvertHostToUnicode(string host)
		{
			return UrlConverter.ConvertHostToUnicode(host, false);
		}

		// Token: 0x06021B78 RID: 138104 RVA: 0x00BBF23C File Offset: 0x00BBD43C
		public static string ConvertHostToUnicode(string host, bool returnHostOnFailure)
		{
			string text = (returnHostOnFailure ? host : null);
			if (!string.IsNullOrEmpty(host))
			{
				try
				{
					text = UrlConverter.Mapping.GetUnicode(host);
				}
				catch (ArgumentException)
				{
					text = (returnHostOnFailure ? host : null);
				}
			}
			return text;
		}

		// Token: 0x06021B79 RID: 138105 RVA: 0x00BBF284 File Offset: 0x00BBD484
		public static string ConvertUrlHostPartToAscii(string url)
		{
			return UrlConverter.ConvertUrlHostPartToAscii(url, false);
		}

		// Token: 0x06021B7A RID: 138106 RVA: 0x00BBF290 File Offset: 0x00BBD490
		public static string ConvertUrlHostPartToAscii(string url, bool returnUrlOnFailure)
		{
			string text = (returnUrlOnFailure ? url : null);
			Uri uri = UrlConverter.ConvertUrlHostPartToAsciiAsUri(url);
			if (uri != null)
			{
				text = uri.AbsoluteUri;
			}
			return text;
		}

		// Token: 0x06021B7B RID: 138107 RVA: 0x00BBF2C0 File Offset: 0x00BBD4C0
		public static Uri ConvertUrlHostPartToAsciiAsUri(string url)
		{
			Uri uri = null;
			if (!string.IsNullOrEmpty(url))
			{
				try
				{
					UriBuilder uriBuilder = new UriBuilder(url);
					string text = UrlConverter.ConvertHostToAscii(uriBuilder.Host);
					uriBuilder.Host = text;
					uri = uriBuilder.Uri;
				}
				catch (UriFormatException)
				{
					uri = null;
				}
			}
			return uri;
		}

		// Token: 0x06021B7C RID: 138108 RVA: 0x00BBF310 File Offset: 0x00BBD510
		public static string ConvertUrlHostPartToUnicode(string url)
		{
			return UrlConverter.ConvertUrlHostPartToUnicode(url, false);
		}

		// Token: 0x06021B7D RID: 138109 RVA: 0x00BBF31C File Offset: 0x00BBD51C
		public static string ConvertUrlHostPartToUnicode(string url, bool returnUrlOnFailure)
		{
			string text = (returnUrlOnFailure ? url : null);
			Uri uri = UrlConverter.ConvertUrlHostPartToUnicodeAsUri(url);
			if (uri != null)
			{
				text = uri.AbsoluteUri;
			}
			return text;
		}

		// Token: 0x06021B7E RID: 138110 RVA: 0x00BBF34C File Offset: 0x00BBD54C
		public static Uri ConvertUrlHostPartToUnicodeAsUri(string url)
		{
			Uri uri = null;
			if (!string.IsNullOrEmpty(url))
			{
				try
				{
					UriBuilder uriBuilder = new UriBuilder(url);
					string text = UrlConverter.ConvertHostToUnicode(uriBuilder.Host);
					uriBuilder.Host = text;
					uri = uriBuilder.Uri;
				}
				catch (UriFormatException)
				{
					uri = null;
				}
			}
			return uri;
		}

		// Token: 0x1700A961 RID: 43361
		// (get) Token: 0x06021B7F RID: 138111 RVA: 0x00BBF39C File Offset: 0x00BBD59C
		private static IdnMapping Mapping
		{
			get
			{
				if (UrlConverter.mapping == null)
				{
					UrlConverter.mapping = new IdnMapping();
				}
				return UrlConverter.mapping;
			}
		}

		// Token: 0x0401B1B4 RID: 111028
		private static IdnMapping mapping;
	}
}
