using System;

namespace Microsoft.Office.Access.SharedClient;

[Imported]
public class CurrentUserPermissions
{
	[IntrinsicProperty]
	[PreserveCase]
	public bool Read { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool Write { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool Author { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public bool IsAuthenticated { get; set; }
}
