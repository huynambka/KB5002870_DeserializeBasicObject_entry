using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TypeDescriptorCollection : List<TypeDescriptor>
{
	public TypeDescriptorCollection()
	{
	}

	public TypeDescriptorCollection(int capacity)
		: base(capacity)
	{
	}
}
