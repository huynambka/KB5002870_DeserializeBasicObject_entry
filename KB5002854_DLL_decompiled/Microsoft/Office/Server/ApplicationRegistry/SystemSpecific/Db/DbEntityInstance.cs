using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DbEntityInstance : AbstractEntityInstance
{
	public DbEntityInstance(SharedEntityState sharedEntityState, object adapterObject)
		: base(sharedEntityState, adapterObject)
	{
	}

	public DbEntityInstance(Entity entity, TypeDescriptor rootTypeDescriptor, object adapterObject, LobSystemInstance lobSystemInstance)
		: base(entity, rootTypeDescriptor, adapterObject, lobSystemInstance)
	{
	}

	public DbEntityInstance(MethodInstance methodInstance, object[] identifierValues, LobSystemInstance lobSystemInstance)
		: base(methodInstance, identifierValues, lobSystemInstance)
	{
	}
}
