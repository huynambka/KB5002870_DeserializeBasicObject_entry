using System.Collections.Generic;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class ValidationPageComparer : IComparer<IValidationPage>
{
	public int Compare(IValidationPage x, IValidationPage y)
	{
		return x.PageName.CompareTo(y.PageName);
	}
}
