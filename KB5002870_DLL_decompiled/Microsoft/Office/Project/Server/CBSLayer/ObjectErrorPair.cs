using System;

namespace Microsoft.Office.Project.Server.CBSLayer;

internal class ObjectErrorPair
{
	private string m_objectName;

	private Exception m_ex;

	internal string ObjectName => m_objectName;

	internal Exception Ex => m_ex;

	internal ObjectErrorPair(string objectName, Exception ex)
	{
		m_objectName = objectName;
		m_ex = ex;
	}
}
