using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D58 RID: 11608
	internal class SPAggregateFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x17009299 RID: 37529
		// (set) Token: 0x0601C24E RID: 115278 RVA: 0x0099647F File Offset: 0x0099467F
		public string GroupName1
		{
			set
			{
				this._groupName1 = value;
			}
		}

		// Token: 0x0601C24F RID: 115279 RVA: 0x00996488 File Offset: 0x00994688
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._fieldName == null || this._groupLevel == -1)
			{
				this._groupLevel = 0;
				this._fieldName = fieldInfo.fieldName;
				if (fieldInfo.virtualField == VirtualFieldType.Group2)
				{
					this._groupLevel = 2;
					int num = this._fieldName.LastIndexOf(DataFormWebPart.FieldNameSeparator);
					this._fieldName = this._fieldName.Substring(0, num);
				}
				else if (fieldInfo.virtualField == VirtualFieldType.Group)
				{
					this._groupLevel = 1;
					int num2 = this._fieldName.LastIndexOf(DataFormWebPart.FieldNameSeparator);
					this._fieldName = this._fieldName.Substring(0, num2);
				}
				this._dotIndex = this._fieldName.IndexOf(DataFormWebPart.FieldNameSeparator);
				if (this._dotIndex > 0 && this._dotIndex < this._fieldName.Length - 1)
				{
					this._realFieldName = (string.IsNullOrEmpty(fieldInfo.realFieldName) ? this._fieldName.Substring(0, this._dotIndex) : fieldInfo.realFieldName);
				}
			}
			if (!string.IsNullOrEmpty(this._realFieldName))
			{
				return navigator.GetAggregateValue(base.GetField(fieldInfo, navigator), fieldInfo.fieldIndex, this._realFieldName, this._groupName1, this._fieldName.Substring(this._dotIndex + 1), this._groupLevel, this._grouping);
			}
			return string.Empty;
		}

		// Token: 0x0401777E RID: 96126
		private string _fieldName;

		// Token: 0x0401777F RID: 96127
		private string _realFieldName;

		// Token: 0x04017780 RID: 96128
		private int _groupLevel = -1;

		// Token: 0x04017781 RID: 96129
		private int _dotIndex = -1;

		// Token: 0x04017782 RID: 96130
		private string _groupName1;

		// Token: 0x04017783 RID: 96131
		internal bool _grouping;
	}
}
