using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class Constants
{
	internal static uint MaximumNumberOfDeviceChannels => 10u;

	internal static uint MaximumNumberOfUserAgentSubstringsPerChannel => 150u;

	internal static string QueryStringAndCookieKey => "DeviceChannel";
}
