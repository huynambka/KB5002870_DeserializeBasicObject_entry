using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB2 RID: 11698
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class FilterOperation
	{
		// Token: 0x17009391 RID: 37777
		// (get) Token: 0x0601C5E4 RID: 116196 RVA: 0x009ABECF File Offset: 0x009AA0CF
		// (set) Token: 0x0601C5E5 RID: 116197 RVA: 0x009ABED7 File Offset: 0x009AA0D7
		public string FilterValue
		{
			get
			{
				return this.m_FilterValue;
			}
			set
			{
				this.m_FilterValue = value;
			}
		}

		// Token: 0x17009392 RID: 37778
		// (get) Token: 0x0601C5E6 RID: 116198 RVA: 0x009ABEE0 File Offset: 0x009AA0E0
		// (set) Token: 0x0601C5E7 RID: 116199 RVA: 0x009ABEE8 File Offset: 0x009AA0E8
		public string FilterData
		{
			get
			{
				return this.m_FilterData;
			}
			set
			{
				this.m_FilterData = value;
			}
		}

		// Token: 0x17009393 RID: 37779
		// (get) Token: 0x0601C5E8 RID: 116200 RVA: 0x009ABEF1 File Offset: 0x009AA0F1
		// (set) Token: 0x0601C5E9 RID: 116201 RVA: 0x009ABEF9 File Offset: 0x009AA0F9
		public bool IsFieldLookupId
		{
			get
			{
				return this.m_IsFieldLookupId;
			}
			set
			{
				this.m_IsFieldLookupId = value;
			}
		}

		// Token: 0x17009394 RID: 37780
		// (get) Token: 0x0601C5EA RID: 116202 RVA: 0x009ABF02 File Offset: 0x009AA102
		// (set) Token: 0x0601C5EB RID: 116203 RVA: 0x009ABF0A File Offset: 0x009AA10A
		internal bool IsFromConnection
		{
			get
			{
				return this.m_IsFromConnection;
			}
			set
			{
				this.m_IsFromConnection = value;
			}
		}

		// Token: 0x17009395 RID: 37781
		// (get) Token: 0x0601C5EC RID: 116204 RVA: 0x009ABF13 File Offset: 0x009AA113
		// (set) Token: 0x0601C5ED RID: 116205 RVA: 0x009ABF1B File Offset: 0x009AA11B
		internal bool IsMultipleFilter
		{
			get
			{
				return this.m_IsMultipleFilter;
			}
			set
			{
				this.m_IsMultipleFilter = value;
			}
		}

		// Token: 0x17009396 RID: 37782
		// (get) Token: 0x0601C5EE RID: 116206 RVA: 0x009ABF24 File Offset: 0x009AA124
		// (set) Token: 0x0601C5EF RID: 116207 RVA: 0x009ABF2C File Offset: 0x009AA12C
		public string OperationType
		{
			get
			{
				return this.m_OperationType;
			}
			set
			{
				this.m_OperationType = value;
			}
		}

		// Token: 0x17009397 RID: 37783
		// (get) Token: 0x0601C5F0 RID: 116208 RVA: 0x009ABF35 File Offset: 0x009AA135
		// (set) Token: 0x0601C5F1 RID: 116209 RVA: 0x009ABF3D File Offset: 0x009AA13D
		internal bool IsFromQueryString
		{
			get
			{
				return this.m_bIsFromQueryString;
			}
			set
			{
				this.m_bIsFromQueryString = value;
			}
		}

		// Token: 0x0601C5F2 RID: 116210 RVA: 0x009ABF48 File Offset: 0x009AA148
		internal static string EncodeAsQstring(Dictionary<string, FilterOperation> dictionary, bool bMultiOnly = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 1;
			foreach (string text in dictionary.Keys)
			{
				FilterOperation filterOperation;
				if (dictionary.TryGetValue(text, out filterOperation) && (!bMultiOnly || filterOperation.IsMultipleFilter))
				{
					string text2 = "FilterField";
					string text3 = "FilterValue";
					if (filterOperation.IsMultipleFilter)
					{
						text2 = "FilterFields";
						text3 = "FilterValues";
					}
					stringBuilder.Append(text2 + num);
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text));
					stringBuilder.Append("&");
					stringBuilder.Append(text3 + num);
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(filterOperation.FilterValue));
					stringBuilder.Append("&");
					if (filterOperation.IsFieldLookupId)
					{
						stringBuilder2.Append("FilterLookupId" + num);
						stringBuilder2.Append("=");
						stringBuilder2.Append(filterOperation.IsFieldLookupId ? 1 : 0);
						stringBuilder2.Append("&");
					}
					if (!string.IsNullOrEmpty(filterOperation.OperationType) && filterOperation.OperationType != "Eq")
					{
						stringBuilder2.Append("FilterOp" + num);
						stringBuilder2.Append("=");
						stringBuilder2.Append(filterOperation.OperationType);
						stringBuilder2.Append("&");
					}
					if (!string.IsNullOrEmpty(filterOperation.FilterData))
					{
						stringBuilder2.Append("FilterData" + num);
						stringBuilder2.Append("=");
						stringBuilder2.Append(filterOperation.FilterData);
						stringBuilder2.Append("&");
					}
					num++;
				}
			}
			if (stringBuilder.Length > 0 && stringBuilder2.Length > 0)
			{
				stringBuilder.Append(stringBuilder2);
			}
			if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '&')
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0401799A RID: 96666
		private string m_FilterValue;

		// Token: 0x0401799B RID: 96667
		private string m_FilterData;

		// Token: 0x0401799C RID: 96668
		private bool m_IsFieldLookupId;

		// Token: 0x0401799D RID: 96669
		private bool m_IsFromConnection;

		// Token: 0x0401799E RID: 96670
		private string m_OperationType;

		// Token: 0x0401799F RID: 96671
		private bool m_bIsFromQueryString;

		// Token: 0x040179A0 RID: 96672
		private bool m_IsMultipleFilter;
	}
}
