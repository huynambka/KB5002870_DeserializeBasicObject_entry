using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LobSystemInstanceStruct
{
	public uint id;

	public string name;

	public int[] lcids;

	public string[] localizedNames;

	public uint lobSystemId;

	public string[] propertyNames;

	public string[] propertyTypes;

	public string[] propertyValues;
}
