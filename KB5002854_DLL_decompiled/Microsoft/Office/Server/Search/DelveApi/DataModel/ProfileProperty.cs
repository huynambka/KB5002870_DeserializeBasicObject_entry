using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ProfileProperty : IVersionable<ProfileProperty>
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Privacy { get; set; }

	[DataMember]
	public ProfilePropertyValue[] Values { get; set; }

	public ProfileProperty ToVersion(int version)
	{
		return this;
	}
}
