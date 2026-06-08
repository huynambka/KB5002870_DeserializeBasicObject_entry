using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SqlServer.Dac;

namespace Microsoft.Office.Access.Services.Design;

internal class DacManagerPeer : IDacManagerPeer
{
	public void Install(string connectionString, Stream dacStream, string databaseName)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		ULS.SendTraceTag(2176064u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManagerPeer.Install: Begin. Database='{0}'.", databaseName);
		try
		{
			using (new MonitoredScope("DacStore.Import: Installing DAC package.", MonitoredScope.LongOperation))
			{
				DacServices val = new DacServices(connectionString);
				val.Message += DacMessageEventHandler;
				DacPackage val2 = DacPackage.Load(dacStream, (DacSchemaModelStorageType)1);
				try
				{
					DacDeployOptions defaultDacDeployOptions = GetDefaultDacDeployOptions();
					defaultDacDeployOptions.IgnoreUserSettingsObjects = true;
					defaultDacDeployOptions.AllowIncompatiblePlatform = true;
					defaultDacDeployOptions.ScriptDatabaseOptions = false;
					val.Deploy(val2, databaseName, true, defaultDacDeployOptions, (CancellationToken?)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(2185247u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DacManagerPeer.Install: Exception thrown installing DAC. Exception {{{0}}}.", ex);
			throw;
		}
	}

	public void Extract(string connectionString, Stream dacStream, IEnumerable<Tuple<string, string>> includedData, string databaseName)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		ULS.SendTraceTag(2176065u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManagerPeer.Extract: Begin. Database='{0}'.", databaseName);
		try
		{
			using (new MonitoredScope("DacStore.Extract: Extracting DAC package.", MonitoredScope.LongOperation))
			{
				DacServices val = new DacServices(connectionString);
				val.Message += DacMessageEventHandler;
				DacExtractOptions defaultDacExtractOptions = GetDefaultDacExtractOptions();
				defaultDacExtractOptions.IgnorePermissions = false;
				defaultDacExtractOptions.IgnoreUserLoginMappings = true;
				defaultDacExtractOptions.ExtractReferencedServerScopedElements = false;
				defaultDacExtractOptions.IgnoreExtendedProperties = true;
				val.Extract(dacStream, databaseName, "appname", new Version(1, 0), (string)null, includedData, defaultDacExtractOptions, (CancellationToken?)null);
			}
		}
		catch (Exception innerException)
		{
			ULS.SendTraceTag(2102789u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "DacManagerPeer.Extract: Exception thrown during package extraction: {{{0}}}", innerException);
			if (innerException is DacServicesException)
			{
				while (innerException.InnerException != null)
				{
					innerException = innerException.InnerException;
				}
				IList<string> parameters;
				AccessServerMessageId accessExceptionId = new AccessExceptionMap().GetAccessExceptionId(-1, innerException.Message, out parameters);
				if (accessExceptionId != AccessServerMessageId.AccessSqlException_GenericError)
				{
					throw new TemplateException(accessExceptionId);
				}
			}
			throw new TemplateException(AccessServerMessageId.TemplateFailedToExtractApp);
		}
	}

	public void Upgrade(string connectionString, Stream dacStream, string databaseName)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		try
		{
			using (new MonitoredScope("DacStore.Upgrade: Upgrading through DAC package.", MonitoredScope.LongOperation))
			{
				DacServices val = new DacServices(connectionString);
				val.Message += DacMessageEventHandler;
				DacDeployOptions defaultDacDeployOptions = GetDefaultDacDeployOptions();
				defaultDacDeployOptions.IgnoreUserSettingsObjects = true;
				defaultDacDeployOptions.BlockWhenDriftDetected = false;
				defaultDacDeployOptions.BlockOnPossibleDataLoss = false;
				defaultDacDeployOptions.AllowIncompatiblePlatform = true;
				defaultDacDeployOptions.ScriptDatabaseOptions = false;
				DacPackage val2 = DacPackage.Load(dacStream, (DacSchemaModelStorageType)1);
				try
				{
					val.Deploy(val2, databaseName, true, defaultDacDeployOptions, (CancellationToken?)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(2185248u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DacManagerPeer.Upgrade: Exception thrown upgrading DAC. Exception {{{0}}}.", ex);
			throw;
		}
	}

	public void ImportBacpac(string connectionString, Stream dacStream, string databaseName)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ULS.SendTraceTag(4212807u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManagerPeer.ImportBacpac: Begin. Database='{0}'.", databaseName);
		try
		{
			using (new MonitoredScope("DacStore.ImportBacpac: Importing Bacpac.", MonitoredScope.LongOperation))
			{
				DacServices val = new DacServices(connectionString);
				val.Message += DacMessageEventHandler;
				BacPackage val2 = BacPackage.Load(dacStream, (DacSchemaModelStorageType)1);
				try
				{
					val.ImportBacpac(val2, databaseName, (CancellationToken?)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(4212808u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DacManagerPeer.ImportBacpac: Exception thrown importing Bacpac. Exception {{{0}}}.", ex);
			throw;
		}
	}

	public void ExportBacpac(string connectionString, Stream dacStream, string databaseName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		ULS.SendTraceTag(4212809u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManagerPeer.ExportBacpac: Begin. Database='{0}'.", databaseName);
		try
		{
			using (new MonitoredScope("DacStore.ExportBacpac: Exporting Bacpac.", MonitoredScope.LongOperation))
			{
				DacServices val = new DacServices(connectionString);
				val.Message += DacMessageEventHandler;
				val.ExportBacpac(dacStream, databaseName, (IEnumerable<Tuple<string, string>>)null, (CancellationToken?)null);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(4212810u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DacManagerPeer.ExportBapac: Exception thrown exporting Bacpac. Exception {{{0}}}.", ex);
			throw;
		}
	}

	private static DacExtractOptions GetDefaultDacExtractOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DacExtractOptions val = new DacExtractOptions();
		val.ExtractApplicationScopedObjectsOnly = true;
		val.ExtractReferencedServerScopedElements = true;
		val.IgnoreExtendedProperties = false;
		val.IgnorePermissions = true;
		val.IgnoreUserLoginMappings = false;
		val.VerifyExtraction = true;
		val.Storage = (DacSchemaModelStorageType)1;
		return val;
	}

	private static DacDeployOptions GetDefaultDacDeployOptions()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		DacDeployOptions val = new DacDeployOptions();
		val.AllowDropBlockingAssemblies = false;
		val.AllowIncompatiblePlatform = false;
		val.BackupDatabaseBeforeChanges = false;
		val.BlockOnPossibleDataLoss = true;
		val.BlockWhenDriftDetected = true;
		val.CommentOutSetVarDeclarations = false;
		val.CompareUsingTargetCollation = false;
		val.CreateNewDatabase = false;
		val.DeployDatabaseInSingleUserMode = false;
		val.DisableAndReenableDdlTriggers = true;
		val.DoNotAlterChangeDataCaptureObjects = true;
		val.DoNotAlterReplicatedObjects = true;
		val.DropConstraintsNotInSource = true;
		val.DropDmlTriggersNotInSource = true;
		val.DropExtendedPropertiesNotInSource = true;
		val.DropIndexesNotInSource = true;
		val.DropObjectsNotInSource = false;
		val.DropPermissionsNotInSource = false;
		val.DropRoleMembersNotInSource = false;
		val.GenerateSmartDefaults = false;
		val.IgnoreAnsiNulls = true;
		val.IgnoreAuthorizer = false;
		val.IgnoreColumnCollation = false;
		val.IgnoreComments = false;
		val.IgnoreCryptographicProviderFilePath = true;
		val.IgnoreDdlTriggerOrder = false;
		val.IgnoreDdlTriggerState = false;
		val.IgnoreDefaultSchema = false;
		val.IgnoreDmlTriggerOrder = false;
		val.IgnoreDmlTriggerState = false;
		val.IgnoreExtendedProperties = false;
		val.IgnoreFileAndLogFilePath = true;
		val.IgnoreFilegroupPlacement = true;
		val.IgnoreFileSize = true;
		val.IgnoreFillFactor = true;
		val.IgnoreFullTextCatalogFilePath = true;
		val.IgnoreIdentitySeed = false;
		val.IgnoreIncrement = false;
		val.IgnoreIndexOptions = false;
		val.IgnoreIndexPadding = true;
		val.IgnoreKeywordCasing = true;
		val.IgnoreLockHintsOnIndexes = false;
		val.IgnoreLoginSids = true;
		val.IgnoreNotForReplication = false;
		val.IgnoreObjectPlacementOnPartitionScheme = true;
		val.IgnorePartitionSchemes = false;
		val.IgnorePermissions = false;
		val.IgnoreQuotedIdentifiers = true;
		val.IgnoreRoleMembership = false;
		val.IgnoreRouteLifetime = true;
		val.IgnoreSemicolonBetweenStatements = true;
		val.IgnoreTableOptions = false;
		val.IgnoreUserSettingsObjects = false;
		val.IgnoreWhitespace = true;
		val.IgnoreWithNocheckOnCheckConstraints = false;
		val.IgnoreWithNocheckOnForeignKeys = false;
		val.IncludeCompositeObjects = false;
		val.IncludeTransactionalScripts = false;
		val.NoAlterStatementsToChangeClrTypes = false;
		val.PopulateFilesOnFileGroups = true;
		val.RegisterDataTierApplication = false;
		val.ScriptDatabaseCollation = false;
		val.ScriptDatabaseCompatibility = false;
		val.ScriptDatabaseOptions = true;
		val.ScriptDeployStateChecks = false;
		val.ScriptFileSize = false;
		val.ScriptNewConstraintValidation = true;
		val.ScriptRefreshModule = true;
		val.TreatVerificationErrorsAsWarnings = false;
		val.UnmodifiableObjectWarnings = true;
		val.VerifyCollationCompatibility = true;
		val.VerifyDeployment = true;
		return val;
	}

	private static void DacMessageEventHandler(object sender, DacMessageEventArgs e)
	{
		ULS.SendTraceTag(2102790u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManagerPeer.DacMessageEventHandler: {0}", e.Message);
	}
}
