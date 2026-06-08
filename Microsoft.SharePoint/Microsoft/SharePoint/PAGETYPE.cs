using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001497 RID: 5271
	[ClientCallableType(Name = "PageType")]
	[SubsetCallableType]
	public enum PAGETYPE
	{
		// Token: 0x040086F4 RID: 34548
		[ClientCallable(Name = "Invalid")]
		PAGE_INVALID = -1,
		// Token: 0x040086F5 RID: 34549
		[ClientCallable(Name = "DefaultView")]
		PAGE_DEFAULTVIEW,
		// Token: 0x040086F6 RID: 34550
		[ClientCallable(Name = "NormalView")]
		PAGE_NORMALVIEW,
		// Token: 0x040086F7 RID: 34551
		[ClientCallable(Name = "DialogView")]
		PAGE_DIALOGVIEW,
		// Token: 0x040086F8 RID: 34552
		[ClientCallable(Name = "View")]
		PAGE_VIEW,
		// Token: 0x040086F9 RID: 34553
		[ClientCallable(Name = "DisplayForm")]
		PAGE_DISPLAYFORM,
		// Token: 0x040086FA RID: 34554
		[ClientCallable(Name = "DisplayFormDialog")]
		PAGE_DISPLAYFORMDIALOG,
		// Token: 0x040086FB RID: 34555
		[ClientCallable(Name = "EditForm")]
		PAGE_EDITFORM,
		// Token: 0x040086FC RID: 34556
		[ClientCallable(Name = "EditFormDialog")]
		PAGE_EDITFORMDIALOG,
		// Token: 0x040086FD RID: 34557
		[ClientCallable(Name = "NewForm")]
		PAGE_NEWFORM,
		// Token: 0x040086FE RID: 34558
		[ClientCallable(Name = "NewFormDialog")]
		PAGE_NEWFORMDIALOG,
		// Token: 0x040086FF RID: 34559
		[ClientCallable(Name = "SolutionForm")]
		PAGE_SOLUTIONFORM,
		// Token: 0x04008700 RID: 34560
		PAGE_MAXITEMS
	}
}
