using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DataContract]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class VideoRendition
{
	[DataMember]
	public string Label { get; set; }

	[DataMember]
	public Uri Source { get; set; }

	[DataMember]
	public string Codec { get; set; }

	public VideoRendition(string label, Uri source, string codec)
	{
		Label = label;
		Source = source;
		Codec = codec;
	}
}
