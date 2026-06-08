using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckContainerResponse
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string HostUrl { get; set; }

	[DataMember]
	public string SharingUrl { get; set; }

	[DataMember]
	public bool UserCanCreateChildContainer { get; set; }

	[DataMember]
	public bool UserCanCreateChildFile { get; set; }

	[DataMember]
	public bool UserCanDelete { get; set; }

	[DataMember]
	public bool UserCanRename { get; set; }

	[DataMember]
	public bool UserCanReview { get; set; }

	[DataMember]
	public bool IsEduUser { get; set; }

	[DataMember]
	public bool LicenseCheckForEditIsEnabled { get; set; }

	[DataMember]
	public string[] SupportedShareUrlTypes { get; set; }

	[DataMember]
	public long AccessTokenExpiry { get; set; }

	public WopiCheckContainerResponse()
	{
		Name = string.Empty;
		HostUrl = string.Empty;
		SharingUrl = string.Empty;
		UserCanCreateChildFile = false;
		UserCanCreateChildContainer = false;
		UserCanDelete = false;
		UserCanRename = false;
		UserCanReview = false;
		IsEduUser = false;
		LicenseCheckForEditIsEnabled = false;
		SupportedShareUrlTypes = new string[0];
		AccessTokenExpiry = 0L;
	}
}
