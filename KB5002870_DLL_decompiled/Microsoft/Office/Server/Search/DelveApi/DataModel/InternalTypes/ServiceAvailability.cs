using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

[DataContract]
internal enum ServiceAvailability
{
	[Description("Service Enabled")]
	Enabled,
	[Description("Not Flighted")]
	NotFlighted,
	[Description("No License")]
	NoLicense,
	[Description("Tenant Opted Out")]
	TenantOptedOut,
	[Description("User Opted Out")]
	UserOptedOut,
	[Description("Service Enabled with Weve")]
	EnabledWithWeve
}
