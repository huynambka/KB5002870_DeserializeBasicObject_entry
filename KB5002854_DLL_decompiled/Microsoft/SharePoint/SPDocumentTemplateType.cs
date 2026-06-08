using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "DocumentTemplateType")]
[SubsetCallableType]
internal enum SPDocumentTemplateType
{
	Invalid = 0,
	Word = 1,
	Excel = 2,
	PowerPoint = 3,
	OneNote = 4,
	ExcelForm = 5,
	Visio = 8,
	Max = 9
}
