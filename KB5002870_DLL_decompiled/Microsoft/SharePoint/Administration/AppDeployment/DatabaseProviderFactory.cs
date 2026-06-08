using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Administration.DatabaseProvider;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class DatabaseProviderFactory
{
	internal static IDatabaseProvider Create(object[] args)
	{
		string text = GetFullyQualifiedTypeName();
		BindingFlags flags = BindingFlags.Default;
		if (args != null)
		{
			text = GetPublicAzureFullyQualifiedTypeName();
			flags = BindingFlags.Instance | BindingFlags.NonPublic;
		}
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered"));
		}
		ULS.SendTraceTag(4995078u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DatabaseProviderFactory: Creating database provider of type '{0}'", text);
		return ObjectInstanceCreator<IDatabaseProvider>.CreateInstance(text, "DatabaseProviderLoadError", args, flags);
	}

	private static string GetFullyQualifiedTypeName()
	{
		DatabaseProviderTypePersistedObject databaseProviderTypePersistedObject = GetDatabaseProviderTypePersistedObject();
		if (databaseProviderTypePersistedObject == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered"));
		}
		return databaseProviderTypePersistedObject.ProviderAssemblyQualifiedTypeName;
	}

	private static string GetPublicAzureFullyQualifiedTypeName()
	{
		DatabaseProviderTypePersistedObject databaseProviderTypePersistedObject = GetDatabaseProviderTypePersistedObject();
		if (databaseProviderTypePersistedObject == null)
		{
			ULS.SendTraceTag(4995079u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "DatabaseProviderFactory: Public Azure database provider type not registered");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered"));
		}
		return databaseProviderTypePersistedObject.WindowsAzureProviderAssemblyQualifiedTypeName;
	}

	private static DatabaseProviderTypePersistedObject GetDatabaseProviderTypePersistedObject()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		return localOrThrow.GetObject(DatabaseProviderConstants.DatabaseProviderTypePersistedObjectGuid) as DatabaseProviderTypePersistedObject;
	}
}
