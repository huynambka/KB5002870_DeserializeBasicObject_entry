using System.Reflection;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal enum EPage
{
	SPCatSec,
	SPCatEditPerm,
	SPCatAddPerm,
	SPEditCategory,
	SPNewListing,
	CatMan,
	QuickLinks,
	Profile,
	Home,
	Search,
	SubCtr,
	Error
}
