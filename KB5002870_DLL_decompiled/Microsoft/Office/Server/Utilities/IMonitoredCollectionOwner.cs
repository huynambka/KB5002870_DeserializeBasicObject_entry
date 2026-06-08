using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IMonitoredCollectionOwner<T>
{
	IList<T> InternalList { get; }

	void OnMonitoredCollectionChanged(IList<T> list);

	void OnMonitoredCollectionValidateItem(IList<T> list, T item);
}
