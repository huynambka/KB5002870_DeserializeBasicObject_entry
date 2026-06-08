using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaWarning : XmlaMessage
{
	private int m_warningCode;

	public int WarningCode => m_warningCode;

	internal XmlaWarning(int warningCode, string description, string source, string helpFile, XmlaMessageLocation location)
		: base(description, source, helpFile, location)
	{
		m_warningCode = warningCode;
	}
}
