using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class SPUserCodeWebPartSerializePropertiesResponse : SPUserCodeWebPartWrapperContextResponse
{
	internal string m_assemblyFullName;

	internal string m_typeFullName;

	internal UpdatePropertiesWebPartDataSet m_updatedPropertiesDataSet;

	internal string AssemblyFullName => m_assemblyFullName;

	internal string TypeFullName => m_typeFullName;
}
