using System;
using System.Xml.Serialization;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.Internal;

public class ScopedDocIdWorkItemPayload
{
	public Guid WebId;

	public Guid ListId;

	public string ContentTypeId;

	[XmlIgnore]
	public SPContentTypeId SPContentTypeId;

	public Guid ListItemId;
}
