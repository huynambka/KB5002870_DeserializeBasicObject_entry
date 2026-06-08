using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class SPCamlRenderer
{
	private string[] m_contextVarNames;

	private string[] m_contextVarVals;

	private Dictionary<string, string> m_context;

	private string m_camlStr;

	public SPCamlRenderer(string camlStr)
	{
		m_context = new Dictionary<string, string>();
		m_camlStr = camlStr;
	}

	public SPCamlRenderer(string camlStr, Dictionary<string, string> context)
	{
		if (context != null)
		{
			m_context = context;
		}
		else
		{
			m_context = new Dictionary<string, string>();
		}
		m_camlStr = camlStr;
	}

	public void AddToContext(string key, string val)
	{
		m_context[key] = val;
	}

	private void RenderContext()
	{
		m_contextVarNames = new string[m_context.Count];
		m_contextVarVals = new string[m_context.Count];
		m_context.Keys.CopyTo(m_contextVarNames, 0);
		m_context.Values.CopyTo(m_contextVarVals, 0);
		for (int i = 0; i < m_context.Keys.Count; i++)
		{
			m_contextVarVals[i] = m_context[m_contextVarNames[i]];
		}
	}

	public string Render()
	{
		string empty = string.Empty;
		RenderContext();
		using SPRequestAny sPRequestAny = SPFarm.RequestAny;
		return sPRequestAny.Request.RenderCAML(m_camlStr, ref m_contextVarNames, ref m_contextVarVals);
	}
}
