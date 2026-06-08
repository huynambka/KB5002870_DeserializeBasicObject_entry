using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[DataContract]
public class GetMoreInfoResult
{
	[DataMember]
	public string PersonalFileStorageUrl { get; set; }

	[DataMember]
	public string StorageServiceDisplayName { get; set; }
}
