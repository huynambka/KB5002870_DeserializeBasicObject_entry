using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ICustomizableStringOwner
{
	string GetCustomValue(Enum propertyId);

	void SetCustomValue(Enum propertyId, string customValue);

	string GetDefaultValue(Enum propertyId);
}
