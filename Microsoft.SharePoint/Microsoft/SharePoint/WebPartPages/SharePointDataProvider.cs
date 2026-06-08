using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED6 RID: 11990
	internal class SharePointDataProvider
	{
		// Token: 0x0601CFE2 RID: 118754 RVA: 0x009EB915 File Offset: 0x009E9B15
		public SharePointDataProvider()
		{
			this._dataSets = new ArrayList();
		}

		// Token: 0x0601CFE3 RID: 118755 RVA: 0x009EB928 File Offset: 0x009E9B28
		internal int RegisterForListData(WebPart webPart, string internalListName, string listViewID, string filter, string sort)
		{
			SharePointDataProvider.SharePointDataSet sharePointDataSet = new SharePointDataProvider.SharePointDataSet(webPart, internalListName, listViewID, filter, sort);
			return this._dataSets.Add(sharePointDataSet);
		}

		// Token: 0x0601CFE4 RID: 118756 RVA: 0x009EB950 File Offset: 0x009E9B50
		internal void Execute()
		{
			if (this._dataSets.Count == 0)
			{
				return;
			}
			int num = 0;
			foreach (object obj in this._dataSets)
			{
				SharePointDataProvider.SharePointDataSet sharePointDataSet = (SharePointDataProvider.SharePointDataSet)obj;
				WebPart dataConsumer = sharePointDataSet.DataConsumer;
				if (dataConsumer is ListViewWebPart)
				{
					if (((ListViewWebPart)dataConsumer).GetRequiresData())
					{
						((ListViewWebPart)dataConsumer).EnsureData(num);
					}
				}
				else
				{
					((ListFormWebPart)dataConsumer).EnsureData(num);
				}
				num++;
			}
			this._dataSets.Clear();
		}

		// Token: 0x040181F1 RID: 98801
		private ArrayList _dataSets;

		// Token: 0x02002ED7 RID: 11991
		private class SharePointDataSet
		{
			// Token: 0x0601CFE5 RID: 118757 RVA: 0x009EB9FC File Offset: 0x009E9BFC
			public SharePointDataSet(WebPart webPart, string internalListName, string listViewID, string filter, string sort)
			{
				this.DataConsumer = webPart;
				this.InternalListName = internalListName;
				this.ListViewID = listViewID;
				this.Filter = filter;
				this.Sort = sort;
			}

			// Token: 0x040181F2 RID: 98802
			public readonly WebPart DataConsumer;

			// Token: 0x040181F3 RID: 98803
			public readonly string InternalListName;

			// Token: 0x040181F4 RID: 98804
			public readonly string ListViewID;

			// Token: 0x040181F5 RID: 98805
			public readonly string Filter;

			// Token: 0x040181F6 RID: 98806
			public readonly string Sort;
		}
	}
}
