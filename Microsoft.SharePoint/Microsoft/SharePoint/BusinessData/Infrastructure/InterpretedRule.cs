using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200360B RID: 13835
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class InterpretedRule : MarshalByRefObject
	{
		// Token: 0x060202EA RID: 131818
		internal abstract void Apply(ref object value);

		// Token: 0x060202EB RID: 131819
		internal abstract void ReverseApply(ref object value);

		// Token: 0x060202EC RID: 131820
		internal abstract void ApplyToType(ref Type type);

		// Token: 0x060202ED RID: 131821
		internal abstract void ApplyToTypeName(ref string typeName);

		// Token: 0x060202EE RID: 131822
		internal abstract bool CanApplyToType(Type type);

		// Token: 0x060202EF RID: 131823 RVA: 0x00B26EFC File Offset: 0x00B250FC
		internal string Serialize()
		{
			string text = this.SpecificSerialization();
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[] { this.TypeCode, text });
		}

		// Token: 0x060202F0 RID: 131824 RVA: 0x00B26F3C File Offset: 0x00B2513C
		internal static InterpretedRule DeSerialize(string serialized)
		{
			string text = serialized.Substring(1);
			char c = serialized[0];
			if (c == 'D')
			{
				return DateTimeNormalize.SpecificDeserialization(text);
			}
			switch (c)
			{
			case 'S':
				return StringNormalize.SpecificDeserialization(text);
			case 'T':
				return TypeConversion.SpecificDeserialization(text);
			default:
				return null;
			}
		}

		// Token: 0x060202F1 RID: 131825 RVA: 0x00B26F87 File Offset: 0x00B25187
		internal virtual void Initialize(ILobSystemStruct lobSystemStruct)
		{
		}

		// Token: 0x060202F2 RID: 131826 RVA: 0x00B26F8C File Offset: 0x00B2518C
		internal static InterpretedRule Create(string name, IDictionary<string, string> configuration)
		{
			if (name != null)
			{
				InterpretedRule interpretedRule;
				if (!(name == "ConvertType"))
				{
					if (!(name == "NormalizeString"))
					{
						if (!(name == "NormalizeDateTime"))
						{
							goto IL_0049;
						}
						interpretedRule = new DateTimeNormalize(configuration);
					}
					else
					{
						interpretedRule = new StringNormalize(configuration);
					}
				}
				else
				{
					interpretedRule = new TypeConversion(configuration);
				}
				return interpretedRule;
			}
			IL_0049:
			throw new InvalidProgramException("You've forgot to add the new rule type to create!");
		}

		// Token: 0x060202F3 RID: 131827
		internal abstract string SpecificSerialization();

		// Token: 0x1700A4E4 RID: 42212
		// (get) Token: 0x060202F4 RID: 131828
		internal abstract char TypeCode { get; }

		// Token: 0x1700A4E5 RID: 42213
		// (get) Token: 0x060202F5 RID: 131829
		internal abstract string RuleName { get; }

		// Token: 0x060202F6 RID: 131830
		internal abstract IDictionary<string, string> GetConfiguration();

		// Token: 0x060202F7 RID: 131831 RVA: 0x00B26FF0 File Offset: 0x00B251F0
		internal static string SerializeAll(IList<InterpretedRule> rules)
		{
			if (rules == null || rules.Count == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (InterpretedRule interpretedRule in rules)
			{
				string text = interpretedRule.Serialize();
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('\0');
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060202F8 RID: 131832 RVA: 0x00B2706C File Offset: 0x00B2526C
		internal static InterpretedRule[] DeserializeAll(string serialized)
		{
			if (string.IsNullOrEmpty(serialized))
			{
				return null;
			}
			char[] array = new char[1];
			string[] array2 = serialized.Split(array);
			InterpretedRule[] array3 = new InterpretedRule[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array3[i] = InterpretedRule.DeSerialize(array2[i]);
			}
			return array3;
		}
	}
}
