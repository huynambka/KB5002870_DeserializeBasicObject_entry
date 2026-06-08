using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartImportResponse : SPUserCodeWebPartWrapperContextResponse
{
	internal string Subtitle;

	internal string m_assemblyFullName;

	internal string m_typeFullName;

	internal UpdatePropertiesWebPartDataSet _webPartDataSet;

	internal string AssemblyFullName => m_assemblyFullName;

	internal string TypeFullName => m_typeFullName;
}
