using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ValidationMethodsManager
{
	public delegate bool ExecuteValidationMethod(IPlatformContext context, MethodInfo method, object[] paramValues, ref IPSError errorsCollector);

	public const BindingFlags MethodFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod;

	private List<KeyValuePair<ValidationMarker, MethodInfo>> ItemValidations;

	private List<KeyValuePair<ValidationMarker, MethodInfo>> GenericValidations;

	internal ValidationMethodsManager()
	{
		ItemValidations = null;
		GenericValidations = null;
		Type[] array = null;
		try
		{
			array = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			array = ex.Types;
		}
		finally
		{
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				if (type == null)
				{
					continue;
				}
				MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod);
				foreach (MethodInfo methodInfo in methods)
				{
					object[] customAttributes = methodInfo.GetCustomAttributes(inherit: false);
					foreach (object obj in customAttributes)
					{
						if (obj is ItemInvariantValidation && CheckSpecificValidationMethodDefinition(methodInfo))
						{
							if (ItemValidations == null)
							{
								ItemValidations = new List<KeyValuePair<ValidationMarker, MethodInfo>>();
							}
							ItemValidations.Add(new KeyValuePair<ValidationMarker, MethodInfo>(obj as ItemInvariantValidation, methodInfo));
						}
						else if (obj is GenericInvariantValidation && CheckGenericValidationMethodDefinition(methodInfo))
						{
							if (GenericValidations == null)
							{
								GenericValidations = new List<KeyValuePair<ValidationMarker, MethodInfo>>();
							}
							GenericValidations.Add(new KeyValuePair<ValidationMarker, MethodInfo>(obj as GenericInvariantValidation, methodInfo));
						}
					}
				}
			}
		}
	}

	public bool FindAndExecuteValidations(IPlatformContext ctx, ValidationStore store, ValidationItemType itemType, Guid itemId, ref IPSError errorsCollector, ExecuteValidationMethod exec)
	{
		if (ItemValidations == null || ItemValidations.Count == 0)
		{
			return false;
		}
		bool result = false;
		foreach (KeyValuePair<ValidationMarker, MethodInfo> itemValidation in ItemValidations)
		{
			if (itemValidation.Key.Matches(store, itemType))
			{
				result = true;
				if (!exec(ctx, itemValidation.Value, GenerateParamValuesArray(ctx, store, itemType, itemId, itemValidation.Value), ref errorsCollector))
				{
					return result;
				}
			}
		}
		return result;
	}

	public bool FindAndExecuteValidations(IPlatformContext ctx, ValidationStore store, ValidationItemType itemType, ref IPSError errorsCollector, ExecuteValidationMethod exec)
	{
		if (GenericValidations == null || GenericValidations.Count == 0)
		{
			return false;
		}
		bool result = false;
		foreach (KeyValuePair<ValidationMarker, MethodInfo> genericValidation in GenericValidations)
		{
			if (genericValidation.Key.Matches(store, itemType))
			{
				result = true;
				if (!exec(ctx, genericValidation.Value, GenerateParamValuesArray(ctx, store, itemType, Guid.Empty, genericValidation.Value), ref errorsCollector))
				{
					return result;
				}
			}
		}
		return result;
	}

	private static object[] GenerateParamValuesArray(IPlatformContext ctx, ValidationStore store, ValidationItemType itemType, Guid itemId, MethodInfo method)
	{
		try
		{
			ParameterInfo[] parameters = method.GetParameters();
			object[] array = new object[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].ParameterType == typeof(IPlatformContext))
				{
					array[i] = ctx;
				}
				else if (parameters[i].ParameterType == typeof(ValidationStore))
				{
					array[i] = store;
				}
				else if (parameters[i].ParameterType == typeof(ValidationItemType))
				{
					array[i] = itemType;
				}
				else if (parameters[i].ParameterType == typeof(Guid))
				{
					array[i] = itemId;
				}
				else
				{
					array[i] = null;
				}
			}
			return array;
		}
		catch
		{
			return new object[0];
		}
	}

	private static bool CheckSpecificValidationMethodDefinition(MethodInfo method)
	{
		ParameterInfo[] parameters = method.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters)
		{
			if (parameterInfo.ParameterType != typeof(Guid) && parameterInfo.ParameterType != typeof(ValidationStore) && parameterInfo.ParameterType != typeof(IPlatformContext))
			{
				return false;
			}
		}
		return true;
	}

	private static bool CheckGenericValidationMethodDefinition(MethodInfo method)
	{
		ParameterInfo[] parameters = method.GetParameters();
		foreach (ParameterInfo parameterInfo in parameters)
		{
			if (parameterInfo.ParameterType != typeof(ValidationStore) && parameterInfo.ParameterType != typeof(IPlatformContext))
			{
				return false;
			}
		}
		return true;
	}
}
