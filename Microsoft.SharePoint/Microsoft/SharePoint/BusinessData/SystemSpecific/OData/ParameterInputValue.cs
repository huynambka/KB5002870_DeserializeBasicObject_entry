using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003793 RID: 14227
	internal class ParameterInputValue
	{
		// Token: 0x1700A793 RID: 42899
		// (get) Token: 0x06020F77 RID: 135031 RVA: 0x00B6BB10 File Offset: 0x00B69D10
		// (set) Token: 0x06020F78 RID: 135032 RVA: 0x00B6BB18 File Offset: 0x00B69D18
		public string ParameterName { get; set; }

		// Token: 0x1700A794 RID: 42900
		// (get) Token: 0x06020F79 RID: 135033 RVA: 0x00B6BB21 File Offset: 0x00B69D21
		// (set) Token: 0x06020F7A RID: 135034 RVA: 0x00B6BB29 File Offset: 0x00B69D29
		public IParameter Parameter { get; set; }

		// Token: 0x1700A795 RID: 42901
		// (get) Token: 0x06020F7B RID: 135035 RVA: 0x00B6BB32 File Offset: 0x00B69D32
		// (set) Token: 0x06020F7C RID: 135036 RVA: 0x00B6BB3A File Offset: 0x00B69D3A
		public object Value { get; set; }

		// Token: 0x06020F7D RID: 135037 RVA: 0x00B6BB44 File Offset: 0x00B69D44
		public static int Comparer(ParameterInputValue s1, ParameterInputValue s2)
		{
			string parameterName = s1.ParameterName;
			string parameterName2 = s2.ParameterName;
			if (parameterName == null)
			{
				if (parameterName2 == null)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (parameterName2 == null)
				{
					return 1;
				}
				int num = parameterName2.Length.CompareTo(parameterName.Length);
				if (num != 0)
				{
					return num;
				}
				return string.Compare(parameterName, parameterName2, StringComparison.OrdinalIgnoreCase);
			}
		}
	}
}
