using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public class SpellerSuggestion
{
	internal string pwsz;

	internal uint ichSugg;

	internal uint cchSugg;

	internal uint rating;
}
