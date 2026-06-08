namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserFieldRenderWorker : SPFieldRenderWorker
{
	private int fieldIndex = -1;

	private bool bFound;

	private bool _bGroupRender;

	public SPUserFieldRenderWorker(bool bGroupRender)
	{
		_bGroupRender = bGroupRender;
	}

	public SPUserFieldRenderWorker()
	{
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (fieldIndex == -1)
		{
			int[][] array = new int[7][]
			{
				new int[2] { 16, 0 },
				new int[2] { 15, 3 },
				new int[2] { 19, 1 },
				new int[2] { 18, 4 },
				new int[2] { 20, 2 },
				new int[2] { 21, 6 },
				new int[2] { 22, 5 }
			};
			fieldIndex = 0;
			if (fieldInfo.virtualField != VirtualFieldType.None)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (fieldInfo.virtualField == (VirtualFieldType)array[i][0])
					{
						bFound = true;
						fieldIndex = array[i][1];
						break;
					}
				}
			}
		}
		if (bFound)
		{
			return (string)navigator.GetRowValue(fieldInfo.fieldIndex + fieldIndex);
		}
		XsltListViewWebPart xsltListViewWebPart = navigator._dsManager._xslLvwp as XsltListViewWebPart;
		if (!_bGroupRender && xsltListViewWebPart != null && xsltListViewWebPart.ClientRender && !((SPFieldUser)fieldInfo.spField).AllowMultipleValues)
		{
			return base.RenderField(fieldInfo, navigator);
		}
		return navigator.RenderUser(fieldInfo, GetField(fieldInfo, navigator));
	}
}
