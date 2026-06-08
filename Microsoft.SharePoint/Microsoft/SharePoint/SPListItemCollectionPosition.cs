using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001510 RID: 5392
	[ClientCallableType(Name = "ListItemCollectionPosition", ServerTypeId = "{922354eb-c56a-4d88-ad59-67496854efe1}", ValueObject = true)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPListItemCollectionPosition
	{
		// Token: 0x0600DBEB RID: 56299 RVA: 0x00568C75 File Offset: 0x00566E75
		internal SPListItemCollectionPosition()
		{
		}

		// Token: 0x0600DBEC RID: 56300 RVA: 0x00568C7D File Offset: 0x00566E7D
		public SPListItemCollectionPosition(string strData)
		{
			this.m_strPagingInfo = strData;
			this.ExtractPagingInfo();
		}

		// Token: 0x170043C3 RID: 17347
		// (get) Token: 0x0600DBED RID: 56301 RVA: 0x00568C92 File Offset: 0x00566E92
		// (set) Token: 0x0600DBEE RID: 56302 RVA: 0x00568C9A File Offset: 0x00566E9A
		[ClientCallableConstraint(FixedId = "PagingInfoRegEx", Type = ClientCallableConstraintType.RegularExpression, Value = "^$|^([-a-zA-Z0-9_\\.!~\\*'\\(\\)]{1,}[=&]{1}([-a-zA-Z0-9_\\.!~\\*'\\(\\)]|(%[A-Fa-f0-9][A-Fa-f0-9])){1,})([&=][-a-zA-Z0-9_\\.!~\\*'\\(\\)]{1,}[=&]{1}([-a-zA-Z0-9_\\.!~\\*'\\(\\)]|(%[A-Fa-f0-9][A-Fa-f0-9])){1,}){0,601}$")]
		[ClientCallable]
		public string PagingInfo
		{
			get
			{
				return this.m_strPagingInfo;
			}
			set
			{
				this.m_strPagingInfo = value;
				this.ExtractPagingInfo();
			}
		}

		// Token: 0x170043C4 RID: 17348
		// (get) Token: 0x0600DBEF RID: 56303 RVA: 0x00568CA9 File Offset: 0x00566EA9
		internal ListDictionary PagingDict
		{
			get
			{
				return this.m_pagingdict;
			}
		}

		// Token: 0x0600DBF0 RID: 56304 RVA: 0x00568CB4 File Offset: 0x00566EB4
		private void ExtractPagingInfo()
		{
			if (this.m_strPagingInfo == null)
			{
				return;
			}
			string[] array = this.m_strPagingInfo.Split(new char[] { '=', '&' }, 1204);
			int num = array.Length;
			this.m_pagingdict = new ListDictionary();
			for (int i = 0; i < num - 1; i++)
			{
				string text = array[i++];
				string text2 = HttpUtility.UrlDecode(array[i]);
				if (!this.m_pagingdict.Contains(text))
				{
					this.m_pagingdict.Add(text, text2);
				}
			}
		}

		// Token: 0x0600DBF1 RID: 56305 RVA: 0x00568D3C File Offset: 0x00566F3C
		internal string SerializePagingInfo()
		{
			string text = null;
			if (this.m_strPagingInfo != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.m_pagingdict)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					stringBuilder.AppendFormat("{0}={1}&", dictionaryEntry.Key, HttpUtility.UrlEncode(dictionaryEntry.Value as string));
				}
				text = stringBuilder.ToString();
				if (text.Length > 0)
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			return text;
		}

		// Token: 0x04008ADB RID: 35547
		private string m_strPagingInfo;

		// Token: 0x04008ADC RID: 35548
		private ListDictionary m_pagingdict;
	}
}
