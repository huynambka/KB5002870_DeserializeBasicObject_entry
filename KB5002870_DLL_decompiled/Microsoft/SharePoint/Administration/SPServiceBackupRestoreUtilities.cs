using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPServiceBackupRestoreUtilities
{
	internal const string ApplicationPoolNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName";

	internal const string DefaultEndpointIdKey = "Microsoft.SharePoint.Administration.SPIisWebServiceEndpoint.DefaultEndPointIdKey";

	internal const string DefaultEndpointNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey";

	internal const string FarmIdentifierClaimKey = "Microsoft.SharePoint.Administration.FarmIdentifierClaim";

	internal const string LoadBalancerFieldKey = "Microsoft.SharePoint.Administration.SPServiceLoadBalancer";

	internal const string ObjectParentKey = "Microsoft.SharePoint.Administration.ServiceObjectParent";

	internal const string PersistedFieldNameKey = "Microsoft.SharePoint.Administration.PersistedFieldName";

	internal const string ReplacementApplicationPoolNameKey = "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolReplacementName";

	internal const string ServiceEndpointUriKey = "Microsoft.SharePoint.Administration.ServiceEndpointUriKey";

	private const BindingFlags BindFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	internal static void StoreObjectParentInformation(SPBackupInformation info, SPPersistedObject obj)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == obj)
		{
			throw new ArgumentNullException("obj");
		}
		info.SetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent", obj.GetType().FullName);
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeStored", obj.GetType().FullName));
	}

	internal static SPService RetrieveApplicationParent(SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPService sPService = null;
		string parameter = info.GetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent");
		if (!string.IsNullOrEmpty(parameter))
		{
			foreach (SPService service in SPFarm.LocalOrThrow.Services)
			{
				if (string.Equals(parameter, service.GetType().FullName, StringComparison.OrdinalIgnoreCase))
				{
					sPService = service;
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeFound", sPService.GetType().FullName));
					break;
				}
			}
		}
		return sPService;
	}

	internal static SPServiceProxy RetrieveApplicationProxyParent(SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPServiceProxy sPServiceProxy = null;
		string parameter = info.GetParameter("Microsoft.SharePoint.Administration.ServiceObjectParent");
		if (!string.IsNullOrEmpty(parameter))
		{
			foreach (SPServiceProxy serviceProxy in SPFarm.LocalOrThrow.ServiceProxies)
			{
				if (string.Equals(parameter, serviceProxy.GetType().FullName, StringComparison.OrdinalIgnoreCase))
				{
					sPServiceProxy = serviceProxy;
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRObjectParentTypeFound", sPServiceProxy.GetType().FullName));
					break;
				}
			}
		}
		return sPServiceProxy;
	}

	internal static void StoreApplicationPoolInformation(SPBackupInformation info, SPIisWebServiceApplicationPool applicationPool)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == applicationPool)
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRNoApplicationPool"));
			return;
		}
		info.SetParameter("ApplicationPoolId", applicationPool.Name);
		info.SetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName", applicationPool.Name);
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRStoredApplicationPoolName", applicationPool.Name));
		SecurityIdentifier securityIdentifier = applicationPool.ProcessAccount.SecurityIdentifier;
		NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
		info.SetParameter("SPUserName", nTAccount.ToString());
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRProcessAccountUserNameStored", nTAccount.ToString()));
	}

	internal static SPIisWebServiceApplicationPool RetrieveOrCreateApplicationPool(SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		string parameter = info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolName");
		if (parameter == null)
		{
			info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRNoApplicationPoolToRestore"));
			return null;
		}
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRetrievedApplicationPoolName", parameter));
		SPIisWebServiceApplicationPool sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.LocalOrThrow, parameter);
		SPProcessAccount sPProcessAccount = null;
		SecurityIdentifier securityIdentifier = null;
		string text = null;
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPUserName");
		if (parameterObject != null)
		{
			text = ((!parameterObject.HasInputValue) ? parameterObject.Value : parameterObject.InputValue);
		}
		if (!string.IsNullOrEmpty(text))
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRLookupProcessAccount", text));
			NTAccount nTAccount = new NTAccount(text);
			securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
			sPProcessAccount = SPProcessAccount.LookupManagedAccount(securityIdentifier);
		}
		if (null == sPIisWebServiceApplicationPool)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRApplicationPoolDoesNotExist"));
			if (sPProcessAccount != null)
			{
				sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, parameter, sPProcessAccount);
				sPIisWebServiceApplicationPool.Update();
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", parameter));
			}
			else
			{
				if (!(null != securityIdentifier))
				{
					throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", parameter));
				}
				SecureString secureString = null;
				SPBackupRestoreParameter parameterObject2 = info.GetParameterObject("SPNewPassword");
				if (parameterObject2 != null)
				{
					secureString = ((!parameterObject2.HasInputValue) ? SPSecureString.FromString(parameterObject2.Value) : SPSecureString.FromString(parameterObject2.InputValue));
				}
				if (secureString == null)
				{
					throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", parameter));
				}
				sPProcessAccount = new SPProcessAccount(securityIdentifier, secureString);
				sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, parameter, sPProcessAccount);
				sPIisWebServiceApplicationPool.Update();
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", parameter));
			}
		}
		else if (sPProcessAccount == null || !sPProcessAccount.SecurityIdentifier.Equals(sPIisWebServiceApplicationPool.ProcessAccount.SecurityIdentifier))
		{
			sPIisWebServiceApplicationPool = null;
			string text2 = null;
			SPBackupRestoreParameter parameterObject3 = info.Parent.Information.GetParameterObject(GetReplacementApplicationPoolLookupKey(parameter));
			if (parameterObject3 != null)
			{
				text2 = parameterObject3.Value;
				if (text2 != null)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAttemptRetrieveReplacementApplicationPool", text2));
					sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.LocalOrThrow, text2);
				}
			}
			if (null == sPIisWebServiceApplicationPool)
			{
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRReplacementApplicationPoolMustBeCreated"));
				text2 = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
				{
					parameter,
					Guid.NewGuid().ToString("N")
				});
				if (null == securityIdentifier)
				{
					throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", parameter));
				}
				SecureString secureString2 = null;
				SPBackupRestoreParameter parameterObject4 = info.GetParameterObject("SPNewPassword");
				if (parameterObject4 != null)
				{
					secureString2 = ((!parameterObject4.HasInputValue) ? SPSecureString.FromString(parameterObject4.Value) : SPSecureString.FromString(parameterObject4.InputValue));
				}
				if (secureString2 == null)
				{
					throw new SPException(SPResource.GetString("SSVCBRUnableToCreateApplicationPoolNoProcessAccount", parameter));
				}
				sPProcessAccount = new SPProcessAccount(securityIdentifier, secureString2);
				sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.LocalOrThrow, text2, sPProcessAccount);
				sPIisWebServiceApplicationPool.Update();
				info.Parent.Information.SetParameter(GetReplacementApplicationPoolLookupKey(parameter), text2);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedApplicationPool", text2));
			}
		}
		else
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRFoundUsableApplicationPool"));
		}
		return sPIisWebServiceApplicationPool;
	}

	private static string GetReplacementApplicationPoolLookupKey(string applicationPoolName)
	{
		if (applicationPoolName == null)
		{
			throw new ArgumentNullException();
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { "Microsoft.SharePoint.Administration.SPIisWebServiceApplicationPoolReplacementName", applicationPoolName });
	}

	internal static void StoreDefaultEndpointName(SPBackupInformation info, SPIisWebServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		SPIisWebServiceEndpoint defaultEndpoint = application.DefaultEndpoint;
		if (null != defaultEndpoint)
		{
			info.SetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey", defaultEndpoint.Name);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRStoredDefaultEndpointName", defaultEndpoint.Name));
		}
	}

	internal static string RetrieveDefaultEndpointName(SPBackupRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceApplication.DefaultEndpointNameKey");
	}

	internal static bool ShouldSuppressEventsForRestore()
	{
		bool result = false;
		SPRestoreContext current = SPRestoreContext.Current;
		if (current != null)
		{
			result = current.IsRunning;
		}
		return result;
	}

	internal static void RenameApplication(SPRestoreInformation info, SPService service)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == service)
		{
			throw new ArgumentNullException("service");
		}
		Guid id = info.Self.IBackupRestore.Id;
		info.Rename();
		info.Self.IBackupRestore.Id = id;
		string name = info.Self.IBackupRestore.Name;
		foreach (SPServiceApplication application in service.Applications)
		{
			if (string.Equals(application.Name, name, StringComparison.Ordinal))
			{
				throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite"));
			}
		}
		SPPersistedObject sPPersistedObject = service.Farm.GetObject(id);
		if (null != sPPersistedObject)
		{
			throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite"));
		}
	}

	internal static void RenameApplicationProxy(SPRestoreInformation info, SPServiceProxy proxy)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == proxy)
		{
			throw new ArgumentNullException("proxy");
		}
		Guid id = info.Self.IBackupRestore.Id;
		info.Rename();
		info.Self.IBackupRestore.Id = id;
		string name = info.Self.IBackupRestore.Name;
		foreach (SPServiceApplicationProxy applicationProxy in proxy.ApplicationProxies)
		{
			if (string.Equals(applicationProxy.Name, name, StringComparison.Ordinal))
			{
				throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite"));
			}
		}
		SPPersistedObject sPPersistedObject = proxy.Farm.GetObject(id);
		if (null != sPPersistedObject)
		{
			throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite"));
		}
	}

	internal static void AddEndpointsToBackupTree(SPBackupRestoreObject parent, SPIisWebServiceApplication application)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		foreach (SPIisWebServiceEndpoint endpoint in application.Endpoints)
		{
			IBackupRestore backupRestore = endpoint;
			if (backupRestore != null)
			{
				backupRestore.AddBackupObjects(parent);
				parent.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddedServiceEndpointToBackupTree", endpoint.ToString()));
			}
		}
	}

	internal static void AddDatabasesToBackupTree(SPBackupRestoreObject parent, SPServiceApplication application)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		Dictionary<FieldInfo, SPDatabase> databases = GetDatabases(parent.Information, application);
		foreach (KeyValuePair<FieldInfo, SPDatabase> item in databases)
		{
			Attribute customAttribute = Attribute.GetCustomAttribute(item.Key, typeof(PersistedAttribute), inherit: true);
			if (!(customAttribute is PersistedAttribute { MergeType: not PersistedAttributeMergeType.NonMerge }))
			{
				continue;
			}
			IBackupRestore value = item.Value;
			if (value == null)
			{
				continue;
			}
			value.AddBackupObjects(parent);
			parent.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddedDatabaseToBackupTree", item.Value.ToString()));
			SPBackupRestoreObject sPBackupRestoreObject = parent.FindObject(value.Id);
			if (sPBackupRestoreObject != null)
			{
				sPBackupRestoreObject.IBackupRestore.CanSelectForBackup = false;
				sPBackupRestoreObject.IBackupRestore.CanSelectForRestore = false;
				SPBackupRestoreInformation information = sPBackupRestoreObject.Information;
				bool isReadOnly = information.IsReadOnly;
				try
				{
					information.IsReadOnly = false;
					information.SetParameter("Microsoft.SharePoint.Administration.PersistedFieldName", item.Key.Name);
					information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRUpdatedMetadataForDatabase", item.Value.ToString()));
				}
				finally
				{
					information.IsReadOnly = isReadOnly;
				}
			}
		}
	}

	private static Dictionary<FieldInfo, SPDatabase> GetDatabases(SPBackupRestoreInformation info, SPServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		Dictionary<FieldInfo, SPDatabase> dictionary = new Dictionary<FieldInfo, SPDatabase>();
		Type type = application.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		List<FieldInfo> list = new List<FieldInfo>();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (typeof(SPDatabase) == fieldInfo.FieldType || fieldInfo.FieldType.IsSubclassOf(typeof(SPDatabase)))
			{
				list.Add(fieldInfo);
			}
		}
		foreach (FieldInfo item in list)
		{
			SPDatabase sPDatabase = item.GetValue(application) as SPDatabase;
			if (null != sPDatabase)
			{
				dictionary.Add(item, sPDatabase);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDatabaseEligibleForBackupRestore", sPDatabase.ToString()));
			}
		}
		return dictionary;
	}

	internal static void AttachDatabases(SPRestoreInformation info, SPServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		foreach (SPBackupRestoreObject child in info.Children)
		{
			SPDatabase sPDatabase = child.IBackupRestore as SPDatabase;
			if (!(null != sPDatabase))
			{
				continue;
			}
			string parameter = child.Information.GetParameter("Microsoft.SharePoint.Administration.PersistedFieldName");
			if (parameter != null)
			{
				Type type = application.GetType();
				FieldInfo field = type.GetField(parameter, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (null != field)
				{
					field.SetValue(application, sPDatabase);
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAttachedDatabaseOnRestore", sPDatabase.ToString(), field.Name));
				}
			}
			else
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SSVCBRUnableToFindMatchingDatabaseAttachField", sPDatabase.ToString()));
			}
		}
	}

	internal static Uri RetrieveServiceEndpointUri(SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		Uri uri = null;
		string text = null;
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("Microsoft.SharePoint.Administration.ServiceEndpointUriKey");
		if (parameterObject != null)
		{
			text = ((!parameterObject.HasInputValue) ? parameterObject.Value : parameterObject.InputValue);
		}
		if (!string.IsNullOrEmpty(text))
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRetrievedServiceEndpointUri", text));
			try
			{
				return new Uri(text);
			}
			catch (UriFormatException)
			{
				throw new SPException(SPResource.GetString("SSVCBRInvalidServiceEndpointUri"));
			}
		}
		throw new SPException(SPResource.GetString("SSVCBRUnableToGetServiceEndpointUri"));
	}

	internal static void AttachServiceEndpoints(SPRestoreInformation info, SPIisWebServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		Guid guid = Guid.Empty;
		string parameter = info.GetParameter("Microsoft.SharePoint.Administration.SPIisWebServiceEndpoint.DefaultEndPointIdKey");
		if (SPUtility.IsGuid(parameter))
		{
			guid = new Guid(parameter);
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointIdFound", guid.ToString()));
		}
		else
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointIdNotFound"));
		}
		foreach (SPBackupRestoreObject child in info.Children)
		{
			SPIisWebServiceEndpoint sPIisWebServiceEndpoint = child.IBackupRestore as SPIisWebServiceEndpoint;
			if (null != sPIisWebServiceEndpoint && child.Information is SPRestoreInformation sPRestoreInformation)
			{
				sPRestoreInformation.ChangePersistedObjectParentId(application.Id);
				sPIisWebServiceEndpoint.Update(ensure: true);
				info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRReparentedEndpoint", sPIisWebServiceEndpoint.Id));
				if (guid == sPIisWebServiceEndpoint.Id)
				{
					application.DefaultEndpoint = sPIisWebServiceEndpoint;
					application.Update();
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRDefaultEndpointSet"));
				}
			}
		}
	}

	internal static void RestoreAdministrationAcl(SPBackupRestoreInformation info, SPIisWebServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		SPCentralAdministrationSecurity administrationAccessControl = application.GetAdministrationAccessControl();
		SPCentralAdministrationAcl sPCentralAdministrationAcl = (SPCentralAdministrationAcl)administrationAccessControl.ToAcl();
		sPCentralAdministrationAcl.OnUpdate();
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRRestoredAdministrationAcl"));
	}

	internal static void RestorePermissionsAcl(SPBackupRestoreInformation info, SPIisWebServiceApplication application)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == application)
		{
			throw new ArgumentNullException("application");
		}
		SPIisWebServiceApplicationSecurity accessControl = application.GetAccessControl();
		string parameter = info.GetParameter("Microsoft.SharePoint.Administration.FarmIdentifierClaim");
		SPAclAccessRule<SPIisWebServiceApplicationRights> sPAclAccessRule = null;
		foreach (SPAclAccessRule<SPIisWebServiceApplicationRights> accessRule in accessControl.GetAccessRules())
		{
			if (string.Equals(parameter, accessRule.PrincipalName, StringComparison.OrdinalIgnoreCase))
			{
				sPAclAccessRule = accessRule;
				break;
			}
		}
		if (sPAclAccessRule != null)
		{
			SPIisWebServiceApplicationRights allowedRights = sPAclAccessRule.AllowedRights;
			accessControl.RemoveAccessRule(sPAclAccessRule);
			SPClaim claim = SPSystemClaimProvider.CreateFarmClaim(application.Farm.Id);
			SPAclAccessRule<SPIisWebServiceApplicationRights> rule = new SPAclAccessRule<SPIisWebServiceApplicationRights>(claim, allowedRights);
			accessControl.AddAccessRule(rule);
			application.SetAccessControl(accessControl);
		}
	}

	internal static void StoreFarmIdentifierClaim(SPBackupInformation info, SPFarm farm)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == farm)
		{
			throw new ArgumentNullException("farm");
		}
		SPClaim claim = SPSystemClaimProvider.CreateFarmClaim(farm.Id);
		string value = SPClaimEncodingManager.EncodeClaim(claim);
		info.SetParameter("Microsoft.SharePoint.Administration.FarmIdentifierClaim", value);
	}

	internal static Uri RefreshServiceEndpointUri(SPRestoreInformation info, SPIisWebServiceApplicationProxy applicationProxy)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		Uri uri = null;
		Uri serviceEndpointUri = applicationProxy.ServiceEndpointUri;
		if (null == serviceEndpointUri)
		{
			return serviceEndpointUri;
		}
		foreach (SPService service in applicationProxy.Farm.Services)
		{
			foreach (SPServiceApplication application in service.Applications)
			{
				SPIisWebServiceApplication sPIisWebServiceApplication = application as SPIisWebServiceApplication;
				if (null != sPIisWebServiceApplication && serviceEndpointUri.Equals(sPIisWebServiceApplication.Uri))
				{
					uri = sPIisWebServiceApplication.Uri;
					break;
				}
			}
			if (null != uri)
			{
				break;
			}
		}
		if (null == uri)
		{
			uri = serviceEndpointUri;
		}
		return uri;
	}

	internal static void BackupRoundRobinLoadBalancers(SPBackupInformation info, SPIisWebServiceApplicationProxy applicationProxy)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		Type type = applicationProxy.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (typeof(SPRoundRobinServiceLoadBalancer) == fieldInfo.FieldType || typeof(SPServiceLoadBalancer) == fieldInfo.FieldType)
			{
				Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), inherit: true);
				if (customAttribute is PersistedAttribute { MergeType: not PersistedAttributeMergeType.NonMerge } && fieldInfo.GetValue(applicationProxy) is SPRoundRobinServiceLoadBalancer)
				{
					info.SetParameter(GetLoadBalancerPropertyKey(fieldInfo.Name), true);
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRAddingRoundRobinLoadBalancerToBackup", fieldInfo.Name));
				}
			}
		}
	}

	internal static void CreateRoundRobinLoadBalancers(SPRestoreInformation info, SPIisWebServiceApplicationProxy applicationProxy)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (null == applicationProxy)
		{
			throw new ArgumentNullException("applicationProxy");
		}
		Type type = applicationProxy.GetType();
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (typeof(SPRoundRobinServiceLoadBalancer) == fieldInfo.FieldType || typeof(SPServiceLoadBalancer) == fieldInfo.FieldType)
			{
				Attribute customAttribute = Attribute.GetCustomAttribute(fieldInfo, typeof(PersistedAttribute), inherit: true);
				if (customAttribute is PersistedAttribute { MergeType: not PersistedAttributeMergeType.NonMerge } && info.GetParameterAsBool(GetLoadBalancerPropertyKey(fieldInfo.Name), defaultValue: false))
				{
					fieldInfo.SetValue(applicationProxy, new SPRoundRobinServiceLoadBalancer(applicationProxy.ServiceEndpointUri));
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SSVCBRCreatedRoundRobinLoadBalancerOnRestore", fieldInfo.Name));
				}
			}
		}
	}

	private static string GetLoadBalancerPropertyKey(string fieldName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { "Microsoft.SharePoint.Administration.SPServiceLoadBalancer", fieldName });
	}
}
