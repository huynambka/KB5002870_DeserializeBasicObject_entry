using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C2F RID: 7215
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class FieldOrderCollection : List<FieldOrder>
	{
		// Token: 0x06011DFB RID: 73211 RVA: 0x006E5824 File Offset: 0x006E3A24
		public void AppendFromParallelArrays(IEnumerable<string> colNames, IEnumerable<bool> isDescending)
		{
			if (colNames != null && isDescending != null)
			{
				List<string> list = new List<string>(colNames);
				List<bool> list2 = new List<bool>(isDescending);
				for (int i = 0; i < list.Count; i++)
				{
					if (!string.IsNullOrEmpty(list[i]))
					{
						base.Add(new FieldOrder(list[i], list2[i]));
					}
				}
			}
		}

		// Token: 0x06011DFC RID: 73212 RVA: 0x006E5880 File Offset: 0x006E3A80
		public void AppendFromCollection(IEnumerable<string> colNames)
		{
			if (colNames != null)
			{
				foreach (string text in colNames)
				{
					base.Add(new FieldOrder(text, false));
				}
			}
		}

		// Token: 0x06011DFD RID: 73213 RVA: 0x006E58D4 File Offset: 0x006E3AD4
		public FieldOrderCollection()
		{
		}

		// Token: 0x06011DFE RID: 73214 RVA: 0x006E58DC File Offset: 0x006E3ADC
		public FieldOrderCollection(IEnumerable<string> col)
		{
			this.AppendFromCollection(col);
		}

		// Token: 0x06011DFF RID: 73215 RVA: 0x006E58EB File Offset: 0x006E3AEB
		public FieldOrderCollection(IEnumerable<string> colNameArray, IEnumerable<bool> isDescendingArray)
		{
			this.AppendFromParallelArrays(colNameArray, isDescendingArray);
		}

		// Token: 0x06011E00 RID: 73216 RVA: 0x006E58FB File Offset: 0x006E3AFB
		public FieldOrderCollection(IEnumerable<FieldOrder> collection)
			: base(collection)
		{
		}
	}
}
