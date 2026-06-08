using System;
using System.IO;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.DatabaseProvider;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
public class MossDatabaseProvider : IDatabaseProvider
{
	private delegate object MossDatabaseProviderOperation();

	public ServerContext GetAvailableServer(SqlAuthenticationMode authMode, PackageSource source)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetAvailableServerInternal(authMode, source);
	}

	internal virtual ServerContext GetAvailableServerInternal(SqlAuthenticationMode authMode, PackageSource source)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteMossDatabaseProviderOperation<ServerContext>(() => Convert(AccessServerSession.GetAvailableServer(Convert(authMode), Convert(source))), "GetAvailableServer", null);
	}

	public DatabaseContext GetReservedDatabase(SqlAuthenticationMode authMode, PackageSource source)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ExecuteMossDatabaseProviderOperation<DatabaseContext>(() => Convert(AccessServerSession.GetReservedDatabase(Convert(authMode), Convert(source))), "GetReservedDatabase", null);
	}

	public string GetServerName(Guid ServerReferenceId)
	{
		return ExecuteMossDatabaseProviderOperation<string>(() => AccessServerSession.GetServerName(ServerReferenceId), "GetServerName", null);
	}

	public ProvisionedDatabaseContext ProvisionDatabase(DatabaseContext databaseContext, Stream dacFile)
	{
		return ExecuteMossDatabaseProviderOperation<ProvisionedDatabaseContext>(() => Convert(AccessServerSession.ProvisionDatabase(Convert(databaseContext), dacFile)), "ProvisionDatabase", databaseContext);
	}

	public void UnprovisionDatabase(DatabaseContext databaseContext, bool dropLogin, DateTime? cutoffDate)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.UnprovisionDatabase(Convert(databaseContext), dropLogin, cutoffDate);
			return (object)null;
		}, "UnprovisionDatabase", databaseContext);
	}

	public void RecycleDatabase(DatabaseContext databaseContext)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.RecycleDatabase(Convert(databaseContext));
			return (object)null;
		}, "RecycleDatabase", databaseContext);
	}

	public void RestoreDatabase(DatabaseContext databaseContext)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.RestoreDatabase(Convert(databaseContext));
			return (object)null;
		}, "RestoreDatabase", databaseContext);
	}

	public void ExecuteDacIncrementalUpgrade(DatabaseContext databaseContext, string loginName, Stream dacFile)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.ExecuteDacIncrementalUpgrade(Convert(databaseContext), loginName, dacFile);
			return (object)null;
		}, "ExecuteDacIncrementalUpgrade", databaseContext);
	}

	public ProvisionedDatabaseContext CopyDatabase(DatabaseContext originalDatabaseContext, string copyDatabaseName)
	{
		return ExecuteMossDatabaseProviderOperation<ProvisionedDatabaseContext>(() => Convert(AccessServerSession.CopyDatabase(Convert(originalDatabaseContext), copyDatabaseName)), "CopyDatabase", originalDatabaseContext);
	}

	public byte CheckCopyStatus(DatabaseContext originalDatabaseContext, DatabaseContext copyDatabaseContext)
	{
		return ExecuteMossDatabaseProviderOperation<byte>(() => AccessServerSession.CheckCopyStatus(Convert(originalDatabaseContext), Convert(copyDatabaseContext)), "CheckCopyStatus", originalDatabaseContext);
	}

	public void RenameDatabase(DatabaseContext currentDatabaseContext, string newDatabaseName)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.RenameDatabase(Convert(currentDatabaseContext), newDatabaseName);
			return (object)null;
		}, "RenameDatabase", currentDatabaseContext);
	}

	public bool DatabaseExists(DatabaseContext databaseContext)
	{
		return ExecuteMossDatabaseProviderOperation<bool>(() => AccessServerSession.DatabaseExists(Convert(databaseContext)), "DatabaseExists", databaseContext);
	}

	public void SetReadWrite(DatabaseContext databaseContext, DatabaseReadWriteState readWriteFlag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			AccessServerSession.SetReadWrite(Convert(databaseContext), Convert(readWriteFlag));
			return (object)null;
		}, "SetReadWrite", databaseContext);
	}

	public void SetEnableDisableDatabase(DatabaseContext databaseContext, DatabaseEnableDisableState enableDisableFlag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			AccessServerSession.SetEnableDisableDatabase(Convert(databaseContext), Convert(enableDisableFlag));
			return (object)null;
		}, "SetEnableDisableDatabase", databaseContext);
	}

	public void UpdateDatabaseConfiguration(DatabaseContext databaseContext, string databaseSize)
	{
		ExecuteMossDatabaseProviderOperation<object>(delegate
		{
			AccessServerSession.UpdateDatabaseConfiguration(Convert(databaseContext), databaseSize);
			return (object)null;
		}, "UpdateDatabaseConfiguration", databaseContext);
	}

	private static SqlAuthenticationMode Convert(SqlAuthenticationMode authMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		return (int)authMode switch
		{
			0 => SqlAuthenticationMode.SqlServerAuth, 
			1 => SqlAuthenticationMode.SqlServerAuthOrWindowsAuth, 
			_ => throw new ArgumentException("Unsupported parameter.", "authMode"), 
		};
	}

	private static ServerContext Convert(ServerContext serverContext)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		return new ServerContext(serverContext.ServerReferenceId, serverContext.MasterCredential);
	}

	private static ServerContext Convert(ServerContext serverContext)
	{
		return new ServerContext(serverContext.ServerReferenceId, serverContext.MasterCredential);
	}

	private static ProvisionedDatabaseContext Convert(ProvisionedDatabaseContext provisionedDatabaseContext)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		return new ProvisionedDatabaseContext(Convert(provisionedDatabaseContext.DatabaseContext), provisionedDatabaseContext.DboCredential, provisionedDatabaseContext.LoginCredential, provisionedDatabaseContext.AccessAccount);
	}

	private static DatabaseContext Convert(DatabaseContext databaseContext)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		DatabaseContext databaseContext2 = new DatabaseContext(Convert(databaseContext.Server), databaseContext.DatabaseName, Convert(databaseContext.PackageSource), databaseContext.PackageType, databaseContext.Collation, databaseContext.InstallationLocaleId, databaseContext.SiteId, databaseContext.SiteSubscriptionId, databaseContext.AppInstanceId, databaseContext.TimeZone, databaseContext.DatabaseSize, databaseContext.ProductId, databaseContext.AppVersion, databaseContext.AppTitle, databaseContext.DacId, databaseContext.Reserved);
		databaseContext2.AddProperties(databaseContext.AppProperties);
		return databaseContext2;
	}

	private static DatabaseContext Convert(DatabaseContext databaseContext)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		DatabaseContext val = new DatabaseContext(Convert(databaseContext.Server), databaseContext.DatabaseName, Convert(databaseContext.PackageSource), databaseContext.PackageType, databaseContext.Collation, databaseContext.InstallationLocaleId, databaseContext.SiteId, databaseContext.SiteSubscriptionId, databaseContext.AppInstanceId, databaseContext.TimeZone, databaseContext.DatabaseSize, databaseContext.ProductId, databaseContext.AppVersion, databaseContext.AppTitle, databaseContext.DacId, databaseContext.Reserved);
		val.AddProperties(databaseContext.AppProperties);
		return val;
	}

	private static PackageSource Convert(PackageSource packageSource)
	{
		switch (packageSource)
		{
		case PackageSource.InvalidSource:
			return (PackageSource)0;
		case PackageSource.Marketplace:
			return (PackageSource)1;
		case PackageSource.CorporateCatalog:
			return (PackageSource)2;
		case PackageSource.DeveloperSite:
			return (PackageSource)3;
		case PackageSource.ObjectModel:
			return (PackageSource)4;
		case PackageSource.RemoteObjectModel:
			return (PackageSource)5;
		default:
			ULS.SendTraceTag(2154699u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.Convert: Unexpected parameter conversion.");
			throw new ArgumentException("Unsupported parameter.", "packageSource");
		}
	}

	private static PackageSource Convert(PackageSource packageSource)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		switch ((int)packageSource)
		{
		case 0:
			return PackageSource.InvalidSource;
		case 1:
			return PackageSource.Marketplace;
		case 2:
			return PackageSource.CorporateCatalog;
		case 3:
			return PackageSource.DeveloperSite;
		case 4:
			return PackageSource.ObjectModel;
		case 5:
			return PackageSource.RemoteObjectModel;
		default:
			ULS.SendTraceTag(2154700u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.Convert: Unexpected parameter conversion.");
			throw new ArgumentException("Unsupported parameter.", "packageSource");
		}
	}

	private static DatabaseReadWriteState Convert(DatabaseReadWriteState readWriteState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		switch ((int)readWriteState)
		{
		case 0:
			return DatabaseReadWriteState.Read;
		case 1:
			return DatabaseReadWriteState.ReadWrite;
		default:
			ULS.SendTraceTag(2154701u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.Convert: Unexpected parameter conversion.");
			throw new ArgumentException("Unsupported parameter.", "readWriteState");
		}
	}

	private static DatabaseEnableDisableState Convert(DatabaseEnableDisableState enableDisableState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected I4, but got Unknown
		switch ((int)enableDisableState)
		{
		case 0:
			return DatabaseEnableDisableState.Enable;
		case 1:
			return DatabaseEnableDisableState.Disable;
		default:
			ULS.SendTraceTag(2201299u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.Convert: Unexpected parameter conversion.");
			throw new ArgumentException("Unsupported parameter.", "enableDisableState");
		}
	}

	private static DatabaseProviderError Convert(DatabaseProviderError error)
	{
		switch (error)
		{
		case DatabaseProviderError.UndefinedError:
			return (DatabaseProviderError)0;
		case DatabaseProviderError.ServiceContextError:
			return (DatabaseProviderError)1;
		case DatabaseProviderError.InvalidArgument:
			return (DatabaseProviderError)2;
		case DatabaseProviderError.NotSupported:
			return (DatabaseProviderError)3;
		default:
			ULS.SendTraceTag(2154702u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossApplicationPeer.Convert: Unexpected parameter conversion.");
			throw new ArgumentException("Unsupported parameter.", "error");
		}
	}

	private static void Validate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			throw new DatabaseProviderException((DatabaseProviderError)1);
		}
	}

	private static T ExecuteMossDatabaseProviderOperation<T>(MossDatabaseProviderOperation operation, string operationName, DatabaseContext databaseContext)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (databaseContext != null)
		{
			DatabaseOperationUsageProvider.WriteUsageData(operationName, databaseContext);
		}
		using (new MonitoredScope(operationName))
		{
			ULS.SendTraceTag(2176033u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossDatabaseProvider.ExecuteMossDatabaseProviderOperation: Begin {0}.", operationName);
			try
			{
				Validate();
				return (T)operation();
			}
			catch (DatabaseProviderException ex)
			{
				DatabaseProviderException ex2 = new DatabaseProviderException(ex.Message, Convert(ex.Error), ex.OriginalStackTrace);
				ULS.SendTraceTag(2176034u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossDatabaseProvider.ExecuteMossDatabaseProviderOperation: Exception thrown during '{0}'. Exception: '{1}'.", operationName, ex.Message);
				throw ex2;
			}
			finally
			{
				ULS.SendTraceTag(2176035u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossDatabaseProvider.ExecuteMossDatabaseProviderOperation: Finished {0}.", operationName);
			}
		}
	}
}
