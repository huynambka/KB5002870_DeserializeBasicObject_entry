using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001420 RID: 5152
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldMultiChoiceValue
	{
		// Token: 0x17003EBA RID: 16058
		// (get) Token: 0x0600CEDB RID: 52955 RVA: 0x00529984 File Offset: 0x00527B84
		public static string Delimiter
		{
			get
			{
				return ";#";
			}
		}

		// Token: 0x17003EBB RID: 16059
		// (get) Token: 0x0600CEDC RID: 52956 RVA: 0x0052998B File Offset: 0x00527B8B
		public int Count
		{
			get
			{
				return this.m_choiceValues.Count;
			}
		}

		// Token: 0x0600CEDD RID: 52957 RVA: 0x00529998 File Offset: 0x00527B98
		public SPFieldMultiChoiceValue()
		{
		}

		// Token: 0x0600CEDE RID: 52958 RVA: 0x005299AC File Offset: 0x00527BAC
		public SPFieldMultiChoiceValue(string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			if (!fieldValue.StartsWith(SPFieldMultiChoiceValue.Delimiter))
			{
				fieldValue = ";#" + fieldValue + ";#";
			}
			int num;
			for (int i = 2; i < fieldValue.Length; i = num + 2)
			{
				num = fieldValue.IndexOf(";#", i);
				if (num < 0)
				{
					return;
				}
				if (num > i)
				{
					string text = fieldValue.Substring(i, num - i);
					this.m_choiceValues.Add(text);
				}
			}
		}

		// Token: 0x0600CEDF RID: 52959 RVA: 0x00529A31 File Offset: 0x00527C31
		public void Add(string choiceValue)
		{
			this.m_choiceValues.Add(choiceValue);
		}

		// Token: 0x17003EBC RID: 16060
		public string this[int index]
		{
			get
			{
				if (this.m_choiceValues.Count == 0)
				{
					return string.Empty;
				}
				return (string)this.m_choiceValues[index];
			}
		}

		// Token: 0x0600CEE1 RID: 52961 RVA: 0x00529A68 File Offset: 0x00527C68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < this.m_choiceValues.Count; i++)
			{
				if (!string.IsNullOrEmpty((string)this.m_choiceValues[i]))
				{
					stringBuilder.Append(";#");
					stringBuilder.Append(this.m_choiceValues[i]);
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(";#");
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0400843E RID: 33854
		private const string delimiter = ";#";

		// Token: 0x0400843F RID: 33855
		private ArrayList m_choiceValues = new ArrayList();
	}
}
