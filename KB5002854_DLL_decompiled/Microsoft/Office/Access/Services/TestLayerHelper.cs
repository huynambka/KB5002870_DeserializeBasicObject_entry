using System;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

public static class TestLayerHelper
{
	private const string testSupportAssemblyName = "Microsoft.Office.Access.Services.TestSupport.dll";

	private const string doNotLoadEnvironmentVariableName = "DoNotLoadTestAssembly";

	private static Assembly testSupportAssembly = null;

	private static object testSupportAssemblyLock = new object();

	private static object testSubsystemInstance = null;

	private static object testSubsystemInstanceLock = new object();

	private static bool attemptedLoad = false;

	private static Assembly TestSupportAssembly
	{
		get
		{
			if (null == testSupportAssembly)
			{
				lock (testSupportAssemblyLock)
				{
					if (null == testSupportAssembly)
					{
						testSupportAssembly = LoadTestSupportAssembly();
					}
				}
			}
			return testSupportAssembly;
		}
	}

	private static bool DoNotLoadTestSupportAssembly
	{
		get
		{
			if (Environment.GetEnvironmentVariable("DoNotLoadTestAssembly") != null)
			{
				return true;
			}
			return false;
		}
	}

	public static void InitializeTestSubsystem()
	{
		if (attemptedLoad)
		{
			return;
		}
		lock (testSubsystemInstanceLock)
		{
			if (attemptedLoad)
			{
				return;
			}
			ULS.SendTraceTag(7432394u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.Medium, "TestLayerHelper.InitializeTestSubsystem: Attempting to load test subsystem.");
			try
			{
				if (null != TestSupportAssembly)
				{
					Type type = TestSupportAssembly.GetType("Microsoft.Office.Access.Services.TestSupport.TestSubsystem.TestSubsystemLoader");
					if (null != type)
					{
						testSubsystemInstance = InstantiateTypeFromSupportAssembly(type, nonPublic: true);
						if (testSubsystemInstance != null)
						{
							MethodInfo method = type.GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic);
							if (null != method)
							{
								method.Invoke(testSubsystemInstance, null);
							}
							else
							{
								ULS.SendTraceTag(6956247u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.High, "TestLayerHelper.InitializeTestSubsystem: unable to find the Initialize method on the test subsystem instance.");
							}
						}
						else
						{
							ULS.SendTraceTag(6956248u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.High, "TestLayerHelper.InitializeTestSubsystem: unable to instantiate the TestSubsystemLoader instance.");
						}
					}
					else
					{
						ULS.SendTraceTag(6956249u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.High, "TestLayerHelper.InitializeTestSubsystem: unable to find the TestSubsystemLoader type.");
					}
				}
				else
				{
					ULS.SendTraceTag(6956250u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.Medium, "TestLayerHelper.InitializeTestSubsystem: test support assembly not found.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6956251u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.Medium, "TestLayerHelper.InitializeTestSubsystem: unexpected exception {0}", ex.ToString());
			}
			finally
			{
				attemptedLoad = true;
			}
		}
	}

	public static object InstantiateTypeFromSupportAssembly(string typeName, bool nonPublic)
	{
		if (null != TestSupportAssembly)
		{
			return InstantiateTypeFromSupportAssembly(TestSupportAssembly.GetType(typeName), nonPublic);
		}
		return null;
	}

	private static object InstantiateTypeFromSupportAssembly(Type instanceType, bool nonPublic)
	{
		if (null != instanceType && null != TestSupportAssembly)
		{
			try
			{
				return Activator.CreateInstance(instanceType, nonPublic);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6956252u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.High, "TestLayerHelper.InstantiateTypeFromSupportAssembly: unexpected exception {0}.", ex.ToString());
			}
		}
		return null;
	}

	private static Assembly LoadTestSupportAssembly()
	{
		if (DoNotLoadTestSupportAssembly)
		{
			return null;
		}
		Assembly assembly = null;
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		assembly = assemblies.SingleOrDefault((Assembly a) => string.Equals(a.FullName, "Microsoft.Office.Access.Services.TestSupport.dll"));
		if (null == assembly)
		{
			try
			{
				assembly = Assembly.Load("Microsoft.Office.Access.Services.TestSupport, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6956253u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.Medium, "TestLayerHelper.LoadTestSupportAssembly: exception occurred attempting to load the assembly: {0}", ex.ToString());
			}
			if (null != assembly)
			{
				byte[] publicKeyToken = assembly.GetName().GetPublicKeyToken();
				byte[] publicKeyToken2 = Assembly.GetExecutingAssembly().GetName().GetPublicKeyToken();
				if (!publicKeyToken2.SequenceEqual(publicKeyToken))
				{
					assembly = null;
					ULS.SendTraceTag(6956254u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.High, "TestLayerHelper.LoadTestSupportAssembly: found assembly has wrong public key token.");
				}
			}
		}
		return assembly;
	}
}
