using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AuditMaskType")]
public enum SPAuditMaskType
{
	None = 0,
	CheckOut = 1,
	CheckIn = 2,
	View = 4,
	[ClientCallableMember(Name = "ObjectDelete")]
	Delete = 8,
	Update = 16,
	ProfileChange = 32,
	ChildDelete = 64,
	SchemaChange = 128,
	SecurityChange = 256,
	Undelete = 512,
	Workflow = 1024,
	Copy = 2048,
	Move = 4096,
	Search = 8192,
	All = -1
}
