using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class AdalRuntimeLibrary
{
	internal class CacheLocalStorage
	{
		private AdalRuntimeLibrary adal = Instance;

		private string cacheFilePath;

		private object cacheFileLock;

		private object cache;

		private bool cleanCacheInProgress;

		internal CacheLocalStorage(object cache, string dataSource)
		{
			this.cache = cache;
			if (!Directory.Exists(AdalCacheDirectory))
			{
				Directory.CreateDirectory(AdalCacheDirectory);
			}
			string text = ConstructSafeIdFromDataSource(dataSource);
			cacheFilePath = string.Format("{0}\\{1}.{2}.dat", AdalCacheDirectory, "omlibs-tokens-cache", text);
			cacheFileLock = ASAzureUtility.GetAppDomainLock("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_ADAL_CACHE_" + text);
			Delegate value = Delegate.CreateDelegate(adal.TokenCacheNotificationT, this, GetMethodInfo(BeforeAccessNotification));
			Delegate value2 = Delegate.CreateDelegate(adal.TokenCacheNotificationT, this, GetMethodInfo(AfterAccessNotification));
			Delegate value3 = Delegate.CreateDelegate(adal.TokenCacheNotificationT, this, GetMethodInfo(BeforeWriteNotification));
			adal.BeforeAccessP.SetValue(cache, value, null);
			adal.AfterAccessP.SetValue(cache, value2, null);
			adal.BeforeWriteP.SetValue(cache, value3, null);
		}

		public void BeforeAccessNotification(object args)
		{
			lock (cacheFileLock)
			{
				if (File.Exists(cacheFilePath))
				{
					byte[] encryptedData = File.ReadAllBytes(cacheFilePath);
					byte[] array = ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser);
					adal.DeserializeM.Invoke(cache, new object[1] { array });
				}
			}
		}

		public void AfterAccessNotification(object args)
		{
			if ((bool)adal.HasStateChangedP.GetValue(cache, null))
			{
				lock (cacheFileLock)
				{
					byte[] userData = (byte[])adal.SerializeM.Invoke(cache, new object[0]);
					byte[] bytes = ProtectedData.Protect(userData, null, DataProtectionScope.CurrentUser);
					File.WriteAllBytes(cacheFilePath, bytes);
					adal.HasStateChangedP.SetValue(cache, false, null);
				}
			}
		}

		public void BeforeWriteNotification(object args)
		{
			if (cleanCacheInProgress)
			{
				return;
			}
			try
			{
				cleanCacheInProgress = true;
				adal.ClearM.Invoke(cache, null);
			}
			finally
			{
				cleanCacheInProgress = false;
			}
		}

		private static MethodInfo GetMethodInfo(Action<object> a)
		{
			return a.Method;
		}

		private static string ConstructSafeIdFromDataSource(string dataSource)
		{
			Uri uri = new Uri(dataSource);
			return $"{uri.Scheme}.{uri.Host}.{SafetifyAbsolutePath(uri)}";
		}

		private static string SafetifyAbsolutePath(Uri uri)
		{
			string absolutePath = uri.AbsolutePath;
			absolutePath = (absolutePath.StartsWith("/") ? absolutePath.Substring(1) : absolutePath);
			absolutePath = (absolutePath.EndsWith("/") ? absolutePath.Substring(0, absolutePath.Length - 1) : absolutePath);
			return absolutePath.Replace("/", ".");
		}
	}

	internal class Usage : IDisposable
	{
		internal Usage()
		{
			BeforeAdalUsage();
		}

		public void Dispose()
		{
			AfterAdalUsage();
		}
	}

	private const string AppDomainAdalLoadingLockName = "MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_ADAL_LOADING_LOCK";

	private const string AppDomainAdalAssembliesKey = "MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_LOADED_ADAL_ASSEMBLIES";

	private static string AdalCacheDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\AADCacheOM";

	private static volatile AdalRuntimeLibrary instance;

	private static object SyncLock = new object();

	private static int CurrentThreads;

	private static string[] AdalAssemblyNames = new string[2] { "Microsoft.IdentityModel.Clients.ActiveDirectory.dll", "Microsoft.IdentityModel.Clients.ActiveDirectory.WindowsForms.dll" };

	internal Type AuthenticationContextT;

	internal Type PromptBehaviorT;

	internal Type AuthenticationResultT;

	internal object PromptBehaviorAutoV;

	internal MethodInfo AcquireTokenM;

	internal MethodInfo AcquireTokenUserIdM;

	internal MethodInfo AcquireTokenCredentialsM;

	internal PropertyInfo TokenCacheP;

	internal PropertyInfo AccessTokenP;

	internal Type TokenCacheT;

	internal Type TokenCacheNotificationT;

	internal PropertyInfo BeforeAccessP;

	internal PropertyInfo AfterAccessP;

	internal PropertyInfo BeforeWriteP;

	internal PropertyInfo HasStateChangedP;

	internal MethodInfo DeserializeM;

	internal MethodInfo SerializeM;

	internal MethodInfo ReadItemsM;

	internal MethodInfo ClearM;

	internal Type TokenCacheItemT;

	internal PropertyInfo AuthorityP;

	internal PropertyInfo ClientIdP;

	internal PropertyInfo DisplayableIdP;

	internal Type UserCredentialT;

	internal Type UserIdentifierT;

	internal Type UserIdentifierTypeT;

	internal object OptionalDisplayableIdV;

	private static Dictionary<string, Assembly> AdalAssembliesDictionary = new Dictionary<string, Assembly>();

	internal static AdalRuntimeLibrary Instance
	{
		get
		{
			if (instance == null)
			{
				lock (SyncLock)
				{
					if (instance == null)
					{
						instance = new AdalRuntimeLibrary();
					}
				}
			}
			return instance;
		}
	}

	internal static void BeforeAdalUsage()
	{
		lock (SyncLock)
		{
			CurrentThreads++;
			if (CurrentThreads == 1)
			{
				AppDomain.CurrentDomain.AssemblyResolve += OnResolveAssembly;
			}
		}
	}

	internal static void AfterAdalUsage()
	{
		lock (SyncLock)
		{
			CurrentThreads--;
			if (CurrentThreads == 0)
			{
				AppDomain.CurrentDomain.AssemblyResolve -= OnResolveAssembly;
			}
		}
	}

	private AdalRuntimeLibrary()
	{
		Assembly assembly = LoadAdalAssembly();
		LoadUserAuthTypes(assembly);
		LoadAuthenticationContextTypes(assembly);
		LoadTokenCacheTypes(assembly);
	}

	private static Assembly OnResolveAssembly(object sender, ResolveEventArgs bargs)
	{
		if (!AdalAssembliesDictionary.ContainsKey(bargs.Name))
		{
			return null;
		}
		return AdalAssembliesDictionary[bargs.Name];
	}

	private static Assembly LoadAdalAssembly()
	{
		List<Assembly> list;
		lock (ASAzureUtility.GetAppDomainLock("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_ADAL_LOADING_LOCK"))
		{
			list = (List<Assembly>)AppDomain.CurrentDomain.GetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_LOADED_ADAL_ASSEMBLIES");
			if (list != null)
			{
				list.ForEach(delegate(Assembly assembly2)
				{
					AdalAssembliesDictionary.Add(assembly2.FullName, assembly2);
				});
			}
			else
			{
				list = new List<Assembly>();
				string[] adalAssemblyNames = AdalAssemblyNames;
				foreach (string name in adalAssemblyNames)
				{
					Assembly assembly = LoadAssemblyFromLocalResource(name);
					list.Add(assembly);
					AdalAssembliesDictionary.Add(assembly.FullName, assembly);
				}
				AppDomain.CurrentDomain.SetData("MICROSOFT_ANALYSISSERVICES_XMLA_LIBS_LOADED_ADAL_ASSEMBLIES", list);
			}
		}
		return list.First();
	}

	private static Assembly LoadAssemblyFromLocalResource(string name)
	{
		using Stream stream = GetResourceAsStream(name);
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		return Assembly.Load(array);
	}

	private void LoadUserAuthTypes(Assembly assembly)
	{
		UserCredentialT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.UserCredential");
		UserIdentifierT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.UserIdentifier");
		UserIdentifierTypeT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.UserIdentifierType");
		OptionalDisplayableIdV = LoadAndValidateEnumValue(UserIdentifierTypeT, "OptionalDisplayableId");
	}

	private void LoadAuthenticationContextTypes(Assembly assembly)
	{
		AuthenticationContextT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.AuthenticationContext");
		PromptBehaviorT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.PromptBehavior");
		AuthenticationResultT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.AuthenticationResult");
		AcquireTokenM = LoadAndValidateMethod(AuthenticationContextT, "AcquireToken", typeof(string), typeof(string), typeof(Uri), PromptBehaviorT);
		AcquireTokenUserIdM = LoadAndValidateMethod(AuthenticationContextT, "AcquireToken", typeof(string), typeof(string), typeof(Uri), PromptBehaviorT, UserIdentifierT);
		AcquireTokenCredentialsM = LoadAndValidateMethod(AuthenticationContextT, "AcquireToken", typeof(string), typeof(string), UserCredentialT);
		TokenCacheP = LoadAndValidateProperty(AuthenticationContextT, "TokenCache");
		AccessTokenP = LoadAndValidateProperty(AuthenticationResultT, "AccessToken");
		PromptBehaviorAutoV = LoadAndValidateEnumValue(PromptBehaviorT, "Auto");
	}

	private void LoadTokenCacheTypes(Assembly assembly)
	{
		TokenCacheT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.TokenCache");
		TokenCacheNotificationT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.TokenCacheNotification");
		BeforeAccessP = LoadAndValidateProperty(TokenCacheT, "BeforeAccess");
		AfterAccessP = LoadAndValidateProperty(TokenCacheT, "AfterAccess");
		BeforeWriteP = LoadAndValidateProperty(TokenCacheT, "BeforeWrite");
		HasStateChangedP = LoadAndValidateProperty(TokenCacheT, "HasStateChanged");
		SerializeM = LoadAndValidateMethod(TokenCacheT, "Serialize");
		DeserializeM = LoadAndValidateMethod(TokenCacheT, "Deserialize", typeof(byte[]));
		ReadItemsM = LoadAndValidateMethod(TokenCacheT, "ReadItems");
		ClearM = LoadAndValidateMethod(TokenCacheT, "Clear");
		TokenCacheItemT = LoadAndValidateType(assembly, "Microsoft.IdentityModel.Clients.ActiveDirectory.TokenCacheItem");
		AuthorityP = LoadAndValidateProperty(TokenCacheItemT, "Authority");
		ClientIdP = LoadAndValidateProperty(TokenCacheItemT, "ClientId");
		DisplayableIdP = LoadAndValidateProperty(TokenCacheItemT, "DisplayableId");
	}

	private Type LoadAndValidateType(Assembly assembly, string typeName)
	{
		Type type = assembly.GetType(typeName);
		if (type == null)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_ClaimsToken_AdalLoadingError($"{typeName} type"));
		}
		return type;
	}

	private PropertyInfo LoadAndValidateProperty(Type type, string propertyName)
	{
		PropertyInfo property = type.GetProperty(propertyName);
		if (property == null)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_ClaimsToken_AdalLoadingError($"{type.Name}.{propertyName} property"));
		}
		return property;
	}

	private object LoadAndValidateEnumValue(Type enumType, string enumValueName)
	{
		object obj = Enum.GetValues(enumType).Cast<object>().FirstOrDefault((object val) => val.ToString() == enumValueName);
		if (obj == null)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_ClaimsToken_AdalLoadingError($"{enumType.Name}.{enumValueName} enum value"));
		}
		return obj;
	}

	private MethodInfo LoadAndValidateMethod(Type type, string methodName, params Type[] argTypes)
	{
		MethodInfo methodInfo = ((argTypes.Length == 0) ? type.GetMethod(methodName) : type.GetMethod(methodName, argTypes));
		if (methodInfo == null)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_ClaimsToken_AdalLoadingError(string.Format("{0}.{1}({2}) method", type.Name, methodName, string.Join(", ", argTypes.Select((Type t) => t.Name).ToArray()))));
		}
		return methodInfo;
	}

	private static Stream GetResourceAsStream(string resourceName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		string text = manifestResourceNames.FirstOrDefault((string rn) => rn.EndsWith(resourceName));
		if (text == null)
		{
			throw new AdomdConnectionException(XmlaSR.Authentication_ClaimsToken_AdalLoadingError($"{resourceName} from embedded resource"));
		}
		return executingAssembly.GetManifestResourceStream(text);
	}
}
