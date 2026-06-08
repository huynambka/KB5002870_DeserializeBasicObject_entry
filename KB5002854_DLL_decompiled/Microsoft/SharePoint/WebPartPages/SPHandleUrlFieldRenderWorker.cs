namespace Microsoft.SharePoint.WebPartPages;

internal class SPHandleUrlFieldRenderWorker : SPFieldRenderWorker
{
	public DataFormDdwRuntime _runtime;

	public SPHandleUrlFieldRenderWorker(BaseXsltListWebPart xslLvwp)
	{
		if (xslLvwp != null)
		{
			_runtime = xslLvwp.RunTime;
		}
	}

	public override string RenderField(SchemaFieldInfo fieldInfo, SPListNavigator navigator)
	{
		if (_runtime != null)
		{
			string text = navigator.GetRowValue(fieldInfo) as string;
			if (!string.IsNullOrEmpty(text))
			{
				return _runtime.HtmlTransHandleUrl(text);
			}
		}
		return string.Empty;
	}
}
