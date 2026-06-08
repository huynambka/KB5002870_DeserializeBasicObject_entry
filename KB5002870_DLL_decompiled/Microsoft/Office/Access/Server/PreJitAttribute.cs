using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class PreJitAttribute : Attribute
{
	internal PreJitAttribute()
	{
	}

	internal static void ProcessAssemblyByType(Type type)
	{
		Assembly assembly = type.Assembly;
		Process(assembly);
	}

	internal static void Process(Assembly assembly)
	{
		TimeStamp timeStamp = new TimeStamp(stamp: true);
		ULS.SendTraceTag(5276630u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "PreJitAttribute.Process: Analyzing assembly {0}.", assembly.FullName);
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			ProcessMethodsInType(type);
		}
		ULS.SendTraceTag(5276631u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "PreJitAttribute.Process: Finished analyzing assembly. Took {0} seconds.", (int)timeStamp.GetAge().TotalSeconds);
	}

	internal static void ProcessMethodsInType(Type type)
	{
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			object[] customAttributes = methodInfo.GetCustomAttributes(typeof(PreJitAttribute), inherit: true);
			if (customAttributes.Length > 0)
			{
				ULS.SendTraceTag(5276632u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "PreJitAttribute.Process: Prejitting {0}.{1}.", type.Name, methodInfo.Name);
				RuntimeHelpers.PrepareMethod(methodInfo.MethodHandle);
			}
		}
	}
}
