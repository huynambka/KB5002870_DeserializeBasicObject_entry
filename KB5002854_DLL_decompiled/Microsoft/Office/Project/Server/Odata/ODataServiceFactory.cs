using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Data.Services;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.CSharp;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Odata;

internal static class ODataServiceFactory
{
	private static readonly ConcurrentDictionary<string, Lazy<ConstructorInfo>> _localizedOdataServiceTypes = new ConcurrentDictionary<string, Lazy<ConstructorInfo>>();

	public static OdataService GetServiceInstanceForRequestedLanguage(IODataContext context)
	{
		ConstructorInfo value = _localizedOdataServiceTypes.GetOrAdd(context.LanguageCulture.Name, new Lazy<ConstructorInfo>(() => GetConstructorMethod(context, GetOdataServiceTypeForCultureThreadSafe(context)))).Value;
		context.Error.SendTraceTag(4847251u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Instantiating ODATA service type: {0}", value.DeclaringType.Name);
		OdataService odataService;
		try
		{
			odataService = value.Invoke(new object[1] { context }) as OdataService;
		}
		catch (Exception ex)
		{
			context.Error.SendTraceTag(4847252u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Exception when instantiating the ODATA service type '{0}': {1}", value.DeclaringType.Name, ex);
			throw;
		}
		if (odataService == null)
		{
			context.Error.SendTraceTag(4847253u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Failed to instantiate the ODATA service type '{0}'", value.DeclaringType.Name);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to create ODATA service instance ({0})", new object[1] { value.DeclaringType.Name }));
		}
		context.Error.SendTraceTag(4847254u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully instantiated the ODATA service");
		return odataService;
	}

	private static ConstructorInfo GetConstructorMethod(IODataContext context, Type odataServiceType)
	{
		context.Error.SendTraceTag(4847255u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Identifying constructor for ODATA service type: {0}", odataServiceType.Name);
		ConstructorInfo constructor;
		try
		{
			constructor = odataServiceType.GetConstructor(new Type[1] { typeof(object) });
		}
		catch (Exception ex)
		{
			context.Error.SendTraceTag(4847256u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Exception encountered when looking for the constructor of the ODATA service type '{0}': {1}", odataServiceType.Name, ex);
			throw;
		}
		if (constructor == null)
		{
			context.Error.SendTraceTag(4847257u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA service type '{0}' does not have a public constructor method with an object argument", odataServiceType.Name);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "ODATA service type: {0} does not appear to have the expected constructor", new object[1] { odataServiceType.Name }));
		}
		return constructor;
	}

	private static Type GetOdataServiceTypeForCultureThreadSafe(IODataContext context)
	{
		Type type = null;
		string text = string.Format(CultureInfo.InvariantCulture, "OdataService_{0}", new object[1] { context.LanguageCulture.Name.Replace('-', '_') });
		string text2 = "Microsoft.Office.Project.Server.BusinessLayer.ODATA.GeneratedLocalizationSpecificServiceType";
		string text3 = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text2, text });
		try
		{
			type = Type.GetType(text3, throwOnError: false, ignoreCase: false);
		}
		catch (FileLoadException ex)
		{
			type = null;
			context.Error.SendTraceTag(4847258u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "The assembly containing the type '{0}' was found ({1}) but could not be loaded. Fusion log: {2}", text3, ex.FileName, ex.FusionLog);
		}
		catch (BadImageFormatException ex2)
		{
			type = null;
			context.Error.SendTraceTag(4847259u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "The assembly containing the type '{0}' was found ({1}) but is invalid: {2}", text3, ex2.FileName, ex2.FusionLog);
		}
		if (type != null)
		{
			context.Error.SendTraceTag(4847260u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "The ODATA generated type ({0}) already exists in: {1}", type.FullName, type.Assembly.CodeBase);
			return type;
		}
		return BuildOdataServiceTypeForCulture(context, text2, text);
	}

	private static Type BuildOdataServiceTypeForCulture(IODataContext context, string nameSpace, string localizedOdataServiceName)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		CompilerResults results = null;
		string odataServiceTypeFullName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { nameSpace, localizedOdataServiceName });
		context.Error.SendTraceTag(4847261u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Preparing to generate ODATA service type for requested culture: {0}. Type name={1}", context.LanguageCulture.NativeName, odataServiceTypeFullName);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("Compiling ODATA localized class: " + odataServiceTypeFullName);
			try
			{
				string text = string.Format(CultureInfo.InvariantCulture, "\r\n                        using Microsoft.Office.Project.Server.Odata;\r\n                        using System.Data.Services;\r\n                        using System.Globalization;\r\n\r\n                        namespace {0}\r\n                        {{\r\n                            public class {1} : OdataService\r\n                            {{\r\n                                public {1}(object context) : base(context) {{ }}\r\n\r\n                                //Note: This STATIC property will be initialized right after the type is compiled and keep that value while the type exists (see bellow, cultureProperty variable usage)\r\n                                private static CultureInfo Culture {{ get; set; }}\r\n\r\n                                public static void InitializeService(DataServiceConfiguration config)\r\n                                {{\r\n                                    InitializeServiceForSpecifiedCulture(config, Culture);\r\n                                }}\r\n                            }}\r\n                        }}", new object[2] { nameSpace, localizedOdataServiceName });
				CodeDomProvider codeDomProvider = new CSharpCodeProvider();
				CompilerParameters compilerParameters = new CompilerParameters
				{
					GenerateInMemory = true,
					GenerateExecutable = false
				};
				try
				{
					Assembly assembly = Assembly.GetAssembly(typeof(DataServiceConfiguration));
					if (assembly == null)
					{
						throw new InvalidOperationException("Failed to add a reference to Microsoft.Data.Services.dll");
					}
					compilerParameters.ReferencedAssemblies.Add(assembly.Location);
					compilerParameters.ReferencedAssemblies.Add(Assembly.GetExecutingAssembly().Location);
				}
				catch (Exception ex)
				{
					context.Error.SendTraceTag(4847262u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Could not access one of the assemblies necessary for compiling the ODATA service type {0}: ", localizedOdataServiceName, ex);
					throw;
				}
				results = codeDomProvider.CompileAssemblyFromSource(compilerParameters, text);
				if (results.Errors.Count > 0)
				{
					foreach (CompilerError error in results.Errors)
					{
						context.Error.SendTraceTag(4847263u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "[ODATA service type {0} build failure]: {1}", localizedOdataServiceName, error.ErrorText);
					}
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to compile the ODATA service class: {0}", new object[1] { text }));
				}
				context.Error.SendTraceTag(4847264u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Type '{0}' compiled successfully in '{1}'", odataServiceTypeFullName, results.CompiledAssembly.FullName);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		Type type = results.CompiledAssembly.GetType(odataServiceTypeFullName, throwOnError: false, ignoreCase: false);
		if (type == null)
		{
			context.Error.SendTraceTag(4847265u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "Dynamically built assembly does not contain the ODATA service type: {0}", localizedOdataServiceName);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The type '{0}' was not found in the generated DLL: {1}", new object[2]
			{
				odataServiceTypeFullName,
				results.CompiledAssembly.CodeBase
			}));
		}
		PropertyInfo property = type.GetProperty("Culture", BindingFlags.Static | BindingFlags.NonPublic);
		if (property == null)
		{
			context.Error.SendTraceTag(4847266u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA service type '{0}' does not contain expected 'Culture' property of type CultureInfo", localizedOdataServiceName);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The dynamic type '{0}' does not have the expected 'Culture' property of type CultureInfo", new object[1] { localizedOdataServiceName }));
		}
		property.SetValue(null, context.LanguageCulture, null);
		context.Error.SendTraceTag(4847267u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "ODATA service type for requested culture: {0} (type name={1}) is initialized properly", context.LanguageCulture.NativeName, odataServiceTypeFullName);
		return type;
	}
}
