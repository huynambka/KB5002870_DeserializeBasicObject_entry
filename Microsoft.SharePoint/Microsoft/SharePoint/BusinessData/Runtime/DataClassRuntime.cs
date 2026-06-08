using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036F7 RID: 14071
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class DataClassRuntime
	{
		// Token: 0x0602087E RID: 133246 RVA: 0x00B444E8 File Offset: 0x00B426E8
		protected DataClassRuntime()
		{
		}

		// Token: 0x1700A5FC RID: 42492
		// (get) Token: 0x0602087F RID: 133247 RVA: 0x00B444F0 File Offset: 0x00B426F0
		public static DataClassRuntime Instance
		{
			get
			{
				if (DataClassRuntime.instance == null)
				{
					lock (DataClassRuntime.sync)
					{
						if (DataClassRuntime.instance == null)
						{
							DataClassRuntime.instance = new DataClassRuntime();
						}
					}
				}
				return DataClassRuntime.instance;
			}
		}

		// Token: 0x06020880 RID: 133248 RVA: 0x00B44548 File Offset: 0x00B42748
		internal ISystemUtility GetSystemUtility(ILobSystem lobsystem)
		{
			ISystemUtility systemUtility;
			if (DataClassRuntime.instantiatedShims == null)
			{
				lock (DataClassRuntime.systemUtilitySync)
				{
					if (DataClassRuntime.instantiatedShims == null)
					{
						DataClassRuntime.instantiatedShims = new Dictionary<Type, ISystemUtility>();
						systemUtility = this.CreateSystemUtility(lobsystem);
						DataClassRuntime.instantiatedShims[lobsystem.SystemUtilityType] = systemUtility;
						return systemUtility;
					}
				}
			}
			DataClassRuntime.instantiatedShims.TryGetValue(lobsystem.SystemUtilityType, out systemUtility);
			if (systemUtility == null || systemUtility == DataClassRuntime.nullSystemUtility)
			{
				lock (DataClassRuntime.systemUtilitySync)
				{
					DataClassRuntime.instantiatedShims.TryGetValue(lobsystem.SystemUtilityType, out systemUtility);
					if (systemUtility == null || systemUtility == DataClassRuntime.nullSystemUtility)
					{
						systemUtility = this.CreateSystemUtility(lobsystem);
						DataClassRuntime.instantiatedShims[lobsystem.SystemUtilityType] = systemUtility;
					}
				}
			}
			return systemUtility;
		}

		// Token: 0x06020881 RID: 133249 RVA: 0x00B44640 File Offset: 0x00B42840
		private void RemoveSystemUtility(ILobSystem lobsystem)
		{
			lock (DataClassRuntime.systemUtilitySync)
			{
				ISystemUtility systemUtility = DataClassRuntime.instantiatedShims[lobsystem.SystemUtilityType];
				IDisposable disposable = systemUtility as IDisposable;
				if (disposable != null)
				{
					try
					{
						disposable.Dispose();
					}
					catch
					{
					}
				}
				DataClassRuntime.instantiatedShims[lobsystem.SystemUtilityType] = DataClassRuntime.nullSystemUtility;
			}
		}

		// Token: 0x06020882 RID: 133250 RVA: 0x00B446C0 File Offset: 0x00B428C0
		public virtual object Execute(IDataClass thisDataClass, IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance)
		{
			if (methodInstanceToExecute == null)
			{
				throw new ArgumentNullException("methodInstanceToExecute");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			if (lobSystem.Id != thisDataClass.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			IMethod method = methodInstanceToExecute.GetMethod();
			if (method.GetDataClass().Id != thisDataClass.Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs1"), "methodInstanceToExecute");
			}
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			object[] array = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
			return this.ExecuteInternal(thisDataClass, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstanceToExecute, method, nonReturnParameters, ref array);
		}

		// Token: 0x06020883 RID: 133251 RVA: 0x00B44780 File Offset: 0x00B42980
		public virtual object Execute(IDataClass thisDataClass, IMethodInstance methodInstanceToExecute, ILobSystemInstance lobSystemInstance, ref object[] overrideArgs)
		{
			if (methodInstanceToExecute == null)
			{
				throw new ArgumentNullException("methodInstanceToExecute");
			}
			if (lobSystemInstance == null)
			{
				throw new ArgumentNullException("lobSystemInstance");
			}
			if (overrideArgs == null)
			{
				throw new ArgumentNullException("overrideArgs");
			}
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			if (lobSystem.Id != thisDataClass.GetLobSystem().Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
			}
			IMethod method = methodInstanceToExecute.GetMethod();
			if (method.GetDataClass().Id != thisDataClass.Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs1"), "methodInstanceToExecute");
			}
			IMethodInternal methodInternal = method as IMethodInternal;
			IParameterCollection parameters = methodInternal.GetParameters();
			if (overrideArgs.Length != parameters.Count)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs2"), "overrideArgs");
			}
			IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
			return this.ExecuteInternal(thisDataClass, lobSystemInstance, lobSystem, methodInstanceToExecute, method, nonReturnParameters, ref overrideArgs);
		}

		// Token: 0x06020884 RID: 133252 RVA: 0x00B44874 File Offset: 0x00B42A74
		internal virtual object ExecuteInternal(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
		{
			MethodExecutionInfo methodExecutionInfo = null;
			ISystemUtility systemUtility = this.GetSystemUtility(lobSystem);
			if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
			{
				AbstractSystemUtility abstractSystemUtility = systemUtility as AbstractSystemUtility;
				if (abstractSystemUtility != null)
				{
					string lobServerName = abstractSystemUtility.GetLobServerName(lobSystemInstance);
					bool flag = CommonUtility.IsIntranetAddress(lobServerName);
					if (flag)
					{
						ULS.SendTraceTag(843875U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_IntranetCall"));
					}
					ULS.SendTraceTag(843904U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It's a internet BCS method call. Allowing the server to make the call.");
				}
				else
				{
					if (!DataClassRuntime.IsLobSystemWhiteListed(lobSystem))
					{
						ULS.SendTraceTag(843905U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "3rd party shims don't support intranet calls blocking feature hence blocking the call.");
						throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ThirdPartyIntranetCallError"));
					}
					ULS.SendTraceTag(2421525U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Intranet BCS method call is allowed for lobSystem {0}. Allowing the server to make the call.", new object[] { lobSystem.Name });
				}
			}
			this.CheckIfAppIsAuthorizedToUseConnection(lobSystemInstance);
			try
			{
				this.LogSqmData(lobSystem, lobSystemInstance, systemUtility);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1953921U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", new object[] { ex.Message });
			}
			if (ExecutionContext.Current != null)
			{
				IFilterCollection filters = methodInstanceToExecute.GetFilters();
				foreach (IFilter filter in filters)
				{
					IUserInputFilterInternal userInputFilterInternal = filter as IUserInputFilterInternal;
					if (userInputFilterInternal != null)
					{
						userInputFilterInternal.SetFilterValues(overrideArgs);
					}
				}
				methodExecutionInfo = new MethodExecutionInfo(lobSystemInstance, methodInstanceToExecute, overrideArgs, filters, lobSystem.SystemUtilityType);
				ExecutionContext.Current.AddExecutedMethod(methodExecutionInfo);
				ExecutionContext.Current.RaiseMethodExecuting(methodExecutionInfo);
				DataClassRuntime.ApplyFilters(overrideArgs, filters, methodToExecute, nonReturnParameters);
			}
			if (RemoterRuntime.Instance.ShouldGoThroughRemoter(lobSystemInstance))
			{
				return RemoterRuntime.Instance.RemoteCall(thisDataClass, lobSystemInstance, methodInstanceToExecute, ref overrideArgs);
			}
			IAccessControlledMetadataObjectInternal accessControlledMetadataObjectInternal = methodInstanceToExecute as IAccessControlledMetadataObjectInternal;
			IAccessControlList accessControlList;
			if (accessControlledMetadataObjectInternal != null)
			{
				accessControlList = accessControlledMetadataObjectInternal.GetAccessControlListInternal();
			}
			else
			{
				accessControlList = methodInstanceToExecute.GetAccessControlList();
			}
			if (!accessControlList.AccessCheck(BdcRights.Execute))
			{
				ULS.SendTraceTag(1731226225U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, methodInstanceToExecute.GetType(), methodInstanceToExecute.Name));
				throw new AccessDeniedException(methodInstanceToExecute.GetType(), methodInstanceToExecute.Name, ExceptionHelper.Instance);
			}
			IDataClass dataClass = methodToExecute.GetDataClass();
			INamedPropertyDictionary properties = dataClass.GetProperties();
			bool flag2 = true;
			if (properties.ContainsKey("Audit"))
			{
				bool? flag3 = properties["Audit"] as bool?;
				if (flag3 != null)
				{
					flag2 = !flag3.Value;
				}
			}
			if (flag2)
			{
				DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = thisDataClass.Catalog as DatabaseBackedMetadataCatalog;
			}
			try
			{
				bool flag4 = true;
				IExecutionContextInternal current = ExecutionContext.Current;
				if (current != null)
				{
					flag4 = !current.PreventNextExecution;
					current.PreventNextExecution = false;
				}
				if (flag4)
				{
					this.LogAppCallForAnalytics(lobSystem);
					this.ExecuteInternalWithAuthNFailureRetry(systemUtility, methodInstanceToExecute, methodToExecute, lobSystemInstance, lobSystem, nonReturnParameters, overrideArgs);
					PerfCounterWrapper.IncrementBdcOnlineStereotypeCounterInstance(methodInstanceToExecute.MethodInstanceType, lobSystemInstance.GetDefaultDisplayName());
				}
			}
			catch (Exception ex2)
			{
				PerfCounterWrapper.IncrementBdcOnlineCounterInstance(BdcOnlinePerfCounter.TotalFailures, lobSystemInstance.GetDefaultDisplayName());
				if (ExecutionContext.Current != null && methodExecutionInfo != null)
				{
					methodExecutionInfo.Exception = ex2;
				}
				if (!typeof(BdcException).IsAssignableFrom(ex2.GetType()))
				{
					this.RemoveSystemUtility(lobSystem);
					throw new BdcException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ShimExecutionException"), new object[] { ex2.Message }), ex2, ExceptionHelper.Instance);
				}
				string text = string.Format(CultureInfo.InvariantCulture, "{0} LOBSystem: '{1}' LOBSytemInstance: '{2}' Entity: '{3}'  Method: '{4}'", new object[]
				{
					ex2.Message,
					lobSystem.GetDefaultDisplayName(),
					lobSystemInstance.GetDefaultDisplayName(),
					thisDataClass.GetDefaultDisplayName(),
					methodToExecute.GetDefaultDisplayName()
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(lobSystem.Catalog, text);
				throw;
			}
			finally
			{
				this.ClearSensitiveFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
			}
			if (flag2)
			{
				DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog2 = thisDataClass.Catalog as DatabaseBackedMetadataCatalog;
			}
			if (ExecutionContext.Current != null)
			{
				DataClassRuntime.SetOutputFilters(methodExecutionInfo.Filters, overrideArgs);
				ExecutionContext.Current.RaiseMethodExecuted(methodExecutionInfo);
				methodExecutionInfo.Parameters = new object[overrideArgs.Length];
				for (int i = 0; i < overrideArgs.Length; i++)
				{
					methodExecutionInfo.Parameters[i] = overrideArgs[i];
				}
			}
			object obj = null;
			if (methodInstanceToExecute.HasReturnTypeDescriptor)
			{
				IParameter parameter = methodInstanceToExecute.GetReturnTypeDescriptor().GetParameter();
				IParameterCollection parameters = methodToExecute.GetParameters();
				int j = 0;
				while (j < parameters.Count)
				{
					IParameter parameter2 = parameters[j];
					if (parameter.Id == parameter2.Id)
					{
						obj = overrideArgs[j];
						if (ExecutionContext.Current != null)
						{
							methodExecutionInfo.Parameters[j] = null;
							break;
						}
						break;
					}
					else
					{
						j++;
					}
				}
			}
			return obj;
		}

		// Token: 0x06020885 RID: 133253 RVA: 0x00B44DD0 File Offset: 0x00B42FD0
		private static bool IsLobSystemWhiteListed(ILobSystem lobSystem)
		{
			if (lobSystem == null)
			{
				return false;
			}
			string name = lobSystem.Name;
			if (string.IsNullOrWhiteSpace(name))
			{
				return false;
			}
			bool flag = false;
			char[] array = new char[] { ',' };
			string text = SPFarm.Local.Properties["EnableIntranetCallForLobSystems"] as string;
			string[] array2 = (string.IsNullOrWhiteSpace(text) ? null : text.Split(array, StringSplitOptions.RemoveEmptyEntries));
			if (array2 != null)
			{
				foreach (string text2 in array2)
				{
					if (string.Compare(text2, name, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				try
				{
					Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem lobSystem2 = lobSystem as Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic.LobSystem;
					if (lobSystem2 == null || !lobSystem2.SystemUtilityType.Assembly.IsFullyTrusted)
					{
						flag = false;
						ULS.SendTraceTag(2421526U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not determine the validity of lobsystem {0}. Assembly is not fully trusted.", new object[] { name });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2421527U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not determine the validity of lobsystem {0} : {1}", new object[]
					{
						name,
						ex.ToString()
					});
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06020886 RID: 133254 RVA: 0x00B44EF8 File Offset: 0x00B430F8
		private void LogSqmData(ILobSystem lobSystem, ILobSystemInstance lobSystemInstance, ISystemUtility systemUtility)
		{
			uint systemType = (uint)lobSystem.SystemType;
			uint num = ((SPAppRequestContext.Current != null) ? 1U : 2U);
			string authModePropertyName = BdcModelFileUtil.GetAuthModePropertyName(lobSystem.SystemType);
			uint num2 = 0U;
			if (!string.IsNullOrEmpty(authModePropertyName))
			{
				INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
				if (properties.ContainsKey(authModePropertyName))
				{
					string text = (string)lobSystemInstance.GetProperties()[authModePropertyName];
					SqmConstants.SqmLobAuthenticationMode sqmLobAuthenticationMode;
					if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(text, true, out sqmLobAuthenticationMode))
					{
						num2 = (uint)sqmLobAuthenticationMode;
					}
				}
			}
			uint num3 = (SPAppAdministrationSecurityContext.CheckIfInClientRequest() ? 1U : 2U);
			AbstractSystemUtility abstractSystemUtility = systemUtility as AbstractSystemUtility;
			SqmConstants.LobHostLocationType lobHostLocationType = SqmConstants.LobHostLocationType.Intranet;
			if (abstractSystemUtility != null)
			{
				string lobServerName = abstractSystemUtility.GetLobServerName(lobSystemInstance);
				lobHostLocationType = (CommonUtility.IsIntranetAddress(lobServerName) ? SqmConstants.LobHostLocationType.Intranet : SqmConstants.LobHostLocationType.Internet);
			}
			ULS.SendTraceTag(2109590U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data - SystemType: {0}, EctScope: {1}, AuthMode: {2}, CallerType: {3}, LobHostType: {4}.", new object[]
			{
				systemType,
				num,
				num2,
				num3,
				(uint)lobHostLocationType
			});
			uint[] array = new uint[]
			{
				systemType,
				num2,
				(uint)lobHostLocationType,
				num3,
				num
			};
			SQM.AddToStream(SQMDP.DATAID_NBR_OF_BDC_TRANSACTIONS, ref array);
		}

		// Token: 0x06020887 RID: 133255 RVA: 0x00B45020 File Offset: 0x00B43220
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private void ExecuteInternalWithAuthNFailureRetry(ISystemUtility systemUtility, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IParameterCollection nonReturnParameters, object[] overrideArgs)
		{
			LobSystemInstanceRuntime.EnsureSystemTypeIsEnabled(lobSystemInstance);
			bool flag = false;
			try
			{
				this.ApplySystemLevelFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
				flag = true;
				using (new SPMonitoredScope("systemUtility.ExecuteStatic: " + lobSystemInstance.Name + " : " + methodInstanceToExecute.Name))
				{
					SQM.DpIncrementOne(SQMDP.DATAID_BDCCALLS);
					systemUtility.ExecuteStatic(methodInstanceToExecute, lobSystemInstance, overrideArgs, ExecutionContext.Current);
				}
			}
			catch (SsoAuthenticationException ex)
			{
				bool flag2 = false;
				INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
				if (!properties.ContainsKey("SsoProviderImplementation"))
				{
					throw;
				}
				ULS.SendTraceTag(1714840940U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Handling SSO AuthenticationException since SSO Provider is available for LobSystemInstance '" + lobSystemInstance.Name + "'");
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(properties, "SsoProviderImplementation");
				try
				{
					using (new SPMonitoredScope("BdcSoapClientProtocolExtension.GetSsoApplicationCredentials: ssoProvider.DeleteCredentials: ssoProviderType : " + ssoProvider.GetType()))
					{
						ssoProvider.DeleteCredentials(ex.TargetApplication);
						ULS.SendTraceTag(1714840941U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted SSO credentials");
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1714840942U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Delete credentials failed: " + ex2.ToString());
					flag2 = true;
				}
				if (flag2)
				{
					throw;
				}
				if (!flag)
				{
					ULS.SendTraceTag(1731343205U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying setting System Filter values after deleting credentials.");
					this.ApplySystemLevelFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
				}
				else
				{
					ULS.SendTraceTag(1714840943U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying '" + methodInstanceToExecute.Name + "' after deleting credentials.");
				}
				systemUtility.ExecuteStatic(methodInstanceToExecute, lobSystemInstance, overrideArgs, ExecutionContext.Current);
			}
		}

		// Token: 0x06020888 RID: 133256 RVA: 0x00B4522C File Offset: 0x00B4342C
		protected virtual void ClearSensitiveFilters(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
		{
			IFilterDescriptorCollection systemFilterDescriptors = methodToExecute.GetSystemFilterDescriptors();
			foreach (IFilterDescriptor filterDescriptor in systemFilterDescriptors)
			{
				if (filterDescriptor.GetMethod().Id != methodToExecute.Id)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs7"));
				}
				ITypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
				if (filterDescriptor.Type == FilterType.Username || filterDescriptor.Type == FilterType.Password || filterDescriptor.Type == FilterType.SsoTicket)
				{
					foreach (ITypeDescriptor typeDescriptor in typeDescriptors)
					{
						IParameter parameter = typeDescriptor.GetParameter();
						for (int i = 0; i < nonReturnParameters.Count; i++)
						{
							if (nonReturnParameters[i].Id == parameter.Id)
							{
								nonReturnParameters[i].TypeReflector.Set(typeDescriptor, nonReturnParameters[i].GetRootTypeDescriptor(), ref overrideArgs[(int)parameter.OrdinalNumber], null);
							}
						}
					}
				}
			}
		}

		// Token: 0x06020889 RID: 133257 RVA: 0x00B4536C File Offset: 0x00B4356C
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		protected virtual void ApplySystemLevelFilters(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
		{
			string text = null;
			string text2 = null;
			IFilterDescriptorCollection systemFilterDescriptors = methodToExecute.GetSystemFilterDescriptors();
			foreach (IFilterDescriptor filterDescriptor in systemFilterDescriptors)
			{
				if (filterDescriptor.GetMethod().Id != methodToExecute.Id)
				{
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs7"));
				}
				ITypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
				SystemFilter systemFilter = null;
				try
				{
					systemFilter = Activator.CreateInstance(filterDescriptor.FilterType, new object[] { filterDescriptor }) as SystemFilter;
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + filterDescriptor.FilterType.AssemblyQualifiedName, new object[0]);
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ", new object[0]);
							PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString(), new object[0]);
							ex2 = ex2.InnerException;
							num++;
						}
					}
					throw ex.InnerException;
				}
				if (systemFilter != null)
				{
					if (filterDescriptor.Type == FilterType.Username)
					{
						if (text == null)
						{
							this.GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out text, out text2);
						}
						((UsernameCredentialFilter)systemFilter).SetValue(text);
					}
					else if (filterDescriptor.Type == FilterType.Password)
					{
						if (text2 == null)
						{
							this.GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out text, out text2);
						}
						((PasswordCredentialFilter)systemFilter).SetValue(text2);
					}
					else if (filterDescriptor.Type == FilterType.SsoTicket)
					{
						ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstance.GetProperties(), "SsoProviderImplementation");
						string text3 = ssoProvider.IssueTicket();
						((SsoTicketFilter)systemFilter).SetValue(text3);
					}
					else
					{
						systemFilter.SetValue();
					}
					foreach (ITypeDescriptor typeDescriptor in typeDescriptors)
					{
						IParameter parameter = typeDescriptor.GetParameter();
						for (int i = 0; i < nonReturnParameters.Count; i++)
						{
							if (nonReturnParameters[i].Id == parameter.Id)
							{
								nonReturnParameters[i].TypeReflector.Set(typeDescriptor, nonReturnParameters[i].GetRootTypeDescriptor(), ref overrideArgs[(int)parameter.OrdinalNumber], systemFilter[typeDescriptor]);
							}
						}
					}
				}
			}
		}

		// Token: 0x0602088A RID: 133258 RVA: 0x00B45630 File Offset: 0x00B43830
		private void GetSecondarySsoApplicationCredentials(INamedPropertyDictionary lobSystemInstanceProperties, out string username, out string password)
		{
			username = null;
			password = null;
			string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
			ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
			if (ssoApplicationId != null && ssoProvider == null)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_CantSetSecondarySsoAppIdWithoutProvider"), new object[0]));
			}
			try
			{
				using (SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId))
				{
					IntPtr intPtr = (IntPtr)0;
					if (restrictedCredentials != null)
					{
						foreach (ISecureStoreCredential secureStoreCredential in restrictedCredentials)
						{
							switch (secureStoreCredential.CredentialType)
							{
							case SecureStoreCredentialType.UserName:
							case SecureStoreCredentialType.WindowsUserName:
								try
								{
									if (secureStoreCredential.Credential != null)
									{
										intPtr = Marshal.SecureStringToBSTR(secureStoreCredential.Credential);
										username = Marshal.PtrToStringBSTR(intPtr);
									}
									continue;
								}
								finally
								{
									Marshal.FreeBSTR(intPtr);
								}
								break;
							case SecureStoreCredentialType.Password:
							case SecureStoreCredentialType.WindowsPassword:
								break;
							case SecureStoreCredentialType.Pin:
							case SecureStoreCredentialType.Key:
							case SecureStoreCredentialType.Generic:
								continue;
							default:
								continue;
							}
							try
							{
								if (secureStoreCredential.Credential != null)
								{
									intPtr = Marshal.SecureStringToBSTR(secureStoreCredential.Credential);
									password = Marshal.PtrToStringBSTR(intPtr);
								}
							}
							finally
							{
								Marshal.FreeBSTR(intPtr);
							}
						}
					}
				}
			}
			catch (SecureStoreCredentialsNotFoundException ex)
			{
				throw new SsoAuthenticationException(ex.Message, ex, ex.TargetApplicationId, ex.CredentialManagementUrl);
			}
		}

		// Token: 0x0602088B RID: 133259 RVA: 0x00B457B4 File Offset: 0x00B439B4
		[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
		private ISystemUtility CreateSystemUtility(ILobSystem lobSystem)
		{
			ISystemUtility systemUtility;
			try
			{
				systemUtility = (ISystemUtility)Activator.CreateInstance(lobSystem.SystemUtilityType);
			}
			catch (MethodAccessException ex)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs3"), ex, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (MissingMethodException ex2)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs4"), ex2, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (MemberAccessException ex3)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs5"), ex3, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (NotSupportedException ex4)
			{
				throw new InvalidMetadataObjectException(null, ex4, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (ArgumentException ex5)
			{
				throw new InvalidMetadataObjectException(null, ex5, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (InvalidCastException ex6)
			{
				throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs6"), ex6, lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
			}
			catch (TargetInvocationException ex7)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SystemUtility Type: " + lobSystem.SystemUtilityType.AssemblyQualifiedName, new object[0]);
					Exception ex8 = ex7;
					int num = 1;
					while (ex8 != null)
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ", new object[0]);
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex8.ToString(), new object[0]);
						ex8 = ex8.InnerException;
						num++;
					}
				}
				throw ex7.InnerException;
			}
			return systemUtility;
		}

		// Token: 0x0602088C RID: 133260 RVA: 0x00B45984 File Offset: 0x00B43B84
		protected static void ApplyFilters(object[] defaultParameterInstances, IFilterCollection filterCollection, IMethod method, IParameterCollection nonReturnParameters)
		{
			foreach (IFilter filter in filterCollection)
			{
				FilterBase filterBase = (FilterBase)filter;
				if (!(filterBase is IOutputFilter) || filterBase is IUserInputFilter)
				{
					IFilterDescriptor filterDescriptor = filterBase.FilterDescriptor;
					if (filterDescriptor.GetMethod().Id != method.Id)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs19"), new object[]
						{
							filterDescriptor.GetMethod().Name,
							method.Name
						}));
					}
					ITypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
					foreach (ITypeDescriptor typeDescriptor in typeDescriptors)
					{
						IParameter parameter = typeDescriptor.GetParameter();
						for (int i = 0; i < nonReturnParameters.Count; i++)
						{
							if (nonReturnParameters[i].Id == parameter.Id)
							{
								ITypeDescriptor rootTypeDescriptor = nonReturnParameters[i].GetRootTypeDescriptor();
								ITypeReflector typeReflector = nonReturnParameters[i].TypeReflector;
								if (rootTypeDescriptor.Id == typeDescriptor.Id)
								{
									defaultParameterInstances[(int)parameter.OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(typeDescriptor, filterBase[typeDescriptor]);
								}
								else
								{
									typeReflector.Set(typeDescriptor, rootTypeDescriptor, ref defaultParameterInstances[(int)parameter.OrdinalNumber], filterBase[typeDescriptor]);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0602088D RID: 133261 RVA: 0x00B45B38 File Offset: 0x00B43D38
		protected static void SetOutputFilters(IFilterCollection filters, object[] parameterValues)
		{
			foreach (IFilter filter in filters)
			{
				IOutputFilter outputFilter = filter as IOutputFilter;
				if (outputFilter != null)
				{
					IParameter parameter = outputFilter.OutputTypeDescriptor.GetParameter();
					OutputFilter outputFilter2 = filter as OutputFilter;
					if (outputFilter2 != null)
					{
						outputFilter2.SetOutputRootAdapterObject(parameterValues[(int)parameter.OrdinalNumber]);
					}
					else
					{
						InputOutputFilter inputOutputFilter = filter as InputOutputFilter;
						if (inputOutputFilter != null)
						{
							inputOutputFilter.SetOutputRootAdapterObject(parameterValues[(int)parameter.OrdinalNumber]);
						}
					}
				}
			}
		}

		// Token: 0x0602088E RID: 133262 RVA: 0x00B45BCC File Offset: 0x00B43DCC
		public string GetActionUrl(IInstance thisInstance, IAction action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			INamedActionParameterDictionary actionParameters = action.GetActionParameters();
			if (actionParameters.Count <= 0)
			{
				return action.Url;
			}
			if (action.GetDataClass().Id != thisInstance.DataClass.Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionIsFromAnotherEntity"));
			}
			IEntityInstance entityInstance = thisInstance as IEntityInstance;
			if (!action.DoesWorkWith(thisInstance.ViewDefinition))
			{
				bool flag = false;
				if (entityInstance != null)
				{
					foreach (IMethodInstance methodInstance in entityInstance.Entity.GetMethodInstances(MethodInstanceType.SpecificFinder).Values)
					{
						IView specificFinderView = entityInstance.Entity.GetSpecificFinderView(methodInstance.Name);
						if (action.DoesWorkWith(specificFinderView))
						{
							thisInstance = entityInstance.SwitchView(methodInstance.Name, false);
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionCannotWorkWithView"));
				}
			}
			object[] array = new object[actionParameters.Count];
			for (int i = 0; i < actionParameters.Count; i++)
			{
				IActionParameter value = actionParameters[i].Value;
				INamedPropertyDictionary properties = value.GetProperties();
				object obj;
				if (properties.TryGetValue("IdOrdinal", out obj))
				{
					byte? b = obj as byte?;
					if (b != null)
					{
						if (entityInstance == null)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionParameterIdentifierRequiresEntity"));
						}
						if (entityInstance.Entity.GetIdentifierCount() <= (int)b.Value)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionParameterIdentifierIndexOutOfRange"), new object[]
							{
								obj,
								entityInstance.Entity.Name,
								entityInstance.Entity.Namespace,
								entityInstance.Entity.GetIdentifierCount(),
								entityInstance.Entity.GetIdentifierCount() - 1
							}));
						}
						array[i] = entityInstance.GetIdentity().GetIdentifierValues()[(int)b.Value];
					}
				}
				else
				{
					array[i] = thisInstance[value.Name];
				}
			}
			string[] array2 = new string[array.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = HttpUtility.UrlEncode(string.Format(CultureInfo.CurrentCulture, "{0}", new object[] { array[j] }));
			}
			return string.Format(CultureInfo.CurrentCulture, action.Url, array2);
		}

		// Token: 0x0602088F RID: 133263 RVA: 0x00B45E78 File Offset: 0x00B44078
		public bool DoesActionWorkWithView(IAction thisAction, IView view)
		{
			if (view.Entity.Id != thisAction.GetDataClass().Id)
			{
				return false;
			}
			foreach (IActionParameter actionParameter in thisAction.GetActionParameters().Values)
			{
				if (!view.Verify(actionParameter.Name))
				{
					INamedPropertyDictionary properties = actionParameter.GetProperties();
					object obj;
					if (!properties.TryGetValue("IdOrdinal", out obj))
					{
						return false;
					}
					byte? b = obj as byte?;
					if (b == null)
					{
						return false;
					}
					if (view.Entity.GetIdentifierCount() <= (int)b)
					{
						return false;
					}
					bool flag = false;
					foreach (IField field in view.Fields)
					{
						if (field.TypeDescriptor.ContainsIdentifier)
						{
							if (field.TypeDescriptor.IsLeaf() && !field.TypeDescriptor.IsAssociationSet)
							{
								IIdentifier identifier = field.TypeDescriptor.GetIdentifier();
								if (identifier.OrdinalNumber == b && identifier.GetEntity().Id == view.Entity.Id)
								{
									flag = true;
									break;
								}
							}
							else
							{
								ITypeDescriptorCollection typeDescriptorsWithIdentifiers = TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(field.TypeDescriptor);
								foreach (ITypeDescriptor typeDescriptor in typeDescriptorsWithIdentifiers)
								{
									if (!typeDescriptor.IsAssociationSet)
									{
										IIdentifier identifier2 = typeDescriptor.GetIdentifier();
										if (identifier2.OrdinalNumber == b && identifier2.GetEntity().Id == view.Entity.Id)
										{
											flag = true;
											break;
										}
									}
								}
								if (flag)
								{
									break;
								}
							}
						}
					}
					if (!flag)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06020890 RID: 133264 RVA: 0x00B46100 File Offset: 0x00B44300
		private void CheckIfAppIsAuthorizedToUseConnection(ILobSystemInstance lobSystemInstance)
		{
			string empty = string.Empty;
			bool flag = false;
			string text = string.Empty;
			bool flag2 = lobSystemInstance.GetLobSystem().Catalog is DatabaseBackedMetadataCatalog;
			if (BdcClientUtil.IsAppScopedRequestContext(lobSystemInstance.GetLobSystem().Catalog, out empty))
			{
				if (flag2 && !SPSecurity.ImpersonatingSelf)
				{
					text = SPResource.GetString("TenantScopedEctAccessDenied", new object[0]);
				}
				else if (lobSystemInstance.GetProperties().ContainsKey("SecondarySsoApplicationId"))
				{
					text = SPResource.GetString("SecondarySsoTargetApplicationAccessDenied", new object[] { empty, lobSystemInstance.Name });
				}
				else if (lobSystemInstance.GetProperties().ContainsKey("SsoApplicationId"))
				{
					if (lobSystemInstance.GetLobSystem().SystemType == SystemType.Database)
					{
						string text2 = lobSystemInstance.GetProperties()["SsoApplicationId"] as string;
						string[] permissibleTargetApplicationsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleTargetApplicationsForApp(SPServiceContext.Current, empty);
						foreach (string text3 in permissibleTargetApplicationsForApp)
						{
							if (string.Compare(text2, text3, StringComparison.Ordinal) == 0)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						text = SPResource.GetString("SsoTargetApplicationAccessDenied", new object[] { empty, lobSystemInstance.Name });
					}
				}
				else if (lobSystemInstance.GetProperties().ContainsKey("ODataConnectionSettingsId"))
				{
					string text4 = lobSystemInstance.GetProperties()["ODataConnectionSettingsId"] as string;
					SPBdcConnectionAppPermissionProvider.CheckIfAppIsAuthorizedToUseConnection(empty, text4, ConnectionSettingsType.OData);
					flag = true;
				}
				else if (lobSystemInstance.GetProperties().ContainsKey("ODataExtensionProvider"))
				{
					text = SPResource.GetString("ExtensionProviderAccessDenied", new object[] { empty, lobSystemInstance.Name });
				}
				else
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				ULS.SendTraceTag(1667091U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
				throw new UnauthorizedAccessException(text);
			}
		}

		// Token: 0x06020891 RID: 133265 RVA: 0x00B462D8 File Offset: 0x00B444D8
		private void LogAppCallForAnalytics(ILobSystem lobSystem)
		{
			string empty = string.Empty;
			if (BdcClientUtil.IsAppScopedRequestContext(lobSystem.Catalog, out empty))
			{
				FileBackedMetadataCatalog fileBackedMetadataCatalog = lobSystem.Catalog as FileBackedMetadataCatalog;
				if (fileBackedMetadataCatalog != null)
				{
					SPAppInstance appInstance = fileBackedMetadataCatalog.AppInstance;
					if (appInstance != null)
					{
						using (SPSite spsite = new SPSite(appInstance.SiteId))
						{
							SPAppAnalyticsUtility.LogInstanceEvent(spsite, AppAnalyticsEventId.AppBCSCalls, appInstance.App.ProductId, appInstance.Id);
						}
					}
				}
			}
		}

		// Token: 0x0401A982 RID: 108930
		private static DataClassRuntime instance;

		// Token: 0x0401A983 RID: 108931
		private static object sync = new object();

		// Token: 0x0401A984 RID: 108932
		private static object systemUtilitySync = new object();

		// Token: 0x0401A985 RID: 108933
		private static ISystemUtility nullSystemUtility = new NullSystemUtility();

		// Token: 0x0401A986 RID: 108934
		private static IDictionary<Type, ISystemUtility> instantiatedShims;
	}
}
