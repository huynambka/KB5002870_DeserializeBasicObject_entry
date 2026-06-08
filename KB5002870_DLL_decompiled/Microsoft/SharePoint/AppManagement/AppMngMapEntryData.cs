using System.Runtime.Serialization;

namespace Microsoft.SharePoint.AppManagement;

[DataContract(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class AppMngMapEntryData
{
	[DataMember]
	public byte[] CompositeKeyStart { get; set; }

	[DataMember]
	public byte[] CompositeKeyEnd { get; set; }

	[DataMember]
	public string ConnectionString { get; set; }

	[DataMember]
	public bool IsSqlAzure { get; set; }
}
