using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AliasInfo : BaseInfo
{
	[DataMember]
	public int ManagedPid { get; set; }

	[DataMember]
	public int SchemaId { get; set; }

	public AliasInfo()
	{
	}

	internal AliasInfo(ManagedPropertyAlias alias)
	{
		ManagedPid = alias.ManagedPropertyPID;
		Name = alias.Name;
		SchemaId = alias.SchemaId;
	}
}
