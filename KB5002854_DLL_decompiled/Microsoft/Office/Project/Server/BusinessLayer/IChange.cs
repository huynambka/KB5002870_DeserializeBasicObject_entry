using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IChange
{
	SPChangeType ChangeType { get; }

	SPListItem ListItem { get; }

	Guid UniqueId { get; }
}
