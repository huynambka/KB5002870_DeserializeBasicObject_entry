using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal struct DocumentTemplateInformation
{
	public SPDocumentTemplateType type;

	public string extension;

	public string filePath;

	public SPWOPIAction action;

	public DocumentTemplateInformation(SPDocumentTemplateType type, string extension, string filePath, SPWOPIAction action = SPWOPIAction.EditNew)
	{
		this.type = type;
		this.extension = extension;
		this.filePath = filePath;
		this.action = action;
	}
}
