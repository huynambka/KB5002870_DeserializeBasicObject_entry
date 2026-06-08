using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration.CrossFarm;

[DataContract]
[Guid("9F3B3B6A-9043-4F97-B7C9-E557567B8D5F")]
internal class AddCrossFarmMessageResponse
{
	[DataMember(Name = "value")]
	public bool Result { get; set; }
}
