using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

public class FunctionFactory : IFunctionFactory
{
	private static string componentName = typeof(FunctionFactory).FullName;

	private readonly object functionLock = new object();

	private readonly IDictionary<Type, FunctionClassInfoAttribute> functionClassInfos = new Dictionary<Type, FunctionClassInfoAttribute>();

	public IEnumerable<FunctionClassInfoAttribute> FunctionClassInfo
	{
		get
		{
			List<FunctionClassInfoAttribute> list = new List<FunctionClassInfoAttribute>();
			lock (functionLock)
			{
				list.AddRange(functionClassInfos.Values);
			}
			return new ReadOnlyCollection<FunctionClassInfoAttribute>(list);
		}
	}

	public void AddFunctions(IFunctionPlugInBinder binderToAdd)
	{
		IList<FunctionClassInfoAttribute> list = binderToAdd.FunctionBinder();
		foreach (FunctionClassInfoAttribute item in list)
		{
			lock (functionLock)
			{
				if (functionClassInfos.ContainsKey(item.FunctionType))
				{
					ULS.SendTraceTag(2241435u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)100, string.Concat(componentName, " : Function ", item.FunctionType, " is already registered. Re-registeriing "));
					functionClassInfos.Remove(item.FunctionType);
					FunctionBinder.RemoveParserType(item.FunctionType);
				}
				functionClassInfos.Add(item.FunctionType, item);
				FunctionBinder.AddParserType(item.FunctionType);
			}
		}
	}

	public void RemoveFunctions(IFunctionPlugInBinder binderToRemove)
	{
		IList<FunctionClassInfoAttribute> list = binderToRemove.FunctionBinder();
		foreach (FunctionClassInfoAttribute item in list)
		{
			lock (functionLock)
			{
				if (!functionClassInfos.ContainsKey(item.FunctionType))
				{
					ULS.SendTraceTag(2241436u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)100, string.Concat(componentName, " : Function ", item.FunctionType, " is already unregistered. Ignoring !!"));
				}
				else
				{
					functionClassInfos.Remove(item.FunctionType);
					FunctionBinder.RemoveParserType(item.FunctionType);
				}
			}
		}
	}
}
