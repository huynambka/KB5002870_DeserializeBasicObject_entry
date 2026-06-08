using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[DataContract]
internal class HoldDatabaseErStampInfo
{
	[DataMember]
	internal string Name { get; set; }

	[DataMember]
	internal int NumberOfRetries { get; set; }

	internal HoldDatabaseErStampInfo(string name, int numberOfRetries)
	{
		Name = name;
		NumberOfRetries = numberOfRetries;
	}
}
