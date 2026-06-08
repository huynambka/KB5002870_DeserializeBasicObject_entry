using System.Collections;

namespace Microsoft.SharePoint.WebPartPages;

internal class SharePointDataProvider
{
	private class SharePointDataSet
	{
		public readonly WebPart DataConsumer;

		public readonly string InternalListName;

		public readonly string ListViewID;

		public readonly string Filter;

		public readonly string Sort;

		public SharePointDataSet(WebPart webPart, string internalListName, string listViewID, string filter, string sort)
		{
			DataConsumer = webPart;
			InternalListName = internalListName;
			ListViewID = listViewID;
			Filter = filter;
			Sort = sort;
		}
	}

	private ArrayList _dataSets;

	public SharePointDataProvider()
	{
		_dataSets = new ArrayList();
	}

	internal int RegisterForListData(WebPart webPart, string internalListName, string listViewID, string filter, string sort)
	{
		SharePointDataSet value = new SharePointDataSet(webPart, internalListName, listViewID, filter, sort);
		return _dataSets.Add(value);
	}

	internal void Execute()
	{
		if (_dataSets.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (SharePointDataSet dataSet in _dataSets)
		{
			WebPart dataConsumer = dataSet.DataConsumer;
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
		_dataSets.Clear();
	}
}
