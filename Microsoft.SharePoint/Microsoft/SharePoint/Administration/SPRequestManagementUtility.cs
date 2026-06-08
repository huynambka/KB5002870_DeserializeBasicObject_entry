using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B01 RID: 2817
	internal static class SPRequestManagementUtility
	{
		// Token: 0x0600795D RID: 31069 RVA: 0x00381B00 File Offset: 0x0037FD00
		internal static IEnumerable<SPRangeHeaderValue> ParseRangeHeader(string[] inputValues)
		{
			foreach (string rangeValue in inputValues)
			{
				string[] ranges = rangeValue.Split(SPRequestManagementUtility.RangeValueSplit, StringSplitOptions.None);
				foreach (string range in ranges)
				{
					int tokenIndex = range.IndexOf('=');
					if (tokenIndex > 0)
					{
						SPRangeHeaderValue value = new SPRangeHeaderValue();
						value.Unit = range.Substring(0, tokenIndex);
						string splitValue = range.Substring(tokenIndex + 1);
						string[] split = splitValue.Split(SPRequestManagementUtility.RangeLengthSplit, StringSplitOptions.None);
						if (split.Length == 2)
						{
							long length = 0L;
							if (split[0].Length != 0 && long.TryParse(split[0], out length) && length >= 0L)
							{
								value.Start = new long?(length);
							}
							if (split[1].Length != 0 && long.TryParse(split[1], out length) && length >= 0L)
							{
								value.End = new long?(length);
							}
							yield return value;
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0600795E RID: 31070 RVA: 0x00381B1D File Offset: 0x0037FD1D
		internal static string TrimHeaderValue(string value)
		{
			return value.Trim(SPRequestManagementUtility.HttpTrimCharacters);
		}

		// Token: 0x0600795F RID: 31071 RVA: 0x00381B2C File Offset: 0x0037FD2C
		internal static WebHeaderCollection GetWebHeaderFromNameValue(NameValueCollection from)
		{
			WebHeaderCollection webHeaderCollection = new WebHeaderCollection();
			for (int i = 0; i < from.Count; i++)
			{
				string key = from.GetKey(i);
				string[] values = from.GetValues(i);
				if (values != null)
				{
					for (int j = 0; j < values.Length; j++)
					{
						if (SPRequestManagementUtility.ContainsBadHeaderCharacters(values[j]))
						{
							ULS.SendTraceTag(2176155U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Header '{0}' contains invalid character with value '{1}'", new object[]
							{
								key,
								values[j]
							});
						}
						else
						{
							webHeaderCollection.Add(key, values[j]);
						}
					}
				}
				else
				{
					webHeaderCollection.Add(key, null);
				}
			}
			return webHeaderCollection;
		}

		// Token: 0x06007960 RID: 31072 RVA: 0x00381BC8 File Offset: 0x0037FDC8
		internal static bool ContainsBadHeaderCharacters(string headerValue)
		{
			if (!string.IsNullOrEmpty(headerValue))
			{
				headerValue = SPRequestManagementUtility.TrimHeaderValue(headerValue);
				int num = 0;
				for (int i = 0; i < headerValue.Length; i++)
				{
					char c = 'ÿ' & headerValue[i];
					switch (num)
					{
					case 0:
						if (c == '\r')
						{
							num = 1;
						}
						else if (c == '\n')
						{
							num = 2;
						}
						else if (c == '\u007f' || (c < ' ' && c != '\t'))
						{
							return true;
						}
						break;
					case 1:
						if (c != '\n')
						{
							return true;
						}
						num = 2;
						break;
					case 2:
						if (c != ' ' && c != '\t')
						{
							return true;
						}
						num = 0;
						break;
					}
				}
				if (num != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040044EC RID: 17644
		private const char RangeUnitSplit = '=';

		// Token: 0x040044ED RID: 17645
		private static readonly char[] RangeValueSplit = new char[] { ',' };

		// Token: 0x040044EE RID: 17646
		private static readonly char[] RangeLengthSplit = new char[] { '-' };

		// Token: 0x040044EF RID: 17647
		private static readonly char[] HttpTrimCharacters = new char[] { '\t', '\n', '\v', '\f', '\r', ' ' };
	}
}
