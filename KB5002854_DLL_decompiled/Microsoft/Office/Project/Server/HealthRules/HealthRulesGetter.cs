using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.HealthRules.Database;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class HealthRulesGetter<TRuleDataType, TRuleContextDataType> where TRuleDataType : class
{
	private readonly TRuleContextDataType _context;

	protected HealthRulesGetter(TRuleContextDataType context)
	{
		_context = context;
	}

	public static HealthRulesGetter<TRuleDataType, TRuleContextDataType> GetInstance(TRuleContextDataType databaseContext)
	{
		return new HealthRulesGetter<TRuleDataType, TRuleContextDataType>(databaseContext);
	}

	public IEnumerable<TRuleDataType> GetRules()
	{
		Assembly[] assemblyList;
		try
		{
			ULS.SendTraceTag(1622424u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Getting the executing assembly");
			assemblyList = new Assembly[1] { Assembly.GetExecutingAssembly() };
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1622425u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[DbHealthCheck] Exception when retreiving assemblies to scan for health rules: {0}", ex);
			throw;
		}
		return GetRulesFromAssemblyList(assemblyList);
	}

	private IEnumerable<TRuleDataType> GetRulesFromAssemblyList(IEnumerable<Assembly> assemblyList)
	{
		foreach (Assembly assembly in assemblyList)
		{
			foreach (TRuleDataType item in GetRulesFromAssembly(assembly))
			{
				yield return item;
			}
		}
	}

	private IEnumerable<TRuleDataType> GetRulesFromAssembly(Assembly assembly)
	{
		ULS.SendTraceTag(1622426u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Loading all the types in: {0}", assembly.FullName);
		Type[] listOfAvailableTypes;
		try
		{
			listOfAvailableTypes = assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			ULS.SendTraceTag(1622427u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Warning: Not all types in '{0}' could be resolved", assembly.FullName);
			Exception[] loaderExceptions = ex.LoaderExceptions;
			for (int i = 0; i < loaderExceptions.Length; i++)
			{
				_ = loaderExceptions[i];
				ULS.SendTraceTag(1622428u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Assembly resolve exception: {0}", ex);
			}
			listOfAvailableTypes = ex.Types;
		}
		foreach (Type type in listOfAvailableTypes.Where((Type t) => t != null))
		{
			if (type.IsAbstract || !type.IsSubclassOf(typeof(TRuleDataType)))
			{
				continue;
			}
			ULS.SendTraceTag(1622429u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Rule '{0}' found", type.FullName);
			ConstructorInfo constructor = type.GetConstructor(new Type[1] { typeof(TRuleContextDataType) });
			if (constructor != null)
			{
				ULS.SendTraceTag(1622430u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Invoking constructor for rule '{0}'", type.FullName);
				TRuleDataType ruleInstance;
				try
				{
					ruleInstance = constructor.Invoke(new object[1] { _context }) as TRuleDataType;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1622431u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[DbHealthCheck] Exception when calling the constructor for rule '{0}': {1}", type.FullName, PreprocessException(ex2));
					throw;
				}
				if (ruleInstance != null)
				{
					yield return ruleInstance;
					continue;
				}
				ULS.SendTraceTag(1622432u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] The call to the constructor for rule '{0}' failed", type.FullName);
			}
			else
			{
				ULS.SendTraceTag(1622433u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "[DbHealthCheck] Warning: Rule '{0}' does not have a constructor with a single '{1}' argument. Skipping!", type.FullName, typeof(IDatabaseHealthRuleContext).FullName);
			}
		}
	}

	private object PreprocessException(Exception ex)
	{
		if (ex is TargetInvocationException ex2)
		{
			return ex2.InnerException ?? ex2;
		}
		return ex;
	}
}
