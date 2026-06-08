using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Utilities;

internal sealed class SecureStoreHelper
{
	internal sealed class TargetApplication : ITargetApplicationDefinition
	{
		public string ContactEmail { get; set; }

		public Uri CredentialManagementUrl { get; set; }

		public string FriendlyName { get; set; }

		public string Name { get; set; }

		public TargetApplicationType Type { get; set; }
	}

	internal sealed class TargetApplicationField : ITargetApplicationField
	{
		public SecureStoreCredentialType CredentialType { get; set; }

		public bool IsMasked { get; set; }

		public string Name { get; set; }
	}

	internal sealed class SecureStoreCredential : ISecureStoreCredential, IDisposable
	{
		public SecureString Credential { get; set; }

		public SecureStoreCredentialType CredentialType { get; set; }

		public void Dispose()
		{
			if (Credential != null)
			{
				Credential.Dispose();
			}
		}
	}

	private const string c_ssoAssemblyName = "Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private const string c_ssoServiceProxyType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceProxy";

	private const string c_ssoServiceApplicationProxyType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceApplicationProxy";

	private const string c_ssoSecureStoreProviderType = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider";

	private const string c_ssoTargetApplicationType = "Microsoft.Office.SecureStoreService.Server.TargetApplication";

	private const string c_ssoTargetApplicationClaimsType = "Microsoft.Office.SecureStoreService.Server.TargetApplicationClaims";

	private const string c_ssoTargetApplicationFieldType = "Microsoft.Office.SecureStoreService.Server.TargetApplicationField";

	private const string c_ssoSecureStoreServiceClaimType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim";

	private const string c_ssoSecureStoreCredentialType = "Microsoft.Office.SecureStoreService.Server.SecureStoreCredential";

	private static Assembly s_ssoAssembly;

	private static object s_ssoSecureStoreProvider;

	private object m_secureStore;

	private SPServiceContext m_serviceContext;

