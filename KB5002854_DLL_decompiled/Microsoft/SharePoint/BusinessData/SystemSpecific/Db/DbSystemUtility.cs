using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db;

internal class DbSystemUtility : AbstractSystemUtility, ISystemPropertyValidator, IAdministrableSystem
{
	private static IDictionary<Type, DbType> dbTypeMap = new Dictionary<Type, DbType>
	{
		{
			typeof(bool),
			DbType.Boolean
		},
		{
			typeof(byte),
			DbType.Byte
		},
		{
			typeof(byte[]),
			DbType.Binary
		},
		{
			typeof(DateTime),
			DbType.DateTime
		},
		{
			typeof(DateTimeOffset),
			DbType.DateTimeOffset
		},
		{
			typeof(decimal),
			DbType.Decimal
		},
		{
			typeof(double),
			DbType.Double
		},
		{
			typeof(Guid),
			DbType.Guid
		},
		{
			typeof(short),
			DbType.Int16
		},
		{
			typeof(int),
			DbType.Int32
		},
		{
			typeof(long),
			DbType.Int64
		},
		{
			typeof(object),
			DbType.Object
		},
		{
			typeof(sbyte),
			DbType.SByte
		},
		{
			typeof(float),
			DbType.Single
		},
		{
			typeof(string),
			DbType.String
		},
		{
			typeof(TimeSpan),
			DbType.Time
		},
		{
			typeof(ushort),
			DbType.UInt16
		},
		{
			typeof(uint),
			DbType.UInt32
		},
		{
			typeof(ulong),
			DbType.UInt64
		},
		{
			typeof(bool?),
			DbType.Boolean
		},
		{
			typeof(byte?),
			DbType.Byte
		},
		{
			typeof(DateTime?),
			DbType.DateTime
		},
		{
			typeof(DateTimeOffset?),
			DbType.DateTimeOffset
		},
		{
			typeof(decimal?),
			DbType.Decimal
		},
		{
			typeof(double?),
			DbType.Double
		},
		{
			typeof(Guid?),
			DbType.Guid
		},
		{
			typeof(short?),
			DbType.Int16
		},
		{
			typeof(int?),
			DbType.Int32
		},
		{
			typeof(long?),
			DbType.Int64
		},
		{
			typeof(sbyte?),
			DbType.SByte
		},
		{
			typeof(float?),
			DbType.Single
		},
		{
			typeof(TimeSpan?),
			DbType.Time
		},
		{
			typeof(ushort?),
			DbType.UInt16
		},
		{
			typeof(uint?),
			DbType.UInt32
		},
		{
			typeof(ulong?),
			DbType.UInt64
		}
	};

	public override ITypeReflector DefaultTypeReflector => DbTypeReflector.Instance;

	public IList<AdministrableProperty> AdministrableLobSystemProperties => new List<AdministrableProperty>(0);

