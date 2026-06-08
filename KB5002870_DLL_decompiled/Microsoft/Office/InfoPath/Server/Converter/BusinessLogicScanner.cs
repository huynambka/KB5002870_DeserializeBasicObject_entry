using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Xslt;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class BusinessLogicScanner
{
	private sealed class VisitedMethodsTable
	{
		private Dictionary<string, Dictionary<int, MethodBase>> _visitedMethodsPerAssembly = new Dictionary<string, Dictionary<int, MethodBase>>(StringComparer.Ordinal);

		internal void Register(MethodBase method)
		{
			string fullyQualifiedName = method.Module.FullyQualifiedName;
			if (!_visitedMethodsPerAssembly.TryGetValue(fullyQualifiedName, out var value))
			{
				value = new Dictionary<int, MethodBase>();
				_visitedMethodsPerAssembly[fullyQualifiedName] = value;
			}
			if (!value.ContainsKey(method.MetadataToken))
			{
				value.Add(method.MetadataToken, method);
			}
		}

		internal bool IsVisited(MethodBase method)
		{
			string fullyQualifiedName = method.Module.FullyQualifiedName;
			if (_visitedMethodsPerAssembly.TryGetValue(fullyQualifiedName, out var value))
			{
				return value.ContainsKey(method.MetadataToken);
			}
			return false;
		}
	}

	internal delegate bool FieldInfoVisitor(FieldInfo field);

	internal delegate bool MethodInfoVisitor(MethodBase method);

	private string _fullModuleName;

	private ConverterLog _converterLog;

	private VisitedMethodsTable _visited = new VisitedMethodsTable();

	internal BusinessLogicScanner(Module module, ConverterLog converterLog)
	{
		_converterLog = converterLog;
		_fullModuleName = ((module != null) ? module.FullyQualifiedName : null);
	}

	internal IEnumerable<Problem> Analyze(Type mainType, List<RuleBase> rules)
	{
		List<Problem> problems = new List<Problem>();
		VisitFields(mainType, delegate(FieldInfo field)
		{
			foreach (RuleBase rule in rules)
			{
				rule.Check(field, problems);
			}
			return true;
		});
		VisitMethods(mainType, delegate(MethodBase method)
		{
			foreach (RuleBase rule2 in rules)
			{
				rule2.Check(method, problems);
			}
			return true;
		});
		return problems;
	}

	internal void VisitMethods(Type mainType, MethodInfoVisitor methodVisitor)
	{
		MethodInfo[] methods = mainType.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (MethodInfo method in methods)
		{
			VisitMethod(method, methodVisitor);
		}
		ConstructorInfo[] constructors = mainType.GetConstructors(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (ConstructorInfo method2 in constructors)
		{
			VisitMethod(method2, methodVisitor);
		}
	}

	private void VisitMethod(MethodBase method, MethodInfoVisitor methodVisitor)
	{
		if (!_visited.IsVisited(method))
		{
			_visited.Register(method);
			methodVisitor(method);
			if (string.IsNullOrEmpty(_fullModuleName) || method.Module.FullyQualifiedName.Equals(_fullModuleName, StringComparison.Ordinal))
			{
				VisitBody(method, methodVisitor);
			}
		}
	}

	private void VisitBody(MethodBase method, MethodInfoVisitor methodVisitor)
	{
		TokenResolver tokenResolver = new TokenResolver(method);
		MethodBody methodBody = null;
		try
		{
			methodBody = method.GetMethodBody();
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1831887464u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Can not scan code of method:{0}.{1} for incompatibilities with Forms Server. BusinessLogicScanner.VisitBody fails with FileNotFoundException: {2}", method.DeclaringType.FullName, method.Name, ex.Message);
			_converterLog.Add(ConverterLogId.BusinessLogicReferencedOptionalAssemblyNotFound, ConverterLogLocation.NoInformation(), ex.FileName);
		}
		if (methodBody == null)
		{
			return;
		}
		byte[] iLAsByteArray = methodBody.GetILAsByteArray();
		ILReader iLReader = new ILReader(method);
		foreach (ILInstruction item in iLReader)
		{
			switch (item.OpCode.OperandType)
			{
			case OperandType.InlineMethod:
			{
				int uintAt = GetUintAt(iLAsByteArray, item.Offset + item.OpCode.Size);
				MethodBase methodBase = null;
				try
				{
					methodBase = tokenResolver.ResolveMethod(uintAt);
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendTraceTag(1831887465u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Can not scan code of method:{0}.{1} for incompatibilities with Forms Server. BusinessLogicScanner.VisitBody fails with FileNotFoundException: {2}", method.DeclaringType.FullName, method.Name, ex2.Message);
					_converterLog.Add(ConverterLogId.BusinessLogicReferencedOptionalAssemblyNotFound, ConverterLogLocation.NoInformation(), ex2.FileName);
				}
				if (methodBase != null)
				{
					VisitMethod(methodBase, methodVisitor);
				}
				break;
			}
			}
		}
	}

	internal static void VisitFields(Type type, FieldInfoVisitor visitor)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.SetField | BindingFlags.GetProperty | BindingFlags.SetProperty);
		FieldInfo[] array = fields;
		foreach (FieldInfo field in array)
		{
			if (!visitor(field))
			{
				break;
			}
		}
	}

	internal static string MethodFullName(MethodBase method)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(method.DeclaringType.FullName);
		stringBuilder.Append('.');
		if (method.IsConstructor && !method.IsStatic)
		{
			stringBuilder.Append("#ctor");
		}
		else if (!string.IsNullOrEmpty(method.Name))
		{
			stringBuilder.Append(method.Name);
		}
		try
		{
			ParameterInfo[] parameters = method.GetParameters();
			int i = 0;
			for (int num = ((parameters != null) ? parameters.Length : 0); i < num; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				if (parameterInfo != null && !(parameterInfo.ParameterType == null))
				{
					stringBuilder.Append((i == 0) ? '(' : ',');
					stringBuilder.Append(parameterInfo.ParameterType.FullName);
					if (i == num - 1)
					{
						stringBuilder.Append(')');
					}
				}
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1831887466u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Can not scan parameters of method:{0}.{1}. BusinessLogicScanner.MethodFullName fails with FileNotFoundException: {2}", method.DeclaringType.FullName, method.Name, ex.Message);
		}
		return stringBuilder.ToString();
	}

	private static int GetUintAt(byte[] methodBody, int position)
	{
		return methodBody[position] | (methodBody[position + 1] << 8) | (methodBody[position + 2] << 16) | (methodBody[position + 3] << 24);
	}
}