	private static Assembly SsoAssembly
	{
		get
		{
			if (s_ssoAssembly == null)
			{
				s_ssoAssembly = Assembly.Load("Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			}
			return s_ssoAssembly;
		}
	}

	private static object SecureStoreProvider
	{
		get
		{
			if (s_ssoSecureStoreProvider == null)
			{
				Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreProvider");
				s_ssoSecureStoreProvider = Activator.CreateInstance(type);
			}
			return s_ssoSecureStoreProvider;
		}
	}

	private object SecureStore
	{
		get
		{
			if (m_secureStore == null)
			{
				Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceProxy");
				object target = Activator.CreateInstance(type);
				m_secureStore = type.InvokeMember("GetSecureStore", BindingFlags.InvokeMethod, null, target, new object[1] { m_serviceContext }, CultureInfo.InvariantCulture);
			}
			return m_secureStore;
		}
	}

	internal static Type SecureStoreServiceApplicationProxyType => SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceApplicationProxy");

	internal SecureStoreHelper(SPServiceContext serviceContext)
	{
		m_serviceContext = serviceContext;
	}

	internal SecureStoreHelper(SPSite siteContext)
	{
		m_serviceContext = SPServiceContext.GetContext(siteContext);
	}

	internal ITargetApplicationDefinition GetTargetApplication(string targetApplicationId)
	{
		object obj = ExecuteSecureStoreMethod("GetApplication", new object[1] { targetApplicationId });
		return (ITargetApplicationDefinition)((obj is ITargetApplicationDefinition) ? obj : null);
	}

	internal void EnsureTargetApplication(ITargetApplicationDefinition targetApplication, IList<ITargetApplicationField> targetApplicationFields, IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim, out bool created)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (addSystemClaim && adminClaims != null && adminClaims.Count > 0)
		{
			throw new InvalidOperationException();
		}
		bool flag = true;
		try
		{
			GetTargetApplication(targetApplication.Name);
			flag = false;
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
			flag = true;
		}
		if (flag)
		{
			Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplication");
			object obj = Activator.CreateInstance(type, targetApplication.Name, targetApplication.FriendlyName, targetApplication.ContactEmail, 5, targetApplication.Type, targetApplication.CredentialManagementUrl);
			object targetApplicationFields2 = GetTargetApplicationFields(targetApplicationFields);
			object targetApplicationClaims = GetTargetApplicationClaims(adminClaims, groupClaims, addSystemClaim);
			ExecuteSecureStoreMethod("CreateApplication", new object[3] { obj, targetApplicationFields2, targetApplicationClaims });
		}
		created = flag;
	}

	internal IList<ITargetApplicationField> GetTargetApplicationFields(string targetApplicationId)
	{
		object obj = null;
		obj = ExecuteSecureStoreMethod("GetApplicationFields", new object[1] { targetApplicationId });
		return obj as IList<ITargetApplicationField>;
	}

	internal void GetTargetApplicationClaims(string targetApplicationId, out IList<SPClaim> adminClaims, out IList<SPClaim> groupClaims, out bool hasSystemClaim)
	{
		object obj = null;
		adminClaims = new List<SPClaim>();
		groupClaims = new List<SPClaim>();
		hasSystemClaim = false;
		obj = ExecuteSecureStoreMethod("GetApplicationClaims", new object[1] { targetApplicationId });
		IEnumerable enumerable = (IEnumerable)GetProperty(obj, "AdministratorClaims");
		IEnumerable enumerable2 = (IEnumerable)GetProperty(obj, "GroupClaims");
		foreach (object item in enumerable)
		{
			if (IsSystemClaim(item))
			{
				hasSystemClaim = true;
			}
			else
			{
				adminClaims.Add(ConvertSecureStoreServiceClaimToSPClaim(item));
			}
		}
		foreach (object item2 in enumerable2)
		{
			if (!IsSystemClaim(item2))
			{
				groupClaims.Add(ConvertSecureStoreServiceClaimToSPClaim(item2));
			}
		}
	}

	internal SecureStoreCredentialCollection GetCredentials(string targetApplicationId)
	{
		object obj = null;
		obj = ExecuteSecureStoreMethod("GetCredentials", new object[1] { targetApplicationId });
		return (SecureStoreCredentialCollection)((obj is SecureStoreCredentialCollection) ? obj : null);
	}

	internal SecureStoreCredentialCollection GetRestrictedCredentials(string targetApplicationId)
	{
		object obj = null;
		obj = ExecuteSecureStoreMethod("GetRestrictedCredentials", new object[1] { targetApplicationId });
		return (SecureStoreCredentialCollection)((obj is SecureStoreCredentialCollection) ? obj : null);
	}

	internal void SetGroupCredentials(string targetApplicationId, IList<ISecureStoreCredential> credentials)
	{
		SecureStoreCredentialCollection targetApplicationCredentials = GetTargetApplicationCredentials(credentials);
		try
		{
			ExecuteSecureStoreMethod("SetGroupCredentials", new object[2] { targetApplicationId, targetApplicationCredentials });
		}
		finally
		{
			((IDisposable)targetApplicationCredentials)?.Dispose();
		}
	}

	internal void DeleteTargetApplication(string targetApplicationId)
	{
		try
		{
			ExecuteSecureStoreMethod("DeleteApplication", new object[1] { targetApplicationId });
		}
		catch (SecureStoreTargetApplicationNotFoundException)
		{
		}
	}

	internal void UpdateTargetApplicationClaims(string targetApplicationId, IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim)
	{
		if (addSystemClaim && adminClaims != null && adminClaims.Count > 0)
		{
			throw new InvalidOperationException();
		}
		ITargetApplicationDefinition targetApplication = GetTargetApplication(targetApplicationId);
		IList<ITargetApplicationField> targetApplicationFields = GetTargetApplicationFields(targetApplicationId);
		object targetApplicationClaims = GetTargetApplicationClaims(adminClaims, groupClaims, addSystemClaim);
		ExecuteSecureStoreMethod("UpdateApplication", new object[3] { targetApplication, targetApplicationFields, targetApplicationClaims });
	}

	internal static ISecureStoreProvider GetSecureStoreProvider()
	{
		object secureStoreProvider = SecureStoreProvider;
		return (ISecureStoreProvider)((secureStoreProvider is ISecureStoreProvider) ? secureStoreProvider : null);
	}

	internal static IConnectionSettingsProvider GetConnectionSettingsProvider()
	{
		object secureStoreProvider = SecureStoreProvider;
		return (IConnectionSettingsProvider)((secureStoreProvider is IConnectionSettingsProvider) ? secureStoreProvider : null);
	}

	private object ExecuteSecureStoreMethod(string methodName, object[] args)
	{
		object result = null;
		try
		{
			SecurityContext.RunAsProcess(delegate
			{
				result = SecureStore.GetType().InvokeMember(methodName, BindingFlags.InvokeMethod, null, SecureStore, args, CultureInfo.InvariantCulture);
			});
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null)
			{
				throw ex.InnerException;
			}
			throw;
		}
		return result;
	}

