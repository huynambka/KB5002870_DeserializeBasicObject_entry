using System;
using System.Globalization;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPMapFieldRenderWorker : SPFieldRenderWorker
{
	public DataFormDdwRuntime _runtime;

	public int fieldIndexFSObjType = -1;

	public SPMapFieldRenderWorker(BaseXsltListWebPart xslLvwp)
	{
		if (xslLvwp != null)
		{
			_runtime = xslLvwp.RunTime;
		}
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (_runtime == null)
		{
			return string.Empty;
		}
		object obj = null;
		obj = ((fieldInfo.fieldIndex < 0) ? "" : navigator.GetRowValue(fieldInfo));
		string text = Convert.ToString(obj, CultureInfo.InvariantCulture);
		object obj2 = ((fieldInfo.fieldIndex2 < 0) ? "" : navigator.GetRowValue(fieldInfo.fieldIndex2));
		string szExt = Convert.ToString(obj2, CultureInfo.InvariantCulture);
		SPFileSystemObjectType sPFileSystemObjectType;
		if (fieldIndexFSObjType < 0)
		{
			sPFileSystemObjectType = SPFileSystemObjectType.File;
		}
		else
		{
			object rowValue = navigator.GetRowValue(fieldIndexFSObjType);
			try
			{
				sPFileSystemObjectType = (SPFileSystemObjectType)Enum.Parse(typeof(SPFileSystemObjectType), Convert.ToString(rowValue, CultureInfo.InvariantCulture));
			}
			catch (ArgumentException)
			{
				sPFileSystemObjectType = SPFileSystemObjectType.File;
			}
		}
		if (fieldInfo.virtualField == VirtualFieldType.MapToAll)
		{
			return _runtime.MapToAll(text, szExt);
		}
		if (fieldInfo.virtualField == VirtualFieldType.MapToControl)
		{
			return _runtime.MapToControl(text, szExt);
		}
		if (fieldInfo.virtualField == VirtualFieldType.MapToApp)
		{
			return _runtime.MapToApp(text, szExt);
		}
		if (sPFileSystemObjectType == SPFileSystemObjectType.Folder)
		{
			return _runtime.MapToIconNoDefault(text, szExt);
		}
		if (SPGlobal.IsSPO && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.FileExtensionControls) && _runtime != null && _runtime.wp != null && _runtime.wp.SPList != null && SPBaseType.DocumentLibrary == _runtime.wp.SPList.BaseType)
		{
			return _runtime.MapToIconNoDefault(text, szExt);
		}
		return _runtime.MapToIcon(text, szExt);
	}
}
