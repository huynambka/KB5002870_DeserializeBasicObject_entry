using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.DocumentPreview;

[DataContract]
internal class SupportedTypes
{
	[DataMember]
	public IList<DocumentType> DocumentTypes { get; set; }
}
