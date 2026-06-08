using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Instrumentation.Utilities
{
	// Token: 0x02001BC0 RID: 7104
	internal class HeaderFilter
	{
		// Token: 0x06011A03 RID: 72195 RVA: 0x006D4D36 File Offset: 0x006D2F36
		internal HeaderFilter()
		{
		}

		// Token: 0x06011A04 RID: 72196 RVA: 0x006D4D60 File Offset: 0x006D2F60
		internal void Add(string headerName, HeaderMatchingFlag matchingFlag, bool isPii, HeaderLoggingLevel loggingLevel)
		{
			HeaderFilterProperty headerFilterProperty = new HeaderFilterProperty(isPii, loggingLevel);
			if (this.exactMatchingFilters.ContainsKey(headerName))
			{
				this.exactMatchingFilters.Remove(headerName);
			}
			if (this.prefixFilters.ContainsKey(headerName))
			{
				this.prefixFilters.Remove(headerName);
			}
			if (matchingFlag == HeaderMatchingFlag.ExactMatch)
			{
				this.exactMatchingFilters.Add(headerName, headerFilterProperty);
				return;
			}
			if (matchingFlag == HeaderMatchingFlag.Prefix)
			{
				this.prefixFilters.Add(headerName, headerFilterProperty);
			}
		}

		// Token: 0x06011A05 RID: 72197 RVA: 0x006D4DD0 File Offset: 0x006D2FD0
		internal HeaderFilterProperty GetHeaderFilterProperty(string headerName)
		{
			if (this.exactMatchingFilters.ContainsKey(headerName))
			{
				return this.exactMatchingFilters[headerName];
			}
			foreach (string text in this.prefixFilters.Keys)
			{
				if (headerName.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return this.prefixFilters[text];
				}
			}
			return null;
		}

		// Token: 0x06011A06 RID: 72198 RVA: 0x006D4E58 File Offset: 0x006D3058
		internal List<string[]> InitializeHeaders(NameValueCollection headers)
		{
			if (headers == null || headers.Count == 0)
			{
				return null;
			}
			List<string[]> list = new List<string[]>();
			for (int i = 0; i < headers.Count; i++)
			{
				string key = headers.GetKey(i);
				HeaderFilterProperty headerFilterProperty = this.GetHeaderFilterProperty(key);
				if (headerFilterProperty == null || headerFilterProperty.LoggingLevel == HeaderLoggingLevel.NameOnly)
				{
					list.Add(new string[] { key, null });
				}
				else if (headerFilterProperty.LoggingLevel == HeaderLoggingLevel.NameAndValue)
				{
					foreach (string text in headers.GetValues(i))
					{
						list.Add(new string[] { key, text });
					}
				}
			}
			return list;
		}

		// Token: 0x0400B95F RID: 47455
		private Dictionary<string, HeaderFilterProperty> exactMatchingFilters = new Dictionary<string, HeaderFilterProperty>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400B960 RID: 47456
		private Dictionary<string, HeaderFilterProperty> prefixFilters = new Dictionary<string, HeaderFilterProperty>(StringComparer.OrdinalIgnoreCase);
	}
}
