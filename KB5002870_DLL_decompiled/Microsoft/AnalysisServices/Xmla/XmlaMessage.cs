using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public abstract class XmlaMessage
{
	private string m_description;

	private string m_source;

	private string m_helpFile;

	private XmlaMessageLocation location;

	public string Description => m_description;

	public string Source => m_source;

	public string HelpFile => m_helpFile;

	public XmlaMessageLocation Location => location;

	internal XmlaMessage(string description, string source, string helpFile, XmlaMessageLocation location)
	{
		m_description = description;
		m_source = source;
		m_helpFile = helpFile;
		this.location = location;
	}
}
