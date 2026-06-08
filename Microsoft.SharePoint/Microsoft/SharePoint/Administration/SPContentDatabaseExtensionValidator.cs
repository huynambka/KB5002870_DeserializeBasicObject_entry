using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000629 RID: 1577
	internal static class SPContentDatabaseExtensionValidator
	{
		// Token: 0x06003EA4 RID: 16036 RVA: 0x001FDE50 File Offset: 0x001FC050
		internal static void VerifyDatabaseCompatibility(SPContentDatabase database)
		{
			if (database == null)
			{
				throw new ArgumentNullException("database");
			}
			SPWebService contentService = SPWebService.ContentService;
			ULS.SendTraceTag(3731523U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Ensuring farm m_extensions.");
			IEnumerable<Type> registeredDatabaseExtensionTypes = contentService.RegisteredDatabaseExtensionTypes;
			SPContentDatabaseExtensionCollection.ThrowIfAnyNull<Type>(registeredDatabaseExtensionTypes);
			SPContentDatabaseExtensionCollection.ThrowIfAnyNotExtensionTypes(registeredDatabaseExtensionTypes);
			ULS.SendTraceTag(3731524U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Ensuring database m_extensions.");
			SPContentDatabaseExtensionCollection databaseExtensions = database.DatabaseExtensions;
			SPContentDatabaseExtensionCollection.ThrowIfAnyNull<SPContentDatabaseExtension>(databaseExtensions);
			SPContentDatabaseExtensionValidator.LogAndThrowIfNotSubset(registeredDatabaseExtensionTypes, databaseExtensions);
			SPContentDatabaseExtensionValidator.LogAndThrowIfVersionsIncompatible(registeredDatabaseExtensionTypes, databaseExtensions);
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x001FDED4 File Offset: 0x001FC0D4
		internal static bool IsSubset(SPContentDatabaseExtensionCollection extensions, IEnumerable<Type> registeredTypes)
		{
			ULS.ShipAssertTag(3731525U, ULSCat.msoulscat_WSS_DatabaseExtensions, extensions != null, "databaseCollection must not be null", new object[0]);
			ULS.ShipAssertTag(3731526U, ULSCat.msoulscat_WSS_DatabaseExtensions, registeredTypes != null, "farmCollection must not be null", new object[0]);
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)extensions))
			{
				if (!registeredTypes.Contains(spcontentDatabaseExtension.GetType()))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x001FDF6C File Offset: 0x001FC16C
		internal static bool AreDatabaseVersionsLessThanOrEqualToInstalledVersions(SPContentDatabaseExtensionCollection databaseCollection)
		{
			ULS.ShipAssertTag(3731527U, ULSCat.msoulscat_WSS_DatabaseExtensions, databaseCollection != null, "databaseCollection must not be null", new object[0]);
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)databaseCollection))
			{
				Version version = spcontentDatabaseExtension.Version;
				Version latestVersionKnownToFarm = spcontentDatabaseExtension.GetLatestVersionKnownToFarm();
				if (version > latestVersionKnownToFarm)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x001FDFF4 File Offset: 0x001FC1F4
		private static void LogAndThrowIfNotSubset(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
		{
			if (!SPContentDatabaseExtensionValidator.IsSubset(databaseExtensions, farmExtensionTypes))
			{
				ULS.SendTraceTag(3731528U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "The m_extensions of the database were not a subset of the m_extensions of the farm.");
				SPContentDatabaseExtensionValidator.LogExtensions(farmExtensionTypes, databaseExtensions);
				throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseExtensionsNotSubsetOfFarmExtensions", new object[0]));
			}
		}

		// Token: 0x06003EA8 RID: 16040 RVA: 0x001FE044 File Offset: 0x001FC244
		private static void LogAndThrowIfVersionsIncompatible(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
		{
			if (!SPContentDatabaseExtensionValidator.AreDatabaseVersionsLessThanOrEqualToInstalledVersions(databaseExtensions))
			{
				ULS.SendTraceTag(3731529U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "The m_extensions of the database were not at versions less than or equal to the versions of the m_extensions of the farm.");
				SPContentDatabaseExtensionValidator.LogExtensions(farmExtensionTypes, databaseExtensions);
				throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseExtensionTooNewForFarm", new object[0]));
			}
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x001FE094 File Offset: 0x001FC294
		private static void LogExtensions(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
		{
			foreach (Type type in farmExtensionTypes)
			{
				ULS.SendTraceTag(3731530U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "farm extension: {0}", new object[] { type.GetType().FullName });
			}
			foreach (SPContentDatabaseExtension spcontentDatabaseExtension in ((IEnumerable<SPContentDatabaseExtension>)databaseExtensions))
			{
				ULS.SendTraceTag(3731531U, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "database extension: {0}, value {1}, latestVersion {2}", new object[]
				{
					spcontentDatabaseExtension.GetType().FullName,
					spcontentDatabaseExtension.Version.ToString(),
					spcontentDatabaseExtension.GetLatestVersionKnownToFarm().ToString()
				});
			}
		}
	}
}
