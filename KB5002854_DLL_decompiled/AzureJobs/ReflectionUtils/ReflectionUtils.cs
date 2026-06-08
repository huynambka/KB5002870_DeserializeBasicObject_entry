using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace AzureJobs.ReflectionUtils;

public static class ReflectionUtils
{
	public static IEnumerable<Type> GetDerivedTypes(this Type baseType, Assembly assembly)
	{
		return from t in assembly.GetTypes()
			where t.IsSubclassOf(baseType)
			select t;
	}
}
