using System;
using System.Globalization;
using System.Security.Principal;
using Microsoft.AnalysisServices.Streaming.Azure.Facade;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class StreamingConnection : IConnection, IDisposable, ICloneable
{
	private Microsoft.AnalysisServices.Streaming.Azure.Facade.Database facadeDatabase;

	private string userName;

	private Database azureDatabase;

	private static readonly string s_strAnonymousUserId = "anonymous";

	IDatabase IConnection.Database => facadeDatabase;

	string IConnection.UserName
	{
		get
		{
			return userName;
		}
		set
		{
			userName = value;
		}
	}

	object IConnection.UsageHandle
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal StreamingConnection(Microsoft.AnalysisServices.Streaming.Azure.Facade.Database database)
	{
		facadeDatabase = database;
		azureDatabase = facadeDatabase.InnerDatabase;
	}

	public string GetAccessToken(string userId, BIServiceType serviceType, DatabaseAccess access)
	{
		ServerPool.Diagnostics.LogVerbose("GetAccessToken: userId='{0}', vs='{1}', db='{2}', svcType='{3}', access='{4}'", userId, azureDatabase.VirtualServerName, azureDatabase.DatabaseName, serviceType, access);
		if (string.IsNullOrWhiteSpace(userId))
		{
			userId = s_strAnonymousUserId;
			ServerPool.Diagnostics.LogInformation("Empty or null userId received. Using '{0}'", s_strAnonymousUserId);
		}
		try
		{
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			return managementService.GetStreamedDatabaseAccessToken(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, new GenericIdentity(userId, "MsoID"), serviceType, access);
		}
		catch (BaseStreamingException inner)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to issue streamed DB access token. Virtual Server={0}, Database={1}, ClusterUri={2}", new object[3] { azureDatabase.VirtualServerName, azureDatabase.DatabaseName, azureDatabase.ManagementEndpointHostingClusterUri });
			ServerPool.Diagnostics.LogError(text);
			throw new StreamingNativeException(ErrorCode.GetAsdbAccessTokenFailure, text, isRetryExceeded: false, inner);
		}
	}

	public void Close()
	{
		ServerPool.Diagnostics.LogVerbose("{0} Delete Called", azureDatabase.ImageID);
		ServerPool.DecrementActiveItem(azureDatabase.ImageID);
		ServerPool.RemovePendingItem(azureDatabase.ImageID);
		if (azureDatabase.Moniker != null)
		{
			ServerPool.Diagnostics.LogVerbose("{0} moniker based database, reference count decreased, no further actions", azureDatabase.ImageID);
			return;
		}
		if (!ServerPool.IsActiveItemExists(azureDatabase.ImageID))
		{
			try
			{
				ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
				string text = (azureDatabase.IsClone ? "ForcedDelete" : "PendingDelete");
				ServerPool.Diagnostics.LogVerbose("{0} Delete Started, Database Name={1}, Delete Type={2}", azureDatabase.ImageID, azureDatabase.DatabaseName, text);
				bool flag = managementService.DeleteDatabase(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, azureDatabase.IsClone);
				ServerPool.Diagnostics.LogVerbose("{0} Delete Ended, Database Name={1}, Result={2}", azureDatabase.ImageID, azureDatabase.DatabaseName, flag);
				return;
			}
			catch (BIAzureOperationException ex)
			{
				ServerPool.Diagnostics.LogError("{0}  Delete failed. VS={1} DB={2} Reason={3}", azureDatabase.ImageID, azureDatabase.VirtualServerName, azureDatabase.DatabaseName, ex.Message);
				return;
			}
		}
		ServerPool.Diagnostics.LogVerbose("{0} reference count decreased", azureDatabase.ImageID);
	}

	public bool IsLicenseRequired(uint algorithmId, byte[] algorithmParams, out byte[] additionalDecisionData)
	{
		ServerPool.Diagnostics.LogVerbose("IsLicenseRequired: vs='{0}', db='{1}'", azureDatabase.VirtualServerName, azureDatabase.DatabaseName);
		additionalDecisionData = null;
		try
		{
			ManagementService managementService = new ManagementService(azureDatabase.ManagementEndpointHostingClusterUri);
			DatabaseLicensingRequirements dbLicensingRequirements = managementService.GetDbLicensingRequirements(azureDatabase.VirtualServerName, azureDatabase.DatabaseName, algorithmId, algorithmParams);
			additionalDecisionData = dbLicensingRequirements.AdditionalDecisionData;
			return dbLicensingRequirements.LicenseRequired;
		}
		catch (BIAzureOperationException ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Failed to check licensing requirements. Virtual Server={0}, Database={1}, ClusterUri={2}", new object[3] { azureDatabase.VirtualServerName, azureDatabase.DatabaseName, azureDatabase.ManagementEndpointHostingClusterUri });
			ServerPool.Diagnostics.LogError(text);
			throw new StreamingNativeException(ErrorCode.GetLicensingRequirementFailure, text, ex.IsRetryExceeded, ex);
		}
	}

	IConnection IConnection.Clone()
	{
		throw new InvalidOperationException();
	}

	void IDisposable.Dispose()
	{
		Close();
	}

	object ICloneable.Clone()
	{
		throw new InvalidOperationException();
	}
}
