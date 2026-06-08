using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003619 RID: 13849
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class RuleInterpretingTypeReflector : MarshalByRefObject, ITypeReflector
	{
		// Token: 0x0602034B RID: 131915 RVA: 0x00B29484 File Offset: 0x00B27684
		internal RuleInterpretingTypeReflector(ITypeReflector wrap, ILobSystemStruct system, INamedPropertyDictionary properties)
		{
			this.internalTypeReflector = wrap;
			if (!RuleInterpretingTypeReflector.LobSystemSpecificRules.TryGetValue(system.Id, out this.specificRules))
			{
				lock (RuleInterpretingTypeReflector.syncRoot)
				{
					if (!RuleInterpretingTypeReflector.LobSystemSpecificRules.TryGetValue(system.Id, out this.specificRules))
					{
						List<InterpretedRule> list = new List<InterpretedRule>(2);
						object obj2;
						if (properties.TryGetValue("NormalizeEmptyStringsAndNull", out obj2))
						{
							if ("ToNull".Equals(obj2))
							{
								list.Add(new StringNormalize(true, true));
							}
							else if ("ToEmptyString".Equals(obj2))
							{
								list.Add(new StringNormalize(false, false));
							}
							else if ("BackEndEmptyStringToNull".Equals(obj2))
							{
								list.Add(new StringNormalize(true, false));
							}
							else if ("BackEndNullToEmptyString".Equals(obj2))
							{
								list.Add(new StringNormalize(false, true));
							}
						}
						if (list.Count > 0)
						{
							this.specificRules = list.ToArray();
						}
						RuleInterpretingTypeReflector.LobSystemSpecificRules[system.Id] = this.specificRules;
					}
				}
			}
		}

		// Token: 0x0602034C RID: 131916 RVA: 0x00B295B0 File Offset: 0x00B277B0
		internal static bool HasRulesForSystem(ILobSystemStruct system, INamedPropertyDictionary properties)
		{
			return RuleInterpretingTypeReflector.LobSystemSpecificRules.ContainsKey(system.Id) || properties.ContainsKey("NormalizeEmptyStringsAndNull");
		}

		// Token: 0x0602034D RID: 131917 RVA: 0x00B295D4 File Offset: 0x00B277D4
		private static InterpretedRule[] GetRulesForTypeDescriptor(ITypeDescriptor td)
		{
			ITypeDescriptorInternal typeDescriptorInternal = td as ITypeDescriptorInternal;
			if (typeDescriptorInternal != null)
			{
				return typeDescriptorInternal.Rules;
			}
			return null;
		}

		// Token: 0x0602034E RID: 131918 RVA: 0x00B295F4 File Offset: 0x00B277F4
		private object ApplyRulesBackwards(object input, ITypeDescriptor td)
		{
			InterpretedRule[] rulesForTypeDescriptor = RuleInterpretingTypeReflector.GetRulesForTypeDescriptor(td);
			Exception ex = null;
			try
			{
				if (this.specificRules != null)
				{
					for (int i = this.specificRules.Length - 1; i >= 0; i--)
					{
						if (this.specificRules[i].CanApplyToType(this.internalTypeReflector.GetDotNetType(td)))
						{
							this.specificRules[i].ReverseApply(ref input);
						}
					}
				}
				if (rulesForTypeDescriptor != null)
				{
					for (int j = rulesForTypeDescriptor.Length - 1; j >= 0; j--)
					{
						rulesForTypeDescriptor[j].ReverseApply(ref input);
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
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_Fail"), new object[]
				{
					td.Name,
					td.GetParameter().Name,
					td.GetParameter().GetMethod().Name,
					td.GetParameter().GetMethod().GetDataClass()
						.Name,
					td.GetParameter().GetMethod().GetDataClass()
						.Namespace,
					ex.Message
				}), ex);
			}
			return input;
		}

		// Token: 0x0602034F RID: 131919 RVA: 0x00B29780 File Offset: 0x00B27980
		private object ApplyRulesForward(object input, ITypeDescriptor td)
		{
			InterpretedRule[] rulesForTypeDescriptor = RuleInterpretingTypeReflector.GetRulesForTypeDescriptor(td);
			Exception ex = null;
			try
			{
				if (this.specificRules != null)
				{
					for (int i = 0; i < this.specificRules.Length; i++)
					{
						if (this.specificRules[i].CanApplyToType(this.internalTypeReflector.GetDotNetType(td)))
						{
							this.specificRules[i].Apply(ref input);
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
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_TypeInterpretation_Fail"), new object[]
				{
					td.Name,
					td.GetParameter().Name,
					td.GetParameter().GetMethod().Name,
					td.GetParameter().GetMethod().GetDataClass()
						.Name,
					td.GetParameter().GetMethod().GetDataClass()
						.Namespace,
					ex.Message
				}), ex);
			}
			return input;
		}

		// Token: 0x06020350 RID: 131920 RVA: 0x00B29908 File Offset: 0x00B27B08
		private static Type ApplyRulesForwardForType(Type input, ITypeDescriptor td)
		{
			InterpretedRule[] rulesForTypeDescriptor = RuleInterpretingTypeReflector.GetRulesForTypeDescriptor(td);
			return RuleInterpretingTypeReflector.ApplyRulesForwardForType(input, rulesForTypeDescriptor);
		}

		// Token: 0x06020351 RID: 131921 RVA: 0x00B29924 File Offset: 0x00B27B24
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

		// Token: 0x1700A4F4 RID: 42228
		// (get) Token: 0x06020352 RID: 131922 RVA: 0x00B2994D File Offset: 0x00B27B4D
		public ITypeReflector InternalTypeReflector
		{
			get
			{
				return this.internalTypeReflector;
			}
		}

		// Token: 0x06020353 RID: 131923 RVA: 0x00B29958 File Offset: 0x00B27B58
		public object Instantiate(ITypeDescriptor typeDescriptor, IMethodInstance methodInstance)
		{
			object obj = this.internalTypeReflector.Instantiate(typeDescriptor, methodInstance);
			return this.ApplyRulesForward(obj, typeDescriptor);
		}

		// Token: 0x06020354 RID: 131924 RVA: 0x00B2997C File Offset: 0x00B27B7C
		public object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size, IMethodInstance methodInstance)
		{
			object obj = this.internalTypeReflector.Instantiate(collectionTypeDescriptor, size, methodInstance);
			return this.ApplyRulesForward(obj, collectionTypeDescriptor);
		}

		// Token: 0x06020355 RID: 131925 RVA: 0x00B299A0 File Offset: 0x00B27BA0
		public object Instantiate(ITypeDescriptor typeDescriptor)
		{
			object obj = this.internalTypeReflector.Instantiate(typeDescriptor);
			return this.ApplyRulesForward(obj, typeDescriptor);
		}

		// Token: 0x06020356 RID: 131926 RVA: 0x00B299C4 File Offset: 0x00B27BC4
		public object Instantiate(ITypeDescriptor collectionTypeDescriptor, int size)
		{
			object obj = this.internalTypeReflector.Instantiate(collectionTypeDescriptor, size);
			return this.ApplyRulesForward(obj, collectionTypeDescriptor);
		}

		// Token: 0x06020357 RID: 131927 RVA: 0x00B299E8 File Offset: 0x00B27BE8
		public object Get(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance)
		{
			object obj = this.ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
			object obj2 = this.internalTypeReflector.Get(typeDescriptor, instanceRootTypeDescriptor, obj);
			return this.ApplyRulesForward(obj2, typeDescriptor);
		}

		// Token: 0x06020358 RID: 131928 RVA: 0x00B29A18 File Offset: 0x00B27C18
		public object Get(ITypeDescriptor collectionTypeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, object instance, int index)
		{
			object obj = this.ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
			object obj2 = this.internalTypeReflector.Get(collectionTypeDescriptor, instanceRootTypeDescriptor, obj, index);
			return this.ApplyRulesForward(obj2, collectionTypeDescriptor);
		}

		// Token: 0x06020359 RID: 131929 RVA: 0x00B29A48 File Offset: 0x00B27C48
		public void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value)
		{
			object obj = this.ApplyRulesBackwards(value, typeDescriptor);
			object obj2 = null;
			if (typeDescriptor.Id != instanceRootTypeDescriptor.Id)
			{
				obj2 = this.ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
			}
			this.internalTypeReflector.Set(typeDescriptor, instanceRootTypeDescriptor, ref obj2, obj);
			instance = this.ApplyRulesForward(obj2, instanceRootTypeDescriptor);
		}

		// Token: 0x0602035A RID: 131930 RVA: 0x00B29A94 File Offset: 0x00B27C94
		public void Set(ITypeDescriptor typeDescriptor, ITypeDescriptor instanceRootTypeDescriptor, ref object instance, object value, int index)
		{
			object obj = this.ApplyRulesBackwards(value, typeDescriptor);
			object obj2 = this.ApplyRulesBackwards(instance, instanceRootTypeDescriptor);
			this.internalTypeReflector.Set(typeDescriptor, instanceRootTypeDescriptor, ref obj2, obj, index);
			instance = this.ApplyRulesForward(obj2, instanceRootTypeDescriptor);
		}

		// Token: 0x0602035B RID: 131931 RVA: 0x00B29AD1 File Offset: 0x00B27CD1
		public object ConvertToBackEnd(ITypeDescriptor typeDescriptor, object value)
		{
			return this.ApplyRulesBackwards(value, typeDescriptor);
		}

		// Token: 0x0602035C RID: 131932 RVA: 0x00B29ADB File Offset: 0x00B27CDB
		public object ConvertToFrontEnd(ITypeDescriptor typeDescriptor, object value)
		{
			return this.ApplyRulesForward(value, typeDescriptor);
		}

		// Token: 0x0602035D RID: 131933 RVA: 0x00B29AE5 File Offset: 0x00B27CE5
		public Type GetRealDotNetType(ITypeDescriptor typeDescriptor)
		{
			return this.internalTypeReflector.GetDotNetType(typeDescriptor);
		}

		// Token: 0x0602035E RID: 131934 RVA: 0x00B29AF4 File Offset: 0x00B27CF4
		public int GetCollectionSize(ITypeDescriptor collectionTypeDescriptor, object instance)
		{
			object obj = this.ApplyRulesBackwards(instance, collectionTypeDescriptor);
			return this.internalTypeReflector.GetCollectionSize(collectionTypeDescriptor, obj);
		}

		// Token: 0x0602035F RID: 131935 RVA: 0x00B29B18 File Offset: 0x00B27D18
		public Type GetDotNetType(ITypeDescriptor typeDescriptor)
		{
			Type dotNetType = this.internalTypeReflector.GetDotNetType(typeDescriptor);
			return RuleInterpretingTypeReflector.ApplyRulesForwardForType(dotNetType, typeDescriptor);
		}

		// Token: 0x06020360 RID: 131936 RVA: 0x00B29B39 File Offset: 0x00B27D39
		public Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
		{
			return this.internalTypeReflector.ResolveDotNetType(abstractTypeName, lobSystemStruct);
		}

		// Token: 0x06020361 RID: 131937 RVA: 0x00B29B48 File Offset: 0x00B27D48
		internal static object GetParameterRootValue(ITypeDescriptor typeDescriptor, object rawValue)
		{
			IParameter parameter = typeDescriptor.GetParameter();
			RuleInterpretingTypeReflector ruleInterpretingTypeReflector = parameter.TypeReflector as RuleInterpretingTypeReflector;
			if (ruleInterpretingTypeReflector != null)
			{
				object obj = ruleInterpretingTypeReflector.InternalTypeReflector.Get(typeDescriptor, typeDescriptor, rawValue);
				return ruleInterpretingTypeReflector.ConvertToFrontEnd(typeDescriptor, obj);
			}
			return parameter.TypeReflector.Get(typeDescriptor, typeDescriptor, rawValue);
		}

		// Token: 0x06020362 RID: 131938 RVA: 0x00B29B94 File Offset: 0x00B27D94
		internal static object SetParameterRootValue(ITypeDescriptor typeDescriptor, object processedValue)
		{
			IParameter parameter = typeDescriptor.GetParameter();
			RuleInterpretingTypeReflector ruleInterpretingTypeReflector = parameter.TypeReflector as RuleInterpretingTypeReflector;
			if (ruleInterpretingTypeReflector != null)
			{
				ruleInterpretingTypeReflector.InternalTypeReflector.Set(typeDescriptor, typeDescriptor, ref processedValue, processedValue);
				return ruleInterpretingTypeReflector.ConvertToBackEnd(typeDescriptor, processedValue);
			}
			parameter.TypeReflector.Set(typeDescriptor, typeDescriptor, ref processedValue, processedValue);
			return processedValue;
		}

		// Token: 0x0401A50D RID: 107789
		private ITypeReflector internalTypeReflector;

		// Token: 0x0401A50E RID: 107790
		private static IDictionary<long, InterpretedRule[]> LobSystemSpecificRules = new Dictionary<long, InterpretedRule[]>();

		// Token: 0x0401A50F RID: 107791
		private InterpretedRule[] specificRules;

		// Token: 0x0401A510 RID: 107792
		private static object syncRoot = new object();
	}
}
