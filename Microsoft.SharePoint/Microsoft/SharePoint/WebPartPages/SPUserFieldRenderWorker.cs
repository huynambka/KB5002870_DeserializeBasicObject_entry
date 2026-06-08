using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D46 RID: 11590
	internal class SPUserFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C226 RID: 115238 RVA: 0x00995C31 File Offset: 0x00993E31
		public SPUserFieldRenderWorker(bool bGroupRender)
		{
			this._bGroupRender = bGroupRender;
		}

		// Token: 0x0601C227 RID: 115239 RVA: 0x00995C47 File Offset: 0x00993E47
		public SPUserFieldRenderWorker()
		{
		}

		// Token: 0x0601C228 RID: 115240 RVA: 0x00995C58 File Offset: 0x00993E58
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this.fieldIndex == -1)
			{
				int[][] array = new int[7][];
				int[][] array2 = array;
				int num = 0;
				int[] array3 = new int[2];
				array3[0] = 16;
				array2[num] = array3;
				array[1] = new int[] { 15, 3 };
				array[2] = new int[] { 19, 1 };
				array[3] = new int[] { 18, 4 };
				array[4] = new int[] { 20, 2 };
				array[5] = new int[] { 21, 6 };
				array[6] = new int[] { 22, 5 };
				int[][] array4 = array;
				this.fieldIndex = 0;
				if (fieldInfo.virtualField != VirtualFieldType.None)
				{
					for (int i = 0; i < array4.Length; i++)
					{
						if (fieldInfo.virtualField == (VirtualFieldType)array4[i][0])
						{
							this.bFound = true;
							this.fieldIndex = array4[i][1];
							break;
						}
					}
				}
			}
			if (this.bFound)
			{
				return (string)navigator.GetRowValue(fieldInfo.fieldIndex + this.fieldIndex);
			}
			XsltListViewWebPart xsltListViewWebPart = navigator._dsManager._xslLvwp as XsltListViewWebPart;
			if (!this._bGroupRender && xsltListViewWebPart != null && xsltListViewWebPart.ClientRender && !((SPFieldUser)fieldInfo.spField).AllowMultipleValues)
			{
				return base.RenderField(fieldInfo, navigator);
			}
			return navigator.RenderUser(fieldInfo, base.GetField(fieldInfo, navigator));
		}

		// Token: 0x04017773 RID: 96115
		private int fieldIndex = -1;

		// Token: 0x04017774 RID: 96116
		private bool bFound;

		// Token: 0x04017775 RID: 96117
		private bool _bGroupRender;
	}
}
