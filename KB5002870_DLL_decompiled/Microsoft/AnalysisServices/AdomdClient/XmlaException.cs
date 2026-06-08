using System;
using System.Collections;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class XmlaException : Exception
{
	private XmlaResultCollection m_results;

	private string message;

	public XmlaResultCollection Results => m_results;

	public override string Message
	{
		get
		{
			if (message == null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (XmlaResult item in (IEnumerable)m_results)
				{
					foreach (XmlaMessage item2 in (IEnumerable)item.Messages)
					{
						stringBuilder.AppendLine(item2.Description);
					}
				}
				message = stringBuilder.ToString();
			}
			return message;
		}
	}

	internal XmlaException(XmlaResultCollection results)
	{
		if (results == null)
		{
			throw new ArgumentNullException("results");
		}
		m_results = results;
	}

	internal XmlaException(XmlaResult result)
	{
		m_results = new XmlaResultCollection();
		m_results.Add(result);
	}
}
