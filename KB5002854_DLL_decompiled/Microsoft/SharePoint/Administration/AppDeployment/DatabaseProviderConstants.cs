using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class DatabaseProviderConstants
{
	private static Guid databaseProviderTypePersistedObjectGuid = new Guid("281068A2-B51F-4DF1-82CA-53CAD1133713");

	public static Guid DatabaseProviderTypePersistedObjectGuid => databaseProviderTypePersistedObjectGuid;

	public static string DatabaseProviderTypePersistedObjectName => "DatabaseProviderTypePersistedObject";
}
