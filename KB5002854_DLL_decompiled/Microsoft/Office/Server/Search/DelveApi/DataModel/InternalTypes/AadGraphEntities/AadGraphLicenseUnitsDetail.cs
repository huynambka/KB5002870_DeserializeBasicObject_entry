using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal class AadGraphLicenseUnitsDetail
{
	[DataMember(Name = "enabled")]
	public int Enabled { get; set; }

	[DataMember(Name = "suspended")]
	public int Suspended { get; set; }

	[DataMember(Name = "warning")]
	public int Warning { get; set; }
}
