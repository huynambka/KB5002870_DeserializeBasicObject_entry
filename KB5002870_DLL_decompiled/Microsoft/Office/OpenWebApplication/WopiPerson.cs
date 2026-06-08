using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiPerson
{
	[DataMember]
	public string Email { get; set; }

	[DataMember]
	public string Id { get; set; }

	[DataMember]
	public string Provider { get; set; }

	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string PictureUrl { get; set; }

	[DataMember]
	public string[] Roles { get; set; }

	[DataMember]
	public string HostEmail { get; set; }

	[DataMember]
	public string HostId { get; set; }

	[DataMember]
	public string HostProvider { get; set; }

	[DataMember]
	public string HostName { get; set; }

	[DataMember]
	public string HostPictureUrl { get; set; }

	[DataMember]
	public string[] HostRoles { get; set; }

	public WopiPerson()
	{
		Email = string.Empty;
		Id = string.Empty;
		Provider = string.Empty;
		Name = string.Empty;
		PictureUrl = string.Empty;
		Roles = new string[0];
		HostEmail = string.Empty;
		HostId = string.Empty;
		HostProvider = string.Empty;
		HostName = string.Empty;
		HostPictureUrl = string.Empty;
		HostRoles = new string[0];
	}
}
