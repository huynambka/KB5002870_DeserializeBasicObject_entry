using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PageType")]
[SubsetCallableType]
public enum PAGETYPE
{
	[ClientCallable(Name = "Invalid")]
	PAGE_INVALID = -1,
	[ClientCallable(Name = "DefaultView")]
	PAGE_DEFAULTVIEW,
	[ClientCallable(Name = "NormalView")]
	PAGE_NORMALVIEW,
	[ClientCallable(Name = "DialogView")]
	PAGE_DIALOGVIEW,
	[ClientCallable(Name = "View")]
	PAGE_VIEW,
	[ClientCallable(Name = "DisplayForm")]
	PAGE_DISPLAYFORM,
	[ClientCallable(Name = "DisplayFormDialog")]
	PAGE_DISPLAYFORMDIALOG,
	[ClientCallable(Name = "EditForm")]
	PAGE_EDITFORM,
	[ClientCallable(Name = "EditFormDialog")]
	PAGE_EDITFORMDIALOG,
	[ClientCallable(Name = "NewForm")]
	PAGE_NEWFORM,
	[ClientCallable(Name = "NewFormDialog")]
	PAGE_NEWFORMDIALOG,
	[ClientCallable(Name = "SolutionForm")]
	PAGE_SOLUTIONFORM,
	PAGE_MAXITEMS
}
