using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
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

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class DataClassRuntime
{
	private static DataClassRuntime instance;

	private static object sync = new object();

	private static object systemUtilitySync = new object();

	private static ISystemUtility nullSystemUtility = (ISystemUtility)(object)new NullSystemUtility();

	private static IDictionary<Type, ISystemUtility> instantiatedShims;

	public static DataClassRuntime Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						instance = new DataClassRuntime();
					}
				}
			}
			return instance;
		}
	}

	protected DataClassRuntime()
	{
	}

	internal ISystemUtility GetSystemUtility(ILobSystem lobsystem)
	{
		ISystemUtility value;
		if (instantiatedShims == null)
		{
			lock (systemUtilitySync)
			{
				if (instantiatedShims == null)
				{
					instantiatedShims = new Dictionary<Type, ISystemUtility>();
					value = CreateSystemUtility(lobsystem);
					instantiatedShims[((ILobSystemStruct)lobsystem).SystemUtilityType] = value;
					return value;
				}
			}
		}
		instantiatedShims.TryGetValue(((ILobSystemStruct)lobsystem).SystemUtilityType, out value);
		if (value == null || value == nullSystemUtility)
		{
			lock (systemUtilitySync)
			{
				instantiatedShims.TryGetValue(((ILobSystemStruct)lobsystem).SystemUtilityType, out value);
				if (value == null || value == nullSystemUtility)
				{
					value = CreateSystemUtility(lobsystem);
					instantiatedShims[((ILobSystemStruct)lobsystem).SystemUtilityType] = value;
				}
			}
		}
		return value;
	}

	private void RemoveSystemUtility(ILobSystem lobsystem)
	{
		lock (systemUtilitySync)
		{
			ISystemUtility val = instantiatedShims[((ILobSystemStruct)lobsystem).SystemUtilityType];
			if (val is IDisposable disposable)
			{
				try
				{
					disposable.Dispose();
				}
				catch
				{
				}
			}
			instantiatedShims[((ILobSystemStruct)lobsystem).SystemUtilityType] = nullSystemUtility;
		}
	}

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
		if (((IMetadataStruct)lobSystem).Id != ((IMetadataStruct)thisDataClass.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
		}
		IMethod method = methodInstanceToExecute.GetMethod();
		if (((IMetadataStruct)method.GetDataClass()).Id != ((IMetadataStruct)thisDataClass).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs1"), "methodInstanceToExecute");
		}
		IMethodInternal methodInternal = method as IMethodInternal;
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		object[] overrideArgs = methodInternal.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, nonReturnParameters);
		return ExecuteInternal(thisDataClass, lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstanceToExecute, method, nonReturnParameters, ref overrideArgs);
	}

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
		if (((IMetadataStruct)lobSystem).Id != ((IMetadataStruct)thisDataClass.GetLobSystem()).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs0"), "lobSystemInstance");
		}
		IMethod method = methodInstanceToExecute.GetMethod();
		if (((IMetadataStruct)method.GetDataClass()).Id != ((IMetadataStruct)thisDataClass).Id)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs1"), "methodInstanceToExecute");
		}
		IMethodInternal methodInternal = method as IMethodInternal;
		IParameterCollection parameters = ((IMethod)methodInternal).GetParameters();
		if (overrideArgs.Length != ((IReadOnlyCollection<IParameter>)(object)parameters).Count)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs2"), "overrideArgs");
		}
		IParameterCollection nonReturnParameters = methodInternal.GetNonReturnParameters();
		return ExecuteInternal(thisDataClass, lobSystemInstance, lobSystem, methodInstanceToExecute, method, nonReturnParameters, ref overrideArgs);
	}

	internal virtual object ExecuteInternal(IDataClass thisDataClass, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
	{
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		MethodExecutionInfo methodExecutionInfo = null;
		ISystemUtility systemUtility = GetSystemUtility(lobSystem);
		string text = null;
		if (SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool? == true)
		{
			bool flag = true;
			if (systemUtility is AbstractSystemUtility abstractSystemUtility)
			{
				text = abstractSystemUtility.GetLobServerName(lobSystemInstance);
				if (CommonUtility.IsIntranetAddress(text))
				{
					ULS.SendTraceTag(843875u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Intranet calls are not allowed in the Farm level setting. Blocking the intranet calls");
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_IntranetCall"));
				}
				ULS.SendTraceTag(843904u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "It's a internet BCS method call. Allowing the server to make the call.");
			}
			else
			{
				if (!IsLobSystemWhiteListed(lobSystem))
				{
					ULS.SendTraceTag(843905u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "3rd party shims don't support intranet calls blocking feature hence blocking the call.");
					throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ThirdPartyIntranetCallError"));
				}
				ULS.SendTraceTag(2421525u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Intranet BCS method call is allowed for lobSystem {0}. Allowing the server to make the call.", ((IMetadataStruct)lobSystem).Name);
				flag = false;
			}
		}
		CheckIfAppIsAuthorizedToUseConnection(lobSystemInstance);
		try
		{
			LogSqmData(lobSystem, lobSystemInstance, systemUtility);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1953921u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", ex.Message);
		}
		if (ExecutionContext.Current != null)
		{
			IFilterCollection filters = methodInstanceToExecute.GetFilters();
			foreach (IFilter item in (IEnumerable<IFilter>)filters)
			{
				if (item is IUserInputFilterInternal userInputFilterInternal)
				{
					userInputFilterInternal.SetFilterValues(overrideArgs);
				}
			}
			methodExecutionInfo = new MethodExecutionInfo(lobSystemInstance, methodInstanceToExecute, overrideArgs, filters, ((ILobSystemStruct)lobSystem).SystemUtilityType);
			ExecutionContext.Current.AddExecutedMethod((IExecutionInfo)(object)methodExecutionInfo);
			ExecutionContext.Current.RaiseMethodExecuting((IExecutionInfo)(object)methodExecutionInfo);
			ApplyFilters(overrideArgs, filters, methodToExecute, nonReturnParameters);
		}
		if (RemoterRuntime.Instance.ShouldGoThroughRemoter(lobSystemInstance))
		{
			return RemoterRuntime.Instance.RemoteCall(thisDataClass, lobSystemInstance, methodInstanceToExecute, ref overrideArgs);
		}
		IAccessControlledMetadataObjectInternal accessControlledMetadataObjectInternal = methodInstanceToExecute as IAccessControlledMetadataObjectInternal;
		IAccessControlList val = null;
		val = ((accessControlledMetadataObjectInternal == null) ? ((IAccessControlledMetadataObject)methodInstanceToExecute).GetAccessControlList() : accessControlledMetadataObjectInternal.GetAccessControlListInternal());
		if (!val.AccessCheck((BdcRights)1))
		{
			ULS.SendTraceTag(1731226225u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val, (MemberInfo)((object)methodInstanceToExecute).GetType(), ((IMetadataStruct)methodInstanceToExecute).Name));
			throw new AccessDeniedException(((object)methodInstanceToExecute).GetType(), ((IMetadataStruct)methodInstanceToExecute).Name, ExceptionHelper.Instance);
		}
		IDataClass dataClass = methodToExecute.GetDataClass();
		INamedPropertyDictionary properties = ((IMetadataObject)dataClass).GetProperties();
		bool flag2 = true;
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Audit"))
		{
			bool? flag3 = ((IReadOnlyDictionary<string, object>)(object)properties)["Audit"] as bool?;
			if (flag3.HasValue)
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
			IExecutionContextInternal current2 = ExecutionContext.Current;
			if (current2 != null)
			{
				flag4 = !current2.PreventNextExecution;
				current2.PreventNextExecution = false;
			}
			if (flag4)
			{
				LogAppCallForAnalytics(lobSystem);
				ExecuteInternalWithAuthNFailureRetry(systemUtility, methodInstanceToExecute, methodToExecute, lobSystemInstance, lobSystem, nonReturnParameters, overrideArgs);
				PerfCounterWrapper.IncrementBdcOnlineStereotypeCounterInstance(methodInstanceToExecute.MethodInstanceType, ((IMetadataObject)lobSystemInstance).GetDefaultDisplayName());
			}
		}
		catch (Exception ex2)
		{
			PerfCounterWrapper.IncrementBdcOnlineCounterInstance(BdcOnlinePerfCounter.TotalFailures, ((IMetadataObject)lobSystemInstance).GetDefaultDisplayName());
			if (ExecutionContext.Current != null && methodExecutionInfo != null)
			{
				methodExecutionInfo.Exception = ex2;
			}
			if (!typeof(BdcException).IsAssignableFrom(ex2.GetType()))
			{
				RemoveSystemUtility(lobSystem);
				throw new BdcException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ShimExecutionException"), new object[1] { ex2.Message }), ex2, ExceptionHelper.Instance);
			}
			string error = string.Format(CultureInfo.InvariantCulture, "{0} LOBSystem: '{1}' LOBSytemInstance: '{2}' Entity: '{3}'  Method: '{4}'", ex2.Message, ((IMetadataObject)lobSystem).GetDefaultDisplayName(), ((IMetadataObject)lobSystemInstance).GetDefaultDisplayName(), ((IMetadataObject)thisDataClass).GetDefaultDisplayName(), ((IMetadataObject)methodToExecute).GetDefaultDisplayName());
			BdcClientUtil.LogBcsErrorToUsageProvider(lobSystem.Catalog, error);
			throw;
		}
		finally
		{
			ClearSensitiveFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
		}
		if (flag2)
		{
			DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog2 = thisDataClass.Catalog as DatabaseBackedMetadataCatalog;
		}
		if (ExecutionContext.Current != null)
		{
			SetOutputFilters(methodExecutionInfo.Filters, overrideArgs);
			ExecutionContext.Current.RaiseMethodExecuted((IExecutionInfo)(object)methodExecutionInfo);
			methodExecutionInfo.Parameters = new object[overrideArgs.Length];
			for (int i = 0; i < overrideArgs.Length; i++)
			{
				methodExecutionInfo.Parameters[i] = overrideArgs[i];
			}
		}
		object result = null;
		if (methodInstanceToExecute.HasReturnTypeDescriptor)
		{
			IParameter parameter = methodInstanceToExecute.GetReturnTypeDescriptor().GetParameter();
			IParameterCollection parameters = methodToExecute.GetParameters();
			for (int j = 0; j < ((IReadOnlyCollection<IParameter>)(object)parameters).Count; j++)
			{
				IParameter val2 = ((IReadOnlyCollection<IParameter>)(object)parameters)[j];
				if (((IMetadataStruct)parameter).Id == ((IMetadataStruct)val2).Id)
				{
					result = overrideArgs[j];
					if (ExecutionContext.Current != null)
					{
						methodExecutionInfo.Parameters[j] = null;
					}
					break;
				}
			}
		}
		return result;
	}

	private static bool IsLobSystemWhiteListed(ILobSystem lobSystem)
	{
		if (lobSystem == null)
		{
			return false;
		}
		string name = ((IMetadataStruct)lobSystem).Name;
		if (string.IsNullOrWhiteSpace(name))
		{
			return false;
		}
		bool result = false;
		char[] separator = new char[1] { ',' };
		string text = SPFarm.Local.Properties["EnableIntranetCallForLobSystems"] as string;
		string[] array = (string.IsNullOrWhiteSpace(text) ? null : text.Split(separator, StringSplitOptions.RemoveEmptyEntries));
		if (array != null)
		{
			string[] array2 = array;
			foreach (string strA in array2)
			{
				if (string.Compare(strA, name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = true;
					break;
				}
			}
			try
			{
				if (!(lobSystem is LobSystem lobSystem2) || !lobSystem2.SystemUtilityType.Assembly.IsFullyTrusted)
				{
					result = false;
					ULS.SendTraceTag(2421526u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not determine the validity of lobsystem {0}. Assembly is not fully trusted.", name);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2421527u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Could not determine the validity of lobsystem {0} : {1}", name, ex.ToString());
				result = false;
			}
		}
		return result;
	}

	private void LogSqmData(ILobSystem lobSystem, ILobSystemInstance lobSystemInstance, ISystemUtility systemUtility)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		uint num = (uint)(int)((ILobSystemStruct)lobSystem).SystemType;
		uint num2 = ((SPAppRequestContext.Current != null) ? 1u : 2u);
		string authModePropertyName = BdcModelFileUtil.GetAuthModePropertyName(((ILobSystemStruct)lobSystem).SystemType);
		uint num3 = 0u;
		if (!string.IsNullOrEmpty(authModePropertyName))
		{
			INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(authModePropertyName))
			{
				string value = (string)((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties())[authModePropertyName];
				if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(value, ignoreCase: true, out var result))
				{
					num3 = (uint)result;
				}
			}
		}
		uint num4 = (SPAppAdministrationSecurityContext.CheckIfInClientRequest() ? 1u : 2u);
		AbstractSystemUtility abstractSystemUtility = systemUtility as AbstractSystemUtility;
		SqmConstants.LobHostLocationType lobHostLocationType = SqmConstants.LobHostLocationType.Intranet;
		if (abstractSystemUtility != null)
		{
			string lobServerName = abstractSystemUtility.GetLobServerName(lobSystemInstance);
			lobHostLocationType = ((!CommonUtility.IsIntranetAddress(lobServerName)) ? SqmConstants.LobHostLocationType.Internet : SqmConstants.LobHostLocationType.Intranet);
		}
		ULS.SendTraceTag(2109590u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data - SystemType: {0}, EctScope: {1}, AuthMode: {2}, CallerType: {3}, LobHostType: {4}.", num, num2, num3, num4, (uint)lobHostLocationType);
		uint[] values = new uint[5]
		{
			num,
			num3,
			(uint)lobHostLocationType,
			num4,
			num2
		};
		SQM.AddToStream(SQMDP.DATAID_NBR_OF_BDC_TRANSACTIONS, ref values);
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private void ExecuteInternalWithAuthNFailureRetry(ISystemUtility systemUtility, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IParameterCollection nonReturnParameters, object[] overrideArgs)
	{
		//IL_006c: Expected O, but got Unknown
		LobSystemInstanceRuntime.EnsureSystemTypeIsEnabled(lobSystemInstance);
		bool flag = false;
		try
		{
			ApplySystemLevelFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
			flag = true;
			using (new SPMonitoredScope("systemUtility.ExecuteStatic: " + ((IMetadataStruct)lobSystemInstance).Name + " : " + ((IMetadataStruct)methodInstanceToExecute).Name))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_BDCCALLS);
				systemUtility.ExecuteStatic(methodInstanceToExecute, lobSystemInstance, overrideArgs, (IExecutionContext)(object)ExecutionContext.Current);
			}
		}
		catch (SsoAuthenticationException ex)
		{
			SsoAuthenticationException ex2 = ex;
			bool flag2 = false;
			INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("SsoProviderImplementation"))
			{
				ULS.SendTraceTag(1714840940u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Handling SSO AuthenticationException since SSO Provider is available for LobSystemInstance '" + ((IMetadataStruct)lobSystemInstance).Name + "'");
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(properties, "SsoProviderImplementation");
				try
				{
					using (new SPMonitoredScope("BdcSoapClientProtocolExtension.GetSsoApplicationCredentials: ssoProvider.DeleteCredentials: ssoProviderType : " + ((object)ssoProvider).GetType()))
					{
						ssoProvider.DeleteCredentials(ex2.TargetApplication);
						ULS.SendTraceTag(1714840941u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Deleted SSO credentials");
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(1714840942u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Delete credentials failed: " + ex3.ToString());
					flag2 = true;
				}
				if (flag2)
				{
					throw;
				}
				if (!flag)
				{
					ULS.SendTraceTag(1731343205u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying setting System Filter values after deleting credentials.");
					ApplySystemLevelFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, nonReturnParameters, ref overrideArgs);
				}
				else
				{
					ULS.SendTraceTag(1714840943u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Retrying '" + ((IMetadataStruct)methodInstanceToExecute).Name + "' after deleting credentials.");
				}
				systemUtility.ExecuteStatic(methodInstanceToExecute, lobSystemInstance, overrideArgs, (IExecutionContext)(object)ExecutionContext.Current);
				return;
			}
			throw;
		}
	}

	protected virtual void ClearSensitiveFilters(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		IFilterDescriptorCollection systemFilterDescriptors = methodToExecute.GetSystemFilterDescriptors();
		foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)systemFilterDescriptors)
		{
			if (((IMetadataStruct)item.GetMethod()).Id != ((IMetadataStruct)methodToExecute).Id)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs7"));
			}
			ITypeDescriptorCollection typeDescriptors = item.GetTypeDescriptors();
			if ((int)item.Type != 11 && (int)item.Type != 6 && (int)item.Type != 8)
			{
				continue;
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptors)
			{
				IParameter parameter = item2.GetParameter();
				for (int i = 0; i < ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters).Count; i++)
				{
					if (((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i]).Id == ((IMetadataStruct)parameter).Id)
					{
						((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].TypeReflector.Set(item2, ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].GetRootTypeDescriptor(), ref overrideArgs[parameter.OrdinalNumber], (object)null);
					}
				}
			}
		}
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	protected virtual void ApplySystemLevelFilters(ILobSystemInstance lobSystemInstance, ILobSystem lobSystem, IMethodInstance methodInstanceToExecute, IMethod methodToExecute, IParameterCollection nonReturnParameters, ref object[] overrideArgs)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Invalid comparison between Unknown and I4
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Invalid comparison between Unknown and I4
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Invalid comparison between Unknown and I4
		string username = null;
		string password = null;
		IFilterDescriptorCollection systemFilterDescriptors = methodToExecute.GetSystemFilterDescriptors();
		foreach (IFilterDescriptor item in (IEnumerable<IFilterDescriptor>)systemFilterDescriptors)
		{
			if (((IMetadataStruct)item.GetMethod()).Id != ((IMetadataStruct)methodToExecute).Id)
			{
				throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs7"));
			}
			ITypeDescriptorCollection typeDescriptors = item.GetTypeDescriptors();
			SystemFilter systemFilter = null;
			try
			{
				systemFilter = Activator.CreateInstance(item.FilterType, item) as SystemFilter;
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + item.FilterType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
				}
				throw ex.InnerException;
			}
			if (systemFilter == null)
			{
				continue;
			}
			if ((int)item.Type == 11)
			{
				if (username == null)
				{
					GetSecondarySsoApplicationCredentials(((IMetadataObject)lobSystemInstance).GetProperties(), out username, out password);
				}
				((UsernameCredentialFilter)systemFilter).SetValue(username);
			}
			else if ((int)item.Type == 6)
			{
				if (password == null)
				{
					GetSecondarySsoApplicationCredentials(((IMetadataObject)lobSystemInstance).GetProperties(), out username, out password);
				}
				((PasswordCredentialFilter)systemFilter).SetValue(password);
			}
			else if ((int)item.Type == 8)
			{
				ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(((IMetadataObject)lobSystemInstance).GetProperties(), "SsoProviderImplementation");
				string value = ssoProvider.IssueTicket();
				((SsoTicketFilter)systemFilter).SetValue(value);
			}
			else
			{
				systemFilter.SetValue();
			}
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptors)
			{
				IParameter parameter = item2.GetParameter();
				for (int i = 0; i < ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters).Count; i++)
				{
					if (((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i]).Id == ((IMetadataStruct)parameter).Id)
					{
						((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].TypeReflector.Set(item2, ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].GetRootTypeDescriptor(), ref overrideArgs[parameter.OrdinalNumber], systemFilter[item2]);
					}
				}
			}
		}
	}

	private void GetSecondarySsoApplicationCredentials(INamedPropertyDictionary lobSystemInstanceProperties, out string username, out string password)
	{
		//IL_011a: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		username = null;
		password = null;
		string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
		ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
		if (ssoApplicationId != null && ssoProvider == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DataClass_CantSetSecondarySsoAppIdWithoutProvider")));
		}
		try
		{
			SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
			try
			{
				IntPtr ptr = (IntPtr)0;
				if (restrictedCredentials == null)
				{
					return;
				}
				foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
				{
					SecureStoreCredentialType credentialType = item.CredentialType;
					switch ((int)credentialType)
					{
					case 0:
					case 5:
						try
						{
							if (item.Credential != null)
							{
								ptr = Marshal.SecureStringToBSTR(item.Credential);
								username = Marshal.PtrToStringBSTR(ptr);
							}
						}
						finally
						{
							Marshal.FreeBSTR(ptr);
						}
						break;
					case 1:
					case 6:
						try
						{
							if (item.Credential != null)
							{
								ptr = Marshal.SecureStringToBSTR(item.Credential);
								password = Marshal.PtrToStringBSTR(ptr);
							}
						}
						finally
						{
							Marshal.FreeBSTR(ptr);
						}
						break;
					}
				}
			}
			finally
			{
				((IDisposable)restrictedCredentials)?.Dispose();
			}
		}
		catch (SecureStoreCredentialsNotFoundException ex)
		{
			SecureStoreCredentialsNotFoundException ex2 = ex;
			throw new SsoAuthenticationException(((Exception)(object)ex2).Message, (Exception)(object)ex2, ex2.TargetApplicationId, ex2.CredentialManagementUrl);
		}
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	private ISystemUtility CreateSystemUtility(ILobSystem lobSystem)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			return (ISystemUtility)Activator.CreateInstance(((ILobSystemStruct)lobSystem).SystemUtilityType);
		}
		catch (MethodAccessException ex)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs3"), (Exception)ex, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (MissingMethodException ex2)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs4"), (Exception)ex2, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (MemberAccessException ex3)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs5"), (Exception)ex3, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (NotSupportedException ex4)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex4, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (ArgumentException ex5)
		{
			throw new InvalidMetadataObjectException((string)null, (Exception)ex5, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (InvalidCastException ex6)
		{
			throw new InvalidMetadataObjectException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_DataClass_cs6"), (Exception)ex6, (IMetadataObject)(object)lobSystem, "SystemUtilityType", ExceptionHelper.Instance);
		}
		catch (TargetInvocationException ex7)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SystemUtility Type: " + ((ILobSystemStruct)lobSystem).SystemUtilityType.AssemblyQualifiedName);
				Exception ex8 = ex7;
				int num = 1;
				while (ex8 != null)
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex8.ToString());
					ex8 = ex8.InnerException;
					num++;
				}
			}
			throw ex7.InnerException;
		}
	}

	protected static void ApplyFilters(object[] defaultParameterInstances, IFilterCollection filterCollection, IMethod method, IParameterCollection nonReturnParameters)
	{
		foreach (FilterBase item in (IEnumerable<IFilter>)filterCollection)
		{
			if (item is IOutputFilter && !(item is IUserInputFilter))
			{
				continue;
			}
			IFilterDescriptor filterDescriptor = item.FilterDescriptor;
			if (((IMetadataStruct)filterDescriptor.GetMethod()).Id != ((IMetadataStruct)method).Id)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_cs19"), new object[2]
				{
					((IMetadataStruct)filterDescriptor.GetMethod()).Name,
					((IMetadataStruct)method).Name
				}));
			}
			ITypeDescriptorCollection typeDescriptors = filterDescriptor.GetTypeDescriptors();
			foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptors)
			{
				IParameter parameter = item2.GetParameter();
				for (int i = 0; i < ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters).Count; i++)
				{
					if (((IMetadataStruct)((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i]).Id == ((IMetadataStruct)parameter).Id)
					{
						ITypeDescriptor rootTypeDescriptor = ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].GetRootTypeDescriptor();
						ITypeReflector typeReflector = ((IReadOnlyCollection<IParameter>)(object)nonReturnParameters)[i].TypeReflector;
						if (((IMetadataStruct)rootTypeDescriptor).Id == ((IMetadataStruct)item2).Id)
						{
							defaultParameterInstances[parameter.OrdinalNumber] = RuleInterpretingTypeReflector.SetParameterRootValue(item2, item[item2]);
						}
						else
						{
							typeReflector.Set(item2, rootTypeDescriptor, ref defaultParameterInstances[parameter.OrdinalNumber], item[item2]);
						}
					}
				}
			}
		}
	}

	protected static void SetOutputFilters(IFilterCollection filters, object[] parameterValues)
	{
		foreach (IFilter item in (IEnumerable<IFilter>)filters)
		{
			IOutputFilter val = (IOutputFilter)(object)((item is IOutputFilter) ? item : null);
			if (val != null)
			{
				IParameter parameter = val.OutputTypeDescriptor.GetParameter();
				if (item is OutputFilter outputFilter)
				{
					outputFilter.SetOutputRootAdapterObject(parameterValues[parameter.OrdinalNumber]);
				}
				else if (item is InputOutputFilter inputOutputFilter)
				{
					inputOutputFilter.SetOutputRootAdapterObject(parameterValues[parameter.OrdinalNumber]);
				}
			}
		}
	}

	public string GetActionUrl(IInstance thisInstance, IAction action)
	{
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		INamedActionParameterDictionary actionParameters = action.GetActionParameters();
		if (((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count > 0)
		{
			if (((IMetadataStruct)action.GetDataClass()).Id != ((IMetadataStruct)thisInstance.DataClass).Id)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionIsFromAnotherEntity"));
			}
			IEntityInstance val = (IEntityInstance)(object)((thisInstance is IEntityInstance) ? thisInstance : null);
			if (!action.DoesWorkWith(((IFieldValueDictionary)thisInstance).ViewDefinition))
			{
				bool flag = false;
				if (val != null)
				{
					foreach (IMethodInstance value2 in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)val.Entity).GetMethodInstances((MethodInstanceType)2)).Values)
					{
						IView specificFinderView = val.Entity.GetSpecificFinderView(((IMetadataStruct)value2).Name);
						if (action.DoesWorkWith(specificFinderView))
						{
							thisInstance = (IInstance)(object)val.SwitchView(((IMetadataStruct)value2).Name, false);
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
			object[] array = new object[((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count];
			object obj = default(object);
			for (int i = 0; i < ((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters).Count; i++)
			{
				IActionParameter value = ((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)actionParameters)[i].Value;
				INamedPropertyDictionary properties = ((IMetadataObject)value).GetProperties();
				if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("IdOrdinal", ref obj))
				{
					byte? b = obj as byte?;
					if (b.HasValue)
					{
						if (val == null)
						{
							throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionParameterIdentifierRequiresEntity"));
						}
						if (val.Entity.GetIdentifierCount() <= b.Value)
						{
							throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Entity_ActionParameterIdentifierIndexOutOfRange"), obj, ((IMetadataStruct)val.Entity).Name, ((IDataClass)val.Entity).Namespace, val.Entity.GetIdentifierCount(), val.Entity.GetIdentifierCount() - 1));
						}
						array[i] = val.GetIdentity().GetIdentifierValues()[b.Value];
					}
				}
				else
				{
					array[i] = ((IFieldValueDictionary)thisInstance)[((IMetadataStruct)value).Name];
				}
			}
			string[] array2 = new string[array.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = HttpUtility.UrlEncode(string.Format(CultureInfo.CurrentCulture, "{0}", new object[1] { array[j] }));
			}
			return string.Format(CultureInfo.CurrentCulture, action.Url, array2);
		}
		return action.Url;
	}

	public bool DoesActionWorkWithView(IAction thisAction, IView view)
	{
		if (((IMetadataStruct)view.Entity).Id != ((IMetadataStruct)thisAction.GetDataClass()).Id)
		{
			return false;
		}
		object obj = default(object);
		foreach (IActionParameter value in ((IReadOnlyDictionary<string, IActionParameter>)(object)thisAction.GetActionParameters()).Values)
		{
			if (view.Verify(((IMetadataStruct)value).Name))
			{
				continue;
			}
			INamedPropertyDictionary properties = ((IMetadataObject)value).GetProperties();
			if (!((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("IdOrdinal", ref obj))
			{
				return false;
			}
			byte? b = obj as byte?;
			if (!b.HasValue)
			{
				return false;
			}
			if (view.Entity.GetIdentifierCount() <= b)
			{
				return false;
			}
			bool flag = false;
			foreach (IField item in (IEnumerable<IField>)view.Fields)
			{
				if (!item.TypeDescriptor.ContainsIdentifier)
				{
					continue;
				}
				if (item.TypeDescriptor.IsLeaf() && !item.TypeDescriptor.IsAssociationSet)
				{
					IIdentifier identifier = item.TypeDescriptor.GetIdentifier();
					int ordinalNumber = identifier.OrdinalNumber;
					byte? b2 = b;
					if (ordinalNumber == b2.GetValueOrDefault() && b2.HasValue && ((IMetadataStruct)identifier.GetEntity()).Id == ((IMetadataStruct)view.Entity).Id)
					{
						flag = true;
						break;
					}
					continue;
				}
				ITypeDescriptorCollection typeDescriptorsWithIdentifiers = (ITypeDescriptorCollection)(object)TypeDescriptorRuntime.Instance.GetTypeDescriptorsWithIdentifiers(item.TypeDescriptor);
				foreach (ITypeDescriptor item2 in (IEnumerable<ITypeDescriptor>)typeDescriptorsWithIdentifiers)
				{
					if (!item2.IsAssociationSet)
					{
						IIdentifier identifier2 = item2.GetIdentifier();
						int ordinalNumber2 = identifier2.OrdinalNumber;
						byte? b3 = b;
						if (ordinalNumber2 == b3.GetValueOrDefault() && b3.HasValue && ((IMetadataStruct)identifier2.GetEntity()).Id == ((IMetadataStruct)view.Entity).Id)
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
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private void CheckIfAppIsAuthorizedToUseConnection(ILobSystemInstance lobSystemInstance)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		string appIdentifier = string.Empty;
		bool flag = false;
		string text = string.Empty;
		bool flag2 = lobSystemInstance.GetLobSystem().Catalog is DatabaseBackedMetadataCatalog;
		if (BdcClientUtil.IsAppScopedRequestContext(lobSystemInstance.GetLobSystem().Catalog, out appIdentifier))
		{
			if (flag2 && !SPSecurity.ImpersonatingSelf)
			{
				text = SPResource.GetString("TenantScopedEctAccessDenied");
			}
			else if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties()).ContainsKey("SecondarySsoApplicationId"))
			{
				text = SPResource.GetString("SecondarySsoTargetApplicationAccessDenied", appIdentifier, ((IMetadataStruct)lobSystemInstance).Name);
			}
			else if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties()).ContainsKey("SsoApplicationId"))
			{
				if ((int)((ILobSystemStruct)lobSystemInstance.GetLobSystem()).SystemType == 1)
				{
					string strA = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties())["SsoApplicationId"] as string;
					string[] permissibleTargetApplicationsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleTargetApplicationsForApp(SPServiceContext.Current, appIdentifier);
					string[] array = permissibleTargetApplicationsForApp;
					foreach (string strB in array)
					{
						if (string.Compare(strA, strB, StringComparison.Ordinal) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					text = SPResource.GetString("SsoTargetApplicationAccessDenied", appIdentifier, ((IMetadataStruct)lobSystemInstance).Name);
				}
			}
			else if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties()).ContainsKey("ODataConnectionSettingsId"))
			{
				string connectionSettingsId = ((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties())["ODataConnectionSettingsId"] as string;
				SPBdcConnectionAppPermissionProvider.CheckIfAppIsAuthorizedToUseConnection(appIdentifier, connectionSettingsId, (ConnectionSettingsType)1);
				flag = true;
			}
			else if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)lobSystemInstance).GetProperties()).ContainsKey("ODataExtensionProvider"))
			{
				text = SPResource.GetString("ExtensionProviderAccessDenied", appIdentifier, ((IMetadataStruct)lobSystemInstance).Name);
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
			ULS.SendTraceTag(1667091u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
			throw new UnauthorizedAccessException(text);
		}
	}

	private void LogAppCallForAnalytics(ILobSystem lobSystem)
	{
		string appIdentifier = string.Empty;
		if (BdcClientUtil.IsAppScopedRequestContext(lobSystem.Catalog, out appIdentifier) && lobSystem.Catalog is FileBackedMetadataCatalog { AppInstance: { } appInstance })
		{
			using SPSite site = new SPSite(appInstance.SiteId);
			SPAppAnalyticsUtility.LogInstanceEvent(site, AppAnalyticsEventId.AppBCSCalls, appInstance.App.ProductId, appInstance.Id);
		}
	}
}
