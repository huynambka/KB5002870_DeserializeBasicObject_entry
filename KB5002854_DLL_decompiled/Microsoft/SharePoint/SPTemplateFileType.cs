using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "TemplateFileType", ServerTypeId = "{a27c3f63-3162-44dd-915f-fcaf888e8a8b}")]
[SubsetCallableType]
public enum SPTemplateFileType
{
	Invalid = -1,
	StandardPage,
	WikiPage,
	FormPage,
	ClientSidePage
}
