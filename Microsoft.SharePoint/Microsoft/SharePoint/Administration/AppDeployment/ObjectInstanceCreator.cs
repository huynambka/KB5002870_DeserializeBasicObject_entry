using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CDD RID: 3293
	internal static class ObjectInstanceCreator<T> where T : class
	{
		// Token: 0x06008D57 RID: 36183 RVA: 0x003E0364 File Offset: 0x003DE564
		public static T CreateInstance(string classAssemblyQualifiedName, string typeLoadFailureErrorMessage, object[] args, BindingFlags flags)
		{
			Type type;
			try
			{
				ULS.SendTraceTag(2924703U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "ObjectInstanceCreator: Loading registered type '{0}'", new object[] { classAssemblyQualifiedName });
				type = Type.GetType(classAssemblyQualifiedName, true);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(2924704U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: ArgumentException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex);
			}
			catch (BadImageFormatException ex2)
			{
				ULS.SendTraceTag(2924705U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: BadImageFormatException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex2.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex2);
			}
			catch (FileLoadException ex3)
			{
				ULS.SendTraceTag(2924706U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: FileLoadException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex3.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex3);
			}
			catch (FileNotFoundException ex4)
			{
				ULS.SendTraceTag(2924707U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: FileNotFoundException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex4.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex4);
			}
			catch (TargetInvocationException ex5)
			{
				ULS.SendTraceTag(2924736U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: TargetInvocationException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex5.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex5);
			}
			catch (TypeLoadException ex6)
			{
				ULS.SendTraceTag(2924737U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: TypeLoadException caught when trying to load registered type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex6.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, typeLoadFailureErrorMessage, new object[0]), ex6);
			}
			ULS.SendTraceTag(2924739U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "ObjectInstanceCreator: Attempting to instantiate interface from '{0}'", new object[] { type.AssemblyQualifiedName });
			object obj = null;
			try
			{
				obj = Activator.CreateInstance(type, flags, null, args, CultureInfo.InvariantCulture);
			}
			catch (Exception ex7)
			{
				ULS.SendTraceTag(2924740U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: failed to create object instance for type '{0}'. {1}", new object[]
				{
					classAssemblyQualifiedName,
					ex7.ToString()
				});
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FailedToCreateInstance", new object[] { classAssemblyQualifiedName }), ex7);
			}
			T t = obj as T;
			if (t == null)
			{
				string assemblyQualifiedName = typeof(T).AssemblyQualifiedName;
				ULS.SendTraceTag(2924741U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "ObjectInstanceCreator: The registered provider '{0}' does not implement '{1}'.", new object[] { classAssemblyQualifiedName, assemblyQualifiedName });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRegisteredType", new object[] { classAssemblyQualifiedName, assemblyQualifiedName }));
			}
			return t;
		}
	}
}
