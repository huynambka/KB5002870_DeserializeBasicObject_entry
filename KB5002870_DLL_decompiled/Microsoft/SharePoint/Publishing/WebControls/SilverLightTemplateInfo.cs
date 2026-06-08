using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Publishing.WebControls;

[DataContract]
internal class SilverLightTemplateInfo
{
	[DataMember]
	public string title { get; set; }

	[DataMember]
	public Uri url { get; set; }
}
