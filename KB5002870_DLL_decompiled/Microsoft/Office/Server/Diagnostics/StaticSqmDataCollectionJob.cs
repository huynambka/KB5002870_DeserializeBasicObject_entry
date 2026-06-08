using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Diagnostics;

[Guid("FCAE503B-F1D6-44db-92F8-9DAE364D11B8")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class StaticSqmDataCollectionJob : SPJobDefinition
{
	private class ExternalSqmHandler
	{
		private string typeName;

		private string assemblyName;

		private string methodName;

		internal ExternalSqmHandler(string typeName, string assemblyName, string methodName)
		{
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentNullException("typeName");
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (string.IsNullOrEmpty(methodName))
			{
				throw new ArgumentNullException("methodName");
			}
			this.typeName = typeName;
			this.assemblyName = assemblyName;
			this.methodName = methodName;
		}

		internal void Execute()
		{
			//IL_01d0: Expected O, but got Unknown
			AssemblyName assemblyName = new AssemblyName();
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			assemblyName.Name = this.assemblyName;
			assemblyName.Version = name.Version;
			assemblyName.SetPublicKey(name.GetPublicKey());
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			try
			{
				Assembly assembly = Assembly.Load(assemblyName);
				if (assembly == null)
				{
					ULS.SendTraceTag(926494823u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Could not load Assembly:" + this.assemblyName);
					return;
				}
				Type type = assembly.GetType(typeName, throwOnError: false, ignoreCase: true);
				if (type == null)
				{
					ULS.SendTraceTag(926494824u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Could not find Type:" + typeName + " in Assembly:" + this.assemblyName);
					return;
				}
				MethodInfo method = type.GetMethod(methodName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				if (method == null)
				{
					ULS.SendTraceTag(926494825u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Could not find Method:" + methodName + " in Type:" + typeName + " in Assembly:" + this.assemblyName);
				}
				else
				{
					method.Invoke(type, new object[0]);
					ULS.SendTraceTag(926494826u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Recorded Data Point from Assembly:" + this.assemblyName + " Type:" + typeName + " Method:" + methodName);
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(959672945u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "File not found for assembly {0}", this.assemblyName);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(926494827u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Error processing SQM Method:" + ((object)ex3).ToString());
			}
		}
	}

	internal const string DefaultName = "job-static-ceip";

	private const string PortalAssemblyName = "Microsoft.SharePoint.Portal";

	private const string WsrpWebPartTypeName = "Microsoft.SharePoint.Portal.WebControls.WSRPConsumerWebPart";

	private const string BdcSqmHandlerTypeName = "Microsoft.Office.Server.ApplicationRegistry.Infrastructure.BdcSQMLogger";

	private const string IViewWebPartTypeName = "Microsoft.SharePoint.Portal.WebControls.IViewWebPart";

	private const string RegisterDataPointsMethodName = "RegisterDataPoints";

	private static ExternalSqmHandler[] externalSqmHandlers = new ExternalSqmHandler[4]
	{
		new ExternalSqmHandler("Microsoft.Office.Server.ApplicationRegistry.Infrastructure.BdcSQMLogger", "Microsoft.SharePoint.Portal", "RegisterDataPoints"),
		new ExternalSqmHandler("Microsoft.SharePoint.Portal.WebControls.WSRPConsumerWebPart", "Microsoft.SharePoint.Portal", "RegisterDataPoints"),
		new ExternalSqmHandler("Microsoft.SharePoint.Portal.WebControls.IViewWebPart", "Microsoft.SharePoint.Portal", "RegisterDataPoints"),
		new ExternalSqmHandler("Microsoft.SharePoint.Portal.SiteDirectory.SiteDirectorySQMUtility", "Microsoft.SharePoint.Portal", "RegisterDataPoints")
	};

	public override string DisplayName => StringResourceManager.GetString("StaticSqmDataCollectionJobTitle");

	private static uint LocalFarmUniqueId
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				return (uint)((SPPersistedObject)local).Id.GetHashCode();
			}
			return 0u;
		}
	}

	public StaticSqmDataCollectionJob()
	{
	}

	internal StaticSqmDataCollectionJob(SPService service)
		: base("job-static-ceip", service, (SPServer)null, (SPJobLockType)2)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ULS.SendTraceTag(926448233u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Begin StaticSqmDataCollectionJob.Execute");
		RecordFarmData();
		ULS.SendTraceTag(926448234u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job Farm level data recorded");
		SPWebService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPWebService>(string.Empty);
		SPWebApplicationCollection val = new SPWebApplicationCollection(value);
		foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)val)
		{
			RecordWebApplicationData(item);
			SPContentDatabaseCollection contentDatabases = item.ContentDatabases;
			foreach (SPContentDatabase item2 in contentDatabases)
			{
				RecordContentDBData(item2);
			}
		}
		ULS.SendTraceTag(926448237u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job Web App level data recorded");
		ULS.SendTraceTag(926448238u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job Content DB level data recorded");
		RecordMiscellaneousData();
		ULS.SendTraceTag(926448239u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job Miscellaneous data recorded");
		RecordExternalSQMData();
		ULS.SendTraceTag(926448240u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM session External project SQM data recorded");
		ULS.SendTraceTag(926448241u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "End StaticSqmDataCollectionJob.Execute");
	}

	internal static void Register()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				StaticSqmDataCollectionJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<StaticSqmDataCollectionJob>("job-static-ceip");
				if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(913338934u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Register SQM job", null);
					value2 = new StaticSqmDataCollectionJob(value);
					((SPJobDefinition)value2).Schedule = (SPSchedule)new SPDailySchedule();
					((SPPersistedObject)value2).Update();
					ULS.SendTraceTag(926448242u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "SQM Job registered", null);
				}
				return;
			}
			ULS.SendTraceTag(926448243u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Office Server service not found in farm.");
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_StaticSqmDataCollectionJob_cs0"));
		}
		ULS.SendTraceTag(926448244u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Local farm not found.");
		throw new InvalidOperationException(StringResourceManager.GetString("Exception_StaticSqmDataCollectionJob_cs1"));
	}

	internal static void Unregister()
	{
		SPFarm local = SPFarm.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			StaticSqmDataCollectionJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<StaticSqmDataCollectionJob>("job-static-ceip");
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(926448245u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Unregistering SQM timer job.");
				((SPPersistedObject)value2).Delete();
				ULS.SendTraceTag(926448246u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Unregistered SQM timer job.");
			}
		}
	}

	private static void RecordFarmData()
	{
		SQM.SetDpValue(SQMDP.DATAID_INTER_FARM_TYPE, GetFarmType());
		ULS.SendTraceTag(926448247u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job set DATAID_INTER_FARM_TYPE to {0}", GetFarmType());
		SQM.SetDpValue(SQMDP.DATAID_SERVERFARMID, LocalFarmUniqueId);
		ULS.SendTraceTag(947337574u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Medium, "Office Server SQM job set DATAID_SERVERFARMID to {0}", LocalFarmUniqueId);
	}

	private static void RecordWebApplicationData(SPWebApplication webApp)
	{
	}

	private static void RecordContentDBData(SPContentDatabase contentDB)
	{
	}

	private static void RecordMiscellaneousData()
	{
	}

	private static uint GetFarmType()
	{
		return 0u;
	}

	private static uint GetDatabaseSize(SPDatabase database)
	{
		SqlDatabaseManager sqlDatabaseManager = SqlDatabaseManager.FromConnectionString(database.DatabaseConnectionString);
		return sqlDatabaseManager.GetSize();
	}

	private static void RecordExternalSQMData()
	{
		if (externalSqmHandlers == null)
		{
			return;
		}
		ExternalSqmHandler[] array = externalSqmHandlers;
		foreach (ExternalSqmHandler externalSqmHandler in array)
		{
			try
			{
				externalSqmHandler.Execute();
			}
			catch (Exception ex)
			{
				ULSEvent.eventOSrvStaticSqmDataCollectionError_ss.Send(ex.Message, ex.ToString());
			}
		}
	}
}
