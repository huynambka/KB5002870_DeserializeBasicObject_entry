using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BD9 RID: 11225
	internal class ExWatsonSetup
	{
		// Token: 0x17008A3F RID: 35391
		// (get) Token: 0x0601B21F RID: 111135 RVA: 0x00956350 File Offset: 0x00954550
		internal static ExWatsonSetup Instance
		{
			get
			{
				Interlocked.CompareExchange<ExWatsonSetup>(ref ExWatsonSetup.s_exWatsonInstance, new ExWatsonSetup(), null);
				return ExWatsonSetup.s_exWatsonInstance;
			}
		}

		// Token: 0x17008A40 RID: 35392
		// (get) Token: 0x0601B220 RID: 111136 RVA: 0x00956368 File Offset: 0x00954568
		private static bool EnabledInRegistry
		{
			get
			{
				object value = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "EnableExWatson", null);
				return value != null;
			}
		}

		// Token: 0x17008A41 RID: 35393
		// (get) Token: 0x0601B221 RID: 111137 RVA: 0x0095638D File Offset: 0x0095458D
		private static string TargetEnvironment
		{
			get
			{
				if (ExWatsonSetup.s_TargetEnvironment == null && !ExWatsonSetup.s_isTargetEnvInitialized)
				{
					ExWatsonSetup.s_TargetEnvironment = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "LabName", null);
					ExWatsonSetup.s_isTargetEnvInitialized = true;
				}
				return ExWatsonSetup.s_TargetEnvironment;
			}
		}

		// Token: 0x17008A42 RID: 35394
		// (get) Token: 0x0601B222 RID: 111138 RVA: 0x009563C4 File Offset: 0x009545C4
		private static Assembly ExWatsonAssembly
		{
			get
			{
				if (ExWatsonSetup.s_assembly == null && !ExWatsonSetup.s_isAssemblyLoadAttempted)
				{
					try
					{
						ExWatsonSetup.s_assembly = Assembly.Load("Microsoft.Exchange.Spo.Diagnostics, Version=15.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
						if (ExWatsonSetup.s_assembly == null)
						{
							ULS.SendTraceTag(6641366U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Unable to load Microsoft.Exchange.Spo.Diagnostics");
						}
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(6641367U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Assembly Microsoft.Exchange.Spo.Diagnostics was not added to the Global Assembly.");
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6641368U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load assembly Microsoft.Exchange.Spo.Diagnostics with error {0}", new object[] { ex.Message });
					}
					ExWatsonSetup.s_isAssemblyLoadAttempted = true;
				}
				return ExWatsonSetup.s_assembly;
			}
		}

		// Token: 0x17008A43 RID: 35395
		// (get) Token: 0x0601B223 RID: 111139 RVA: 0x00956488 File Offset: 0x00954688
		private static Type ExWatsonType
		{
			get
			{
				if (ExWatsonSetup.s_exWatsonType == null && ExWatsonSetup.ExWatsonAssembly != null)
				{
					try
					{
						ExWatsonSetup.s_exWatsonType = ExWatsonSetup.ExWatsonAssembly.GetType("Microsoft.Exchange.Diagnostics.ExWatson");
					}
					catch (TypeLoadException)
					{
						ULS.SendTraceTag(6641369U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "This binary is not added to the InternalsVisibleTo in Assembly.cs for internal class Microsoft.Exchange.Diagnostics.ExWatson.");
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6641370U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load class ExWatson with error {0}", new object[] { ex.Message });
					}
				}
				return ExWatsonSetup.s_exWatsonType;
			}
		}

		// Token: 0x17008A44 RID: 35396
		// (get) Token: 0x0601B224 RID: 111140 RVA: 0x0095652C File Offset: 0x0095472C
		private static MethodInfo SendReport
		{
			get
			{
				if (ExWatsonSetup.s_sendReport == null)
				{
					ExWatsonSetup.s_sendReport = ExWatsonSetup.GetMethodObject("SendReport", ExWatsonSetup.s_ExceptionType);
				}
				return ExWatsonSetup.s_sendReport;
			}
		}

		// Token: 0x0601B225 RID: 111141 RVA: 0x00956554 File Offset: 0x00954754
		internal void RegisterWatson()
		{
			if (!ExWatsonSetup.s_isWatsonRegistered && ExWatsonSetup.TargetEnvironment != null)
			{
				if (ExWatsonSetup.EnabledInRegistry)
				{
					ExWatsonSetup.InvokeExWatsonUsingReflection(ExWatsonSetup.GetMethodObject("Register", new Type[] { typeof(string) }), new object[] { "E12IIS" });
				}
				ExWatsonSetup.s_isWatsonRegistered = true;
			}
		}

		// Token: 0x0601B226 RID: 111142 RVA: 0x009565B0 File Offset: 0x009547B0
		internal void SendWatsonReport(Exception ex)
		{
			if (ex == null)
			{
				ULS.SendTraceTag(6641371U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "The exception was null. No watson report is being sent.");
				return;
			}
			if (ExWatsonSetup.TargetEnvironment != null && ExWatsonSetup.s_isWatsonRegistered && ExWatsonSetup.IsCriticalWatsonException(ex))
			{
				ExWatsonSetup.InvokeExWatsonUsingReflection(ExWatsonSetup.SendReport, new object[] { ex });
			}
		}

		// Token: 0x0601B227 RID: 111143 RVA: 0x00956604 File Offset: 0x00954804
		private static MethodInfo GetMethodObject(string methodName, Type[] methodParamType)
		{
			if (ExWatsonSetup.ExWatsonType == null)
			{
				return null;
			}
			MethodInfo methodInfo = null;
			try
			{
				methodInfo = ExWatsonSetup.ExWatsonType.GetMethod(methodName, methodParamType);
			}
			catch (MissingMemberException)
			{
				ULS.SendTraceTag(6641372U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Method {0} does not exist in ExWatson or has been renamed.", new object[] { methodName });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6641373U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Failed to load method {0} in class ExWatson with error {1}", new object[] { methodName, ex.Message });
			}
			if (methodInfo == null)
			{
				ULS.SendTraceTag(6641374U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "ExWatson method {0} could not be found", new object[] { methodName });
			}
			return methodInfo;
		}

		// Token: 0x0601B228 RID: 111144 RVA: 0x009566D0 File Offset: 0x009548D0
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
					ULS.SendTraceTag(6641375U, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Monitorable, "Ran into an exception {0} when trying to load Exchange Watson.", new object[] { ex.Message });
				}
			}
		}

		// Token: 0x0601B229 RID: 111145 RVA: 0x0095672C File Offset: 0x0095492C
		private static bool IsCriticalWatsonException(Exception ex)
		{
			return ex is AccessViolationException || ex is AppDomainUnloadedException || ex is BadImageFormatException || ex is MissingMethodException || ex is OutOfMemoryException || ex is StackOverflowException || ex is SecurityException || ex is SEHException;
		}

		// Token: 0x04011E35 RID: 73269
		private static string s_TargetEnvironment;

		// Token: 0x04011E36 RID: 73270
		private static bool s_isWatsonRegistered;

		// Token: 0x04011E37 RID: 73271
		private static bool s_isAssemblyLoadAttempted;

		// Token: 0x04011E38 RID: 73272
		private static bool s_isTargetEnvInitialized;

		// Token: 0x04011E39 RID: 73273
		private static ExWatsonSetup s_exWatsonInstance;

		// Token: 0x04011E3A RID: 73274
		private static readonly Type[] s_ExceptionType = new Type[] { typeof(Exception) };

		// Token: 0x04011E3B RID: 73275
		private static Type s_exWatsonType;

		// Token: 0x04011E3C RID: 73276
		private static MethodInfo s_sendReport;

		// Token: 0x04011E3D RID: 73277
		private static Assembly s_assembly;
	}
}
