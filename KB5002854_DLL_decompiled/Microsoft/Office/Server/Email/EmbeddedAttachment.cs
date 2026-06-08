using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Email;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class EmbeddedAttachment
{
	internal Stream ContentStream { get; set; }

	internal string ContentId { get; set; }

	internal string ContentType { get; set; }

	internal EmbeddedAttachment(Stream contentStream, string contentId, string contentType)
	{
		ContentStream = contentStream;
		ContentId = contentId;
		ContentType = contentType;
	}
}
