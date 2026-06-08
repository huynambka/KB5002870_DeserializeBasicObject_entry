using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class WikiPageEventArgs : EventArgs
{
}
