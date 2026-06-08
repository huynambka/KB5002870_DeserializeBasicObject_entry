using System;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IInstance
{
	DataClass DataClass { get; }

	TypeDescriptor TypeDescriptor { get; }

	object AdapterObject { get; }

	object this[string fieldName] { get; }

	object this[Field field] { get; }

	View ViewDefinition { get; }

	object Execute(MethodInstance methodToExecute, LobSystemInstance lobSystemInstance);

	object Execute(MethodInstance methodToExecute, LobSystemInstance lobSystemInstance, ref object[] overrideArgs);
}
