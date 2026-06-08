using System;
using System.CodeDom;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A9 RID: 14249
	internal sealed class FieldAccessorModifier
	{
		// Token: 0x06020FE6 RID: 135142 RVA: 0x00B6F42C File Offset: 0x00B6D62C
		public FieldAccessorModifier(CodeNamespace codeNamespace)
		{
			this.proxyNamespace = codeNamespace;
		}

		// Token: 0x06020FE7 RID: 135143 RVA: 0x00B6F454 File Offset: 0x00B6D654
		public void Modify()
		{
			if (this.proxyNamespace.Types == null)
			{
				return;
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>(4);
			foreach (object obj in this.proxyNamespace.Types)
			{
				CodeTypeDeclaration codeTypeDeclaration = (CodeTypeDeclaration)obj;
				this.CollectDataContractsAndValueTypes(codeTypeDeclaration, dictionary, this.discoveredDataContracts);
			}
			SortedDictionary<int, List<CodeTypeDeclaration>> sortedDictionary = new SortedDictionary<int, List<CodeTypeDeclaration>>();
			foreach (CodeTypeDeclaration codeTypeDeclaration2 in this.discoveredDataContracts.Values)
			{
				int num = this.CodeTypeDeclarationClassDepth(codeTypeDeclaration2);
				if (!sortedDictionary.ContainsKey(num))
				{
					sortedDictionary[num] = new List<CodeTypeDeclaration>();
				}
				sortedDictionary[num].Add(codeTypeDeclaration2);
			}
			Dictionary<string, CodeTypeDeclaration> dictionary2 = new Dictionary<string, CodeTypeDeclaration>(this.discoveredDataContracts.Count);
			foreach (List<CodeTypeDeclaration> list in sortedDictionary.Values)
			{
				foreach (CodeTypeDeclaration codeTypeDeclaration3 in list)
				{
					FieldAccessorMethodGenerator fieldAccessorMethodGenerator = new FieldAccessorMethodGenerator(this.proxyNamespace.Name, codeTypeDeclaration3, dictionary, dictionary2);
					codeTypeDeclaration3.BaseTypes.Add(fieldAccessorMethodGenerator.GetInterface());
					codeTypeDeclaration3.Members.Add(fieldAccessorMethodGenerator.GenerateGetFieldMethod());
					codeTypeDeclaration3.Members.Add(fieldAccessorMethodGenerator.GenerateSetFieldMethod());
					dictionary2[this.GetQualifiedName(codeTypeDeclaration3)] = codeTypeDeclaration3;
				}
			}
		}

		// Token: 0x06020FE8 RID: 135144 RVA: 0x00B6F63C File Offset: 0x00B6D83C
		public static string RetrieveBaseTypeName(string @namespace, string baseTypeName)
		{
			string text = @namespace + ".";
			string text2;
			if (baseTypeName.StartsWith(text, StringComparison.Ordinal))
			{
				text2 = baseTypeName.Substring(text.Length);
			}
			else
			{
				text2 = baseTypeName;
			}
			return text2;
		}

		// Token: 0x06020FE9 RID: 135145 RVA: 0x00B6F674 File Offset: 0x00B6D874
		private int CodeTypeDeclarationClassDepth(CodeTypeDeclaration ctd)
		{
			string text = FieldAccessorModifier.RetrieveBaseTypeName(this.proxyNamespace.Name, ctd.Name);
			if (this.dataContractDepths.ContainsKey(text))
			{
				return this.dataContractDepths[text];
			}
			int num = 1;
			foreach (object obj in ctd.BaseTypes)
			{
				CodeTypeReference codeTypeReference = (CodeTypeReference)obj;
				string text2 = FieldAccessorModifier.RetrieveBaseTypeName(this.proxyNamespace.Name, codeTypeReference.BaseType);
				if (this.discoveredDataContracts.ContainsKey(text2))
				{
					num += this.CodeTypeDeclarationClassDepth(this.discoveredDataContracts[text2]);
					break;
				}
			}
			this.dataContractDepths.Add(text, num);
			return num;
		}

		// Token: 0x06020FEA RID: 135146 RVA: 0x00B6F74C File Offset: 0x00B6D94C
		private string GetQualifiedName(CodeTypeDeclaration ctd)
		{
			return ctd.Name;
		}

		// Token: 0x06020FEB RID: 135147 RVA: 0x00B6F754 File Offset: 0x00B6D954
		private static CodeTypeDeclaration MergePartialClassesMembers(CodeTypeDeclaration primaryClass, CodeTypeDeclaration secondaryClass)
		{
			primaryClass.Members.AddRange(secondaryClass.Members);
			secondaryClass.Members.Clear();
			return primaryClass;
		}

		// Token: 0x06020FEC RID: 135148 RVA: 0x00B6F774 File Offset: 0x00B6D974
		private void CollectDataContractsAndValueTypes(CodeTypeDeclaration codeTypeDeclaration, Dictionary<string, bool> valueTypesDefinedInService, Dictionary<string, CodeTypeDeclaration> alreadyFoundDataContracts)
		{
			if (codeTypeDeclaration != null)
			{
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
						string qualifiedName = this.GetQualifiedName(codeTypeDeclaration);
						if (codeTypeDeclaration.IsEnum || codeTypeDeclaration.IsStruct)
						{
							valueTypesDefinedInService[qualifiedName] = true;
						}
						else
						{
							CodeTypeDeclaration codeTypeDeclaration2 = codeTypeDeclaration;
							if (alreadyFoundDataContracts.ContainsKey(qualifiedName))
							{
								codeTypeDeclaration2 = FieldAccessorModifier.MergePartialClassesMembers(alreadyFoundDataContracts[qualifiedName], codeTypeDeclaration2);
							}
							alreadyFoundDataContracts[qualifiedName] = codeTypeDeclaration2;
						}
					}
				}
				foreach (object obj in codeTypeDeclaration.Members)
				{
					CodeTypeMember codeTypeMember = (CodeTypeMember)obj;
					CodeTypeDeclaration codeTypeDeclaration3 = codeTypeMember as CodeTypeDeclaration;
					if (codeTypeDeclaration3 != null && (codeTypeDeclaration3.IsStruct || codeTypeDeclaration3.IsEnum))
					{
						this.CollectDataContractsAndValueTypes(codeTypeDeclaration3, valueTypesDefinedInService, alreadyFoundDataContracts);
					}
				}
			}
		}

		// Token: 0x0401AC00 RID: 109568
		private const string NonDataContractBaseType = "System.ServiceModel.ClientBase`1";

		// Token: 0x0401AC01 RID: 109569
		private const string NonDataContractBdcBaseType = "Microsoft.BusinessData.SystemSpecific.Wcf.BdcClientBase`1";

		// Token: 0x0401AC02 RID: 109570
		private CodeNamespace proxyNamespace;

		// Token: 0x0401AC03 RID: 109571
		private Dictionary<string, int> dataContractDepths = new Dictionary<string, int>();

		// Token: 0x0401AC04 RID: 109572
		private Dictionary<string, CodeTypeDeclaration> discoveredDataContracts = new Dictionary<string, CodeTypeDeclaration>();
	}
}
