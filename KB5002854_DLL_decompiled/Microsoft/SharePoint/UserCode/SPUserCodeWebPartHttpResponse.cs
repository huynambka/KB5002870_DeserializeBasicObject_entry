using System;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartHttpResponse : SPUserCodeWebPartWrapperContextResponse
{
	internal byte[] _output;

	internal string _htmlContent;

	internal object PageProperties;

	internal object PageStateCache;

	internal string Subtitle;

	internal string m_assemblyFullName;

	internal string m_typeFullName;

	internal UpdatePropertiesWebPartDataSet _updatedPropertiesDataSet;

	internal WebPartChromeDataSet _partChromeDataSet;

	internal SPEditorChromeEditorPartSettings _customPropertyGrid;

	internal SPEditorChromeEditorPartSettings[] _editorPartsSettings;

	internal string AssemblyFullName => m_assemblyFullName;

	internal string TypeFullName => m_typeFullName;
}
