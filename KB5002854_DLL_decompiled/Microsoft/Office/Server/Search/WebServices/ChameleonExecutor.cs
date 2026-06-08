using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonExecutor<ExecutingInterface>
{
	private static Dictionary<string, List<Tuple<MethodInfo, ParameterInfo[]>>> methods;

	static ChameleonExecutor()
	{
		methods = new Dictionary<string, List<Tuple<MethodInfo, ParameterInfo[]>>>();
		Type typeFromHandle = typeof(ExecutingInterface);
		List<Type> list = new List<Type> { typeFromHandle };
		list.AddRange(typeFromHandle.GetInterfaces());
		foreach (Type item in list)
		{
			MethodInfo[] array = item.GetMethods();
			foreach (MethodInfo methodInfo in array)
			{
				if (!methods.ContainsKey(methodInfo.Name))
				{
					methods.Add(methodInfo.Name, new List<Tuple<MethodInfo, ParameterInfo[]>>());
				}
				methods[methodInfo.Name].Add(Tuple.Create(methodInfo, methodInfo.GetParameters()));
			}
		}
	}

	public static ChameleonResponse Execute(ChameleonRequest request, object instance, ChameleonTools.QueryTimer timer = null)
	{
		MethodInfo method = GetMethod(request);
		timer?.Sample("GetMethod");
		try
		{
			object[] array = request.Parameters;
			object p = method.Invoke(instance, array);
			timer?.Sample("InvokeMethod");
			ChameleonResponse chameleonResponse = new ChameleonResponse();
			chameleonResponse.ReturnObject = new ChameleonParameter(p);
			chameleonResponse.Parameters = new ChameleonParameters(array);
			return chameleonResponse;
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException;
		}
	}

	private static MethodInfo GetMethod(ChameleonRequest ec)
	{
		if (ec.Parameters == null)
		{
			throw new ArgumentException("Parameters can not be null");
		}
		if (methods.ContainsKey(ec.Method))
		{
			foreach (Tuple<MethodInfo, ParameterInfo[]> item3 in methods[ec.Method])
			{
				MethodInfo item = item3.Item1;
				ParameterInfo[] item2 = item3.Item2;
				if (item2.Length != ec.Parameters.Count)
				{
					continue;
				}
				bool flag = true;
				for (int i = 0; i < item2.Length; i++)
				{
					if (item2[i].IsOut)
					{
						continue;
					}
					Type type = item2[i].ParameterType;
					if (type.IsByRef)
					{
						type = type.GetElementType();
					}
					if (ec.Parameters[i] == null)
					{
						if (!type.IsValueType || Nullable.GetUnderlyingType(type) != null)
						{
							continue;
						}
					}
					else
					{
						Type type2 = ec.Parameters[i].GetType();
						if (type.IsAssignableFrom(type2))
						{
							continue;
						}
					}
					flag = false;
					break;
				}
				if (flag)
				{
					return item;
				}
			}
		}
		string text = ec.Method;
		if (ec.Parameters != null)
		{
			text = text + " " + ec.Parameters.GetSignature();
		}
		throw new InvalidOperationException("No such method: " + text);
	}
}
