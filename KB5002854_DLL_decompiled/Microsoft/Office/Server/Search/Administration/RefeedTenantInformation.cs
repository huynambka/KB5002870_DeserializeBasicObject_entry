using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class RefeedTenantInformation
{
	[DataMember]
	public string TenantId { get; set; }

	[DataMember]
	public long Documents { get; set; }

	public RefeedTenantInformation()
	{
		TenantId = string.Empty;
		Documents = 0L;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TenantId: {0}, Documents:{1} \n", new object[2] { TenantId, Documents });
	}
}
