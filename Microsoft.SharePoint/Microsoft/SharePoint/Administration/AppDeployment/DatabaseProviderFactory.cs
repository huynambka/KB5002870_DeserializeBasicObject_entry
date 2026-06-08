using System;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Administration.DatabaseProvider;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD9 RID: 3289
	internal static class DatabaseProviderFactory
	{
		// Token: 0x06008D49 RID: 36169 RVA: 0x003E01A4 File Offset: 0x003DE3A4
		internal static IDatabaseProvider Create(object[] args)
		{
			string text = DatabaseProviderFactory.GetFullyQualifiedTypeName();
			BindingFlags bindingFlags = BindingFlags.Default;
			if (args != null)
			{
				text = DatabaseProviderFactory.GetPublicAzureFullyQualifiedTypeName();
				bindingFlags = BindingFlags.Instance | BindingFlags.NonPublic;
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered", new object[0]));
			}
			ULS.SendTraceTag(4995078U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "DatabaseProviderFactory: Creating database provider of type '{0}'", new object[] { text });
			return ObjectInstanceCreator<IDatabaseProvider>.CreateInstance(text, "DatabaseProviderLoadError", args, bindingFlags);
		}

		// Token: 0x06008D4A RID: 36170 RVA: 0x003E0218 File Offset: 0x003DE418
		private static string GetFullyQualifiedTypeName()
		{
			DatabaseProviderTypePersistedObject databaseProviderTypePersistedObject = DatabaseProviderFactory.GetDatabaseProviderTypePersistedObject();
			if (databaseProviderTypePersistedObject == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered", new object[0]));
			}
			return databaseProviderTypePersistedObject.ProviderAssemblyQualifiedTypeName;
		}

		// Token: 0x06008D4B RID: 36171 RVA: 0x003E0258 File Offset: 0x003DE458
		private static string GetPublicAzureFullyQualifiedTypeName()
		{
			DatabaseProviderTypePersistedObject databaseProviderTypePersistedObject = DatabaseProviderFactory.GetDatabaseProviderTypePersistedObject();
			if (databaseProviderTypePersistedObject == null)
			{
				ULS.SendTraceTag(4995079U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "DatabaseProviderFactory: Public Azure database provider type not registered");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseProviderNotRegistered", new object[0]));
			}
			return databaseProviderTypePersistedObject.WindowsAzureProviderAssemblyQualifiedTypeName;
		}

		// Token: 0x06008D4C RID: 36172 RVA: 0x003E02AC File Offset: 0x003DE4AC
		private static DatabaseProviderTypePersistedObject GetDatabaseProviderTypePersistedObject()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			return localOrThrow.GetObject(DatabaseProviderConstants.DatabaseProviderTypePersistedObjectGuid) as DatabaseProviderTypePersistedObject;
		}
	}
}
