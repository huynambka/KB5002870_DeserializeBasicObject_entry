using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPChangeFileFragment : SPChange
{
	public Guid WebId => base.InternalWebId;

	public Guid ListId => base.InternalListId;

	public Guid DocId => base.InternalUniqueId;

	[PoundPercentUnsafe(ID = "9494d2c0-5be8-4d41-ad9a-11f2f638cc95", AlternateNotImplemented = true)]
	internal string ServerRelativeUrl => "/" + base.InternalUrl;

	internal SPChangeFileFragment(SPChangeCollection changes, ArrayList rows, int rowIndex)
		: base(changes, rows, rowIndex)
	{
	}
}
