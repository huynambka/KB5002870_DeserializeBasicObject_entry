using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Access.Services.MossHost;

internal static class ExpFeatureIdExtensions
{
	public static ExpFeatureId ToExpFeatureId(this AccessFeatureId value)
	{
		switch (value)
		{
		case AccessFeatureId.AccessAppForOffice:
			return ExpFeatureId.AccessAppForOffice;
		case AccessFeatureId.AccessADSNoCache:
			return ExpFeatureId.AccessADSNoCache;
		case AccessFeatureId.AccessFormsOverSPLists:
			return ExpFeatureId.AccessFormsOverSPLists;
		case AccessFeatureId.AccessAppForOfficeStore:
			return ExpFeatureId.AccessAppForOfficeStore;
		case AccessFeatureId.AccessWebDesigner:
			return ExpFeatureId.AccessWebDesigner;
		case AccessFeatureId.AccessRaddata:
			return ExpFeatureId.AccessRaddata;
		case AccessFeatureId.AccessEnableBrowserTelemetry:
			return ExpFeatureId.AccessEnableBrowserTelemetry;
		case AccessFeatureId.AccessODataForLegacyForms:
			return ExpFeatureId.AccessODataForLegacyForms;
		case AccessFeatureId.AccessODataConsumption:
			return ExpFeatureId.AccessODataConsumption;
		case AccessFeatureId.AccessOrphanDetection:
			return ExpFeatureId.AccessOrphanDetection;
		case AccessFeatureId.AccessPerformanceLoggingSerializeDatatable:
			return ExpFeatureId.AccessPerformanceLoggingSerializeDatatable;
		case AccessFeatureId.AccessShowErrorMessage:
			return ExpFeatureId.AccessShowErrorMessage;
		case AccessFeatureId.AccessClientSideParse:
			return ExpFeatureId.AccessClientSideParse;
		case AccessFeatureId.AccessSterlingServerSupport:
			return ExpFeatureId.AccessSterlingServerSupport;
		case AccessFeatureId.AccessDeleteImageColumnBugFix:
			return ExpFeatureId.AccessDeleteImageColumnBugFix;
		case AccessFeatureId.AccessForGov:
			return ExpFeatureId.AccessForGov;
		case AccessFeatureId.AccessSchemaUpgraderV2:
			return ExpFeatureId.AccessSchemaUpgraderV2;
		case AccessFeatureId.AccessServerLockPerfFix:
			return ExpFeatureId.AccessServerLockPerfFix;
		case AccessFeatureId.AccessResourceCatalog:
			return ExpFeatureId.AccessResourceCatalog;
		case AccessFeatureId.AccessResourceCatalogUseLatest:
			return ExpFeatureId.AccessResourceCatalogUseLatest;
		case AccessFeatureId.AccessAdsHealthCheck:
			return ExpFeatureId.AccessAdsHealthCheck;
		case AccessFeatureId.AccessODataGetSubForm:
			return ExpFeatureId.AccessODataGetSubForm;
		case AccessFeatureId.AccessDomainFramework:
			return ExpFeatureId.AccessDomainFramework;
		case AccessFeatureId.AccessODataETag:
			return ExpFeatureId.AccessODataETag;
		case AccessFeatureId.AccessPingSecureStore:
			return ExpFeatureId.AccessPingSecureStore;
		case AccessFeatureId.AccessResponsiveForms:
			return ExpFeatureId.AccessResponsiveForms;
		case AccessFeatureId.AccessDomainFrameworkConsumption:
			return ExpFeatureId.AccessDomainFrameworkConsumption;
		case AccessFeatureId.AccessReduceSqlRoundtrips:
			return ExpFeatureId.AccessReduceSqlRoundtrips;
		case AccessFeatureId.AccessDRWaitBeforeDelete:
			return ExpFeatureId.AccessDRWaitBeforeDelete;
		case AccessFeatureId.AccessEditRecordCompilerFix:
			return ExpFeatureId.AccessEditRecordCompilerFix;
		case AccessFeatureId.AccessReplaceRelativeURL:
			return ExpFeatureId.AccessReplaceRelativeURL;
		case AccessFeatureId.AccessDatabasePreCreation:
			return ExpFeatureId.AccessDatabasePreCreation;
		case AccessFeatureId.AccessLinkedTablePerfAB:
			return ExpFeatureId.AccessLinkedTablePerfAB;
		case AccessFeatureId.AccessServicesDeprecationWarning:
			return ExpFeatureId.AccessServicesDeprecationWarning;
		case AccessFeatureId.AccessPassSelectAllQueryExecutionPlan:
			return ExpFeatureId.AccessPassSelectAllQueryExecutionPlan;
		case AccessFeatureId.AccessServicesDisallowedByDefault:
			return ExpFeatureId.AccessServicesDisallowedByDefault;
		case AccessFeatureId.AccessPackageAppTimerJob:
			return ExpFeatureId.AccessPackageAppTimerJob;
		case AccessFeatureId.AccessEnablePackageAppInOrphanAppDetection:
			return ExpFeatureId.AccessEnablePackageAppInOrphanAppDetection;
		case AccessFeatureId.AccessServicesExtended:
			return ExpFeatureId.AccessServicesExtended;
		case AccessFeatureId.AccessPackageAllApps:
			return ExpFeatureId.AccessPackageAllApps;
		case AccessFeatureId.AccessServicesDeprecationWarningUpdate:
			return ExpFeatureId.AccessServicesDeprecationWarningUpdate;
		case AccessFeatureId.AccessServicesSetDatabasesAsReadOnly:
			return ExpFeatureId.AccessServicesSetDatabasesAsReadOnly;
		case AccessFeatureId.AccessServicesSetDatabasesAsReadOnlyEngaged:
			return ExpFeatureId.AccessServicesSetDatabasesAsReadOnlyEngaged;
		case AccessFeatureId.AccessServicesBlockExternalConnections:
			return ExpFeatureId.AccessServicesBlockExternalConnections;
		case AccessFeatureId.AccessServicesBlockExternalConnectionsEngaged:
			return ExpFeatureId.AccessServicesBlockExternalConnectionsEngaged;
		case AccessFeatureId.AccessServicesUninstallApps:
			return ExpFeatureId.AccessServicesUninstallApps;
		case AccessFeatureId.AccessServicesUninstallAppsEngaged:
			return ExpFeatureId.AccessServicesUninstallAppsEngaged;
		case AccessFeatureId.AccessServicesBlockAppAccess:
			return ExpFeatureId.AccessServicesBlockAppAccess;
		case AccessFeatureId.AccessServicesBlockAppAccessEngaged:
			return ExpFeatureId.AccessServicesBlockAppAccessEngaged;
		case AccessFeatureId.AlchemyControlGroup:
			return ExpFeatureId.AlchemyControlGroup;
		case AccessFeatureId.AlchemyRaddataAllowMultipleValues:
			return ExpFeatureId.AlchemyRaddataAllowMultipleValues;
		case AccessFeatureId.AlchemyODataExternalDataBinding:
			return ExpFeatureId.AlchemyODataExternalDataBinding;
		case AccessFeatureId.AlchemyDataBoundImageControl:
			return ExpFeatureId.AlchemyDataBoundImageControl;
		case AccessFeatureId.AlchemyAllowComplexDataType:
			return ExpFeatureId.AlchemyAllowComplexDataType;
		case AccessFeatureId.AlchemyListDetails:
			return ExpFeatureId.AlchemyListDetails;
		default:
			ULS.SendTraceTag(3486660u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExpFeatureIdExtensions: AccessExpFeatureId: {0} not found", value.ToString());
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "'{0}' is not a member of the SPO ExpFeatureId enum.", new object[1] { value }));
		}
	}
}
