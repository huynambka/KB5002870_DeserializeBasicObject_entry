using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ProfilePropertyValue : IVersionable<ProfilePropertyValue>
{
	[DataMember]
	public object Value { get; set; }

	[DataMember]
	public string TermId { get; set; }

	public ProfilePropertyValue ToVersion(int version)
	{
		return this;
	}
}
