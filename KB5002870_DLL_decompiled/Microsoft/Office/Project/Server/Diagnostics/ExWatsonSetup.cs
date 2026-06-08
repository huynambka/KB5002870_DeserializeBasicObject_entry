using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Diagnostics;

internal class ExWatsonSetup
{
	private static string s_TargetEnvironment;

	private static bool s_isWatsonRegistered;

	private static bool s_isAssemblyLoadAttempted;

	private static bool s_isTargetEnvInitialized;

	private static ExWatsonSetup s_exWatsonInstance;

	private static readonly Type[] s_ExceptionType = new Type[1] { typeof(Exception) };

	private static Type s_exWatsonType;

	private static MethodInfo s_sendReport;

	private static Assembly s_assembly;

	internal static ExWatsonSetup Instance
	{
		get
		{
			Interlocked.CompareExchange(ref s_exWatsonInstance, new ExWatsonSetup(), null);
			return s_exWatsonInstance;
		}
	}

	private static bool EnabledInRegistry
	{
		get
		{
			object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "EnableExWatson", null);
			return value != null;
		}
	}

	private static string TargetEnvironment
	{
		get
		{
			if (s_TargetEnvironment == null && !s_isTargetEnvInitialized)
			{
				s_TargetEnvironment = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "LabName", null);
				s_isTargetEnvInitialized = true;
			}
			return s_TargetEnvironment;
		}
	}

	private static Assembly ExWatsonAssembly
	{
		get
		{
			if (s_assembly == null && !s_isAssemblyLoadAttempted)
			{
				try
				{
					s_assembly = Assembly.Load("Microsoft.Exchange.Spo.Diagnostics, Version=15.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
					if (s_assembly == null)
					{
						ULS.SendTraceTag(6641366u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Unable to load Microsoft.Exchange.Spo.Diagnostics");
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(6641367u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Assembly Microsoft.Exchange.Spo.Diagnostics was not added to the Global Assembly.");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6641368u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load assembly Microsoft.Exchange.Spo.Diagnostics with error {0}", ex2.Message);
				}
				s_isAssemblyLoadAttempted = true;
			}
			return s_assembly;
		}
	}

	private static Type ExWatsonType
	{
		get
		{
			if (s_exWatsonType == null && ExWatsonAssembly != null)
			{
				try
				{
					s_exWatsonType = ExWatsonAssembly.GetType("Microsoft.Exchange.Diagnostics.ExWatson");
				}
				catch (TypeLoadException)
				{
					ULS.SendTraceTag(6641369u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "This binary is not added to the InternalsVisibleTo in Assembly.cs for internal class Microsoft.Exchange.Diagnostics.ExWatson.");
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(6641370u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load class ExWatson with error {0}", ex2.Message);
				}
			}
			return s_exWatsonType;
		}
	}

	private static MethodInfo SendReport
	{
		get
		{
			if (s_sendReport == null)
			{
				s_sendReport = GetMethodObject("SendReport", s_ExceptionType);
			}
			return s_sendReport;
		}
	}

	internal void RegisterWatson()
	{
		if (!s_isWatsonRegistered && TargetEnvironment != null)
		{
			if (EnabledInRegistry)
			{
				InvokeExWatsonUsingReflection(GetMethodObject("Register", new Type[1] { typeof(string) }), new object[1] { "E12IIS" });
			}
			s_isWatsonRegistered = true;
		}
	}

	internal void SendWatsonReport(Exception ex)
	{
		if (ex == null)
		{
			ULS.SendTraceTag(6641371u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "The exception was null. No watson report is being sent.");
		}
		else if (TargetEnvironment != null && s_isWatsonRegistered && IsCriticalWatsonException(ex))
		{
			InvokeExWatsonUsingReflection(SendReport, new object[1] { ex });
		}
	}

	private static MethodInfo GetMethodObject(string methodName, Type[] methodParamType)
	{
		if (ExWatsonType == null)
		{
			return null;
		}
		MethodInfo methodInfo = null;
		try
		{
			methodInfo = ExWatsonType.GetMethod(methodName, methodParamType);
		}
		catch (MissingMemberException)
		{
			ULS.SendTraceTag(6641372u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Method {0} does not exist in ExWatson or has been renamed.", methodName);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6641373u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load method {0} in class ExWatson with error {1}", methodName, ex2.Message);
		}
		if (methodInfo == null)
		{
			ULS.SendTraceTag(6641374u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "ExWatson method {0} could not be found", methodName);
		}
		return methodInfo;
	}

	private static void InvokeExWatsonUsingReflection(MethodInfo method, object[] parameters)
	{
		if (method != null)
		{
			try
			{
				method.Invoke(null, parameters);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6641375u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Ran into an exception {0} when trying to load Exchange Watson.", ex.Message);
			}
		}
	}

	private static bool IsCriticalWatsonException(Exception ex)
	{
		if (ex is AccessViolationException || ex is AppDomainUnloadedException || ex is BadImageFormatException || ex is MissingMethodException || ex is OutOfMemoryException || ex is StackOverflowException || ex is SecurityException || ex is SEHException)
		{
			return true;
		}
		return false;
	}
}