	private static object GetProperty(object obj, string propName)
	{
		object obj2 = null;
		try
		{
			return obj.GetType().InvokeMember(propName, BindingFlags.GetProperty, null, obj, null);
		}
		catch (TargetInvocationException ex)
		{
			if (ex.InnerException != null)
			{
				throw ex.InnerException;
			}
			throw;
		}
	}

	private static object GetTargetApplicationFields(IList<ITargetApplicationField> targetApplicationFields)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplicationField");
		Type type2 = typeof(List<>).MakeGenericType(type);
		object obj = Activator.CreateInstance(type2);
		foreach (ITargetApplicationField targetApplicationField in targetApplicationFields)
		{
			object obj2 = Activator.CreateInstance(type, targetApplicationField.Name, targetApplicationField.IsMasked, targetApplicationField.CredentialType);
			type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[1] { obj2 }, CultureInfo.InvariantCulture);
		}
		return obj;
	}

	private static object GetTargetApplicationClaims(IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim)
	{
		Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
		Type type2 = typeof(List<>).MakeGenericType(type);
		object obj = Activator.CreateInstance(type2);
		object obj2 = Activator.CreateInstance(type2);
		if (addSystemClaim)
		{
			object systemClaim = GetSystemClaim();
			type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[1] { systemClaim }, CultureInfo.InvariantCulture);
			type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj2, new object[1] { systemClaim }, CultureInfo.InvariantCulture);
		}
		else
		{
			foreach (SPClaim adminClaim in adminClaims)
			{
				object obj3 = Activator.CreateInstance(type, adminClaim);
				type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[1] { obj3 }, CultureInfo.InvariantCulture);
			}
		}
		foreach (SPClaim groupClaim in groupClaims)
		{
			object obj4 = Activator.CreateInstance(type, groupClaim);
			type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj2, new object[1] { obj4 }, CultureInfo.InvariantCulture);
		}
		Type type3 = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplicationClaims");
		return Activator.CreateInstance(type3, obj, obj2, null);
	}

	private static SecureStoreCredentialCollection GetTargetApplicationCredentials(IList<ISecureStoreCredential> credentials)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreCredential");
		List<ISecureStoreCredential> list = new List<ISecureStoreCredential>(credentials.Count);
		foreach (ISecureStoreCredential credential in credentials)
		{
			object obj = Activator.CreateInstance(type, credential.Credential, credential.CredentialType);
			list.Add((ISecureStoreCredential)((obj is ISecureStoreCredential) ? obj : null));
		}
		return new SecureStoreCredentialCollection((IList<ISecureStoreCredential>)list);
	}

	private static SPClaim ConvertSecureStoreServiceClaimToSPClaim(object secureStoreServiceClaim)
	{
		string type = (string)GetProperty(secureStoreServiceClaim, "ClaimType");
		string value = (string)GetProperty(secureStoreServiceClaim, "ClaimValue");
		string originalIssuer = (string)GetProperty(secureStoreServiceClaim, "ClaimIssuer");
		return new SPClaim(type, value, SPClaimValueTypes.String, originalIssuer);
	}

	private static object GetSystemClaim()
	{
		Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
		return type.InvokeMember("SystemClaim", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty, null, null, null);
	}

	private static bool IsSystemClaim(object claim)
	{
		Type type = SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
		return (bool)type.InvokeMember("IsSystemClaim", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[1] { claim });
	}
}
