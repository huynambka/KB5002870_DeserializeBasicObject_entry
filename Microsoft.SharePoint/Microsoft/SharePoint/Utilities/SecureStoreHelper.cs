using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002186 RID: 8582
	internal sealed class SecureStoreHelper
	{
		// Token: 0x06015140 RID: 86336 RVA: 0x0081F73C File Offset: 0x0081D93C
		internal SecureStoreHelper(SPServiceContext serviceContext)
		{
			this.m_serviceContext = serviceContext;
		}

		// Token: 0x06015141 RID: 86337 RVA: 0x0081F74B File Offset: 0x0081D94B
		internal SecureStoreHelper(SPSite siteContext)
		{
			this.m_serviceContext = SPServiceContext.GetContext(siteContext);
		}

		// Token: 0x170064A0 RID: 25760
		// (get) Token: 0x06015142 RID: 86338 RVA: 0x0081F75F File Offset: 0x0081D95F
		private static Assembly SsoAssembly
		{
			get
			{
				if (SecureStoreHelper.s_ssoAssembly == null)
				{
					SecureStoreHelper.s_ssoAssembly = Assembly.Load("Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				}
				return SecureStoreHelper.s_ssoAssembly;
			}
		}

		// Token: 0x170064A1 RID: 25761
		// (get) Token: 0x06015143 RID: 86339 RVA: 0x0081F784 File Offset: 0x0081D984
		private static object SecureStoreProvider
		{
			get
			{
				if (SecureStoreHelper.s_ssoSecureStoreProvider == null)
				{
					Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreProvider");
					SecureStoreHelper.s_ssoSecureStoreProvider = Activator.CreateInstance(type);
				}
				return SecureStoreHelper.s_ssoSecureStoreProvider;
			}
		}

		// Token: 0x170064A2 RID: 25762
		// (get) Token: 0x06015144 RID: 86340 RVA: 0x0081F7B8 File Offset: 0x0081D9B8
		private object SecureStore
		{
			get
			{
				if (this.m_secureStore == null)
				{
					Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceProxy");
					object obj = Activator.CreateInstance(type);
					this.m_secureStore = type.InvokeMember("GetSecureStore", BindingFlags.InvokeMethod, null, obj, new object[] { this.m_serviceContext }, CultureInfo.InvariantCulture);
				}
				return this.m_secureStore;
			}
		}

		// Token: 0x170064A3 RID: 25763
		// (get) Token: 0x06015145 RID: 86341 RVA: 0x0081F818 File Offset: 0x0081DA18
		internal static Type SecureStoreServiceApplicationProxyType
		{
			get
			{
				return SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceApplicationProxy");
			}
		}

		// Token: 0x06015146 RID: 86342 RVA: 0x0081F82C File Offset: 0x0081DA2C
		internal ITargetApplicationDefinition GetTargetApplication(string targetApplicationId)
		{
			object obj = this.ExecuteSecureStoreMethod("GetApplication", new object[] { targetApplicationId });
			return obj as ITargetApplicationDefinition;
		}

		// Token: 0x06015147 RID: 86343 RVA: 0x0081F858 File Offset: 0x0081DA58
		internal void EnsureTargetApplication(ITargetApplicationDefinition targetApplication, IList<ITargetApplicationField> targetApplicationFields, IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim, out bool created)
		{
			if (addSystemClaim && adminClaims != null && adminClaims.Count > 0)
			{
				throw new InvalidOperationException();
			}
			bool flag = true;
			try
			{
				this.GetTargetApplication(targetApplication.Name);
				flag = false;
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
				flag = true;
			}
			if (flag)
			{
				Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplication");
				object obj = Activator.CreateInstance(type, new object[] { targetApplication.Name, targetApplication.FriendlyName, targetApplication.ContactEmail, 5, targetApplication.Type, targetApplication.CredentialManagementUrl });
				object targetApplicationFields2 = SecureStoreHelper.GetTargetApplicationFields(targetApplicationFields);
				object targetApplicationClaims = SecureStoreHelper.GetTargetApplicationClaims(adminClaims, groupClaims, addSystemClaim);
				this.ExecuteSecureStoreMethod("CreateApplication", new object[] { obj, targetApplicationFields2, targetApplicationClaims });
			}
			created = flag;
		}

		// Token: 0x06015148 RID: 86344 RVA: 0x0081F948 File Offset: 0x0081DB48
		internal IList<ITargetApplicationField> GetTargetApplicationFields(string targetApplicationId)
		{
			object obj = this.ExecuteSecureStoreMethod("GetApplicationFields", new object[] { targetApplicationId });
			return obj as IList<ITargetApplicationField>;
		}

		// Token: 0x06015149 RID: 86345 RVA: 0x0081F978 File Offset: 0x0081DB78
		internal void GetTargetApplicationClaims(string targetApplicationId, out IList<SPClaim> adminClaims, out IList<SPClaim> groupClaims, out bool hasSystemClaim)
		{
			adminClaims = new List<SPClaim>();
			groupClaims = new List<SPClaim>();
			hasSystemClaim = false;
			object obj = this.ExecuteSecureStoreMethod("GetApplicationClaims", new object[] { targetApplicationId });
			IEnumerable enumerable = (IEnumerable)SecureStoreHelper.GetProperty(obj, "AdministratorClaims");
			IEnumerable enumerable2 = (IEnumerable)SecureStoreHelper.GetProperty(obj, "GroupClaims");
			foreach (object obj2 in enumerable)
			{
				if (SecureStoreHelper.IsSystemClaim(obj2))
				{
					hasSystemClaim = true;
				}
				else
				{
					adminClaims.Add(SecureStoreHelper.ConvertSecureStoreServiceClaimToSPClaim(obj2));
				}
			}
			foreach (object obj3 in enumerable2)
			{
				if (!SecureStoreHelper.IsSystemClaim(obj3))
				{
					groupClaims.Add(SecureStoreHelper.ConvertSecureStoreServiceClaimToSPClaim(obj3));
				}
			}
		}

		// Token: 0x0601514A RID: 86346 RVA: 0x0081FA8C File Offset: 0x0081DC8C
		internal SecureStoreCredentialCollection GetCredentials(string targetApplicationId)
		{
			object obj = this.ExecuteSecureStoreMethod("GetCredentials", new object[] { targetApplicationId });
			return obj as SecureStoreCredentialCollection;
		}

		// Token: 0x0601514B RID: 86347 RVA: 0x0081FABC File Offset: 0x0081DCBC
		internal SecureStoreCredentialCollection GetRestrictedCredentials(string targetApplicationId)
		{
			object obj = this.ExecuteSecureStoreMethod("GetRestrictedCredentials", new object[] { targetApplicationId });
			return obj as SecureStoreCredentialCollection;
		}

		// Token: 0x0601514C RID: 86348 RVA: 0x0081FAEC File Offset: 0x0081DCEC
		internal void SetGroupCredentials(string targetApplicationId, IList<ISecureStoreCredential> credentials)
		{
			using (SecureStoreCredentialCollection targetApplicationCredentials = SecureStoreHelper.GetTargetApplicationCredentials(credentials))
			{
				this.ExecuteSecureStoreMethod("SetGroupCredentials", new object[] { targetApplicationId, targetApplicationCredentials });
			}
		}

		// Token: 0x0601514D RID: 86349 RVA: 0x0081FB38 File Offset: 0x0081DD38
		internal void DeleteTargetApplication(string targetApplicationId)
		{
			try
			{
				this.ExecuteSecureStoreMethod("DeleteApplication", new object[] { targetApplicationId });
			}
			catch (SecureStoreTargetApplicationNotFoundException)
			{
			}
		}

		// Token: 0x0601514E RID: 86350 RVA: 0x0081FB74 File Offset: 0x0081DD74
		internal void UpdateTargetApplicationClaims(string targetApplicationId, IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim)
		{
			if (addSystemClaim && adminClaims != null && adminClaims.Count > 0)
			{
				throw new InvalidOperationException();
			}
			ITargetApplicationDefinition targetApplication = this.GetTargetApplication(targetApplicationId);
			IList<ITargetApplicationField> targetApplicationFields = this.GetTargetApplicationFields(targetApplicationId);
			object targetApplicationClaims = SecureStoreHelper.GetTargetApplicationClaims(adminClaims, groupClaims, addSystemClaim);
			this.ExecuteSecureStoreMethod("UpdateApplication", new object[] { targetApplication, targetApplicationFields, targetApplicationClaims });
		}

		// Token: 0x0601514F RID: 86351 RVA: 0x0081FBD1 File Offset: 0x0081DDD1
		internal static ISecureStoreProvider GetSecureStoreProvider()
		{
			return SecureStoreHelper.SecureStoreProvider as ISecureStoreProvider;
		}

		// Token: 0x06015150 RID: 86352 RVA: 0x0081FBDD File Offset: 0x0081DDDD
		internal static IConnectionSettingsProvider GetConnectionSettingsProvider()
		{
			return SecureStoreHelper.SecureStoreProvider as IConnectionSettingsProvider;
		}

		// Token: 0x06015151 RID: 86353 RVA: 0x0081FC30 File Offset: 0x0081DE30
		private object ExecuteSecureStoreMethod(string methodName, object[] args)
		{
			object result = null;
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					result = this.SecureStore.GetType().InvokeMember(methodName, BindingFlags.InvokeMethod, null, this.SecureStore, args, CultureInfo.InvariantCulture);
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

		// Token: 0x06015152 RID: 86354 RVA: 0x0081FCA4 File Offset: 0x0081DEA4
		private static object GetProperty(object obj, string propName)
		{
			object obj2 = null;
			try
			{
				obj2 = obj.GetType().InvokeMember(propName, BindingFlags.GetProperty, null, obj, null);
			}
			catch (TargetInvocationException ex)
			{
				if (ex.InnerException != null)
				{
					throw ex.InnerException;
				}
				throw;
			}
			return obj2;
		}

		// Token: 0x06015153 RID: 86355 RVA: 0x0081FCF0 File Offset: 0x0081DEF0
		private static object GetTargetApplicationFields(IList<ITargetApplicationField> targetApplicationFields)
		{
			Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplicationField");
			Type type2 = typeof(List<>).MakeGenericType(new Type[] { type });
			object obj = Activator.CreateInstance(type2);
			foreach (ITargetApplicationField targetApplicationField in targetApplicationFields)
			{
				object obj2 = Activator.CreateInstance(type, new object[] { targetApplicationField.Name, targetApplicationField.IsMasked, targetApplicationField.CredentialType });
				type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[] { obj2 }, CultureInfo.InvariantCulture);
			}
			return obj;
		}

		// Token: 0x06015154 RID: 86356 RVA: 0x0081FDD0 File Offset: 0x0081DFD0
		private static object GetTargetApplicationClaims(IList<SPClaim> adminClaims, IList<SPClaim> groupClaims, bool addSystemClaim)
		{
			Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
			Type type2 = typeof(List<>).MakeGenericType(new Type[] { type });
			object obj = Activator.CreateInstance(type2);
			object obj2 = Activator.CreateInstance(type2);
			if (addSystemClaim)
			{
				object systemClaim = SecureStoreHelper.GetSystemClaim();
				type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[] { systemClaim }, CultureInfo.InvariantCulture);
				type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj2, new object[] { systemClaim }, CultureInfo.InvariantCulture);
			}
			else
			{
				foreach (SPClaim spclaim in adminClaims)
				{
					object obj3 = Activator.CreateInstance(type, new object[] { spclaim });
					type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj, new object[] { obj3 }, CultureInfo.InvariantCulture);
				}
			}
			foreach (SPClaim spclaim2 in groupClaims)
			{
				object obj4 = Activator.CreateInstance(type, new object[] { spclaim2 });
				type2.InvokeMember("Add", BindingFlags.InvokeMethod, null, obj2, new object[] { obj4 }, CultureInfo.InvariantCulture);
			}
			Type type3 = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.TargetApplicationClaims");
			Type type4 = type3;
			object[] array = new object[3];
			array[0] = obj;
			array[1] = obj2;
			return Activator.CreateInstance(type4, array);
		}

		// Token: 0x06015155 RID: 86357 RVA: 0x0081FF98 File Offset: 0x0081E198
		private static SecureStoreCredentialCollection GetTargetApplicationCredentials(IList<ISecureStoreCredential> credentials)
		{
			Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreCredential");
			List<ISecureStoreCredential> list = new List<ISecureStoreCredential>(credentials.Count);
			foreach (ISecureStoreCredential secureStoreCredential in credentials)
			{
				object obj = Activator.CreateInstance(type, new object[] { secureStoreCredential.Credential, secureStoreCredential.CredentialType });
				list.Add(obj as ISecureStoreCredential);
			}
			return new SecureStoreCredentialCollection(list);
		}

		// Token: 0x06015156 RID: 86358 RVA: 0x00820038 File Offset: 0x0081E238
		private static SPClaim ConvertSecureStoreServiceClaimToSPClaim(object secureStoreServiceClaim)
		{
			string text = (string)SecureStoreHelper.GetProperty(secureStoreServiceClaim, "ClaimType");
			string text2 = (string)SecureStoreHelper.GetProperty(secureStoreServiceClaim, "ClaimValue");
			string text3 = (string)SecureStoreHelper.GetProperty(secureStoreServiceClaim, "ClaimIssuer");
			return new SPClaim(text, text2, SPClaimValueTypes.String, text3);
		}

		// Token: 0x06015157 RID: 86359 RVA: 0x00820088 File Offset: 0x0081E288
		private static object GetSystemClaim()
		{
			Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
			return type.InvokeMember("SystemClaim", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty, null, null, null);
		}

		// Token: 0x06015158 RID: 86360 RVA: 0x008200BC File Offset: 0x0081E2BC
		private static bool IsSystemClaim(object claim)
		{
			Type type = SecureStoreHelper.SsoAssembly.GetType("Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim");
			return (bool)type.InvokeMember("IsSystemClaim", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { claim });
		}

		// Token: 0x0400DB8C RID: 56204
		private const string c_ssoAssemblyName = "Microsoft.Office.SecureStoreService, Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

		// Token: 0x0400DB8D RID: 56205
		private const string c_ssoServiceProxyType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceProxy";

		// Token: 0x0400DB8E RID: 56206
		private const string c_ssoServiceApplicationProxyType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceApplicationProxy";

		// Token: 0x0400DB8F RID: 56207
		private const string c_ssoSecureStoreProviderType = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider";

		// Token: 0x0400DB90 RID: 56208
		private const string c_ssoTargetApplicationType = "Microsoft.Office.SecureStoreService.Server.TargetApplication";

		// Token: 0x0400DB91 RID: 56209
		private const string c_ssoTargetApplicationClaimsType = "Microsoft.Office.SecureStoreService.Server.TargetApplicationClaims";

		// Token: 0x0400DB92 RID: 56210
		private const string c_ssoTargetApplicationFieldType = "Microsoft.Office.SecureStoreService.Server.TargetApplicationField";

		// Token: 0x0400DB93 RID: 56211
		private const string c_ssoSecureStoreServiceClaimType = "Microsoft.Office.SecureStoreService.Server.SecureStoreServiceClaim";

		// Token: 0x0400DB94 RID: 56212
		private const string c_ssoSecureStoreCredentialType = "Microsoft.Office.SecureStoreService.Server.SecureStoreCredential";

		// Token: 0x0400DB95 RID: 56213
		private static Assembly s_ssoAssembly;

		// Token: 0x0400DB96 RID: 56214
		private static object s_ssoSecureStoreProvider;

		// Token: 0x0400DB97 RID: 56215
		private object m_secureStore;

		// Token: 0x0400DB98 RID: 56216
		private SPServiceContext m_serviceContext;

		// Token: 0x02002187 RID: 8583
		internal sealed class TargetApplication : ITargetApplicationDefinition
		{
			// Token: 0x170064A4 RID: 25764
			// (get) Token: 0x0601515A RID: 86362 RVA: 0x00820106 File Offset: 0x0081E306
			// (set) Token: 0x0601515B RID: 86363 RVA: 0x0082010E File Offset: 0x0081E30E
			public string ContactEmail { get; set; }

			// Token: 0x170064A5 RID: 25765
			// (get) Token: 0x0601515C RID: 86364 RVA: 0x00820117 File Offset: 0x0081E317
			// (set) Token: 0x0601515D RID: 86365 RVA: 0x0082011F File Offset: 0x0081E31F
			public Uri CredentialManagementUrl { get; set; }

			// Token: 0x170064A6 RID: 25766
			// (get) Token: 0x0601515E RID: 86366 RVA: 0x00820128 File Offset: 0x0081E328
			// (set) Token: 0x0601515F RID: 86367 RVA: 0x00820130 File Offset: 0x0081E330
			public string FriendlyName { get; set; }

			// Token: 0x170064A7 RID: 25767
			// (get) Token: 0x06015160 RID: 86368 RVA: 0x00820139 File Offset: 0x0081E339
			// (set) Token: 0x06015161 RID: 86369 RVA: 0x00820141 File Offset: 0x0081E341
			public string Name { get; set; }

			// Token: 0x170064A8 RID: 25768
			// (get) Token: 0x06015162 RID: 86370 RVA: 0x0082014A File Offset: 0x0081E34A
			// (set) Token: 0x06015163 RID: 86371 RVA: 0x00820152 File Offset: 0x0081E352
			public TargetApplicationType Type { get; set; }
		}

		// Token: 0x02002188 RID: 8584
		internal sealed class TargetApplicationField : ITargetApplicationField
		{
			// Token: 0x170064A9 RID: 25769
			// (get) Token: 0x06015165 RID: 86373 RVA: 0x00820163 File Offset: 0x0081E363
			// (set) Token: 0x06015166 RID: 86374 RVA: 0x0082016B File Offset: 0x0081E36B
			public SecureStoreCredentialType CredentialType { get; set; }

			// Token: 0x170064AA RID: 25770
			// (get) Token: 0x06015167 RID: 86375 RVA: 0x00820174 File Offset: 0x0081E374
			// (set) Token: 0x06015168 RID: 86376 RVA: 0x0082017C File Offset: 0x0081E37C
			public bool IsMasked { get; set; }

			// Token: 0x170064AB RID: 25771
			// (get) Token: 0x06015169 RID: 86377 RVA: 0x00820185 File Offset: 0x0081E385
			// (set) Token: 0x0601516A RID: 86378 RVA: 0x0082018D File Offset: 0x0081E38D
			public string Name { get; set; }
		}

		// Token: 0x02002189 RID: 8585
		internal sealed class SecureStoreCredential : ISecureStoreCredential, IDisposable
		{
			// Token: 0x170064AC RID: 25772
			// (get) Token: 0x0601516C RID: 86380 RVA: 0x0082019E File Offset: 0x0081E39E
			// (set) Token: 0x0601516D RID: 86381 RVA: 0x008201A6 File Offset: 0x0081E3A6
			public SecureString Credential { get; set; }

			// Token: 0x170064AD RID: 25773
			// (get) Token: 0x0601516E RID: 86382 RVA: 0x008201AF File Offset: 0x0081E3AF
			// (set) Token: 0x0601516F RID: 86383 RVA: 0x008201B7 File Offset: 0x0081E3B7
			public SecureStoreCredentialType CredentialType { get; set; }

			// Token: 0x06015170 RID: 86384 RVA: 0x008201C0 File Offset: 0x0081E3C0
			public void Dispose()
			{
				if (this.Credential != null)
				{
					this.Credential.Dispose();
				}
			}
		}
	}
}
