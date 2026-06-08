using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemFormUpdateValue", ServerTypeId = "{03745A5A-2400-440e-92D6-DAD4AFEE30A6}", ValueObject = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPListItemFormUpdateValue : ICloneable
{
	[ClientCallable]
	public string FieldName { get; set; }

	[ClientCallable]
	public string FieldValue { get; set; }

	[ClientCallable]
	public bool HasException { get; set; }

	[ClientCallable]
	public string ErrorMessage { get; set; }

	[ClientCallable]
	public int ItemId { get; set; }

	[ClientCallable]
	public SPListItemFormUpdateValue()
	{
	}

	public object Clone()
	{
		return MemberwiseClone();
	}
}
