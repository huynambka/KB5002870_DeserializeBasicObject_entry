using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LobSystemInstance : MetadataObject
{
	public const string NumberOfConnectionsPropertyName = "NumberOfConnections";

	public const string UseForSearchPropertyName = "UseForSearch";

	internal const string LobSystemIdFieldName = "lobSystemId";

	private static ILobSystemInstanceMaterializer lobSystemInstanceMaterializer = MaterializerFactory.CreateLobSystemInstanceMaterializer();

	private static ILobSystemMaterializer lobSystemMaterializer = MaterializerFactory.CreateLobSystemMaterializer();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint lobSystemId;

	private IDictionary<Thread, object> threadConnectionDictionary = new Dictionary<Thread, object>();

	public object CurrentConnection
	{
		get
		{
			lock (threadConnectionDictionary)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987120u, ULSCat.msoulscat_SPS_BusinessData, "Checking for current connection to SystemInstance: " + base.Name);
				}
				if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
				{
					return threadConnectionDictionary[Thread.CurrentThread];
				}
				return null;
			}
		}
	}

	public static LobSystemInstance GetById(uint metadataObjectId)
	{
		PortalLog.EnterFunctionTag(925986930u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetById");
		LobSystemInstance result = (LobSystemInstance)lobSystemInstanceMaterializer.GetById(metadataObjectId);
		PortalLog.LeaveFunctionTag(925986931u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetById");
		return result;
	}

	internal LobSystemInstance()
	{
		Initialize();
	}

	public LobSystem GetLobSystem()
	{
		PortalLog.EnterFunctionTag(925986932u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetLobSystem");
		LobSystem result = (LobSystem)lobSystemMaterializer.GetById(lobSystemId);
		PortalLog.LeaveFunctionTag(925986933u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetLobSystem");
		return result;
	}

	public NamedDataClassDictionary GetDataClasses()
	{
		PortalLog.EnterFunctionTag(925986934u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetNamedDataClassDictionary");
		NamedDataClassDictionary dataClasses = GetLobSystem().GetDataClasses();
		PortalLog.LeaveFunctionTag(925986935u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetNamedDataClassDictionary");
		return dataClasses;
	}

	public NamedEntityDictionary GetEntities()
	{
		PortalLog.EnterFunctionTag(925986936u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetNamedEntityDictionary");
		NamedEntityDictionary entities = GetLobSystem().GetEntities();
		PortalLog.LeaveFunctionTag(925986937u, ULSCat.msoulscat_SPS_BusinessData, "LobSystemInstance.GetNamedEntityDictionary");
		return entities;
	}

	public void OpenConnection()
	{
		lock (threadConnectionDictionary)
		{
			if (threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(StringResourceManager.GetString((LocStringId)8937));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986938u, ULSCat.msoulscat_SPS_BusinessData, "Opening connection to SystemInstance: " + base.Name);
			}
			object connection = ConnectionManagerFactory.Value.GetConnectionManager(this).GetConnection();
			threadConnectionDictionary[Thread.CurrentThread] = connection;
		}
	}

	public void CloseConnection()
	{
		lock (threadConnectionDictionary)
		{
			if (!threadConnectionDictionary.ContainsKey(Thread.CurrentThread))
			{
				throw new CannotConnectException(StringResourceManager.GetString((LocStringId)8938));
			}
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987121u, ULSCat.msoulscat_SPS_BusinessData, "Closing connection to SystemInstance: " + base.Name);
			}
			object connection = threadConnectionDictionary[Thread.CurrentThread];
			ConnectionManagerFactory.Value.GetConnectionManager(this).CloseConnection(connection);
			threadConnectionDictionary.Remove(Thread.CurrentThread);
		}
	}

	public void FlushConnections()
	{
		ConnectionManagerFactory.Value.GetConnectionManager(this).FlushConnections();
	}

	protected new void Initialize()
	{
		lobSystemId = 0u;
	}
}
