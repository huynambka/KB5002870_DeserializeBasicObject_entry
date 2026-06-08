using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

internal class FunctionPlugInBinder : IFunctionPlugInBinder
{
	private readonly IList<FunctionClassInfoAttribute> functionClasses = new List<FunctionClassInfoAttribute>();

	public IList<FunctionClassInfoAttribute> FunctionClasses => functionClasses;

	public Func<IList<FunctionClassInfoAttribute>> FunctionBinder => () => FunctionClasses;

	internal void ExtractAttributes(Assembly assembly)
	{
		IEnumerable<Type> enumerable = from typ in assembly.GetTypes()
			where typ.GetCustomAttributes(typeof(FunctionClassInfoAttribute), inherit: false).Length == 1
			select typ;
		foreach (Type item in enumerable)
		{
			if (!(item.GetCustomAttributes(typeof(FunctionClassInfoAttribute), inherit: false)[0] is FunctionClassInfoAttribute functionClassInfoAttribute))
			{
				throw new ArgumentException("Function class must annotate with FunctionClassInfoAttribute");
			}
			functionClasses.Add(functionClassInfoAttribute);
			IEnumerable<MethodInfo> enumerable2 = from method in item.GetMethods(BindingFlags.Static | BindingFlags.Public)
				where method.GetCustomAttributes(typeof(FunctionInfoAttribute), inherit: false).Length == 1
				select method;
			foreach (MethodInfo item2 in enumerable2)
			{
				if (!(item2.GetCustomAttributes(typeof(FunctionInfoAttribute), inherit: false)[0] is FunctionInfoAttribute functionInfoAttribute))
				{
					throw new ArgumentException("Function method must annotate with FunctionInfoAttribute");
				}
				functionClassInfoAttribute.AddFunction(functionInfoAttribute);
				IEnumerable<ParameterInfo> enumerable3 = from param in item2.GetParameters()
					where param.GetCustomAttributes(typeof(FunctionParameterInfoAttribute), inherit: false).Length == 1
					select param;
				foreach (ParameterInfo item3 in enumerable3)
				{
					if (!(item3.GetCustomAttributes(typeof(FunctionParameterInfoAttribute), inherit: false)[0] is FunctionParameterInfoAttribute parameter))
					{
						throw new ArgumentException("Parameter must annotate with FunctionParameterInfoAttribute");
					}
					functionInfoAttribute.AddFunctionParameter(parameter);
				}
			}
		}
	}
}
