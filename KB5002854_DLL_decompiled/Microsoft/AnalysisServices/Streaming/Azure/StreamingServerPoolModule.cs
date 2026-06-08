using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AnalysisServices.Streaming.Azure.Facade;
using Microsoft.AnalysisServices.Xmla;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class StreamingServerPoolModule
{
	private const int CONNECT_RETRY_COUNT = 3;

	private const string DATABASE_ID_QUERY_PARAM = "dbid";

	private Guid imageID;

	internal IConnection GetDatabase(Guid imageId, string workbookLocation, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		imageID = imageId;
		LogVerbose("Get Database Called");
		if (ServerPool.IsPendingItemExists(imageId))
		{
			TaskWaitHandler handler;
			LoadItemStatus itemStatus = GetItemStatus(imageID, out handler);
			LogVerbose("Item status: {0}", itemStatus);
			HandleItemLoadStatus(itemStatus, imageId, isCloneDatabase: false, handler);
		}
		if (!ServerPool.IsActiveItemExists(imageId))
		{
			throw new StreamingNativeException(ErrorCode.ResolveDatabaseFailure, string.Format(CultureInfo.InvariantCulture, "Resolve Database failed, Image id '{0}' doesn't exist in the active items.", new object[1] { imageId }), isRetryExceeded: false);
		}
		Database database = ((!(facadeDb.LoadedDatabaseUri != null)) ? new Database(imageID, Guid.Empty, workbookLocation, null, facadeDb.IsReadOnly, facadeDb.TenantName, facadeDb.UnattendedRefresh, string.Empty, null) : CreateDatabaseFromUri(imageId, workbookLocation, facadeDb.LoadedDatabaseUri, facadeDb));
		if (!TryResolveDatabase(database))
		{
			throw new StreamingNativeException(ErrorCode.ResolveDatabaseFailure, string.Format(CultureInfo.InvariantCulture, "Resolve Database failed. Database={0}, ClusterUri={1}", new object[2] { database.DatabaseName, database.ManagementEndpointHostingClusterUri }), isRetryExceeded: false);
		}
		ServerPool.IncrementActiveItem(imageID);
		facadeDb.InnerDatabase = database;
		return new StreamingConnection(facadeDb);
	}

	internal IConnection LoadDatabase(Guid imageId, Guid itemId, Stream workbookStream, string workbookLocation, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		imageID = imageId;
		LogVerbose("Load Database Called");
		ValidateLoadDatabaseInputs(imageId, itemId, workbookStream, workbookLocation);
		TaskWaitHandler handler;
		LoadItemStatus itemStatus = GetItemStatus(imageID, out handler);
		LogVerbose("Item Status:{0}", itemStatus);
		HandleItemLoadStatus(itemStatus, imageID, isCloneDatabase: false, handler);
		Database azureDatabase = null;
		if (!TryCreateDatabaseFromMoniker(imageId, itemId, workbookLocation, workbookStream, facadeDb, out azureDatabase))
		{
			azureDatabase = CreateDatabaseFromImage(imageId, itemId, workbookLocation, workbookStream, facadeDb);
		}
		ServerPool.IncrementActiveItem(imageID);
		ServerPool.RemovePendingItem(imageID);
		facadeDb.InnerDatabase = azureDatabase;
		return new StreamingConnection(facadeDb);
	}

	internal IConnection CloneDatabase(Guid imageId, Guid parentImageId, Uri parentDatabaseUri, string workbookLocation, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		imageID = imageId;
		ValidateCloneDatabaseInputs(imageId, parentImageId, workbookLocation);
		TaskWaitHandler handler;
		LoadItemStatus itemStatus = GetItemStatus(imageId, out handler);
		HandleItemLoadStatus(itemStatus, imageId, isCloneDatabase: true, handler);
		Database database = ((!(parentDatabaseUri != null)) ? new Database(parentImageId, Guid.Empty, workbookLocation, null, facadeDb.IsReadOnly, facadeDb.TenantName, isUnattendedRefresh: false, string.Empty, null) : CreateDatabaseFromUri(parentImageId, workbookLocation, parentDatabaseUri, facadeDb));
		if (!TryResolveDatabase(database))
		{
			throw new StreamingNativeException(ErrorCode.CloneDatabaseFailueParentNotAvailable, string.Format(CultureInfo.InvariantCulture, "Clone Database failed to create due to absence of root database. ClusterUri={0}", new object[1] { database.ManagementEndpointHostingClusterUri }), isRetryExceeded: false);
		}
		Database database2 = new Database(imageId, parentImageId, workbookLocation, null, facadeDb.IsReadOnly, facadeDb.TenantName, isUnattendedRefresh: false, database.VirtualServerName, database.ManagementEndpointHostingClusterUri);
		if (TryResolveDatabase(database2))
		{
			ServerPool.IncrementActiveItem(imageId);
			facadeDb.InnerDatabase = database2;
			return new StreamingConnection(facadeDb);
		}
		CloneDatabase(database2, database);
		ServerPool.IncrementActiveItem(imageId);
		ServerPool.RemovePendingItem(imageId);
		facadeDb.InnerDatabase = database2;
		return new StreamingConnection(facadeDb);
	}

	private bool TryCreateDatabaseFromMoniker(Guid imageId, Guid itemId, string workbookLocation, Stream stream, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb, out Database azureDatabase)
	{
		bool flag = false;
		azureDatabase = null;
		if (!DatabaseMonikerSerializationHelper.TryGetMoniker(stream, out var moniker))
		{
			LogVerbose("Stream was successfully read but moniker not found. ItemId={0}", itemId);
			return false;
		}
		LogVerbose("Moniker found. ItemId={0}, Workbook={1}, Moniker={2}", itemId, workbookLocation, moniker);
		Database database = new Database(imageID, Guid.Empty, workbookLocation, moniker, facadeDb.IsReadOnly, facadeDb.TenantName);
		if (!TryResolveDatabase(database))
		{
			LogError("Database pointed by moniker cannot be found. ItemId={0}, Workbook={1}, DbMoniker={2}", itemId, workbookLocation, moniker);
			throw new StreamingNativeException(ErrorCode.LoadDatabaseFailure, string.Format(CultureInfo.InvariantCulture, "Failed to load database from moniker. ClusterUri={0}", new object[1] { database.ManagementEndpointHostingClusterUri }), isRetryExceeded: false);
		}
		LogVerbose("Successfully created database from moniker. ItemId={0}, Workbook={1}, Azure DB server={2}, Azure DB name={3}", itemId, workbookLocation, database.DatabaseName, database.ServerName);
		azureDatabase = database;
		return true;
	}

	private Database CreateDatabaseFromUri(Guid imageId, string workbookLocation, Uri databaseUri, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		string mgmtEpUrl = ClusterMapper.GetEndpoint(databaseUri, ClusterEndpoint.Management).ToString();
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(databaseUri.Query);
		string text = nameValueCollection["vs"];
		string text2 = nameValueCollection["db"];
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The database Uri:{0} must contain the \"vs\" and \"db\" query parameters", new object[1] { databaseUri }));
		}
		DatabaseMoniker databaseMoniker = new DatabaseMoniker(mgmtEpUrl, text, text2);
		LogVerbose("Database Moniker created from Uri. Uri={0}, Moniker={1}", databaseUri, databaseMoniker);
		return new Database(imageID, Guid.Empty, workbookLocation, databaseMoniker, facadeDb.IsReadOnly, facadeDb.TenantName);
	}

	private Database CreateDatabaseFromImage(Guid imageId, Guid itemId, string workbookLocation, Stream stream, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		Database database = new Database(imageID, Guid.Empty, workbookLocation, stream, facadeDb.IsReadOnly, facadeDb.TenantName, facadeDb.UnattendedRefresh, string.Empty, null);
		if (TryResolveDatabase(database))
		{
			return database;
		}
		CreateDatabase(database, imageID);
		try
		{
			ImageLoad(database, imageID, facadeDb);
			return database;
		}
		catch (StreamingNativeException)
		{
			DeleteDatabase(database);
			ServerPool.RemovePendingItem(imageID);
			throw;
		}
	}

	private bool TryResolveDatabase(Database azureDatabase)
	{
		try
		{
			LogVerbose("Resolve Database called. MgmtEp={0}", azureDatabase.ManagementEndpointHostingClusterUri);
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			DatabaseDescription databaseDescription = managementService.ResolveDatabase(azureDatabase.VirtualServerName, azureDatabase.DatabaseName);
			if (databaseDescription != null)
			{
				azureDatabase.SetFullyQualifiedDbName(databaseDescription.DatabaseName);
				azureDatabase.ServerName = databaseDescription.DatabaseUri;
				LogVerbose("Resolved successfully. Uri={0}", azureDatabase.ServerName);
				return true;
			}
			LogVerbose("Database not found. MgmtEp={0}", azureDatabase.ManagementEndpointHostingClusterUri);
			return false;
		}
		catch (BIAzureOperationException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Resolve Database failed. ClusterUri={0}", new object[1] { azureDatabase.ManagementEndpointHostingClusterUri });
			LogError(ErrorCode.ResolveDatabaseFailure, text, ex);
			throw new StreamingNativeException(ErrorCode.ResolveDatabaseFailure, text, ex.IsRetryExceeded, ex);
		}
	}

	private void CreateDatabase(Database azureDatabase, Guid imageID)
	{
		try
		{
			if (azureDatabase.Moniker != null)
			{
				LogError("Attempt to create moniker-based database {0}", azureDatabase.Moniker);
				throw new ArgumentException($"Moniker based database cannot be created");
			}
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			LogVerbose("Create Database called.");
			Stopwatch stopwatch = Stopwatch.StartNew();
			DatabaseDescription databaseDescription = managementService.CreateDatabase(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, azureDatabase.WorkbookLocation, azureDatabase.IsReadOnly);
			stopwatch.Stop();
			azureDatabase.SetFullyQualifiedDbName(databaseDescription.DatabaseName);
			azureDatabase.ServerName = databaseDescription.DatabaseUri;
			LogWarningWithoutPII("Database created successfully. Database Id={0}, Database Name={1}, Database Uri={2}, Time Elapsed={3} ms", azureDatabase.DatabaseId, azureDatabase.FullyQualifiedDbName, azureDatabase.ServerName, stopwatch.ElapsedMilliseconds);
		}
		catch (BIAzureOperationException ex)
		{
			ServerPool.RemovePendingItem(imageID);
			string text = string.Format(CultureInfo.InvariantCulture, "Load database failed when trying to create the database. ClusterUri={0}", new object[1] { azureDatabase.ManagementEndpointHostingClusterUri });
			LogErrorWithoutPII(ErrorCode.LoadDatabaseFailure, text, ex);
			throw new StreamingNativeException(ErrorCode.LoadDatabaseFailure, text, ex.IsRetryExceeded, ex);
		}
	}

	private void ImageLoad(Database azureDatabase, Guid imageID, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb)
	{
		LogVerbose("Image Load Called for {0}", azureDatabase.FullyQualifiedDbName);
		ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
		managementService.TryGetStreamedDatabaseAccessToken(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, new GenericIdentity(string.Format(CultureInfo.InvariantCulture, "ECS-{0}", new object[1] { ServerPool.ServiceId })), BIServiceType.Xmla, DatabaseAccess.ReadWrite, out var asdbAccessToken);
		XmlaClient xmlaClient = GetXmlaClient(azureDatabase, facadeDb, asdbAccessToken, appendDatabaseId: true);
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			xmlaClient.BinaryImageLoad(azureDatabase.FullyQualifiedDbName, azureDatabase.DatabaseId, azureDatabase.AbfStream, true, facadeDb.IsReadOnly);
			stopwatch.Stop();
			LogWarningWithoutPII("Database image load successfully. Database Id={0}, Database Name={1}, Database Uri={2}, Time Elapsed={3} ms", azureDatabase.DatabaseId, azureDatabase.FullyQualifiedDbName, azureDatabase.ServerName, stopwatch.ElapsedMilliseconds);
		}
		catch (Exception inner)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Image load failed. ClusterUri={0}", new object[1] { azureDatabase.ManagementEndpointHostingClusterUri });
			LogError(text);
			throw new StreamingNativeException(ErrorCode.ImageLoadFailure, text, isRetryExceeded: false, inner);
		}
		finally
		{
			if (xmlaClient != null)
			{
				Task.Factory.StartNew(DisconnectClient, xmlaClient);
			}
		}
	}

	private void CloneDatabase(Database azureDatabase, Database parentDatabase)
	{
		try
		{
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			LogVerbose("Clone Database called.");
			DatabaseDescription databaseDescription = managementService.CloneDatabase(azureDatabase.VirtualServerName, parentDatabase.DatabaseName, azureDatabase.DatabaseName, azureDatabase.IsReadOnly);
			azureDatabase.SetFullyQualifiedDbName(databaseDescription.DatabaseName);
			azureDatabase.ServerName = databaseDescription.DatabaseUri;
			LogVerbose("Clone completed. Uri={0}", azureDatabase.ServerName);
		}
		catch (BIAzureOperationException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Clone Database failed. ClusterUri={0}", new object[1] { azureDatabase.ManagementEndpointHostingClusterUri });
			LogError(ErrorCode.CloneDatabaseFailure, text, ex);
			ServerPool.RemovePendingItem(imageID);
			DeleteDatabase(azureDatabase);
			throw new StreamingNativeException(ErrorCode.CloneDatabaseFailure, text, ex.IsRetryExceeded, ex);
		}
	}

	private void DeleteDatabase(Database azureDatabase)
	{
		try
		{
			if (azureDatabase.Moniker != null)
			{
				LogError("Attempt to delete moniker-based database {0}", azureDatabase.Moniker);
				throw new ArgumentException($"Moniker based database cannot be deleted");
			}
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			LogVerbose("Delete Database Called.");
			managementService.DeleteDatabase(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, forceDelete: true);
			LogVerbose("Delete Completed");
		}
		catch (BIAzureOperationException exception)
		{
			LogError(ErrorCode.DeleteDatabaseFailure, "Delete database failed", exception);
		}
	}

	private XmlaClient GetXmlaClient(Database azureDatabase, Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDb, string asdbAccessToken, bool appendDatabaseId = false)
	{
		//IL_01a0: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Data Source={0}", new object[1] { azureDatabase.ServerName });
		if (appendDatabaseId && !string.Equals(azureDatabase.DatabaseId, azureDatabase.DatabaseName, StringComparison.OrdinalIgnoreCase))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[2] { "dbid", azureDatabase.DatabaseId });
		}
		if (!string.IsNullOrWhiteSpace(ServerPool.ClientCertificateThumbprint))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";Client Certificate Thumbprint={0}", new object[1] { ServerPool.ClientCertificateThumbprint });
		}
		if (!string.IsNullOrWhiteSpace(azureDatabase.TenantName))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";Authorized User Tenant={0}", new object[1] { azureDatabase.TenantName });
		}
		if (!string.IsNullOrWhiteSpace(facadeDb.LoadedBy))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";Authorized User Name={0}", new object[1] { facadeDb.LoadedBy });
		}
		if (!string.IsNullOrWhiteSpace(facadeDb.LoadedByUserId))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";Authorized User Id={0}", new object[1] { facadeDb.LoadedByUserId });
		}
		if (!string.IsNullOrWhiteSpace(asdbAccessToken))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ";ASDatabaseAccessToken={0}", new object[1] { asdbAccessToken });
		}
		string text = stringBuilder.ToString();
		LogVerbose("Connection string: {0}", text);
		for (int i = 1; i <= 3; i++)
		{
			try
			{
				XmlaClient val = new XmlaClient(false, true);
				val.Connect(text);
				return val;
			}
			catch (XmlaException ex)
			{
				XmlaException ex2 = ex;
				LogError("Error occurred while connecting to server. Attempt:{0} Reason:{1}, CallStack:{2}", i, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
				if (i == 3)
				{
					throw new StreamingNativeException(ErrorCode.ConnectDatabaseFailure, string.Format(CultureInfo.InvariantCulture, "Connect to database failed. ClusterUri={0}", new object[1] { azureDatabase.ServerName }), isRetryExceeded: true, (Exception)(object)ex2);
				}
			}
		}
		throw new StreamingNativeException(ErrorCode.ConnectDatabaseFailure, string.Empty, isRetryExceeded: false);
	}

	private void DisconnectClient(object input)
	{
		//IL_0013: Expected O, but got Unknown
		try
		{
			XmlaClient val = (XmlaClient)((input is XmlaClient) ? input : null);
			if (val != null)
			{
				val.Disconnect();
			}
		}
		catch (XmlaException ex)
		{
			XmlaException ex2 = ex;
			LogError("Error occurred while disconnecting. Message={0},StackTrack={1}", ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
		}
	}

	private void ValidateLoadDatabaseInputs(Guid imageId, Guid itemId, Stream workbookStream, string workbookLocation)
	{
		if (imageId == Guid.Empty)
		{
			LogError("Image ID is empty guid");
			throw new ArgumentException("Image cannot be empty guid", "imageId");
		}
		if (itemId == Guid.Empty)
		{
			LogError("Item ID is empty guid");
			throw new ArgumentException("Item cannot be empty guid", "uidItemId");
		}
		if (string.IsNullOrWhiteSpace(workbookLocation))
		{
			LogError("Location of the file is empty");
			throw new ArgumentException("abf location cannot be empty or null", "bstrLocation");
		}
		if (workbookStream == null)
		{
			LogError("Stream is empty");
			throw new ArgumentException("Stream pointer is not initalized", "pStream");
		}
	}

	private LoadItemStatus GetItemStatus(Guid imageID, out TaskWaitHandler handler)
	{
		if (!ServerPool.GetItemStatus(imageID, out var status, out handler))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Internal Error, Pending Item cannot be created. ImageId={0}", new object[1] { imageID });
			LogError(text);
			throw new StreamingNativeException(ErrorCode.InternalErrorPendingItemCreation, text, isRetryExceeded: false);
		}
		return status;
	}

	private void HandleItemLoadStatus(LoadItemStatus status, Guid imageID, bool isCloneDatabase, TaskWaitHandler handler)
	{
		if (status == LoadItemStatus.AlreadyPending)
		{
			LogVerbose("Item is in Waiting mode");
			if (!handler.WaitUntilItemisActive(out var timedOut))
			{
				ErrorCode errorCode = ((!timedOut) ? (isCloneDatabase ? ErrorCode.CloneDatabaseFailure : ErrorCode.LoadDatabaseFailure) : (isCloneDatabase ? ErrorCode.CloneDatabaseTimeout : ErrorCode.LoadDatabaseTimeout));
				LogError(errorCode.ToString(), null);
				throw new StreamingNativeException(errorCode, errorCode.ToString(), isRetryExceeded: false);
			}
			LogVerbose("Item reached Active mode");
		}
	}

	private void ValidateCloneDatabaseInputs(Guid imageId, Guid parentImageId, string workbookLocation)
	{
		if (imageId == Guid.Empty)
		{
			LogError("Image ID is empty guid");
			throw new ArgumentException("Image cannot be empty guid", "imageId");
		}
		if (parentImageId == Guid.Empty)
		{
			LogError("Parent Id is empty guid");
			throw new ArgumentException("Parent Image ID cannot be empty guid", "uidParentImageId");
		}
		if (string.IsNullOrWhiteSpace(workbookLocation))
		{
			LogError("Location of the file is empty");
			throw new ArgumentException("abf location cannot be empty or null", "workbookLocation");
		}
	}

	private void LogWarningWithoutPII(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { imageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogWarningWithoutPII(messageFormat, formatParameters);
	}

	private void LogVerbose(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { imageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogVerbose(messageFormat, formatParameters);
	}

	private void LogError(string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}: ", new object[1] { imageID });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogError(messageFormat, formatParameters);
	}

	private void LogErrorWithoutPII(ErrorCode errorCode, string errorMessage, BIAzureOperationException exception)
	{
		LogError(errorCode, errorMessage, exception, noPII: true);
	}

	private void LogError(ErrorCode errorCode, string errorMessage, BIAzureOperationException exception, bool noPII = false)
	{
		int num = (int)errorCode;
		if (exception != null && exception.IsRetryExceeded)
		{
			num += 100;
		}
		string text = string.Empty;
		if (exception != null && exception.InnerException != null)
		{
			text = exception.InnerException.Message;
			if (exception.InnerException is WebException { Response: HttpWebResponse response } && !string.IsNullOrEmpty(response.StatusDescription))
			{
				text = response.StatusDescription;
			}
		}
		if (noPII)
		{
			ServerPool.Diagnostics.LogErrorWithoutPII("{0} HRESULT={1} Error Description={2} Inner Exception={3}", imageID, num, errorMessage, text);
		}
		else
		{
			ServerPool.Diagnostics.LogError("{0} HRESULT={1} Error Description={2} Inner Exception={3}", imageID, num, errorMessage, text);
		}
	}
}
