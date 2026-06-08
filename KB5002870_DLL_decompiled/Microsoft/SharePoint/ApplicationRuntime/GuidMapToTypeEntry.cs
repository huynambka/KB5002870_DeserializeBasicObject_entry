using System;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class GuidMapToTypeEntry
{
	private Type m_type;

	private bool m_SafeForAppWeb;

	internal Type Type => m_type;

	internal bool SafeForAppWeb => m_SafeForAppWeb;

	internal GuidMapToTypeEntry(Type type, bool SafeForAppWeb)
	{
		m_type = type;
		m_SafeForAppWeb = SafeForAppWeb;
	}
}
