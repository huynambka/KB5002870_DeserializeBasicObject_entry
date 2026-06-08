using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016CD RID: 5837
	internal static class SPTokenResolver
	{
		// Token: 0x0600ED95 RID: 60821 RVA: 0x005D1867 File Offset: 0x005CFA67
		internal static string ResolveAndEncode(string input, IDictionary<string, SPTokenResolver.GetTokenValueCallback> tokens)
		{
			return SPTokenResolver.ResolveAndEncode(input, tokens, SPTokenResolver.SPTokenEncoding.None, 0, 0, 0);
		}

		// Token: 0x0600ED96 RID: 60822 RVA: 0x005D1874 File Offset: 0x005CFA74
		private static string ResolveAndEncode(string input, IDictionary<string, SPTokenResolver.GetTokenValueCallback> tokens, SPTokenResolver.SPTokenEncoding encoding, int nestingDepth, int callDepth, int charsProcessed)
		{
			if (string.IsNullOrEmpty(input))
			{
				return string.Empty;
			}
			if (callDepth > 20)
			{
				return input;
			}
			if (charsProcessed == 0 && input.Length >= 5 && '~' == input[0] && 's' == input[1])
			{
				input = SPUtility.GetServerRelativeUrlFromPrefixedUrl(input);
			}
			string text = null;
			string text2 = null;
			for (int i = 0; i < input.Length; i++)
			{
				if ('(' == input[i])
				{
					SPTokenResolver.SPTokenEncoding sptokenEncoding = SPTokenResolver.SplitOnEncodingStart(input, i, out text, out text2);
					if (sptokenEncoding != SPTokenResolver.SPTokenEncoding.None)
					{
						string text3;
						if (nestingDepth == 0)
						{
							text3 = SPTokenResolver.ResolveTokens(text, tokens, null, false) + SPTokenResolver.Encode(SPTokenResolver.ResolveAndEncode(text2, tokens, sptokenEncoding, nestingDepth + 1, callDepth + 1, charsProcessed + text.Length), encoding);
						}
						else
						{
							text3 = SPTokenResolver.ResolveTokens(text, tokens, null, false) + SPTokenResolver.ResolveAndEncode(text2, tokens, sptokenEncoding, nestingDepth + 1, callDepth + 1, charsProcessed + text.Length);
						}
						return text3;
					}
				}
				else if (')' == input[i] && nestingDepth > 0)
				{
					SPTokenResolver.SplitOnEncodingEnd(input, i, out text, out text2);
					return SPTokenResolver.Encode(SPTokenResolver.ResolveTokens(text, tokens, null, false), encoding) + SPTokenResolver.ResolveAndEncode(text2, tokens, SPTokenResolver.SPTokenEncoding.None, nestingDepth - 1, callDepth + 1, charsProcessed + text.Length);
				}
			}
			return SPTokenResolver.Encode(SPTokenResolver.ResolveTokens(input, tokens, null, false), encoding);
		}

		// Token: 0x0600ED97 RID: 60823 RVA: 0x005D19B4 File Offset: 0x005CFBB4
		private static SPTokenResolver.SPTokenEncoding SplitOnEncodingStart(string input, int openParenIndex, out string before, out string after)
		{
			string text = null;
			string text2 = null;
			SPTokenResolver.SPTokenEncoding sptokenEncoding = SPTokenResolver.SPTokenEncoding.None;
			if (openParenIndex >= 10)
			{
				text = input.Substring(openParenIndex - 10, 10);
				if (SPTokenResolver.s_encodingMethods == null)
				{
					lock (SPTokenResolver.s_lock)
					{
						if (SPTokenResolver.s_encodingMethods == null)
						{
							SPTokenResolver.s_encodingMethods = new Dictionary<string, SPTokenResolver.SPTokenEncoding>(4, StringComparer.Ordinal)
							{
								{
									"BUTEENCODE",
									SPTokenResolver.SPTokenEncoding.HtmlUrlAttributeEncode
								},
								{
									"ALUEENCODE",
									SPTokenResolver.SPTokenEncoding.UrlKeyValueEncode
								},
								{
									"HTMLENCODE",
									SPTokenResolver.SPTokenEncoding.HtmlEncode
								},
								{
									"ERALENCODE",
									SPTokenResolver.SPTokenEncoding.EcmaScriptStringLiteralEncode
								}
							};
						}
					}
				}
				if (SPTokenResolver.s_encodingMethods.TryGetValue(text.ToUpperInvariant(), out sptokenEncoding))
				{
					text2 = sptokenEncoding.ToString();
					text2 = text2.Substring(0, text2.Length - 10).ToUpperInvariant();
				}
				else
				{
					text2 = string.Empty;
					sptokenEncoding = SPTokenResolver.SPTokenEncoding.None;
				}
			}
			after = ((openParenIndex + 1 == input.Length) ? string.Empty : input.Substring(openParenIndex + 1));
			if (text2 == null || openParenIndex < 10 + text2.Length)
			{
				before = input.Substring(0, openParenIndex + 1);
			}
			else
			{
				for (int i = 0; i < text2.Length; i++)
				{
					if (char.ToUpper(input[openParenIndex - (10 + text2.Length) + i], CultureInfo.InvariantCulture) != text2[i])
					{
						before = input.Substring(0, openParenIndex + 1);
						return SPTokenResolver.SPTokenEncoding.None;
					}
				}
				if (openParenIndex - (10 + text2.Length) == 0)
				{
					before = string.Empty;
				}
				else
				{
					before = input.Substring(0, openParenIndex - (10 + text2.Length));
				}
			}
			return sptokenEncoding;
		}

		// Token: 0x0600ED98 RID: 60824 RVA: 0x005D1B4C File Offset: 0x005CFD4C
		private static void SplitOnEncodingEnd(string input, int closeParenIndex, out string before, out string after)
		{
			before = ((closeParenIndex == 0) ? string.Empty : input.Substring(0, closeParenIndex));
			after = ((closeParenIndex + 1 == input.Length) ? string.Empty : input.Substring(closeParenIndex + 1));
		}

		// Token: 0x0600ED99 RID: 60825 RVA: 0x005D1B80 File Offset: 0x005CFD80
		private static string Encode(string input, SPTokenResolver.SPTokenEncoding encoding)
		{
			switch (encoding)
			{
			case SPTokenResolver.SPTokenEncoding.None:
				break;
			case SPTokenResolver.SPTokenEncoding.HtmlUrlAttributeEncode:
				input = SPHttpUtility.HtmlUrlAttributeEncode(input);
				break;
			case SPTokenResolver.SPTokenEncoding.UrlKeyValueEncode:
				input = SPHttpUtility.UrlKeyValueEncode(input);
				break;
			case SPTokenResolver.SPTokenEncoding.HtmlEncode:
				input = SPHttpUtility.HtmlEncode(input);
				break;
			case SPTokenResolver.SPTokenEncoding.EcmaScriptStringLiteralEncode:
				input = SPHttpUtility.EcmaScriptStringLiteralEncode(input);
				break;
			default:
				throw new NotImplementedException();
			}
			return input;
		}

		// Token: 0x0600ED9A RID: 60826 RVA: 0x005D1BDC File Offset: 0x005CFDDC
		internal static string ResolveTokens(string input, IDictionary<string, SPTokenResolver.GetTokenValueCallback> tokens, SPTokenResolver.EncodingCallback encodingCallback, bool onlyResolveAtStart)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2 = (onlyResolveAtStart ? 1 : input.Length);
			for (int i = 0; i < num2; i++)
			{
				bool flag = false;
				int j = -1;
				char c = input[i];
				if (c == '{' || (c == '~' && i == 0))
				{
					for (j = i + 1; j < input.Length; j++)
					{
						if ((input[j] == '}' && c == '{') || (input[j] == '/' && c == '~') || (j + 1 >= input.Length && c == '~'))
						{
							if (c == '~' && input[j] == '/')
							{
								j--;
							}
							flag = true;
							break;
						}
						if (input[j] == '{' || input[j] == '~')
						{
							i = j - 1;
						}
					}
				}
				if (flag)
				{
					stringBuilder.Append(input.Substring(num, i - num));
					string text = input.Substring(i, j - i + 1);
					SPTokenResolver.GetTokenValueCallback getTokenValueCallback;
					if (tokens.TryGetValue(text, out getTokenValueCallback))
					{
						string text2 = getTokenValueCallback();
						if (encodingCallback != null && !string.IsNullOrEmpty(text2))
						{
							text2 = encodingCallback(text2);
						}
						stringBuilder.Append(text2);
						num = j + 1;
						i = j;
					}
					else
					{
						num = i;
					}
				}
			}
			stringBuilder.Append(input.Substring(num, input.Length - num));
			return stringBuilder.ToString();
		}

		// Token: 0x04009520 RID: 38176
		internal const string AppContextTildeToken = "~appContextToken";

		// Token: 0x04009521 RID: 38177
		internal const string AppContextCurlyBraceToken = "{AppContextToken}";

		// Token: 0x04009522 RID: 38178
		internal const string SiteTildeToken = "~site";

		// Token: 0x04009523 RID: 38179
		internal const string SiteCurlyBraceToken = "{Site}";

		// Token: 0x04009524 RID: 38180
		internal const string SiteCollectionTildeToken = "~siteCollection";

		// Token: 0x04009525 RID: 38181
		internal const string SiteCollectionCurlyBraceToken = "{SiteCollection}";

		// Token: 0x04009526 RID: 38182
		internal const string LanguageTildeToken = "~language";

		// Token: 0x04009527 RID: 38183
		internal const string LanguageCurlyBraceToken = "{Language}";

		// Token: 0x04009528 RID: 38184
		internal const string LayoutsTildeToken = "~layouts";

		// Token: 0x04009529 RID: 38185
		internal const string LayoutsCurlyBraceToken = "{Layouts}";

		// Token: 0x0400952A RID: 38186
		internal const string ControlTemplatesTildeToken = "~controlTemplates";

		// Token: 0x0400952B RID: 38187
		internal const string ControlTemplatesCurlyBraceToken = "{ControlTemplates}";

		// Token: 0x0400952C RID: 38188
		internal const int MinTokenNameLength = 5;

		// Token: 0x0400952D RID: 38189
		private const int MinEncodingNameLength = 10;

		// Token: 0x0400952E RID: 38190
		private static IDictionary<string, SPTokenResolver.SPTokenEncoding> s_encodingMethods = null;

		// Token: 0x0400952F RID: 38191
		private static object s_lock = new object();

		// Token: 0x020016CE RID: 5838
		internal enum SPTokenEncoding
		{
			// Token: 0x04009531 RID: 38193
			None,
			// Token: 0x04009532 RID: 38194
			HtmlUrlAttributeEncode,
			// Token: 0x04009533 RID: 38195
			UrlKeyValueEncode,
			// Token: 0x04009534 RID: 38196
			HtmlEncode,
			// Token: 0x04009535 RID: 38197
			EcmaScriptStringLiteralEncode
		}

		// Token: 0x020016CF RID: 5839
		internal class TokenComparer : IComparer<int>
		{
			// Token: 0x0600ED9C RID: 60828 RVA: 0x005D1D50 File Offset: 0x005CFF50
			public int Compare(int length1, int length2)
			{
				return length2 - length1;
			}
		}

		// Token: 0x020016D0 RID: 5840
		// (Invoke) Token: 0x0600ED9F RID: 60831
		public delegate string GetTokenValueCallback();

		// Token: 0x020016D1 RID: 5841
		// (Invoke) Token: 0x0600EDA3 RID: 60835
		public delegate string EncodingCallback(string tokenValue);
	}
}
