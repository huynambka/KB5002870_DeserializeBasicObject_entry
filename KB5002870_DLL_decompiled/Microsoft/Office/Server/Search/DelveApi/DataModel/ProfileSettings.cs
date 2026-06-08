using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ProfileSettings : IVersionable<ProfileSettings>
{
	[DataMember]
	public string BackgroundPhotoType { get; set; }

	[DataMember]
	public int BackgroundPhotoOffsetX { get; set; }

	[DataMember]
	public int BackgroundPhotoOffsetY { get; set; }

	public ProfileSettings ToVersion(int version)
	{
		return this;
	}
}
