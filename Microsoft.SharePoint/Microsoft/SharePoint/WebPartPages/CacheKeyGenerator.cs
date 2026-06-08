using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC8 RID: 11720
	internal class CacheKeyGenerator
	{
		// Token: 0x170093BE RID: 37822
		// (get) Token: 0x0601C6A8 RID: 116392 RVA: 0x009B2A71 File Offset: 0x009B0C71
		// (set) Token: 0x0601C6A9 RID: 116393 RVA: 0x009B2A8C File Offset: 0x009B0C8C
		public SortedList List
		{
			get
			{
				if (this._list == null)
				{
					this._list = new SortedList();
				}
				return this._list;
			}
			set
			{
				this._list = value;
			}
		}

		// Token: 0x0601C6AA RID: 116394 RVA: 0x009B2A95 File Offset: 0x009B0C95
		public void AddNameValue(string name, string value)
		{
			this.List.Remove(name);
			this.List.Add(name, value);
		}

		// Token: 0x0601C6AB RID: 116395 RVA: 0x009B2AB0 File Offset: 0x009B0CB0
		public void AddNameValueNoOverwrite(string name, string value)
		{
			int num = 0;
			string text = name;
			if (this.List.Contains(text))
			{
				do
				{
					num++;
					text = name + num;
				}
				while (this.List.Contains(text));
			}
			this.List.Add(text, value);
		}

		// Token: 0x0601C6AC RID: 116396 RVA: 0x009B2B00 File Offset: 0x009B0D00
		public string GetCacheKey()
		{
			string text = "DVWPXML;";
			for (int i = 0; i < this.List.Count; i++)
			{
				text += this.List.GetKey(i);
				text += "=";
				text += this.List.GetByIndex(i);
				if (i + 1 < this.List.Count)
				{
					text += ";";
				}
			}
			return text;
		}

		// Token: 0x04017A08 RID: 96776
		private SortedList _list;
	}
}
