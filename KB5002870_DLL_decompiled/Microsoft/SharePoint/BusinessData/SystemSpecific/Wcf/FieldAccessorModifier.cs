using System;
using System.CodeDom;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal sealed class FieldAccessorModifier
{
	private const string NonDataContractBaseType = "System.ServiceModel.ClientBase`1";

	private const string NonDataContractBdcBaseType = "Microsoft.BusinessData.SystemSpecific.Wcf.BdcClientBase`1";

	private CodeNamespace proxyNamespace;

	private Dictionary<string, int> dataContractDepths = new Dictionary<string, int>();

	private Dictionary<string, CodeTypeDeclaration> discoveredDataContracts = new Dictionary<string, CodeTypeDeclaration>();

	public FieldAccessorModifier(CodeNamespace codeNamespace)
	{
		proxyNamespace = codeNamespace;
	}

	public void Modify()
	{
		if (proxyNamespace.Types == null)
		{
			return;
		}
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(4);
		foreach (CodeTypeDeclaration type in proxyNamespace.Types)
		{
			CollectDataContractsAndValueTypes(type, dictionary, discoveredDataContracts);
		}
		SortedDictionary<int, List<CodeTypeDeclaration>> sortedDictionary = new SortedDictionary<int, List<CodeTypeDeclaration>>();
		foreach (CodeTypeDeclaration value in discoveredDataContracts.Values)
		{
			int key = CodeTypeDeclarationClassDepth(value);
			if (!sortedDictionary.ContainsKey(key))
			{
				sortedDictionary[key] = new List<CodeTypeDeclaration>();
			}
			sortedDictionary[key].Add(value);
		}
		Dictionary<string, CodeTypeDeclaration> dictionary2 = new Dictionary<string, CodeTypeDeclaration>(discoveredDataContracts.Count);
		foreach (List<CodeTypeDeclaration> value2 in sortedDictionary.Values)
		{
			foreach (CodeTypeDeclaration item in value2)
			{
				FieldAccessorMethodGenerator fieldAccessorMethodGenerator = new FieldAccessorMethodGenerator(proxyNamespace.Name, item, dictionary, dictionary2);
				item.BaseTypes.Add(fieldAccessorMethodGenerator.GetInterface());
				item.Members.Add(fieldAccessorMethodGenerator.GenerateGetFieldMethod());
				item.Members.Add(fieldAccessorMethodGenerator.GenerateSetFieldMethod());
				dictionary2[GetQualifiedName(item)] = item;
			}
		}
	}

	public static string RetrieveBaseTypeName(string @namespace, string baseTypeName)
	{
		string text = @namespace + ".";
		string text2 = null;
		if (baseTypeName.StartsWith(text, StringComparison.Ordinal))
		{
			return baseTypeName.Substring(text.Length);
		}
		return baseTypeName;
	}

	private int CodeTypeDeclarationClassDepth(CodeTypeDeclaration ctd)
	{
		string key = RetrieveBaseTypeName(proxyNamespace.Name, ctd.Name);
		if (dataContractDepths.ContainsKey(key))
		{
			return dataContractDepths[key];
		}
		int num = 1;
		foreach (CodeTypeReference baseType in ctd.BaseTypes)
		{
			string key2 = RetrieveBaseTypeName(proxyNamespace.Name, baseType.BaseType);
			if (discoveredDataContracts.ContainsKey(key2))
			{
				num += CodeTypeDeclarationClassDepth(discoveredDataContracts[key2]);
				break;
			}
		}
		dataContractDepths.Add(key, num);
		return num;
	}

	private string GetQualifiedName(CodeTypeDeclaration ctd)
	{
		return ctd.Name;
	}

	private static CodeTypeDeclaration MergePartialClassesMembers(CodeTypeDeclaration primaryClass, CodeTypeDeclaration secondaryClass)
	{
		primaryClass.Members.AddRange(secondaryClass.Members);
		secondaryClass.Members.Clear();
		return primaryClass;
	}

	private void CollectDataContractsAndValueTypes(CodeTypeDeclaration codeTypeDeclaration, Dictionary<string, bool> valueTypesDefinedInService, Dictionary<string, CodeTypeDeclaration> alreadyFoundDataContracts)
	{
		if (codeTypeDeclaration == null)
		{
			return;
		}
		if (codeTypeDeclaration.BaseTypes != null)
		{
			bool flag = true;
			for (int i = 0; i < codeTypeDeclaration.BaseTypes.Count; i++)
			{
				if (codeTypeDeclaration.BaseTypes[i].BaseType != null && (string.CompareOrdinal(codeTypeDeclaration.BaseTypes[i].BaseType, "System.ServiceModel.ClientBase`1") == 0 || string.CompareOrdinal(codeTypeDeclaration.BaseTypes[i].BaseType, "Microsoft.BusinessData.SystemSpecific.Wcf.BdcClientBase`1") == 0))
				{
					flag = false;
				}
			}
			if (flag && !codeTypeDeclaration.IsInterface)
			{
				string qualifiedName = GetQualifiedName(codeTypeDeclaration);
				if (codeTypeDeclaration.IsEnum || codeTypeDeclaration.IsStruct)
				{
					valueTypesDefinedInService[qualifiedName] = true;
				}
				else
				{
					CodeTypeDeclaration codeTypeDeclaration2 = codeTypeDeclaration;
					if (alreadyFoundDataContracts.ContainsKey(qualifiedName))
					{
						codeTypeDeclaration2 = MergePartialClassesMembers(alreadyFoundDataContracts[qualifiedName], codeTypeDeclaration2);
					}
					alreadyFoundDataContracts[qualifiedName] = codeTypeDeclaration2;
				}
			}
		}
		foreach (CodeTypeMember member in codeTypeDeclaration.Members)
		{
			if (member is CodeTypeDeclaration codeTypeDeclaration3 && (codeTypeDeclaration3.IsStruct || codeTypeDeclaration3.IsEnum))
			{
				CollectDataContractsAndValueTypes(codeTypeDeclaration3, valueTypesDefinedInService, alreadyFoundDataContracts);
			}
		}
	}
}
