using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Access.Services.Design;

internal class TemplateManager
{
	private delegate void ExecuteExtractAsyncOperation(TemplateState state, DacManager dacManager);

	private class ExtractStateParametersForAsyncOperation : AsyncRequestState
	{
		public TemplateState State { get; private set; }

		public DacManager DacManager { get; private set; }

		public ExecuteExtractAsyncOperation Operation { get; private set; }

		public ExtractStateParametersForAsyncOperation(TemplateState state, DacManager dacManager, ExecuteExtractAsyncOperation operation, string sessionId, Guid correlationId, string webMethodName)
			: base(sessionId, correlationId, webMethodName)
		{
			State = state;
			DacManager = dacManager;
			Operation = operation;
		}
	}

	private const int MaxTemplateMB = 100;

	public const string HostPropertiesTableName = "HostProperties";

	private static readonly IPackageManager s_hostPackageManager = CreatePackageManagerInstance();

	private static IPackageManager CreatePackageManagerInstance()
	{
		return HostManager.GetInstance<IPackageManager>(null);
	}

	public static RequestContext InstallAlchemyPackage(string appName, CollationInfo collation, string collationName, Uri installationUrl, PageTemplateType pageTemplate, Dictionary<string, string> appProperties)
	{
		ULS.SendTraceTag(1410211u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.InstallBlankPackage: Installing blank host package");
		Template template = new Template();
		Guid packageId = AccessPackageBuilder.CreateAlchemyPackage(template, appName, collation.CultureName, collationName, pageTemplate, appProperties);
		return s_hostPackageManager.InstallPackage(template.Stream, packageId, installationUrl, collation.Culture.LCID, isAlchemy: true);
	}

	public static RequestContext InstallBlankPackage(string appName, CollationInfo collation, string collationName, Uri installationUrl, PageTemplateType pageTemplate)
	{
		ULS.SendTraceTag(7440351u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.InstallBlankPackage: Installing blank host package");
		Template template = new Template();
		Guid packageId = AccessPackageBuilder.CreateBlankPackage(template, appName, collation.CultureName, collationName, isAlchemy: false, pageTemplate);
		return s_hostPackageManager.InstallPackage(template.Stream, packageId, installationUrl, collation.Culture.LCID);
	}

	public static void InstallBlankPackageAndDoNotWait(string appName, CollationInfo collation, string collationName, Uri installationUrl, bool isAlchemy)
	{
		ULS.SendTraceTag(2397590u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.InstallBlankPackageAndDoNotWait: Installing blank host package");
		Template template = new Template();
		AccessPackageBuilder.CreateBlankPackage(template, appName, collation.CultureName, collationName, isAlchemy);
		s_hostPackageManager.InstallPackageAndDoNotWaitForCreation(template.Stream, installationUrl, collation.Culture.LCID, isAlchemy);
	}

	public static RequestContext InstallAccessPackage(Stream appPackageStream, Uri installationUrl)
	{
		int installationLocaleLCID = ValidateAndGetLCID(appPackageStream);
		Guid empty = Guid.Empty;
		return s_hostPackageManager.InstallPackage(appPackageStream, empty, installationUrl, installationLocaleLCID);
	}

	public static void InstallAccessPackageAndDoNotWait(Stream appPackageStream, Uri installationUrl)
	{
		int installationLocaleLCID = ValidateAndGetLCID(appPackageStream);
		s_hostPackageManager.InstallPackageAndDoNotWaitForCreation(appPackageStream, installationUrl, installationLocaleLCID);
	}

	public static int ValidateAndGetLCID(Stream appPackageStream)
	{
		ULS.SendTraceTag(2929442u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ValidateAndGetLCID: Validating the Access .app package");
		AccessPackageBuilder.ValidateAccessPackage(appPackageStream);
		int firstSupportedLCID = AppManifestManager.GetFirstSupportedLCID(appPackageStream);
		ULS.SendTraceTag(2929438u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ValidateAndGetLCID: Extracted locale info {0} from package.", firstSupportedLCID);
		if (appPackageStream.CanSeek)
		{
			appPackageStream.Seek(0L, SeekOrigin.Begin);
		}
		return firstSupportedLCID;
	}

	public static PackingInfo GetPackingInfo(Application app, PackagingOption option, string title, bool includeData)
	{
		PackingInfo packingInfo = new PackingInfo(title, includeData, "Access");
		IDictionary<string, string> properties = app.HostProperties.SelectAll();
		string propertyValue = HostProperties.GetPropertyValue(properties, HostProperty.PackageVersion);
		string propertyValue2 = HostProperties.GetPropertyValue(properties, HostProperty.ProductId);
		string propertyValue3 = HostProperties.GetPropertyValue(properties, HostProperty.DacId);
		string propertyValue4 = HostProperties.GetPropertyValue(properties, HostProperty.PackageType);
		ULS.SendTraceTag(36513886u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.GetPackingInfo: Host properties found: AppVersion:'{0}', ProductId:'{1}', DacId:'{2}', AppType:'{3}'.", propertyValue, propertyValue2, propertyValue3, propertyValue4);
		switch (option)
		{
		case PackagingOption.Snapshot:
			packingInfo.AppVersion = propertyValue;
			packingInfo.ProductID = new Guid(propertyValue2);
			packingInfo.DacID = new Guid(propertyValue3);
			packingInfo.AppType = "Access";
			packingInfo.DataOption = DataIncludingOption.All;
			break;
		case PackagingOption.Deployment:
			packingInfo.AppVersion = propertyValue;
			packingInfo.ProductID = new Guid(propertyValue2);
			packingInfo.DacID = new Guid(propertyValue3);
			packingInfo.AppType = propertyValue4;
			packingInfo.DataOption = DataIncludingOption.ReadOnly;
			break;
		}
		return packingInfo;
	}

	public static TemplateState ExtractAsync(Application app, bool includeData, string title, string appVersion, bool isLocked, PackagingOption option, string sessionId, Guid correlationId, string webMethodName)
	{
		ULS.SendTraceTag(4470370u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ExtractAsync: Extracting template asynchronously. Packaging option: {0}. ", option.ToString());
		ContextScope.Current.User.VerifyPrivileges(app, UserPrivileges.Author);
		if (PackagingOption.Deployment == option)
		{
			app.HostProperties.UpdatePackingInfo(title, appVersion, isLocked);
		}
		PackingInfo packingInfo = GetPackingInfo(app, option, title, includeData);
		ULS.SendTraceTag(1632336u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ExtractAsync: Author permission verified and packaging option processed. Title: {0}; AppVersion: {1}; AppType: {2}; Include data: {3}. ", packingInfo.AppTitle, packingInfo.AppVersion, packingInfo.AppType, packingInfo.DataOption);
		string tempFileName = Path.GetTempFileName();
		ULS.SendTraceTag(2159373u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ExtractAsync: Extracting package into temporary file: {0}.", tempFileName);
		TemplateState templateState = new TemplateState();
		templateState.StartTime = DateTime.Now;
		templateState.FileName = tempFileName;
		DacManager dacManager = ConfigureDacManager(app, packingInfo.DataOption);
		ApplicationCommandScope commandScope = app.GetCommandScope(ContextScope.Current.User, UserPrivileges.Read);
		string collation;
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("SELECT {0}();", SqlString.QualifiedIdentifier("AccessSystem", "DatabaseCollationSelect"));
			collation = secureSqlCommand.ExecuteScalarLogged(commandScope) as string;
		}
		using (Template template = new Template(tempFileName))
		{
			AccessPackageBuilder.CreateBlankPackageWithPackingInfo(template, CultureInfo.GetCultureInfo((int)app.LocaleId).Name, collation, packingInfo);
		}
		ExecuteExtractAsyncOperation operation = delegate(TemplateState stateParam, DacManager dacManagerParam)
		{
			using (Template template2 = new Template(stateParam.FileName))
			{
				using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseProvisioning(app.DatabaseConfiguration);
				if (ServerApplication.IsSPO && !SPKillSwitch.IsActivated(new Guid("1BDFD27D-BEFD-412E-AA61-E7CF7EE061B2"), "2/23/2018", "Access_CreatePackage_SterlingSupportsFulltextCatalog"))
				{
					AccessPackageBuilder.AddDataToDacPart(template2, dacManagerParam);
				}
				else
				{
					ULS.SendTraceTag(36975892u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ExtractAsync: Running on-premises. Will drop full-text catalog.");
					FtsCatalogManager.DropFulltextCatalogIfPresent(elevatedSqlConnectionScope.Connection);
					try
					{
						AccessPackageBuilder.AddDataToDacPart(template2, dacManagerParam);
					}
					finally
					{
						FtsCatalogManager.CreateFulltextCatalogIfSupported(elevatedSqlConnectionScope.Connection, (int)app.LocaleId, app, addIndexes: true);
					}
				}
			}
			PerfmonUtilities.SetDurationTicks(PCID.AsTemplateManagerSPAppExtractionDuration, PCID.AsTemplateManagerSPAppExtractionDurationBase, stateParam.StartTime.Ticks);
		};
		ApplicationHost.QueueUserWorkItem(ExecuteExtractAsync, new ExtractStateParametersForAsyncOperation(templateState, dacManager, operation, sessionId, correlationId, webMethodName));
		return templateState;
	}

	public static Template RetrieveTemplate(TemplateState state)
	{
		lock (state)
		{
			if (state.LastError != null)
			{
				throw state.LastError;
			}
			string fileName = state.FileName;
			return Template.LoadFromFileAndDelete(fileName);
		}
	}

	internal static DacManager ConfigureDacManager(Application app, DataIncludingOption dataOption)
	{
		ULS.SendTraceTag(4735953u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ConfigureDacManager: Starting to configure dac manager for database '{0}' with dataOption '{1}'.", app.DatabaseName, dataOption);
		DacManager dacManager = new DacManager(app.DatabaseConfiguration);
		foreach (string item in app.GetTableNamesFromSchema("AccessSystem"))
		{
			if (!SqlIdentifierComparer.Comparer.Equals(item, "HostProperties"))
			{
				dacManager.IncludeData("AccessSystem", item);
			}
		}
		IEnumerable<string> enumerable = new List<string>();
		switch (dataOption)
		{
		case DataIncludingOption.All:
			enumerable = app.GetTableNamesFromSchema("Access");
			break;
		case DataIncludingOption.ReadOnly:
			enumerable = app.GetTableNamesFromSchema("Access");
			dacManager.ReadOnlyTables = Application.GetReadOnlyObjects(app.GetCommandScope(UserPrivileges.ReadMetadata).CreateCommand(), includeExternalLinks: false);
			break;
		}
		foreach (string item2 in enumerable)
		{
			if (string.Compare(item2, ApplicationDatabase.TraceTableName, StringComparison.OrdinalIgnoreCase) != 0)
			{
				dacManager.IncludeData("Access", item2);
			}
		}
		return dacManager;
	}

	public static bool IsValidAppVersion(string appVersionValue, out Version version)
	{
		if (Version.TryParse(appVersionValue, out version))
		{
			return Regex.IsMatch(version.ToString(), "^\\d{1,4}\\.\\d{1,4}\\.\\d{1,4}\\.\\d{1,4}$");
		}
		return false;
	}

	public static void ValidateBase64Size(int sizeBase64)
	{
		if (sizeBase64 * 3 > 419430400)
		{
			ULS.SendTraceTag(812576u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ValidateBase64Size: Template size of {0} MB (Base64 encoded) exceeds limit.", sizeBase64);
			throw new TemplateException(AccessServerMessageId.TemplateSizeExceeded, 100);
		}
	}

	private static void ExecuteExtractAsync(object data)
	{
		ExtractStateParametersForAsyncOperation extractStateParametersForAsyncOperation = (ExtractStateParametersForAsyncOperation)data;
		using (new AsyncRequestStateScope(extractStateParametersForAsyncOperation))
		{
			try
			{
				lock (extractStateParametersForAsyncOperation.State)
				{
					ULS.SendTraceTag(2159374u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "TemplateManager.ExecuteExtractAsync: Starting extraction in extraction-thread");
					extractStateParametersForAsyncOperation.Operation(extractStateParametersForAsyncOperation.State, extractStateParametersForAsyncOperation.DacManager);
					extractStateParametersForAsyncOperation.State.Loaded = true;
				}
			}
			catch (Exception lastError)
			{
				lock (extractStateParametersForAsyncOperation.State)
				{
					extractStateParametersForAsyncOperation.State.LastError = lastError;
				}
			}
		}
	}
}
