using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IEntityInstance : IInstance
{
	Entity Entity { get; }

	DataTable EntityAsDataTable { get; }

	DataTable EntityAsFormattedDataTable { get; }

	IList<object> GetIdentifierValues();

	object GetFormatted(Field field);

	object GetFormatted(string fieldName);

	DataRow EntityAsDataRow(DataTable tableToAddRowTo);

	DataRow EntityAsFormattedDataRow(DataTable tableToAddRowTo);

	IEntityInstance GetView(string viewName);

	IEntityInstanceEnumerator GetAssociatedInstances(string associationName);

	IEntityInstanceEnumerator GetAssociatedInstances(Association association);

	string GetActionUrl(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action action);

	IEntityInstanceEnumerator GetAssociatedInstances(Association association, FilterCollection filters);
}
