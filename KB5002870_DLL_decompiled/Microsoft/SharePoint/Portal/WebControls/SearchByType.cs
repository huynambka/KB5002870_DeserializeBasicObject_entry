using System.Reflection;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal enum SearchByType
{
	Person,
	Category,
	Listing,
	Picture,
	STSLists,
	PictureLibrary,
	DocLibrary,
	Document,
	MaxValue
}
