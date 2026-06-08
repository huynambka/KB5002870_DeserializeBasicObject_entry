using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal enum ManifestType
{
	FrontEnd,
	Microservice
}
