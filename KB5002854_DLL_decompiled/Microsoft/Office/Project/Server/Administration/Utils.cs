using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal static class Utils
{
	private static readonly string typeNameFormat = "{0}, {1}";

	private static readonly string assemblyName = "Microsoft.Office.Project.Server";

	internal static object GetPlatformContextAsFarmAdminViaReflection(Type contextFactoryType, Guid siteId, SPUrlZone siteZone, bool noThrowOnInvoke = false)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		object obj = ExecuteStaticMethodThroughReflection(contextFactoryType, "CreatePlatformContextAsFarmAdmin", noThrowOnInvoke, siteId, siteZone);
		if (obj == null && !noThrowOnInvoke)
		{
			InvalidOperationException ex = new InvalidOperationException("PlatformContext could not be created");
			ULS.SendExceptionTag(1643909u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception when instantiating the PlatformContext through reflection");
			throw ex;
		}
		return obj;
	}

	internal static Type GetTypeViaReflection(Assembly typeAssembly, string typeName)
	{
		return GetTypeViaReflection(typeAssembly, typeName, assemblyName);
	}

	internal static Type GetTypeViaReflection(Assembly typeAssembly, string typeName, string assembly)
	{
		if (null == typeAssembly)
		{
			throw new ArgumentNullException("typeAssembly");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentNullException("typeName");
		}
		AssemblyName assemblyName = new AssemblyName(typeAssembly.FullName);
		assemblyName.Name = assembly;
		string typeName2 = string.Format(CultureInfo.InvariantCulture, typeNameFormat, new object[2] { typeName, assemblyName });
		try
		{
			Type type = Type.GetType(typeName2);
			if (null == type)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create type {0}", new object[1] { typeName }));
			}
			return type;
		}
		catch (TargetInvocationException ex)
		{
			ULS.SendExceptionTag(1643910u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex);
			throw;
		}
		catch (TypeLoadException ex2)
		{
			ULS.SendExceptionTag(1643911u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2);
			throw;
		}
	}

	internal static Type GetPlatformContextFactoryTypeViaReflection()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		return GetTypeViaReflection(executingAssembly, "Microsoft.Office.Project.Server.Base.ContextFactory");
	}

	internal static object ExecuteStaticMethodThroughReflection(Type typeDefiningTheMethod, string staticMethodName, bool noThrowOnInvoke = false, params object[] methodArgs)
	{
		MethodInfo method;
		try
		{
			method = typeDefiningTheMethod.GetMethod(staticMethodName, BindingFlags.Static | BindingFlags.Public, null, (methodArgs == null || methodArgs.Length == 0) ? new Type[0] : methodArgs.Select((object paramValue) => paramValue.GetType()).ToArray(), null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2421409u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Failed to call {0}.{1}() through reflection: {2}", typeDefiningTheMethod.Name, staticMethodName, ex);
			throw;
		}
		if (method == null)
		{
			ULS.SendTraceTag(2421410u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Failed to call {0}.{1}() through reflection: Static method was not found!", typeDefiningTheMethod.Name, staticMethodName);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "{0}.{1} static method was not found", new object[2] { typeDefiningTheMethod.Name, staticMethodName }));
		}
		try
		{
			return method.Invoke(null, BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, methodArgs, CultureInfo.InvariantCulture);
		}
		catch (Exception ex2)
		{
			if (!noThrowOnInvoke)
			{
				ULS.SendTraceTag(2421411u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Failed to call {0}.{1}() through reflection: {2}", typeDefiningTheMethod.Name, staticMethodName, ex2);
				throw;
			}
			return null;
		}
	}

	internal static CultureInfo GetUserLanguageCulture()
	{
		return CultureInfo.CurrentUICulture;
	}

	internal static CultureInfo GetUserLocaleCulture()
	{
		return CultureInfo.CurrentCulture;
	}

	public static T PerformUpdateWithRetry<T>(T objectToUpdate, Func<T, bool> operation) where T : SPPersistedObject
	{
		//IL_001c: Expected O, but got Unknown
		//IL_0088: Expected O, but got Unknown
		try
		{
			if (operation(objectToUpdate))
			{
				((SPPersistedObject)objectToUpdate/*cast due to .constrained prefix*/).Update();
			}
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			SPUpdatedConcurrencyException ex2 = ex;
			ULS.SendTraceTag(3003590u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Updated concurrency exception performing operation. Exception was {0}, Stack Trace was {1}", ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			SPPersistedObject obj = SPFarm.Local.GetObject(((SPPersistedObject)objectToUpdate).Id);
			objectToUpdate = (T)(object)((obj is T) ? obj : null);
			if (operation(objectToUpdate))
			{
				((SPPersistedObject)objectToUpdate/*cast due to .constrained prefix*/).Update();
			}
		}
		catch (SPDeletedConcurrencyException ex3)
		{
			SPDeletedConcurrencyException ex4 = ex3;
			ULS.SendTraceTag(3003591u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Unexpected, "Deleted concurrency exception performing operation. Exception was {0}, Stack Trace was {1}", ((Exception)(object)ex4).Message, ((Exception)(object)ex4).StackTrace);
		}
		return objectToUpdate;
	}

	internal static bool IsConnected(this SPWebApplication webApplication, PsiServiceApplication psiServiceApplication)
	{
		if ((SPPersistedObject)(object)psiServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("psiServiceApplication");
		}
		if ((SPPersistedObject)(object)webApplication.ServiceApplicationProxyGroup == (SPPersistedObject)null || webApplication.ServiceApplicationProxyGroup.Proxies == null)
		{
			ULS.SendTraceTag(4506249u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Web Application with Id='{0}', Name='{1}' has a null or empty ServiceApplicationProxyGroup", ((SPPersistedObject)webApplication).Id, ((SPPersistedObject)webApplication).Name);
			return false;
		}
		foreach (SPServiceApplicationProxy proxy in webApplication.ServiceApplicationProxyGroup.Proxies)
		{
			PsiServiceApplicationProxy psiServiceApplicationProxy = proxy as PsiServiceApplicationProxy;
			if ((SPPersistedObject)(object)psiServiceApplicationProxy != (SPPersistedObject)null && ((SPServiceApplication)psiServiceApplication).IsConnected((SPServiceApplicationProxy)(object)psiServiceApplicationProxy))
			{
				ULS.SendTraceTag(4506250u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Web Application with Id='{0}', Name='{1}' is connected to Project Service Application with Id='{2}', Name='{3}'", ((SPPersistedObject)webApplication).Id, ((SPPersistedObject)webApplication).Name, ((SPPersistedObject)psiServiceApplication).Id, ((SPPersistedObject)psiServiceApplication).Name);
				return true;
			}
		}
		ULS.SendTraceTag(4506251u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Web Application with Id='{0}', Name='{1}' is NOT connected to Project Service Application with Id='{2}', Name='{3}'", ((SPPersistedObject)webApplication).Id, ((SPPersistedObject)webApplication).Name, ((SPPersistedObject)psiServiceApplication).Id, ((SPPersistedObject)psiServiceApplication).Name);
		return false;
	}

	public static bool TryActivateNewBIFeatures(SPWeb pwaweb)
	{
		bool flag = false;
		ULS.SendTraceTag(6038943u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature PWABIDocLibsFeature on web={0}", pwaweb.Url);
		Guid guid = new Guid("00BFEA71-DBD7-4F72-B8CB-DA7AC0440130");
		if (pwaweb.Features[guid] == null)
		{
			pwaweb.Features.Add(guid);
		}
		if (pwaweb.Features[ReportingConstants.PWABIDocLibsFeatureId] == null)
		{
			ULS.SendTraceTag(5843168u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature PWABIDocLibsFeature with ID={0}", ReportingConstants.PWABIDocLibsFeatureId);
			pwaweb.Features.Add(ReportingConstants.PWABIDocLibsFeatureId);
		}
		return true;
	}
}
