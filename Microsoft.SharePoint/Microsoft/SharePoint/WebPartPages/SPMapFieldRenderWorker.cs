using System;
using System.Globalization;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D4F RID: 11599
	internal class SPMapFieldRenderWorker : SPFieldRenderWorker
	{
		// Token: 0x0601C23B RID: 115259 RVA: 0x00995F2B File Offset: 0x0099412B
		public SPMapFieldRenderWorker(BaseXsltListWebPart xslLvwp)
		{
			if (xslLvwp != null)
			{
				this._runtime = xslLvwp.RunTime;
			}
		}

		// Token: 0x0601C23C RID: 115260 RVA: 0x00995F4C File Offset: 0x0099414C
		public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
		{
			if (this._runtime == null)
			{
				return string.Empty;
			}
			object obj = ((fieldInfo.fieldIndex < 0) ? "" : navigator.GetRowValue(fieldInfo));
			string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
			object obj2 = ((fieldInfo.fieldIndex2 < 0) ? "" : navigator.GetRowValue(fieldInfo.fieldIndex2));
			string text2 = Convert.ToString(obj2, CultureInfo.InvariantCulture);
			SPFileSystemObjectType spfileSystemObjectType;
			if (this.fieldIndexFSObjType < 0)
			{
				spfileSystemObjectType = SPFileSystemObjectType.File;
			}
			else
			{
				object rowValue = navigator.GetRowValue(this.fieldIndexFSObjType);
				try
				{
					spfileSystemObjectType = (SPFileSystemObjectType)Enum.Parse(typeof(SPFileSystemObjectType), Convert.ToString(rowValue, CultureInfo.InvariantCulture));
				}
				catch (ArgumentException)
				{
					spfileSystemObjectType = SPFileSystemObjectType.File;
				}
			}
			if (fieldInfo.virtualField == VirtualFieldType.MapToAll)
			{
				return this._runtime.MapToAll(text, text2);
			}
			if (fieldInfo.virtualField == VirtualFieldType.MapToControl)
			{
				return this._runtime.MapToControl(text, text2);
			}
			if (fieldInfo.virtualField == VirtualFieldType.MapToApp)
			{
				return this._runtime.MapToApp(text, text2);
			}
			if (spfileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				return this._runtime.MapToIconNoDefault(text, text2);
			}
			if (SPGlobal.IsSPO && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.FileExtensionControls, null) && this._runtime != null && this._runtime.wp != null && this._runtime.wp.SPList != null && SPBaseType.DocumentLibrary == this._runtime.wp.SPList.BaseType)
			{
				return this._runtime.MapToIconNoDefault(text, text2);
			}
			return this._runtime.MapToIcon(text, text2);
		}

		// Token: 0x04017778 RID: 96120
		public DataFormDdwRuntime _runtime;

		// Token: 0x04017779 RID: 96121
		public int fieldIndexFSObjType = -1;
	}
}
