using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MethodInstanceStruct
{
	public uint id;

	public string name;

	public uint methodId;

	public uint returnTypeDescriptorId;

	public MethodInstanceType methodInstanceType;

	public int[] lcids;

	public string[] localizedNames;

	public string[] propertyNames;

	public string[] propertyTypes;

	public string[] propertyValues;
}
