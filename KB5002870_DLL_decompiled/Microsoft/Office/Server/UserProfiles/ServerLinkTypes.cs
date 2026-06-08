using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ServerLinkTypes
{
	public const long AssetLibrary = 268435456L;

	public const long BigDocumentRepository = 16777216L;

	public const long DataConnectionLibrary = 67108864L;

	public const long DocumentLibrary = 33554432L;

	public const long MySiteDocumentLibrary = 144115188075855872L;

	public const long MySitePersonalDocLibSync = 288230376151711744L;

	public const long MySiteSharedDocLibSync = 576460752303423488L;

	public const long None = 0L;

	public const long PersonalSite = 2L;

	public const long PortalSite = 4L;

	public const long ProcessRepository = 536870912L;

	public const long ProfileSite = 72057594037927936L;

	public const long ProjectWorkspace = 8L;

	public const long SharePointSite = 1L;

	public const long SlideLibrary = 134217728L;

	public const long TemplateSource = 1152921504606846976L;
}
