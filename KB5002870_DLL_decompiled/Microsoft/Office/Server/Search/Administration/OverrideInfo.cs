using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OverrideInfo : BaseInfo
{
	[DataMember]
	public int ManagedPid { get; set; }

	[DataMember]
	public int SchemaId { get; set; }

	[DataMember]
	public bool MappingsOverridden { get; set; }

	[DataMember]
	public bool AliasesOverridden { get; set; }

	[DataMember]
	public bool TokenNormalization { get; set; }

	[DataMember]
	public string ExtraProperties { get; set; }

	[DataMember]
	public int EntityExtractorBitMap { get; set; }

	internal OverrideInfo(ManagedPropertyOverride managedPropertyOverride)
	{
		ManagedPid = managedPropertyOverride.ManagedPropertyPid;
		SchemaId = managedPropertyOverride.SchemaId;
		Name = ManagedPid.ToString();
		MappingsOverridden = managedPropertyOverride.MappingsOverridden;
		AliasesOverridden = managedPropertyOverride.AliasesOverridden;
		TokenNormalization = managedPropertyOverride.TokenNormalization;
		ExtraProperties = managedPropertyOverride.ExtraProperties;
		EntityExtractorBitMap = managedPropertyOverride.EntityExtractorBitMap;
	}
}
