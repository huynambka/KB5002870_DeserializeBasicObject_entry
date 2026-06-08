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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Db
{
	// Token: 0x0200376C RID: 14188
	internal class DbSystemUtility : AbstractSystemUtility, ISystemPropertyValidator, IAdministrableSystem
	{
		// Token: 0x06020DAF RID: 134575 RVA: 0x00B60AA0 File Offset: 0x00B5ECA0
		public override IEnumerator CreateEntityInstanceDataEnumerator(object rawAdapterEntityInstanceStream, ISharedEntityState sharedEntityState)
		{
			IDataReader dataReader = rawAdapterEntityInstanceStream as IDataReader;
			if (dataReader == null)
			{
				try
				{
					return base.CreateEntityInstanceDataEnumerator(rawAdapterEntityInstanceStream, sharedEntityState);
				}
				catch (ArgumentException ex)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidStream"), "rawAdapterEntityInstanceStream", ex);
				}
			}
			return new DbEntityInstanceEnumerator(dataReader, sharedEntityState);
		}

		// Token: 0x06020DB0 RID: 134576 RVA: 0x00B60AF8 File Offset: 0x00B5ECF8
		public override void ExecuteStatic(IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, object[] args, IExecutionContext context)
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
			DbAccessProviderObjectFactory dbAccessProviderObjectFactory;
			IConnectionManager connectionManager;
			DbAuthenticationMode dbAuthenticationMode;
			this.Initialize(lobSystemInstance, out dbAccessProviderObjectFactory, out connectionManager, out dbAuthenticationMode);
			IDbConnection dbConnection = (IDbConnection)lobSystemInstance.CurrentConnection;
			bool flag = dbConnection != null;
			if (!flag)
			{
				try
				{
					dbConnection = (IDbConnection)connectionManager.GetConnection();
					ULS.SendTraceTag(1664562023U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Obtained connection from connection manager");
					goto IL_00B0;
				}
				catch (InvalidCastException)
				{
					throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs0"), lobSystemInstance.GetLobSystem(), "ConnectionManagerType", ExceptionHelper.Instance);
				}
			}
			ULS.SendTraceTag(1664562024U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reusing open connection");
			IL_00B0:
			if (!dbConnection.State.Equals(ConnectionState.Open))
			{
				throw new CannotConnectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs1"));
			}
			try
			{
				this.ExecuteStaticInternal(dbAccessProviderObjectFactory, connectionManager, methodInstance, lobSystemInstance, lobSystemInstance.GetProperties(), ref args, dbConnection, flag);
			}
			catch (DbException ex)
			{
				ULS.SendTraceTag(1717777007U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The query against the database for LobSystem '{0}', LobSystemInstance '{1}', MethodInstance '{2}', caused an error : {3}", new object[]
				{
					lobSystemInstance.GetLobSystem().Name,
					lobSystemInstance.Name,
					methodInstance.Name,
					ex.Message
				});
				throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs2"), ex);
			}
			finally
			{
				if (!flag && !methodInstance.HasReturnTypeDescriptor)
				{
					connectionManager.CloseConnection(dbConnection);
				}
			}
		}

		// Token: 0x1700A731 RID: 42801
		// (get) Token: 0x06020DB1 RID: 134577 RVA: 0x00B60CA0 File Offset: 0x00B5EEA0
		public override ITypeReflector DefaultTypeReflector
		{
			get
			{
				return DbTypeReflector.Instance;
			}
		}

		// Token: 0x06020DB2 RID: 134578 RVA: 0x00B60CA8 File Offset: 0x00B5EEA8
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

		// Token: 0x06020DB3 RID: 134579 RVA: 0x00B60D48 File Offset: 0x00B5EF48
		internal virtual void ExecuteStaticInternal(DbAccessProviderObjectFactory accessProviderObjectFactory, IConnectionManager connectionManager, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance, INamedPropertyDictionary lobSystemInstanceProperties, ref object[] args, IDbConnection connection, bool connectionExplicitlyManaged)
		{
			IMethod method = methodInstance.GetMethod();
			INamedPropertyDictionary properties = method.GetProperties();
			ILoadController loadController = method.GetDataClass().Catalog.GetLoadController();
			bool flag = loadController.IsThrottleRuleEnabled(ThrottleScope.Database, ThrottleType.Timeout);
			int num = 90;
			if (flag)
			{
				num = loadController.GetThrottleRuleDefault(ThrottleScope.Database, ThrottleType.Timeout) / 1000;
			}
			if (connection == null)
			{
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbConnectionManager_NullConnectionReturned"), new object[0]));
			}
			IDbCommand dbCommand = accessProviderObjectFactory.CreateProviderCommand();
			dbCommand.Connection = connection;
			dbCommand.CommandType = this.GetCommandType(properties, method);
			dbCommand.CommandText = this.GetCommandText(properties, method).Trim();
			dbCommand.CommandTimeout = num;
			ULS.SendTraceTag(1664562025U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Executing MethodInstance '{0}' representing command type '{1}'", new object[]
			{
				methodInstance.Name,
				dbCommand.CommandType.ToString()
			});
			ULS.SendTraceTag(1664562026U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, dbCommand.CommandText);
			IParameter parameter = this.SetUpParameters(accessProviderObjectFactory, dbCommand, methodInstance.HasReturnTypeDescriptor ? methodInstance.GetReturnTypeDescriptor().GetParameter() : null, method.GetParameters(), ref args);
			ULS.SendTraceTag(1664562027U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Signature : {0}", new object[] { this.DumpSignature(method) });
			ULS.SendTraceTag(1664562028U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Parameter Values");
			string[] array = this.DumpParameters(method, args).Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				ULS.SendTraceTag(1664562029U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, text);
			}
			CommandBehavior commandBehavior = CommandBehavior.Default;
			commandBehavior |= ((methodInstance.MethodInstanceType == MethodInstanceType.StreamAccessor) ? CommandBehavior.SequentialAccess : CommandBehavior.Default);
			IDataReader dataReader = null;
			try
			{
				accessProviderObjectFactory.GetProviderCasPermission().Assert();
				try
				{
					using (SPBandwidthUsageMonitoredScope spbandwidthUsageMonitoredScope = new SPBandwidthUsageMonitoredScope(SPBandwidthUserComponentId.BCS, SPBandwidthAccessType.DB, null))
					{
						spbandwidthUsageMonitoredScope.RequestContentLen = (int)SPUtility.GetObjectSize(dbCommand.CommandText);
						dataReader = dbCommand.ExecuteReader(commandBehavior);
						spbandwidthUsageMonitoredScope.ResponseContentLen = 0;
						spbandwidthUsageMonitoredScope.Result = 200;
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch (Exception ex)
			{
				this.SendExecuteExceptionEvent(dbCommand.CommandText, dbCommand.Connection.ConnectionString, ex.Message);
				if (!connectionExplicitlyManaged)
				{
					connectionManager.CloseConnection(connection);
				}
				SqlException ex2 = ex as SqlException;
				if (flag && ex2 != null && ex2.Number == -2)
				{
					string text2 = (SPGlobal.IsSPO ? Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeoutForSPO") : Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingTimeout"));
					throw new ExceededLimitException(string.Format(CultureInfo.CurrentCulture, text2, new object[] { loadController.GetThrottleRuleDefault(ThrottleScope.Database, ThrottleType.Timeout) }), ex2);
				}
				throw;
			}
			if (parameter != null)
			{
				args[(int)parameter.OrdinalNumber] = this.PackageReturnValue(new ManagedThrottledIDataReader(dataReader, loadController, connectionManager, connection, connectionExplicitlyManaged, dbCommand), methodInstance, accessProviderObjectFactory);
			}
			ULS.SendTraceTag(1664562030U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Finished executing query");
		}

		// Token: 0x06020DB4 RID: 134580 RVA: 0x00B6109C File Offset: 0x00B5F29C
		protected virtual IParameter SetUpParameters(DbAccessProviderObjectFactory accessProviderObjectFactory, IDbCommand command, IParameter returnParameter, IParameterCollection parameters, ref object[] parameterValues)
		{
			IParameter parameter = null;
			foreach (IParameter parameter2 in parameters)
			{
				if (parameter2.Direction == DirectionType.Return)
				{
					parameter = parameter2;
				}
				if (returnParameter == null || parameter2.Id != returnParameter.Id)
				{
					ITypeDescriptor rootTypeDescriptor = parameter2.GetRootTypeDescriptor();
					ITypeDescriptor typeDescriptor = null;
					ITypeReflector typeReflector = parameter2.TypeReflector;
					StringBuilder stringBuilder = null;
					int num = 1;
					bool flag = false;
					object obj = parameterValues[(int)parameter2.OrdinalNumber];
					object obj2 = obj;
					if (rootTypeDescriptor.IsSortInput)
					{
						command.CommandText = command.CommandText.Replace(parameter2.Name, DbSystemUtility.GetSqlOrderByClause(obj));
					}
					else
					{
						if (rootTypeDescriptor.IsCollection && obj != null)
						{
							flag = true;
							num = typeReflector.GetCollectionSize(rootTypeDescriptor, obj);
							ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
							typeDescriptor = childTypeDescriptors[0];
							stringBuilder = new StringBuilder();
						}
						bool flag2 = false;
						Type type;
						if (flag)
						{
							type = typeReflector.GetDotNetType(typeDescriptor);
						}
						else
						{
							type = typeReflector.GetDotNetType(rootTypeDescriptor);
						}
						DbType dbType;
						if (!DbSystemUtility.dbTypeMap.TryGetValue(type, out dbType))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_UnsupportedParameterType"), new object[]
							{
								type.FullName,
								parameter2.GetRootTypeDescriptor().Name,
								parameter2.Name,
								parameter2.GetMethod().Name,
								parameter2.GetMethod().GetDataClass().Name,
								parameter2.GetMethod().GetDataClass().Namespace
							}));
						}
						int i = 0;
						while (i < num)
						{
							if (!flag)
							{
								goto IL_0198;
							}
							obj = typeReflector.Get(typeDescriptor, rootTypeDescriptor, obj2, i);
							if (obj != null)
							{
								goto IL_0198;
							}
							IL_02B4:
							i++;
							continue;
							IL_0198:
							IDbDataParameter dbDataParameter = accessProviderObjectFactory.CreateProviderDataParameter();
							switch (parameter2.Direction)
							{
							case DirectionType.Out:
								dbDataParameter.Direction = ParameterDirection.Output;
								break;
							case DirectionType.InOut:
								dbDataParameter.Direction = ParameterDirection.InputOutput;
								break;
							case DirectionType.Return:
								dbDataParameter.Direction = ParameterDirection.ReturnValue;
								break;
							default:
								dbDataParameter.Direction = ParameterDirection.Input;
								break;
							}
							dbDataParameter.ParameterName = (flag ? string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { parameter2.Name, i }) : parameter2.Name);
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
							accessProviderObjectFactory.SetProviderDataParameterType(dbDataParameter, dbType);
							command.Parameters.Add(dbDataParameter);
							flag2 = true;
							if (!flag && (parameter2.Direction == DirectionType.InOut || parameter2.Direction == DirectionType.Out || parameter2.Direction == DirectionType.Return))
							{
								parameterValues[(int)parameter2.OrdinalNumber] = dbDataParameter;
								goto IL_02B4;
							}
							goto IL_02B4;
						}
						if (!flag2)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs5"), new object[]
							{
								type.FullName,
								parameter2.GetRootTypeDescriptor().Name,
								parameter2.Name,
								parameter2.GetMethod().Name,
								parameter2.GetMethod().GetDataClass().Name,
								parameter2.GetMethod().GetDataClass().Namespace
							}));
						}
						if (flag)
						{
							command.CommandText = command.CommandText.Replace(parameter2.Name, stringBuilder.ToString());
						}
					}
				}
			}
			return parameter;
		}

		// Token: 0x06020DB5 RID: 134581 RVA: 0x00B61450 File Offset: 0x00B5F650
		protected virtual object PackageReturnValue(ManagedThrottledIDataReader dataReader, IMethodInstance methodInstance, DbAccessProviderObjectFactory accessProviderObjectFactory)
		{
			ITypeDescriptor rootTypeDescriptor = methodInstance.GetReturnTypeDescriptor().GetParameter().GetRootTypeDescriptor();
			ITypeDescriptorCollection childTypeDescriptors = rootTypeDescriptor.GetChildTypeDescriptors();
			ITypeDescriptor typeDescriptor = ((childTypeDescriptors.Count > 0) ? childTypeDescriptors[0] : null);
			ITypeReflector typeReflector = rootTypeDescriptor.GetParameter().TypeReflector;
			if (!typeof(IDataReader).IsAssignableFrom(typeReflector.GetDotNetType(rootTypeDescriptor)) || (short)(rootTypeDescriptor.Flags & TypeDescriptorFlags.IsCollection) != 8)
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidReturnTD"), new object[]
				{
					rootTypeDescriptor.Name,
					methodInstance.GetMethod().Name,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace
				}), rootTypeDescriptor, (!typeof(IDataReader).IsAssignableFrom(typeReflector.GetDotNetType(rootTypeDescriptor))) ? "TypeName" : "Flags", ExceptionHelper.Instance);
			}
			if (typeDescriptor == null || childTypeDescriptors.Count != 1 || !typeof(IDataRecord).IsAssignableFrom(typeReflector.GetDotNetType(typeDescriptor)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbSystemUtility_InvalidReturnTDChild"), new object[]
				{
					rootTypeDescriptor.Name,
					methodInstance.GetMethod().Name,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace
				}), rootTypeDescriptor, (!typeof(IDataRecord).IsAssignableFrom(typeReflector.GetDotNetType(typeDescriptor))) ? "TypeName" : "ChildTypeDescriptors", ExceptionHelper.Instance);
			}
			if (methodInstance.MethodInstanceType != MethodInstanceType.StreamAccessor)
			{
				return dataReader;
			}
			if (dataReader.FieldCount != 1)
			{
				dataReader.Close();
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_StreamsNeedOneColumnDataReaders"), new object[]
				{
					methodInstance.Name,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace
				}));
			}
			if (!dataReader.GetName(0).Equals(methodInstance.GetReturnTypeDescriptor().Name))
			{
				dataReader.Close();
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAccessProviderObjectFactory_WrongColumn"), new object[]
				{
					methodInstance.GetReturnTypeDescriptor().Name,
					methodInstance.Name,
					methodInstance.GetMethod().GetDataClass().Name,
					methodInstance.GetMethod().GetDataClass().Namespace
				}));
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

		// Token: 0x06020DB6 RID: 134582 RVA: 0x00B61764 File Offset: 0x00B5F964
		protected virtual CommandType GetCommandType(INamedPropertyDictionary methodProperties, IMethod method)
		{
			if (!methodProperties.ContainsKey("RdbCommandType"))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs4"), new object[] { "RdbCommandType", method.Id }), method, "Properties", ExceptionHelper.Instance);
			}
			object obj = methodProperties["RdbCommandType"];
			CommandType? commandType = obj as CommandType?;
			string text = ((commandType != null) ? null : (obj as string));
			if (commandType != null)
			{
				return commandType.Value;
			}
			if (!string.IsNullOrEmpty(text))
			{
				return (CommandType)Enum.Parse(typeof(CommandType), text.Trim());
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs3"), new object[] { "RdbCommandType", method.Id }), method, "Properties", ExceptionHelper.Instance);
		}

		// Token: 0x06020DB7 RID: 134583 RVA: 0x00B61874 File Offset: 0x00B5FA74
		protected virtual string GetCommandText(INamedPropertyDictionary methodProperties, IMethod method)
		{
			if (!methodProperties.ContainsKey("RdbCommandText"))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs4"), new object[] { "RdbCommandText", method.Id }), method, "Properties", ExceptionHelper.Instance);
			}
			string text = methodProperties["RdbCommandText"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				return text.Trim();
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DbSystemUtility_cs3"), new object[] { "RdbCommandText", method.Id }), method, "Properties", ExceptionHelper.Instance);
		}

		// Token: 0x06020DB8 RID: 134584 RVA: 0x00B61940 File Offset: 0x00B5FB40
		protected virtual void Initialize(ILobSystemInstance lobSystemInstance, out DbAccessProviderObjectFactory accessProviderObjectFactory, out IConnectionManager connectionManager, out DbAuthenticationMode authenticationMode)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			accessProviderObjectFactory = DbAccessProviderObjectFactory.CreateDbAccessProviderObjectFactory(properties);
			connectionManager = ConnectionManagerFactory.Value.GetConnectionManager(lobSystemInstance);
			authenticationMode = DbSystemPropertyParser.GetDbAuthenticationMode(properties);
			ULS.SendTraceTag(1664562031U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initialized DbSystemUtility for LobSystemInstance with Id '{0}'", new object[] { lobSystemInstance.Id });
			ULS.SendTraceTag(1664562032U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Db AuthN Mode: '{0}' Db Provider: '{1}'", new object[] { authenticationMode, accessProviderObjectFactory.DbAccessProvider });
		}

		// Token: 0x06020DB9 RID: 134585 RVA: 0x00B619D8 File Offset: 0x00B5FBD8
		private void SendExecuteExceptionEvent(string commandText, string connectionString, string errorMessage)
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
			dbConnectionStringBuilder.ConnectionString = connectionString;
			IList<string> list = new List<string>();
			foreach (object obj in dbConnectionStringBuilder.Keys)
			{
				string text = (string)obj;
				if (text.Equals("pwd", StringComparison.OrdinalIgnoreCase) || text.Equals("password", StringComparison.OrdinalIgnoreCase))
				{
					list.Add(text);
				}
			}
			foreach (string text2 in list)
			{
				dbConnectionStringBuilder[text2] = "****";
			}
			ThrottledEventLogger.Instance.SendThrottledMappedEvent(ULSEvent.eventBdcDatabaseAdapterExecutionException, connectionString, 300, new object[]
			{
				commandText,
				connectionString,
				AppDomain.CurrentDomain.FriendlyName,
				errorMessage
			});
		}

		// Token: 0x06020DBA RID: 134586 RVA: 0x00B61AE4 File Offset: 0x00B5FCE4
		public void ValidateLobSystemProperty(string name, ref object value, string metadataObjectName, Type metadataObjectType)
		{
		}

		// Token: 0x06020DBB RID: 134587 RVA: 0x00B61AE8 File Offset: 0x00B5FCE8
		public void ValidateLobSystemInstanceProperty(string name, ref object rawValue, string metadataObjectName, Type metadataObjectType)
		{
			if (name.Equals("DatabaseAccessProvider"))
			{
				if (rawValue is DbAccessProvider)
				{
					rawValue = rawValue.ToString();
				}
				string text = rawValue as string;
				if (text == null || !Enum.IsDefined(typeof(DbAccessProvider), text.Trim()))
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
				string text2 = rawValue as string;
				if (text2 == null || !Enum.IsDefined(typeof(DbAuthenticationMode), text2.Trim()))
				{
					throw new InvalidMetadataPropertyException(name, metadataObjectName, metadataObjectType, ExceptionHelper.Instance);
				}
			}
		}

		// Token: 0x1700A732 RID: 42802
		// (get) Token: 0x06020DBC RID: 134588 RVA: 0x00B61B95 File Offset: 0x00B5FD95
		public IList<AdministrableProperty> AdministrableLobSystemProperties
		{
			get
			{
				return new List<AdministrableProperty>(0);
			}
		}

		// Token: 0x1700A733 RID: 42803
		// (get) Token: 0x06020DBD RID: 134589 RVA: 0x00B61BA0 File Offset: 0x00B5FDA0
		public IList<AdministrableProperty> AdministrableLobSystemInstanceProperties
		{
			get
			{
				return new List<AdministrableProperty>
				{
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_AccessProvider"), "", typeof(DbAccessProvider), "DatabaseAccessProvider", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_AuthenticationMode"), "", typeof(DbAuthenticationMode), "AuthenticationMode", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_DataSource"), "", typeof(string), "RdbConnection Data Source", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_InitialCatalog"), "", typeof(string), "RdbConnection Initial Catalog", typeof(string), true),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_IntegratedSecurity"), "", typeof(string), "RdbConnection Integrated Security", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_SsoApplicationId"), "", typeof(string), "SsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Db_ConnectionPooling"), "", typeof(bool), "RdbConnection Pooling", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SecondarySsoApplicationId"), "", typeof(string), "SecondarySsoApplicationId", typeof(string), false),
					new AdministrableProperty(Resources.ResourceManager.GetString("ApplicationRegistry_AdministrablePropertyName_Wcf_SsoImplementation"), "", typeof(string), "SsoProviderImplementation", typeof(string), false)
				};
			}
		}

		// Token: 0x06020DBE RID: 134590 RVA: 0x00B61DB8 File Offset: 0x00B5FFB8
		internal override string GetLobServerName(ILobSystemInstance lobSystemInstance)
		{
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			string text = (string)lobSystemInstance.GetProperties()["RdbConnection Data Source"];
			if (text == null)
			{
				return null;
			}
			text = text.Trim();
			string text2 = text;
			if (text.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
			{
				int num = text.IndexOf(",", StringComparison.Ordinal);
				int num2;
				if (num > 0)
				{
					num2 = num - 4;
				}
				else
				{
					num2 = text.Length - 4;
				}
				text2 = text.Substring(4, num2);
			}
			else if (text.Contains("\\"))
			{
				int num3 = text.IndexOf("\\", StringComparison.Ordinal);
				text2 = text.Remove(num3);
			}
			if (string.Compare(text2, ".", StringComparison.Ordinal) == 0)
			{
				text2 = "localhost";
			}
			return text2;
		}

		// Token: 0x0401AB29 RID: 109353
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
	}
}
