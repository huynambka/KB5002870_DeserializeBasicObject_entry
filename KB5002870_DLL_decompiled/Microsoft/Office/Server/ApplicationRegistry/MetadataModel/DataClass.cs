using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Auditing;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataClass : AccessControlledMetadataObject
{
	public const string SsoProviderImplementationPropertyName = "SsoProviderImplementation";

	public const string SecondarySsoApplicationIdPropertyName = "SecondarySsoApplicationId";

	internal const string LobSystemIdFieldName = "lobSystemId";

	private static IDataClassMaterializer dataClassMaterializer = MaterializerFactory.CreateDataClassMaterializer();

	private static ILobSystemMaterializer lobSystemMaterializer = MaterializerFactory.CreateLobSystemMaterializer();

	private static IMethodInstanceMaterializer methodInstanceMaterializer = MaterializerFactory.CreateMethodInstanceMaterializer();

	private static IMethodMaterializer methodMaterializer = MaterializerFactory.CreateMethodMaterializer();

	private object syncRoot1 = new object();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint lobSystemId;

	private uint[] methodIds;

	private uint methodCacheInvalidationStamp;

	private uint[] methodInstanceIds;

	private uint methodInstanceCacheInvalidationStamp;

	internal DataClass()
	{
		Initialize();
	}

	public static DataClass GetById(uint metadataObjectId)
	{
		return (DataClass)dataClassMaterializer.GetById(metadataObjectId);
	}

	public virtual object Execute(MethodInstance methodInstanceToExecute, LobSystemInstance lobSystemInstance)
	{
		if (methodInstanceToExecute == null)
		{
			throw new ArgumentNullException("methodInstanceToExecute");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		LobSystem lobSystem = lobSystemInstance.GetLobSystem();
		if (lobSystem.Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8906), "lobSystemInstance");
		}
		Method method = methodInstanceToExecute.GetMethod();
		if (method.GetDataClass().Id != base.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8907), "methodInstanceToExecute");
		}
		ParameterCollection inputParameters = method.GetInputParameters();
		object[] overrideArgs = method.CreateDefaultParameterInstancesInternal(methodInstanceToExecute, inputParameters);
		return ExecuteInternal(lobSystemInstance, lobSystemInstance.GetLobSystem(), methodInstanceToExecute, method, inputParameters, ref overrideArgs);
	}

	public virtual object Execute(MethodInstance methodInstanceToExecute, LobSystemInstance lobSystemInstance, ref object[] overrideArgs)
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
		LobSystem lobSystem = lobSystemInstance.GetLobSystem();
		if (lobSystem.Id != GetLobSystem().Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8906), "lobSystemInstance");
		}
		Method method = methodInstanceToExecute.GetMethod();
		if (method.GetDataClass().Id != base.Id)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8907), "methodInstanceToExecute");
		}
		ParameterCollection inputParameters = method.GetInputParameters();
		if (overrideArgs.Length != inputParameters.Count)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8908), "overrideArgs");
		}
		return ExecuteInternal(lobSystemInstance, lobSystem, methodInstanceToExecute, method, inputParameters, ref overrideArgs);
	}

	internal virtual object ExecuteInternal(LobSystemInstance lobSystemInstance, LobSystem lobSystem, MethodInstance methodInstanceToExecute, Method methodToExecute, ParameterCollection inputParameters, ref object[] overrideArgs)
	{
		ApplySystemLevelFilters(lobSystemInstance, lobSystem, methodInstanceToExecute, methodToExecute, inputParameters, ref overrideArgs);
		if (!methodInstanceToExecute.GetAccessControlList().AccessCheck(BdcRights.Execute))
		{
			throw new AccessDeniedException(methodInstanceToExecute.GetAccessControlList(), methodInstanceToExecute.GetType(), methodInstanceToExecute.Name);
		}
		ISystemUtility systemUtility = null;
		checked
		{
			try
			{
				systemUtility = (ISystemUtility)Activator.CreateInstance(lobSystem.SystemUtilityType);
			}
			catch (MethodAccessException inner)
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8909), inner, lobSystem, "SystemUtilityType");
			}
			catch (MissingMethodException inner2)
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8910), inner2, lobSystem, "SystemUtilityType");
			}
			catch (MemberAccessException inner3)
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8911), inner3, lobSystem, "SystemUtilityType");
			}
			catch (NotSupportedException inner4)
			{
				throw new InvalidMetadataObjectException(null, inner4, lobSystem, "SystemUtilityType");
			}
			catch (ArgumentException inner5)
			{
				throw new InvalidMetadataObjectException(null, inner5, lobSystem, "SystemUtilityType");
			}
			catch (InvalidCastException inner6)
			{
				throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8912), inner6, lobSystem, "SystemUtilityType");
			}
			catch (TargetInvocationException ex)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986678u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating SystemUtility Type: " + lobSystem.SystemUtilityType.AssemblyQualifiedName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						PortalLog.LogStringTag(925986679u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
						PortalLog.LogStringTag(925986680u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
				}
				throw ex.InnerException;
			}
			if (systemUtility == null)
			{
				throw new InvalidMetadataObjectException(lobSystem, "SystemUtilityType");
			}
			DataClass dataClass = methodToExecute.GetDataClass();
			NamedPropertyDictionary namedPropertyDictionary = dataClass.GetProperties();
			object obj = true;
			if (namedPropertyDictionary.ContainsKey("Audit"))
			{
				obj = namedPropertyDictionary["Audit"];
			}
			if (!(obj is bool) || (bool)obj)
			{
				Audit.LogEvent(SqlSessionProvider.Instance().GetSqlSession(), Source.BusinessDataCatalog, methodInstanceToExecute.Id, Operation.Execute, Result.None);
			}
			systemUtility.ExecuteStatic(methodInstanceToExecute, lobSystemInstance, ref overrideArgs);
			if (!(obj is bool) || (bool)obj)
			{
				Audit.LogEvent(SqlSessionProvider.Instance().GetSqlSession(), Source.BusinessDataCatalog, methodInstanceToExecute.Id, Operation.Execute, Result.Success);
			}
			object result = null;
			Parameter parameter = methodInstanceToExecute.GetReturnTypeDescriptor().GetParameter();
			ParameterCollection parameters = methodToExecute.GetParameters();
			for (int i = 0; i < parameters.Count; i++)
			{
				Parameter parameter2 = parameters[i];
				if (parameter.Id == parameter2.Id)
				{
					result = overrideArgs[i];
					break;
				}
			}
			return result;
		}
	}

	public LobSystem GetLobSystem()
	{
		return (LobSystem)lobSystemMaterializer.GetById(lobSystemId);
	}

	public NamedMethodDictionary GetMethods()
	{
		if (methodIds == null || methodCacheInvalidationStamp != methodMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodIds == null || methodCacheInvalidationStamp != methodMaterializer.CacheInvalidationStamp)
				{
					methodIds = methodMaterializer.GetMethodIdsForDataClass(base.Id);
					methodCacheInvalidationStamp = methodMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return methodMaterializer.GetNamedMethodDictionary(methodIds);
	}

	public NamedMethodInstanceDictionary GetMethodInstances()
	{
		if (methodInstanceIds == null || methodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot1)
			{
				if (methodInstanceIds == null || methodInstanceCacheInvalidationStamp != methodInstanceMaterializer.CacheInvalidationStamp)
				{
					methodInstanceIds = methodInstanceMaterializer.GetMethodInstanceIdsForDataClass(base.Id);
					methodInstanceCacheInvalidationStamp = methodInstanceMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return methodInstanceMaterializer.GetNamedMethodInstanceDictionary(methodInstanceIds);
	}

	protected new void Initialize()
	{
		lobSystemId = 0u;
		methodIds = null;
		methodCacheInvalidationStamp = uint.MaxValue;
		methodInstanceIds = null;
		methodInstanceCacheInvalidationStamp = uint.MaxValue;
	}

	protected virtual void ApplySystemLevelFilters(LobSystemInstance lobSystemInstance, LobSystem lobSystem, MethodInstance methodInstanceToExecute, Method methodToExecute, ParameterCollection inputParameters, ref object[] overrideArgs)
	{
		string username = null;
		string password = null;
		FilterDescriptorCollection systemFilterDescriptors = methodToExecute.GetSystemFilterDescriptors();
		checked
		{
			foreach (FilterDescriptor item in systemFilterDescriptors)
			{
				if (item.GetMethod().Id != methodToExecute.Id)
				{
					throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8913));
				}
				TypeDescriptorCollection typeDescriptors = item.GetTypeDescriptors();
				SystemFilter systemFilter = null;
				try
				{
					systemFilter = Activator.CreateInstance(item.FilterType, item) as SystemFilter;
				}
				catch (TargetInvocationException ex)
				{
					if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925986681u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating Filter Type: " + item.FilterType.AssemblyQualifiedName);
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							PortalLog.LogStringTag(925986682u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
							PortalLog.LogStringTag(925986864u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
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
				if (item.FilterType.Equals(typeof(UsernameCredentialFilter)))
				{
					if (username == null)
					{
						GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out username, out password);
					}
					((UsernameCredentialFilter)systemFilter).SetValue(username);
				}
				else if (item.FilterType.Equals(typeof(PasswordCredentialFilter)))
				{
					if (password == null)
					{
						GetSecondarySsoApplicationCredentials(lobSystemInstance.GetProperties(), out username, out password);
					}
					((PasswordCredentialFilter)systemFilter).SetValue(password);
				}
				else if (item.FilterType.Equals(typeof(SsoTicketFilter)))
				{
					ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstance.GetProperties(), "SsoProviderImplementation");
					string value = ssoProvider.IssueTicket();
					((SsoTicketFilter)systemFilter).SetValue(value);
				}
				else
				{
					systemFilter.SetValue();
				}
				foreach (TypeDescriptor item2 in typeDescriptors)
				{
					Parameter parameter = item2.GetParameter();
					for (int i = 0; i < inputParameters.Count; i++)
					{
						if (inputParameters[i].Id == parameter.Id)
						{
							inputParameters[i].TypeReflector.Set(item2, inputParameters[i].GetRootTypeDescriptor(), ref overrideArgs[i], systemFilter[item2.Id]);
						}
					}
				}
			}
		}
	}

	private void GetSecondarySsoApplicationCredentials(NamedPropertyDictionary lobSystemInstanceProperties, out string username, out string password)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected I4, but got Unknown
		username = null;
		password = null;
		string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(lobSystemInstanceProperties, "SecondarySsoApplicationId");
		ISecureStoreProvider ssoProvider = LobSystemInstancePropertyParser.GetSsoProvider(lobSystemInstanceProperties, "SsoProviderImplementation");
		if (ssoApplicationId != null && ssoProvider == null)
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8617)));
		}
		SecureStoreCredentialCollection restrictedCredentials = ssoProvider.GetRestrictedCredentials(ssoApplicationId);
		try
		{
			SecureString secureString = null;
			SecureString secureString2 = null;
			if (restrictedCredentials == null)
			{
				return;
			}
			foreach (ISecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)restrictedCredentials)
			{
				if (item == null)
				{
					continue;
				}
				SecureStoreCredentialType credentialType = item.CredentialType;
				switch ((int)credentialType)
				{
				case 0:
				case 5:
					if (secureString == null)
					{
						secureString = item.Credential;
					}
					break;
				case 1:
				case 6:
					if (secureString2 == null)
					{
						secureString2 = item.Credential;
					}
					break;
				}
				if (secureString2 != null && secureString != null)
				{
					break;
				}
			}
			IntPtr ptr = (IntPtr)0;
			if (secureString != null)
			{
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString);
					username = Marshal.PtrToStringBSTR(ptr);
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
			}
			if (secureString2 != null)
			{
				try
				{
					ptr = Marshal.SecureStringToBSTR(secureString2);
					password = Marshal.PtrToStringBSTR(ptr);
					return;
				}
				finally
				{
					Marshal.FreeBSTR(ptr);
				}
			}
		}
		finally
		{
			((IDisposable)restrictedCredentials)?.Dispose();
		}
	}
}
