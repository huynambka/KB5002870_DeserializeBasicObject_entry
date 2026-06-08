using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RuleInterpretingTypeReflector : MarshalByRefObject, ITypeReflector
{
	private ITypeReflector internalTypeReflector;

	private static IDictionary<long, InterpretedRule[]> LobSystemSpecificRules = new Dictionary<long, InterpretedRule[]>();

	private InterpretedRule[] specificRules;

	private static object syncRoot = new object();

	public ITypeReflector InternalTypeReflector => internalTypeReflector;

	internal RuleInterpretingTypeReflector(ITypeReflector wrap, ILobSystemStruct system, INamedPropertyDictionary properties)
	{
		internalTypeReflector = wrap;
		if (LobSystemSpecificRules.TryGetValue(((IMetadataStruct)system).Id, out specificRules))
		{
			return;
		}
		lock (syncRoot)
		{
			if (LobSystemSpecificRules.TryGetValue(((IMetadataStruct)system).Id, out specificRules))
			{
				return;
			}
			List<InterpretedRule> list = new List<InterpretedRule>(2);
			object obj = default(object);
			if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("NormalizeEmptyStringsAndNull", ref obj))
			{
				if ("ToNull".Equals(obj))
				{
					list.Add(new StringNormalize(bdcnull: true, backendNull: true));
				}
				else if ("ToEmptyString".Equals(obj))
				{
					list.Add(new StringNormalize(bdcnull: false, backendNull: false));
				}
				else if ("BackEndEmptyStringToNull".Equals(obj))
				{
					list.Add(new StringNormalize(bdcnull: true, backendNull: false));
				}
				else if ("BackEndNullToEmptyString".Equals(obj))
				{
					list.Add(new StringNormalize(bdcnull: false, backendNull: true));
				}
			}
			if (list.Count > 0)
			{
				specificRules = list.ToArray();
			}
			LobSystemSpecificRules[((IMetadataStruct)system).Id] = specificRules;
		}
	}

	internal static bool HasRulesForSystem(ILobSystemStruct system, INamedPropertyDictionary properties)
	{
		if (!LobSystemSpecificRules.ContainsKey(((IMetadataStruct)system).Id))
		{
			return ((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("NormalizeEmptyStringsAndNull");
		}
		return true;
	}

	private static InterpretedRule[] GetRulesForTypeDescriptor(ITypeDescriptor td)
	{
		if (td is ITypeDescriptorInternal typeDescriptorInternal)
		{
			return typeDescriptorInternal.Rules;
		}
		return null;
	}

	private object ApplyRulesBackwards(object input, ITypeDescriptor td)
	{
		InterpretedRule[] rulesForTypeDescriptor = GetRulesForTypeDescriptor(td);
		Exception ex = null;
		try
		{
			if (specificRules != null)
			{
				for (int num = specificRules.Length - 1; num >= 0; num--)
				{
					if (specificRules[num].CanApplyToType(internalTypeReflector.GetDotNetType(td)))
					{
						specificRules[num].ReverseApply(ref input);
					}
				}
			}
			if (rulesForTypeDescriptor != null)
			{
				for (int num2 = rulesForTypeDescriptor.Length - 1; num2 >= 0; num2--)
				{
					rulesForTypeDescriptor[num2].ReverseApply(ref input);
				}
			}
		}
		catch (ArgumentNullException ex2)
		{
			ex = ex2;
		}
		catch (FormatException ex3)
		{
			ex = ex3;
		}
		catch (OverflowException ex4)
		{
			ex = ex4;
		}
		catch (InvalidCastException ex5)
		{
			ex = ex5;
		}
		catch (ArgumentOutOfRangeException ex6)
		{
			ex = ex6;
		}
		catch (ArgumentException ex7)
		{
			ex = ex7;
		}
		if (ex != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_Fail"), ((IMetadataStruct)td).Name, ((IMetadataStruct)td.GetParameter()).Name, ((IMetadataStruct)td.GetParameter().GetMethod()).Name, ((IMetadataStruct)td.GetParameter().GetMethod().GetDataClass()).Name, td.GetParameter().GetMethod().GetDataClass()
				.Namespace, ex.Message), ex);
			}
			return input;
		}

		private object ApplyRulesForward(object input, ITypeDescriptor td)
		{
			InterpretedRule[] rulesForTypeDescriptor = GetRulesForTypeDescriptor(td);
			Exception ex = null;
			try
			{
				if (specificRules != null)
				{
					for (int i = 0; i < specificRules.Length; i++)
					{
						if (specificRules[i].CanApplyToType(internalTypeReflector.GetDotNetType(td)))
						{
							specificRules[i].Apply(ref input);
						}
					}
				}
				if (rulesForTypeDescriptor != null)
				{
					for (int j = 0; j < rulesForTypeDescriptor.Length; j++)
					{
						rulesForTypeDescriptor[j].Apply(ref input);
					}
				}
			}
			catch (ArgumentNullException ex2)
			{
				ex = ex2;
			}
			catch (FormatException ex3)
			{
				ex = ex3;
			}
			catch (OverflowException ex4)
			{
				ex = ex4;
			}
			catch (InvalidCastException ex5)
			{
				ex = ex5;
			}
			catch (ArgumentOutOfRangeException ex6)
			{
				ex = ex6;
			}
			catch (ArgumentException ex7)
			{
				ex = ex7;
			}
			if (ex != null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_Fail"), ((IMetadataStruct)td).Name, ((IMetadataStruct)td.GetParameter()).Name, ((IMetadataStruct)td.GetParameter().GetMethod()).Name, ((IMetadataStruct)td.GetParameter().GetMethod().GetDataClass()).Name, td.GetParameter().GetMethod().GetDataClass()
					.Namespace, ex.Message), ex);
				}
				return input;
			}

			private static Type ApplyRulesForwardForType(Type input, ITypeDescriptor td)
			{
				InterpretedRule[] rulesForTypeDescriptor = GetRulesForTypeDescriptor(td);
				return ApplyRulesForwardForType(input, rulesForTypeDescriptor);
			}

			internal static Type ApplyRulesForwardForType(Type input, InterpretedRule[] rules)
			{
				if (rules != null)
				{
					for (int i = 0; i < rules.Length; i++)
					{
						rules[i].ApplyToType(ref input);
					}
				}
				return input;
			}

			public object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance)
			{
				object input = internalTypeReflector.Instantiate(typeDescriptor, methodInstance);
				return ApplyRulesForward(input, typeDescriptor);
			}

			public object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size, IMethodInstance methodInstance)
			{
				object input = internalTypeReflector.Instantiate(collectionTypeDescriptor, size, methodInstance);
				return ApplyRulesForward(input, collectionTypeDescriptor);
			}

			public object Instantiate(ITypeDescriptor typeDescriptor)
			{
				object input = internalTypeReflector.Instantiate(typeDescriptor);
				return ApplyRulesForward(input, typeDescriptor);
			}

			public object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size)
			{
				object input = internalTypeReflector.Instantiate(collectionTypeDescriptor, size);
				return ApplyRulesForward(input, collectionTypeDescriptor);
			}

			public object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
			{
				object obj = ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
				object input = internalTypeReflector.Get(typeDescriptor, instanceRootTypeDescriptor, obj);
				return ApplyRulesForward(input, typeDescriptor);
			}

			public object Get(ITypeDescriptor collectionTypeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance, int index)
			{
				object obj = ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
				object input = internalTypeReflector.Get(collectionTypeDescriptor, instanceRootTypeDescriptor, obj, index);
				return ApplyRulesForward(input, collectionTypeDescriptor);
			}

			public void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value)
			{
				object obj = ApplyRulesBackwards(value, typeDescriptor);
				object input = null;
				if (((IMetadataStruct)typeDescriptor).Id != ((IMetadataStruct)instanceRootTypeDescriptor).Id)
				{
					input = ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
				}
				internalTypeReflector.Set(typeDescriptor, instanceRootTypeDescriptor, ref input, obj);
				instance = ApplyRulesForward(input, instanceRootTypeDescriptor);
			}

			public void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value, int index)
			{
				object obj = ApplyRulesBackwards(value, typeDescriptor);
				object input = ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
				internalTypeReflector.Set(typeDescriptor, instanceRootTypeDescriptor, ref input, obj, index);
				instance = ApplyRulesForward(input, instanceRootTypeDescriptor);
			}

			public object ConvertToBackEnd(ITypeDescriptor typeDescriptor, object value)
			{
				return ApplyRulesBackwards(value, typeDescriptor);
			}

			public object ConvertToFrontEnd(ITypeDescriptor typeDescriptor, object value)
			{
				return ApplyRulesForward(value, typeDescriptor);
			}

			public Type GetRealDotNetType(ITypeDescriptor typeDescriptor)
			{
				return internalTypeReflector.GetDotNetType(typeDescriptor);
			}

			public int GetCollectionSize(ITypeDescriptor collectionTypeDescriptor, object instance)
			{
				object obj = ApplyRulesBackwards(instance, collectionTypeDescriptor);
				return internalTypeReflector.GetCollectionSize(collectionTypeDescriptor, obj);
			}

			public Type GetDotNetType(ITypeDescriptor typeDescriptor)
			{
				Type dotNetType = internalTypeReflector.GetDotNetType(typeDescriptor);
				return ApplyRulesForwardForType(dotNetType, typeDescriptor);
			}

			public Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
			{
				return internalTypeReflector.ResolveDotNetType(abstractTypeName, lobSystemStruct);
			}

			internal static object GetParameterRootValue(ITypeDescriptor typeDescriptor, object rawValue)
			{
				IParameter parameter = typeDescriptor.GetParameter();
				if (parameter.TypeReflector is RuleInterpretingTypeReflector ruleInterpretingTypeReflector)
				{
					object value = ruleInterpretingTypeReflector.InternalTypeReflector.Get(typeDescriptor, typeDescriptor, rawValue);
					return ruleInterpretingTypeReflector.ConvertToFrontEnd(typeDescriptor, value);
				}
				return parameter.TypeReflector.Get(typeDescriptor, typeDescriptor, rawValue);
			}

			internal static object SetParameterRootValue(ITypeDescriptor typeDescriptor, object processedValue)
			{
				IParameter parameter = typeDescriptor.GetParameter();
				if (parameter.TypeReflector is RuleInterpretingTypeReflector ruleInterpretingTypeReflector)
				{
					ruleInterpretingTypeReflector.InternalTypeReflector.Set(typeDescriptor, typeDescriptor, ref processedValue, processedValue);
					return ruleInterpretingTypeReflector.ConvertToBackEnd(typeDescriptor, processedValue);
				}
				parameter.TypeReflector.Set(typeDescriptor, typeDescriptor, ref processedValue, processedValue);
				return processedValue;
			}
		}
