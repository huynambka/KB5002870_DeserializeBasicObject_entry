using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal delegate void SPSiteCacheChangeEventHandler(object sender, SPSiteCacheEntryChangeEventArgs e);
