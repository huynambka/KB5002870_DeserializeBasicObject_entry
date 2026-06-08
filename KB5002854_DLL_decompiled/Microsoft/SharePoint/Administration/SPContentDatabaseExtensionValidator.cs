using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

internal static class SPContentDatabaseExtensionValidator
{
	internal static void VerifyDatabaseCompatibility(SPContentDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		SPWebService contentService = SPWebService.ContentService;
		ULS.SendTraceTag(3731523u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Ensuring farm m_extensions.");
		IEnumerable<Type> registeredDatabaseExtensionTypes = contentService.RegisteredDatabaseExtensionTypes;
		SPContentDatabaseExtensionCollection.ThrowIfAnyNull(registeredDatabaseExtensionTypes);
		SPContentDatabaseExtensionCollection.ThrowIfAnyNotExtensionTypes(registeredDatabaseExtensionTypes);
		ULS.SendTraceTag(3731524u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.Medium, "Ensuring database m_extensions.");
		SPContentDatabaseExtensionCollection databaseExtensions = database.DatabaseExtensions;
		SPContentDatabaseExtensionCollection.ThrowIfAnyNull(databaseExtensions);
		LogAndThrowIfNotSubset(registeredDatabaseExtensionTypes, databaseExtensions);
		LogAndThrowIfVersionsIncompatible(registeredDatabaseExtensionTypes, databaseExtensions);
	}

	internal static bool IsSubset(SPContentDatabaseExtensionCollection extensions, IEnumerable<Type> registeredTypes)
	{
		ULS.ShipAssertTag(3731525u, ULSCat.msoulscat_WSS_DatabaseExtensions, extensions != null, "databaseCollection must not be null");
		ULS.ShipAssertTag(3731526u, ULSCat.msoulscat_WSS_DatabaseExtensions, registeredTypes != null, "farmCollection must not be null");
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)extensions)
		{
			if (!registeredTypes.Contains(item.GetType()))
			{
				return false;
			}
		}
		return true;
	}

	internal static bool AreDatabaseVersionsLessThanOrEqualToInstalledVersions(SPContentDatabaseExtensionCollection databaseCollection)
	{
		ULS.ShipAssertTag(3731527u, ULSCat.msoulscat_WSS_DatabaseExtensions, databaseCollection != null, "databaseCollection must not be null");
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)databaseCollection)
		{
			Version version = item.Version;
			Version latestVersionKnownToFarm = item.GetLatestVersionKnownToFarm();
			if (version > latestVersionKnownToFarm)
			{
				return false;
			}
		}
		return true;
	}

	private static void LogAndThrowIfNotSubset(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
	{
		if (!IsSubset(databaseExtensions, farmExtensionTypes))
		{
			ULS.SendTraceTag(3731528u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "The m_extensions of the database were not a subset of the m_extensions of the farm.");
			LogExtensions(farmExtensionTypes, databaseExtensions);
			throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseExtensionsNotSubsetOfFarmExtensions"));
		}
	}

	private static void LogAndThrowIfVersionsIncompatible(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
	{
		if (!AreDatabaseVersionsLessThanOrEqualToInstalledVersions(databaseExtensions))
		{
			ULS.SendTraceTag(3731529u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "The m_extensions of the database were not at versions less than or equal to the versions of the m_extensions of the farm.");
			LogExtensions(farmExtensionTypes, databaseExtensions);
			throw new SPUpgradeException(SPResource.GetString(CultureInfo.CurrentUICulture, "DatabaseExtensionTooNewForFarm"));
		}
	}

	private static void LogExtensions(IEnumerable<Type> farmExtensionTypes, SPContentDatabaseExtensionCollection databaseExtensions)
	{
		foreach (Type farmExtensionType in farmExtensionTypes)
		{
			ULS.SendTraceTag(3731530u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "farm extension: {0}", farmExtensionType.GetType().FullName);
		}
		foreach (SPContentDatabaseExtension item in (IEnumerable<SPContentDatabaseExtension>)databaseExtensions)
		{
			ULS.SendTraceTag(3731531u, ULSCat.msoulscat_WSS_DatabaseExtensions, ULSTraceLevel.High, "database extension: {0}, value {1}, latestVersion {2}", item.GetType().FullName, item.Version.ToString(), item.GetLatestVersionKnownToFarm().ToString());
		}
	}
}
