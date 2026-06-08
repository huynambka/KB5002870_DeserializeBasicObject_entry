using System;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaResult
{
	private string m_value = string.Empty;

	private XmlaMessageCollection m_messages = new XmlaMessageCollection();

	internal bool ContainsErrors
	{
		get
		{
			int i = 0;
			for (int count = m_messages.Count; i < count; i++)
			{
				if (m_messages[i] is XmlaError)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool ContainsInvalidSessionError
	{
		get
		{
			int i = 0;
			for (int count = m_messages.Count; i < count; i++)
			{
				if (m_messages[i] is XmlaError && ((XmlaError)m_messages[i]).IsInvalidSession)
				{
					return true;
				}
			}
			return false;
		}
	}

	public string Value => m_value;

	public XmlaMessageCollection Messages => m_messages;

	internal XmlaResult()
	{
	}

	internal XmlaResult(XmlaError error)
	{
		Messages.Add(error);
	}

	internal void SetValue(string value)
	{
		m_value = value;
	}
}
