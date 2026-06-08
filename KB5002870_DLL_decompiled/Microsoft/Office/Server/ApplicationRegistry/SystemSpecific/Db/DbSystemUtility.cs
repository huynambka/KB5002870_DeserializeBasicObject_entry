using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Security;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class DbSystemUtility : AbstractSystemUtility
{
	public const string RdbCommandTypePropertyName = "RdbCommandType";

	public const string RdbCommandTextPropertyName = "RdbCommandText";

	private static IDictionary<Type, DbType> dbTypeMap;

	private DbAccessProviderObjectFactory accessProviderObjectFactory;

	private IConnectionManager connectionManager;

	private DbAuthenticationMode authenticationMode;

	private bool initialized;

	static DbSystemUtility()
	{
		dbTypeMap = new Dictionary<Type, DbType>();
		if (dbTypeMap.Count != 0)
		{
			return;
		}
		lock (dbTypeMap)
		{
			if (dbTypeMap.Count == 0)
			{
				dbTypeMap[typeof(bool)] = DbType.Boolean;
				dbTypeMap[typeof(byte)] = DbType.Byte;
				dbTypeMap[typeof(DateTime)] = DbType.DateTime;
				dbTypeMap[typeof(decimal)] = DbType.Decimal;
				dbTypeMap[typeof(double)] = DbType.Double;
				dbTypeMap[typeof(short)] = DbType.Int16;
				dbTypeMap[typeof(int)] = DbType.Int32;
				dbTypeMap[typeof(long)] = DbType.Int64;
				dbTypeMap[typeof(object)] = DbType.Object;
				dbTypeMap[typeof(sbyte)] = DbType.SByte;
				dbTypeMap[typeof(float)] = DbType.Single;
				dbTypeMap[typeof(string)] = DbType.String;
				dbTypeMap[typeof(ushort)] = DbType.UInt16;
				dbTypeMap[typeof(uint)] = DbType.UInt32;
				dbTypeMap[typeof(ulong)] = DbType.UInt64;
				dbTypeMap[typeof(Guid)] = DbType.Guid;
				dbTypeMap[typeof(bool?)] = DbType.Boolean;
				dbTypeMap[typeof(byte?)] = DbType.Byte;
				dbTypeMap[typeof(DateTime?)] = DbType.DateTime;
				dbTypeMap[typeof(decimal?)] = DbType.Decimal;
				dbTypeMap[typeof(double?)] = DbType.Double;
				dbTypeMap[typeof(short?)] = DbType.Int16;
				dbTypeMap[typeof(int?)] = DbType.Int32;
				dbTypeMap[typeof(long?)] = DbType.Int64;
				dbTypeMap[typeof(sbyte?)] = DbType.SByte;
				dbTypeMap[typeof(float?)] = DbType.Single;
				dbTypeMap[typeof(ushort?)] = DbType.UInt16;
				dbTypeMap[typeof(uint?)] = DbType.UInt32;
				dbTypeMap[typeof(ulong?)] = DbType.UInt64;
				dbTypeMap[typeof(Guid?)] = DbType.Guid;
			}
		}
	}

	public override IEntityInstanceEnumerator CreateEntityInstanceDataReader(object rawAdapterEntityInstanceStream, SharedEntityState sharedEntityState)
	{
		if (!(rawAdapterEntityInstanceStream is IDataReader))
		{
			try
			{
				return base.CreateEntityInstanceDataReader(rawAdapterEntityInstanceStream, sharedEntityState);
			}
			catch (ArgumentException innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8621), "rawAdapterEntityInstanceStream", innerException);
			}
		}
		return new DbEntityInstanceEnumerator((IDataReader)rawAdapterEntityInstanceStream, sharedEntityState);
	}

	public override void ExecuteStatic(MethodInstance methodInstance, LobSystemInstance lobSystemInstance, ref object[] args)
	{
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (!initialized)
		{
			Initialize(lobSystemInstance);
		}
		IDbConnection dbConnection = (IDbConnection)lobSystemInstance.CurrentConnection;
		bool flag = dbConnection != null;
		if (!flag)
		{
			try
			{
				dbConnection = (IDbConnection)connectionManager.GetConnection();
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987953u, ULSCat.msoulscat_SPS_BusinessData, "Obtained connection from connection manager");
				}
			}
			catch (InvalidCastException)
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8843), lobSystemInstance.GetLobSystem(), "ConnectionManagerType");
			}
		}
		else if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987954u, ULSCat.msoulscat_SPS_BusinessData, "Reusing open connection");
		}
		if (!dbConnection.State.Equals(ConnectionState.Open))
		{
			throw new CannotConnectException(StringResourceManager.GetString((LocStringId)8844));
		}
		ExecuteStaticInternal(methodInstance, lobSystemInstance, lobSystemInstance.GetProperties(), ref args, dbConnection, flag);
	}

	internal virtual void ExecuteStaticInternal(MethodInstance methodInstance, LobSystemInstance lobSystemInstance, NamedPropertyDictionary lobSystemInstanceProperties, ref object[] args, IDbConnection connection, bool connectionExplicitlyManaged)
	{
		Method method = methodInstance.GetMethod();
		NamedPropertyDictionary properties = method.GetProperties();
		if (connection == null)
		{
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8620)));
		}
		IDbCommand dbCommand = accessProviderObjectFactory.CreateProviderCommand();
		dbCommand.Connection = connection;
		dbCommand.CommandType = GetCommandType(properties, method);
		dbCommand.CommandText = GetCommandText(properties, method).Trim();
		dbCommand.CommandTimeout = 90;
		PortalLog.LogStringTag(926507894u, ULSCat.msoulscat_SPS_BusinessData, "Executing MethodInstance '" + methodInstance.Name + "' representing command type '" + dbCommand.CommandType.ToString() + "': ");
		PortalLog.LogStringTag(926507895u, ULSCat.msoulscat_SPS_BusinessData, dbCommand.CommandText);
		SetUpParameters(dbCommand, methodInstance.GetReturnTypeDescriptor().GetParameter(), method.GetParameters(), ref args);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926507896u, ULSCat.msoulscat_SPS_BusinessData, "Parameter Signature: " + DumpSignature(method));
			PortalLog.LogStringTag(926507897u, ULSCat.msoulscat_SPS_BusinessData, "Parameter Values: ");
			string[] array = DumpParameters(method, args).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string format in array2)
			{
				PortalLog.LogStringTag(926507898u, ULSCat.msoulscat_SPS_BusinessData, format);
			}
		}
		IDataReader dataReader = null;
		try
		{
			if (connectionExplicitlyManaged)
			{
				accessProviderObjectFactory.GetProviderCasPermission().Assert();
				try
				{
					dataReader = dbCommand.ExecuteReader();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			else
			{
				accessProviderObjectFactory.GetProviderCasPermission().Assert();
				try
				{
					dataReader = dbCommand.ExecuteReader(CommandBehavior.CloseConnection);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
		}
		catch (Exception ex)
		{
			SendExecuteExceptionEvent(dbCommand.CommandText, dbCommand.Connection.ConnectionString, ex.Message);
			throw;
		}
		checked
		{
			object[] array3 = new object[args.Length + 1];
			args.CopyTo(array3, 0);
			array3[array3.Length - 1] = dataReader;
			args = array3;
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987957u, ULSCat.msoulscat_SPS_BusinessData, "Finished executing query");
			}
		}
	}

	protected virtual void SetUpParameters(IDbCommand command, Parameter returnParameter, ParameterCollection parameters, ref object[] parameterValues)
	{
		int num = 0;
		foreach (Parameter parameter in parameters)
		{
			if (parameter.Id != returnParameter.Id)
			{
				if (parameter.Direction.Equals(DirectionType.InOut) || parameter.Direction.Equals(DirectionType.Out) || parameter.Direction.Equals(DirectionType.Return))
				{
					throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8845), parameter, "Direction");
				}
				IDbDataParameter dbDataParameter = accessProviderObjectFactory.CreateProviderDataParameter();
				dbDataParameter.Direction = ParameterDirection.Input;
				dbDataParameter.ParameterName = parameter.Name;
				if (parameterValues[num] != null)
				{
					dbDataParameter.Value = parameterValues[num];
				}
				else
				{
					dbDataParameter.Value = DBNull.Value;
				}
				if (parameterValues[num] != null)
				{
					dbDataParameter.DbType = dbTypeMap[parameterValues[num].GetType()];
				}
				else
				{
					dbDataParameter.DbType = dbTypeMap[Type.GetType(parameter.GetRootTypeDescriptor().TypeName, throwOnError: true)];
				}
				num = checked(num + 1);
				command.Parameters.Add(dbDataParameter);
			}
		}
	}

	protected virtual CommandType GetCommandType(NamedPropertyDictionary methodProperties, Method method)
	{
		if (methodProperties.ContainsKey("RdbCommandType"))
		{
			object obj = methodProperties["RdbCommandType"];
			if (obj != null && obj is CommandType)
			{
				return (CommandType)obj;
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8846), new object[2] { "RdbCommandType", method.Id }), method, "Properties");
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8847), new object[2] { "RdbCommandType", method.Id }), method, "Properties");
	}

	protected virtual string GetCommandText(NamedPropertyDictionary methodProperties, Method method)
	{
		if (methodProperties.ContainsKey("RdbCommandText"))
		{
			object obj = methodProperties["RdbCommandText"];
			if (obj != null && obj is string)
			{
				return (string)obj;
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8846), new object[2] { "RdbCommandText", method.Id }), method, "Properties");
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8847), new object[2] { "RdbCommandText", method.Id }), method, "Properties");
	}

	protected virtual void Initialize(LobSystemInstance lobSystemInstance)
	{
		NamedPropertyDictionary properties = lobSystemInstance.GetProperties();
		accessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(properties);
		connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
		authenticationMode = DbSystemPropertyParser.GetDbAuthenticationMode(properties);
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925987959u, ULSCat.msoulscat_SPS_BusinessData, "Initialized DbSystemUtility for LobSystemInstance with Id '" + lobSystemInstance.Id + "'");
			PortalLog.LogStringTag(925987960u, ULSCat.msoulscat_SPS_BusinessData, "Db AuthN Mode: " + authenticationMode);
			PortalLog.LogStringTag(925987961u, ULSCat.msoulscat_SPS_BusinessData, "Db Provider: " + accessProviderObjectFactory.DbAccessProvider);
		}
	}

	private void SendExecuteExceptionEvent(string commandText, string connectionString, string errorMessage)
	{
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		dbConnectionStringBuilder.ConnectionString = connectionString;
		IList<string> list = new List<string>();
		foreach (string key in dbConnectionStringBuilder.Keys)
		{
			if (key.Equals("pwd", StringComparison.OrdinalIgnoreCase) || key.Equals("password", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(key);
			}
		}
		foreach (string item in list)
		{
			dbConnectionStringBuilder[item] = "****";
		}
		ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventSpsBdcDatabaseAdapterExecutionException, connectionString, 300, commandText, connectionString, AppDomain.CurrentDomain.FriendlyName, errorMessage);
	}
}
