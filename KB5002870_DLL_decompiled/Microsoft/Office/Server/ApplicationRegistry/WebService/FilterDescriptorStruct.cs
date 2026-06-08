using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FilterDescriptorStruct
{
	public uint id;

	public string name;

	public string typeName;

	public uint methodId;

	public int[] lcids;

	public string[] localizedNames;

	public string[] propertyNames;

	public string[] propertyTypes;

	public string[] propertyValues;
}
