using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AttachmentCreationInformation", ServerTypeId = "edf6309c-8142-4133-921e-4d6aec35550d", ValueObject = true)]
internal class SPAttachmentCreationInformation
{
	[ClientCallable]
	public string FileName { get; set; }

	[ClientCallable]
	public Stream ContentStream { get; set; }
}
