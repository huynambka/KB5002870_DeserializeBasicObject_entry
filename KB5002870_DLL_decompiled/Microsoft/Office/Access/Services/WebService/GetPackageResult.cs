using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class GetPackageResult : ServiceResult
{
	[DataMember]
	public PackageStatus Status { get; set; }

	[DataMember]
	public string Data { get; set; }

	public GetPackageResult()
	{
	}

	internal GetPackageResult(PackageStatus status, string data)
	{
		Status = status;
		Data = data;
	}
}
