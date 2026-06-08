using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class CreatePackageResult : ServiceResult
{
	[DataMember]
	public string PackageId { get; set; }

	public CreatePackageResult()
	{
	}

	internal CreatePackageResult(string packageId)
	{
		PackageId = packageId;
	}
}
