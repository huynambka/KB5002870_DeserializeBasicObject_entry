using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing;

[Obsolete("The Microsoft.SharePoint.Publishing.MappingsFileBasePage class has been deprecated and should not be used.")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class MappingsFileBasePage : Microsoft.SharePoint.Publishing.Internal.WebControls.MappingsFileBasePage
{
}
