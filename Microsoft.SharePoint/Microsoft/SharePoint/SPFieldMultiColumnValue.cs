using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001423 RID: 5155
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldMultiColumnValue
	{
		// Token: 0x17003EC1 RID: 16065
		// (get) Token: 0x0600CEED RID: 52973 RVA: 0x00529C7E File Offset: 0x00527E7E
		public static string Delimiter
		{
			get
			{
				return ";#";
			}
		}

		// Token: 0x17003EC2 RID: 16066
		// (get) Token: 0x0600CEEE RID: 52974 RVA: 0x00529C85 File Offset: 0x00527E85
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public List<string> ColumnValues
		{
			get
			{
				return this.m_subColumnValues;
			}
		}

		// Token: 0x17003EC3 RID: 16067
		// (get) Token: 0x0600CEEF RID: 52975 RVA: 0x00529C8D File Offset: 0x00527E8D
		public int Count
		{
			get
			{
				return this.m_subColumnValues.Count;
			}
		}

		// Token: 0x0600CEF0 RID: 52976 RVA: 0x00529C9A File Offset: 0x00527E9A
		public SPFieldMultiColumnValue()
		{
			this.m_subColumnValues = new List<string>();
		}

		// Token: 0x0600CEF1 RID: 52977 RVA: 0x00529CB0 File Offset: 0x00527EB0
		public SPFieldMultiColumnValue(int numberOfSubColumns)
		{
			this.m_subColumnValues = new List<string>(numberOfSubColumns);
			for (int i = 0; i < numberOfSubColumns; i++)
			{
				this.Add(string.Empty);
			}
		}

		// Token: 0x0600CEF2 RID: 52978 RVA: 0x00529CE6 File Offset: 0x00527EE6
		public SPFieldMultiColumnValue(string fieldValue)
		{
			this.m_subColumnValues = SPFieldMultiColumnValue.ParseMultiColumnValue(fieldValue);
		}

		// Token: 0x0600CEF3 RID: 52979 RVA: 0x00529CFA File Offset: 0x00527EFA
		internal static List<string> ParseMultiColumnValue(string fieldValue)
		{
			return SPFieldMultiColumnValue.ParseMultiColumnValue(fieldValue, SPGlobal.DelimiterType.Internal);
		}

		// Token: 0x0600CEF4 RID: 52980 RVA: 0x00529D03 File Offset: 0x00527F03
		internal static List<string> ParseMultiColumnValue(string fieldValue, SPGlobal.DelimiterType delimiterType)
		{
			return SPFieldMultiColumnValue.ParseMultiColumnValue(fieldValue, delimiterType, false);
		}

		// Token: 0x0600CEF5 RID: 52981 RVA: 0x00529D10 File Offset: 0x00527F10
		internal static List<string> ParseMultiColumnValue(string fieldValue, SPGlobal.DelimiterType delimiterType, bool bIncludeEmpty)
		{
			List<string> list = null;
			if (!SPFieldMultiColumnValue.TryParseMultiColumnValue(fieldValue, delimiterType, bIncludeEmpty, out list))
			{
				throw new ArgumentException();
			}
			return list;
		}

		// Token: 0x0600CEF6 RID: 52982 RVA: 0x00529D34 File Offset: 0x00527F34
		internal static bool TryParseMultiColumnValue(string fieldValue, SPGlobal.DelimiterType delimiterType, bool bIncludeEmpty, out List<string> subColumnValues)
		{
			subColumnValues = new List<string>();
			if (string.IsNullOrEmpty(fieldValue))
			{
				return true;
			}
			string text = ((delimiterType == SPGlobal.DelimiterType.Internal) ? ";#" : ",#");
			if (text.Length != 2)
			{
				return false;
			}
			char c = text[0];
			char c2 = text[1];
			string text2 = new string(c, 2);
			string text3 = new string(c, 1);
			int num = 0;
			if (fieldValue.StartsWith(text, StringComparison.Ordinal))
			{
				if (bIncludeEmpty)
				{
					subColumnValues.Add(string.Empty);
				}
				num = text.Length;
			}
			int i = num;
			bool flag = false;
			while (i < fieldValue.Length)
			{
				if (fieldValue[i] == c)
				{
					i++;
					if (i >= fieldValue.Length)
					{
						break;
					}
					if (fieldValue[i] == c2)
					{
						if (i - 1 > num)
						{
							string text4 = fieldValue.Substring(num, i - num - 1);
							if (flag)
							{
								text4 = text4.Replace(text2, text3);
							}
							subColumnValues.Add(text4);
							flag = false;
						}
						else
						{
							subColumnValues.Add(string.Empty);
						}
						i++;
						num = i;
					}
					else
					{
						if (fieldValue[i] != c)
						{
							return false;
						}
						i++;
						flag = true;
					}
				}
				else
				{
					i++;
				}
			}
			if (i > num)
			{
				string text5 = fieldValue.Substring(num, i - num);
				if (flag)
				{
					text5 = text5.Replace(text2, text3);
				}
				subColumnValues.Add(text5);
			}
			else if (bIncludeEmpty)
			{
				subColumnValues.Add(string.Empty);
			}
			return true;
		}

		// Token: 0x0600CEF7 RID: 52983 RVA: 0x00529EA4 File Offset: 0x005280A4
		public void Add(string subColumnValue)
		{
			this.m_subColumnValues.Add(subColumnValue);
		}

		// Token: 0x17003EC4 RID: 16068
		public string this[int index]
		{
			get
			{
				if (this.m_subColumnValues.Count == 0)
				{
					return string.Empty;
				}
				return this.m_subColumnValues[index];
			}
			set
			{
				this.m_subColumnValues[index] = value;
			}
		}

		// Token: 0x0600CEFA RID: 52986 RVA: 0x00529EE2 File Offset: 0x005280E2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return SPFieldMultiColumnValue.ConvertMultiColumnValueToString(this.m_subColumnValues, true);
		}

		// Token: 0x0600CEFB RID: 52987 RVA: 0x00529EF0 File Offset: 0x005280F0
		internal static string ConvertMultiColumnValueToString(List<string> subColumnValues, bool bAddLeadingTailingDelimiter)
		{
			return SPFieldMultiColumnValue.ConvertMultiColumnValueToString(subColumnValues, bAddLeadingTailingDelimiter, false);
		}

		// Token: 0x0600CEFC RID: 52988 RVA: 0x00529EFC File Offset: 0x005280FC
		internal static string ConvertMultiColumnValueToString(List<string> subColumnValues, bool bAddLeadingTailingDelimiter, bool bPreserveEmpty)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder(255);
			for (int i = 0; i < subColumnValues.Count; i++)
			{
				string text = subColumnValues[i];
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Replace(";", ";;");
				}
				if (!string.IsNullOrEmpty(text))
				{
					flag = true;
				}
				if (bAddLeadingTailingDelimiter || i != 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(text);
			}
			if (flag || bPreserveEmpty)
			{
				if (bAddLeadingTailingDelimiter)
				{
					stringBuilder.Append(";#");
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04008445 RID: 33861
		private const string delimiter = ";#";

		// Token: 0x04008446 RID: 33862
		private List<string> m_subColumnValues;
	}
}
