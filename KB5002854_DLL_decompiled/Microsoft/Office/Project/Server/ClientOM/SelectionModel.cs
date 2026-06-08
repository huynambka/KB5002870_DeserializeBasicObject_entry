using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.ClientOM;

[ComVisible(false)]
public enum SelectionModel
{
	SelectAndForget = 1,
	SingleSelect,
	MultiSelect,
	MultiSelectWithOkCancel
}
