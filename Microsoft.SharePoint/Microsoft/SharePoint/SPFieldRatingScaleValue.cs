using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001422 RID: 5154
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldRatingScaleValue
	{
		// Token: 0x17003EBF RID: 16063
		// (get) Token: 0x0600CEE7 RID: 52967 RVA: 0x00529B18 File Offset: 0x00527D18
		public int Count
		{
			get
			{
				return this.m_alQuestionsWithAnswers.Count;
			}
		}

		// Token: 0x17003EC0 RID: 16064
		public string this[int index]
		{
			get
			{
				if (this.m_alQuestionsWithAnswers.Count == 0)
				{
					return string.Empty;
				}
				return (string)this.m_alQuestionsWithAnswers[index];
			}
		}

		// Token: 0x0600CEE9 RID: 52969 RVA: 0x00529B4B File Offset: 0x00527D4B
		public SPFieldRatingScaleValue()
		{
		}

		// Token: 0x0600CEEA RID: 52970 RVA: 0x00529B60 File Offset: 0x00527D60
		public SPFieldRatingScaleValue(string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			int num;
			for (int i = 0; i < fieldValue.Length; i = num + 1)
			{
				num = fieldValue.IndexOf(";#", i);
				if (num < 0)
				{
					return;
				}
				string text = fieldValue.Substring(i, num - i);
				i = num + 2;
				num = fieldValue.IndexOf("#", i);
				if (num < 0)
				{
					return;
				}
				string text2 = fieldValue.Substring(i, num - i);
				this.m_alQuestionsWithAnswers.Add(text + ";#" + text2);
			}
		}

		// Token: 0x0600CEEB RID: 52971 RVA: 0x00529BEE File Offset: 0x00527DEE
		public void Add(string choiceValue, int choiceNumber)
		{
			this.m_alQuestionsWithAnswers.Add(choiceValue + ";#" + Convert.ToInt32(choiceNumber, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600CEEC RID: 52972 RVA: 0x00529C1C File Offset: 0x00527E1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < this.m_alQuestionsWithAnswers.Count; i++)
			{
				stringBuilder.Append(this.m_alQuestionsWithAnswers[i]);
				stringBuilder.Append("#");
			}
			if (stringBuilder.Length <= 0)
			{
				return string.Empty;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04008442 RID: 33858
		private const string delimiter = ";#";

		// Token: 0x04008443 RID: 33859
		private const string numberDelimiter = "#";

		// Token: 0x04008444 RID: 33860
		private ArrayList m_alQuestionsWithAnswers = new ArrayList();
	}
}
