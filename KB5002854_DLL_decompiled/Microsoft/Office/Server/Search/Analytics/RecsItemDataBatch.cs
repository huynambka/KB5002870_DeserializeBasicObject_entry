using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RecsItemDataBatch
{
	private List<RecsItemData> _items;

	private ContinuationTokenItemData _token;

	public List<RecsItemData> Items => _items;

	public ContinuationTokenItemData Token => _token;

	internal RecsItemDataBatch(ContinuationTokenItemData token)
	{
		_items = new List<RecsItemData>(1000);
		_token = new ContinuationTokenItemData(token);
	}
}
