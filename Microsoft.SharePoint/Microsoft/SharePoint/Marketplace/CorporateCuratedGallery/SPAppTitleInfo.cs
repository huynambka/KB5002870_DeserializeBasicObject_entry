using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C91 RID: 7313
	internal class SPAppTitleInfo
	{
		// Token: 0x06012135 RID: 74037 RVA: 0x006F3F80 File Offset: 0x006F2180
		internal SPAppTitleInfo(string defaultTitle)
		{
			if (string.IsNullOrWhiteSpace(defaultTitle))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2421068U, ULSCat.msoulscat_WSS_AppMarketplace, "defaultTitle", typeof(ArgumentException));
			}
			this.defaultTitle = defaultTitle;
		}

		// Token: 0x06012136 RID: 74038 RVA: 0x006F3FC0 File Offset: 0x006F21C0
		private SPAppTitleInfo()
		{
		}

		// Token: 0x17005801 RID: 22529
		// (get) Token: 0x06012137 RID: 74039 RVA: 0x006F3FD3 File Offset: 0x006F21D3
		internal IList<int> Languages
		{
			get
			{
				return this.titleDictionary.Keys.ToList<int>();
			}
		}

		// Token: 0x06012138 RID: 74040 RVA: 0x006F3FE5 File Offset: 0x006F21E5
		internal void SetTitle(int lcid, string title)
		{
			if (string.IsNullOrWhiteSpace(title))
			{
				title = this.defaultTitle;
			}
			if (this.titleDictionary.ContainsKey(lcid))
			{
				this.titleDictionary[lcid] = title;
				return;
			}
			this.titleDictionary.Add(lcid, title);
		}

		// Token: 0x06012139 RID: 74041 RVA: 0x006F4020 File Offset: 0x006F2220
		internal string GetTitle(int lcid)
		{
			string text;
			if (!this.titleDictionary.TryGetValue(lcid, out text))
			{
				text = this.defaultTitle;
			}
			return text;
		}

		// Token: 0x0601213A RID: 74042 RVA: 0x006F4048 File Offset: 0x006F2248
		internal void LoadFromJson(string jsonString)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, string> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, string>>(jsonString);
			this.titleDictionary = new Dictionary<int, string>();
			this.defaultTitle = string.Empty;
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				int num = 0;
				if (string.Equals(keyValuePair.Key, "Default", StringComparison.Ordinal))
				{
					this.defaultTitle = keyValuePair.Value;
				}
				else if (int.TryParse(keyValuePair.Key, out num))
				{
					this.titleDictionary.Add(num, keyValuePair.Value);
				}
				else
				{
					ULS.SendTraceTag(2376737U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Encounter invalid LCID '{0}' while parsing app title info", new object[] { keyValuePair.Key });
				}
			}
		}

		// Token: 0x0601213B RID: 74043 RVA: 0x006F412C File Offset: 0x006F232C
		internal string ToJson()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Default", this.defaultTitle);
			foreach (int num in this.titleDictionary.Keys)
			{
				dictionary.Add(num.ToString(CultureInfo.InvariantCulture), this.titleDictionary[num]);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(dictionary);
		}

		// Token: 0x0601213C RID: 74044 RVA: 0x006F41C0 File Offset: 0x006F23C0
		internal static SPAppTitleInfo CreateFromJson(string jsonString)
		{
			SPAppTitleInfo spappTitleInfo = new SPAppTitleInfo();
			spappTitleInfo.LoadFromJson(jsonString);
			return spappTitleInfo;
		}

		// Token: 0x0400BCAE RID: 48302
		private const string DefaultKeyName = "Default";

		// Token: 0x0400BCAF RID: 48303
		private string defaultTitle;

		// Token: 0x0400BCB0 RID: 48304
		private Dictionary<int, string> titleDictionary = new Dictionary<int, string>();
	}
}
