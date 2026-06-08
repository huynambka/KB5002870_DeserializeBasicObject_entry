using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal static class ObjectInstanceCreator<T> where T : class
{
	public static T CreateInstance(string classAssemblyQualifiedName, string typeLoadFailureErrorMessage, object[] args, BindingFlags flags)
	{
		Type type;
		try
		{
			ULS.SendTraceTag(2924703u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "ObjectInstanceCreator: Loading registered type '{0}'", classAssemblyQualifiedName);
			type = Type.GetType(classAssemblyQualifiedName, throwOnError: true);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2924704u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: ArgumentException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex);
		}
		catch (BadImageFormatException ex2)
		{
			ULS.SendTraceTag(2924705u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: BadImageFormatException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex2.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex2);
		}
		catch (FileLoadException ex3)
		{
			ULS.SendTraceTag(2924706u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: FileLoadException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex3.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex3);
		}
		catch (FileNotFoundException ex4)
		{
			ULS.SendTraceTag(2924707u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: FileNotFoundException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex4.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex4);
		}
		catch (TargetInvocationException ex5)
		{
			ULS.SendTraceTag(2924736u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: TargetInvocationException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex5.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex5);
		}
		catch (TypeLoadException ex6)
		{
			ULS.SendTraceTag(2924737u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: TypeLoadException caught when trying to load registered type '{0}'. {1}", classAssemblyQualifiedName, ex6.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage), ex6);
		}
		ULS.SendTraceTag(2924739u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "ObjectInstanceCreator: Attempting to instantiate interface from '{0}'", type.AssemblyQualifiedName);
		object obj = null;
		try
		{
			obj = Activator.CreateInstance(type, flags, null, args, CultureInfo.InvariantCulture);
		}
		catch (Exception ex7)
		{
			ULS.SendTraceTag(2924740u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: failed to create object instance for type '{0}'. {1}", classAssemblyQualifiedName, ex7.ToString());
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FailedToCreateInstance", classAssemblyQualifiedName), ex7);
		}
		if (!(obj is T result))
		{
			string assemblyQualifiedName = typeof(T).AssemblyQualifiedName;
			ULS.SendTraceTag(2924741u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: The registered provider '{0}' does not implement '{1}'.", classAssemblyQualifiedName, assemblyQualifiedName);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRegisteredType", classAssemblyQualifiedName, assemblyQualifiedName));
		}
		return result;
	}
}
