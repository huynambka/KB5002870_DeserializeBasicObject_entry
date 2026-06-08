using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2011/01")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AnalyticsItemDataBatch
{
	internal const int MaxBatchSize = 1000;

	private List<AnalyticsItemData> _items;

	private ContinuationTokenItemData _token;

	[DataMember]
	public List<AnalyticsItemData> Items
	{
		get
		{
			return _items;
		}
		private set
		{
			_items = value;
		}
	}

	[DataMember]
	public ContinuationTokenItemData Token
	{
		get
		{
			return _token;
		}
		private set
		{
			_token = value;
		}
	}

	internal AnalyticsItemDataBatch(ContinuationTokenItemData token)
		: this(1000, token)
	{
	}

	internal AnalyticsItemDataBatch(int batchSize, ContinuationTokenItemData token)
	{
		_items = new List<AnalyticsItemData>(batchSize);
		_token = new ContinuationTokenItemData(token);
	}
}