	public IList<AdministrableProperty> AdministrableLobSystemInstanceProperties
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected O, but got Unknown
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Expected O, but got Unknown
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Expected O, but got Unknown
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Expected O, but got Unknown
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Expected O, but got Unknown
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Expected O, but got Unknown
			List<AdministrableProperty> list = new List<AdministrableProperty>();
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_AccessProvider"), "", typeof(DbAccessProvider), "DatabaseAccessProvider", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_AuthenticationMode"), "", typeof(DbAuthenticationMode), "AuthenticationMode", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_DataSource"), "", typeof(string), "RdbConnection Data Source", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_InitialCatalog"), "", typeof(string), "RdbConnection Initial Catalog", typeof(string), true));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_IntegratedSecurity"), "", typeof(string), "RdbConnection Integrated Security", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_ConnectionPooling"), "", typeof(bool), "RdbConnection Pooling", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false));
			list.Add(new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false));
			return list;
		}
	}

	public override IEnumerator CreateEntityInstanceDataEnumerator(object rawAdapterEntityInstanceStream, ISharedEntityState sharedEntityState)
	{
		if (!(rawAdapterEntityInstanceStream is IDataReader dataReader))
		{
			try
			{
				return base.CreateEntityInstanceDataEnumerator(rawAdapterEntityInstanceStream, sharedEntityState);
			}
			catch (ArgumentException innerException)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidStream"), "rawAdapterEntityInstanceStream", innerException);
			}
		}
		return new DbEntityInstanceEnumerator(dataReader, sharedEntityState);
	}

	public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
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
		Initialize(lobSystemInstance, out var accessProviderObjectFactory, out var connectionManager, out var _);
		IDbConnection dbConnection = (IDbConnection)lobSystemInstance.CurrentConnection;
		bool flag = dbConnection != null;
		if (!flag)
		{
			try
			{
				dbConnection = (IDbConnection)connectionManager.GetConnection();
				ULS.SendTraceTag(1664562023u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Obtained connection from connection manager");
			}
			catch (InvalidCastException)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs0"), (IMetadataObject)(object)lobSystemInstance.GetLobSystem(), "ConnectionManagerType", ExceptionHelper.Instance);
			}
		}
		else
		{
			ULS.SendTraceTag(1664562024u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reusing open connection");
		}
		if (!dbConnection.State.Equals(ConnectionState.Open))
		{
			throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs1"));
		}
		try
		{
			ExecuteStaticInternal(accessProviderObjectFactory, connectionManager, methodInstance, lobSystemInstance, ((IMetadataObject)lobSystemInstance).GetProperties(), ref args, dbConnection, flag);
		}
		catch (DbException ex2)
		{
			ULS.SendTraceTag(1717777007u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The query against the database for LobSystem '{0}', LobSystemInstance '{1}', MethodInstance '{2}', caused an error : {3}", ((IMetadataStruct)lobSystemInstance.GetLobSystem()).Name, ((IMetadataStruct)lobSystemInstance).Name, ((IMetadataStruct)methodInstance).Name, ex2.Message);
			throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs2"), (Exception)ex2);
		}
		finally
		{
			if (!flag && !methodInstance.HasReturnTypeDescriptor)
			{
				connectionManager.CloseConnection((object)dbConnection);
			}
		}
	}

	internal static string GetSqlOrderByClause(object sortInput)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (sortInput != null)
		{
			List<SortingUtils.SortType> listOfSortTypesFromXml = SortingUtils.GetListOfSortTypesFromXml(sortInput.ToString());
			if (listOfSortTypesFromXml != null && listOfSortTypesFromXml.Count > 0)
			{
				stringBuilder.Append("ORDER BY ");
				for (int i = 0; i < listOfSortTypesFromXml.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(listOfSortTypesFromXml[i].ColumnName);
					if (listOfSortTypesFromXml[i].Ascending)
					{
						stringBuilder.Append(" ASC");
					}
					else
					{
						stringBuilder.Append(" DESC");
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal virtual void ExecuteStaticInternal(DbAccessProviderObjectFactory accessProviderObjectFactory, IConnectionManager connectionManager, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, INamedPropertyDictionary lobSystemInstanceProperties, ref object[] args, IDbConnection connection, bool connectionExplicitlyManaged)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Invalid comparison between Unknown and I4
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		IMethod method = methodInstance.GetMethod();
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		ILoadController loadController = method.GetDataClass().Catalog.GetLoadController();
		bool flag = loadController.IsThrottleRuleEnabled((ThrottleScope)1, (ThrottleType)4);
		int commandTimeout = 90;
		if (flag)
		{
			commandTimeout = loadController.GetThrottleRuleDefault((ThrottleScope)1, (ThrottleType)4) / 1000;
		}
		if (connection == null)
		{
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_NullConnectionReturned")));
		}
		IDbCommand dbCommand = accessProviderObjectFactory.CreateProviderCommand();
		dbCommand.Connection = connection;
		dbCommand.CommandType = GetCommandType(properties, method);
		dbCommand.CommandText = GetCommandText(properties, method).Trim();
		dbCommand.CommandTimeout = commandTimeout;
		ULS.SendTraceTag(1664562025u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Executing MethodInstance '{0}' representing command type '{1}'", ((IMetadataStruct)methodInstance).Name, dbCommand.CommandType.ToString());
		ULS.SendTraceTag(1664562026u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, dbCommand.CommandText);
		IParameter val = SetUpParameters(accessProviderObjectFactory, dbCommand, methodInstance.HasReturnTypeDescriptor ? methodInstance.GetReturnTypeDescriptor().GetParameter() : null, method.GetParameters(), ref args);
		ULS.SendTraceTag(1664562027u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature : {0}", DumpSignature(method));
		ULS.SendTraceTag(1664562028u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values");
		string[] array = DumpParameters(method, args).Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string output in array2)
		{
			ULS.SendTraceTag(1664562029u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, output);
		}
		CommandBehavior commandBehavior = CommandBehavior.Default;
		commandBehavior = (CommandBehavior)((int)commandBehavior | (((int)methodInstance.MethodInstanceType == 16) ? 16 : 0));
		IDataReader dataReader = null;
		try
		{
			accessProviderObjectFactory.GetProviderCasPermission().Assert();
			try
			{
				using SPBandwidthUsageMonitoredScope sPBandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null);
				sPBandwidthUsageMonitoredScope.RequestContentLen = (int)SPUtility.GetObjectSize(dbCommand.CommandText);
				dataReader = dbCommand.ExecuteReader(commandBehavior);
				sPBandwidthUsageMonitoredScope.ResponseContentLen = 0;
				sPBandwidthUsageMonitoredScope.Result = 200;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}
		catch (Exception ex)
		{
			SendExecuteExceptionEvent(dbCommand.CommandText, dbCommand.Connection.ConnectionString, ex.Message);
			if (!connectionExplicitlyManaged)
			{
				connectionManager.CloseConnection((object)connection);
			}
			SqlException ex2 = ex as SqlException;
			if (flag && ex2 != null && ex2.Number == -2)
			{
				bool flag2 = false;
				string format = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeoutForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeout"));
				throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, format, new object[1] { loadController.GetThrottleRuleDefault((ThrottleScope)1, (ThrottleType)4) }), (Exception)ex2);
			}
			throw;
		}
		if (val != null)
		{
			args[val.OrdinalNumber] = PackageReturnValue(new ManagedThrottledIDataReader(dataReader, loadController, connectionManager, connection, connectionExplicitlyManaged, dbCommand), methodInstance, accessProviderObjectFactory);
		}
		ULS.SendTraceTag(1664562030u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finished executing query");
	}

	protected virtual IParameter SetUpParameters(DbAccessProviderObjectFactory accessProviderObjectFactory, IDbCommand command, IParameter returnParameter, IParameterCollection parameters, ref object[] parameterValues)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected I4, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Invalid comparison between Unknown and I4
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Invalid comparison between Unknown and I4
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Invalid comparison between Unknown and I4
		IParameter result = null;
		foreach (IParameter item in (IEnumerable<IParameter>)parameters)
		{
			if ((int)item.Direction == 4)
			{
				result = item;
			}
			if (returnParameter != null && ((IMetadataStruct)item).Id == ((IMetadataStruct)returnParameter).Id)
			{
				continue;
			}
			ITypeDescriptor rootTypeDescriptor = item.GetRootTypeDescriptor();
			ITypeDescriptor val = null;
			ITypeReflector typeReflector = item.TypeReflector;
			StringBuilder stringBuilder = null;
			int num = 1;
			bool flag = false;
			object obj = parameterValues[item.OrdinalNumber];
			object obj2 = obj;
			if (rootTypeDescriptor.IsSortInput)
			{
				command.CommandText = command.CommandText.Replace(((IMetadataStruct)item).Name, GetSqlOrderByClause(obj));
				continue;
			}
			if (rootTypeDescriptor.IsCollection && obj != null)
			{
				flag = true;
				num = typeReflector.GetCollectionSize(rootTypeDescriptor, obj);
				ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
				val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
				stringBuilder = new StringBuilder();
			}
			bool flag2 = false;
			Type type = null;
			type = ((!flag) ? typeReflector.GetDotNetType(rootTypeDescriptor) : typeReflector.GetDotNetType(val));
			if (!dbTypeMap.TryGetValue(type, out var value))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_UnsupportedParameterType"), type.FullName, ((IMetadataStruct)item.GetRootTypeDescriptor()).Name, ((IMetadataStruct)item).Name, ((IMetadataStruct)item.GetMethod()).Name, ((IMetadataStruct)item.GetMethod().GetDataClass()).Name, item.GetMethod().GetDataClass().Namespace));
			}
			for (int i = 0; i < num; i++)
			{
				if (flag)
				{
					obj = typeReflector.Get(val, rootTypeDescriptor, obj2, i);
					if (obj == null)
					{
						continue;
					}
				}
				IDbDataParameter dbDataParameter = accessProviderObjectFactory.CreateProviderDataParameter();
				DirectionType direction = item.Direction;
				switch (direction - 2)
				{
				case 1:
					dbDataParameter.Direction = ParameterDirection.InputOutput;
					break;
				case 0:
					dbDataParameter.Direction = ParameterDirection.Output;
					break;
				case 2:
					dbDataParameter.Direction = ParameterDirection.ReturnValue;
					break;
				default:
					dbDataParameter.Direction = ParameterDirection.Input;
					break;
				}
				dbDataParameter.ParameterName = (flag ? string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
				{
					((IMetadataStruct)item).Name,
					i
				}) : ((IMetadataStruct)item).Name);
				if (flag)
				{
					if (flag2)
					{
						stringBuilder.AppendFormat(", {0}", dbDataParameter.ParameterName);
					}
					else
					{
						stringBuilder.Append(dbDataParameter.ParameterName);
					}
				}
				if (obj != null)
				{
					dbDataParameter.Value = obj;
				}
				else
				{
					dbDataParameter.Value = DBNull.Value;
				}
				accessProviderObjectFactory.SetProviderDataParameterType(dbDataParameter, value);
				command.Parameters.Add(dbDataParameter);
				flag2 = true;
				if (!flag && ((int)item.Direction == 3 || (int)item.Direction == 2 || (int)item.Direction == 4))
				{
					parameterValues[item.OrdinalNumber] = dbDataParameter;
				}
			}
			if (!flag2)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs5"), type.FullName, ((IMetadataStruct)item.GetRootTypeDescriptor()).Name, ((IMetadataStruct)item).Name, ((IMetadataStruct)item.GetMethod()).Name, ((IMetadataStruct)item.GetMethod().GetDataClass()).Name, item.GetMethod().GetDataClass().Namespace));
			}
			if (flag)
			{
				command.CommandText = command.CommandText.Replace(((IMetadataStruct)item).Name, stringBuilder.ToString());
			}
		}
		return result;
	}

	protected virtual object PackageReturnValue(ManagedThrottledIDataReader dataReader, IMethodInstance methodInstance, DbAccessProviderObjectFactory accessProviderObjectFactory)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Invalid comparison between Unknown and I4
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		ITypeDescriptor rootTypeDescriptor = methodInstance.GetReturnTypeDescriptor().GetParameter().GetRootTypeDescriptor();
		ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
		ITypeDescriptor val = ((((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count > 0) ? ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0] : null);
		ITypeReflector typeReflector = rootTypeDescriptor.GetParameter().TypeReflector;
		if (!typeof(IDataReader).IsAssignableFrom(typeReflector.GetDotNetType(rootTypeDescriptor)) || (short)(rootTypeDescriptor.Flags & 8) != 8)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidReturnTD"), ((IMetadataStruct)rootTypeDescriptor).Name, ((IMetadataStruct)methodInstance.GetMethod()).Name, ((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name, methodInstance.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)rootTypeDescriptor, (!typeof(IDataReader).IsAssignableFrom(typeReflector.GetDotNetType(rootTypeDescriptor))) ? "TypeName" : "Flags", ExceptionHelper.Instance);
		}
		if (val == null || ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors).Count != 1 || !typeof(IDataRecord).IsAssignableFrom(typeReflector.GetDotNetType(val)))
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidReturnTDChild"), ((IMetadataStruct)rootTypeDescriptor).Name, ((IMetadataStruct)methodInstance.GetMethod()).Name, ((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name, methodInstance.GetMethod().GetDataClass().Namespace), (IMetadataObject)(object)rootTypeDescriptor, (!typeof(IDataRecord).IsAssignableFrom(typeReflector.GetDotNetType(val))) ? "TypeName" : "ChildTypeDescriptors", ExceptionHelper.Instance);
		}
		if ((int)methodInstance.MethodInstanceType == 16)
		{
			if (dataReader.FieldCount != 1)
			{
				dataReader.Close();
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_StreamsNeedOneColumnDataReaders"), new object[3]
				{
					((IMetadataStruct)methodInstance).Name,
					((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name,
					methodInstance.GetMethod().GetDataClass().Namespace
				}));
			}
			if (!dataReader.GetName(0).Equals(((IMetadataStruct)methodInstance.GetReturnTypeDescriptor()).Name))
			{
				dataReader.Close();
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_WrongColumn"), ((IMetadataStruct)methodInstance.GetReturnTypeDescriptor()).Name, ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)methodInstance.GetMethod().GetDataClass()).Name, methodInstance.GetMethod().GetDataClass().Namespace));
			}
			if (dataReader.Read())
			{
				ITypeDescriptor returnTypeDescriptor = methodInstance.GetReturnTypeDescriptor();
				Type dotNetType = returnTypeDescriptor.GetParameter().TypeReflector.GetDotNetType(returnTypeDescriptor);
				return new DbStreamingAdapterObject(accessProviderObjectFactory.GetProviderStream(dotNetType, dataReader.UnderlyingDataReader), dataReader);
			}
			dataReader.Close();
			throw new ObjectNotFoundException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractEntityInstance_cs2"));
		}
		return dataReader;
	}

	protected virtual CommandType GetCommandType(INamedPropertyDictionary methodProperties, IMethod method)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (((IReadOnlyDictionary<string, object>)(object)methodProperties).ContainsKey("RdbCommandType"))
		{
			object obj = ((IReadOnlyDictionary<string, object>)(object)methodProperties)["RdbCommandType"];
			CommandType? commandType = obj as CommandType?;
			string text = (commandType.HasValue ? null : (obj as string));
			if (commandType.HasValue)
			{
				return commandType.Value;
			}
			if (!string.IsNullOrEmpty(text))
			{
				return (CommandType)Enum.Parse(typeof(CommandType), text.Trim());
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs3"), new object[2]
			{
				"RdbCommandType",
				((IMetadataStruct)method).Id
			}), (IMetadataObject)(object)method, "Properties", ExceptionHelper.Instance);
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs4"), new object[2]
		{
			"RdbCommandType",
			((IMetadataStruct)method).Id
		}), (IMetadataObject)(object)method, "Properties", ExceptionHelper.Instance);
	}

	protected virtual string GetCommandText(INamedPropertyDictionary methodProperties, IMethod method)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (((IReadOnlyDictionary<string, object>)(object)methodProperties).ContainsKey("RdbCommandText"))
		{
			string text = ((IReadOnlyDictionary<string, object>)(object)methodProperties)["RdbCommandText"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs3"), new object[2]
			{
				"RdbCommandText",
				((IMetadataStruct)method).Id
			}), (IMetadataObject)(object)method, "Properties", ExceptionHelper.Instance);
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs4"), new object[2]
		{
			"RdbCommandText",
			((IMetadataStruct)method).Id
		}), (IMetadataObject)(object)method, "Properties", ExceptionHelper.Instance);
	}

	protected virtual void Initialize(ILobSystemInstance lobSystemInstance, out DbAccessProviderObjectFactory accessProviderObjectFactory, out IConnectionManager connectionManager, out DbAuthenticationMode authenticationMode)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		accessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(properties);
		connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
		authenticationMode = DbSystemPropertyParser.GetDbAuthenticationMode(properties);
		ULS.SendTraceTag(1664562031u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initialized DbSystemUtility for LobSystemInstance with Id '{0}'", ((IMetadataStruct)lobSystemInstance).Id);
		ULS.SendTraceTag(1664562032u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db AuthN Mode: '{0}' Db Provider: '{1}'", authenticationMode, accessProviderObjectFactory.DbAccessProvider);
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
		ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcDatabaseAdapterExecutionException, connectionString, 300, commandText, connectionString, AppDomain.CurrentDomain.FriendlyName, errorMessage);
	}

	public void ValidateLobSystemProperty(string name, ref object value, string metadataObjectName, Type metadataObjectType)
	{
	}

	public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (name.Equals("DatabaseAccessProvider"))
		{
			if (rawValue is DbAccessProvider)
			{
				rawValue = rawValue.ToString();
			}
			if (!(rawValue is string text) || !Enum.IsDefined(typeof(DbAccessProvider), text.Trim()))
			{
				throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
		}
		else if (name.Equals("AuthenticationMode"))
		{
			if (rawValue is DbAuthenticationMode)
			{
				rawValue = rawValue.ToString();
			}
			if (!(rawValue is string text2) || !Enum.IsDefined(typeof(DbAuthenticationMode), text2.Trim()))
			{
				throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
			}
		}
	}

	internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
	{
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		string text = null;
		string text2 = (string)((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties())["RdbConnection Data Source"];
		if (text2 == null)
		{
			return null;
		}
		text2 = text2.Trim();
		text = text2;
		if (text2.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
		{
			int num = text2.IndexOf(",", StringComparison.Ordinal);
			int num2 = 0;
			num2 = ((num <= 0) ? (text2.Length - 4) : (num - 4));
			text = text2.Substring(4, num2);
		}
		else if (text2.Contains("\\"))
		{
			int startIndex = text2.IndexOf("\\", StringComparison.Ordinal);
			text = text2.Remove(startIndex);
		}
		if (string.Compare(text, ".", StringComparison.Ordinal) == 0)
		{
			text = "localhost";
		}
		return text;
	}
}
