using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class SharedWithMeViewJsonWriterBase : IDisposable
{
	protected abstract string m_start { get; }

	protected abstract string m_end { get; }

	protected TextWriter m_output { get; set; }

	protected string m_webPartQualifier { get; set; }

	protected void Init(string webPartQualifier, TextWriter output)
	{
		m_webPartQualifier = webPartQualifier;
		m_output = output;
		m_output.Write(m_start);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			m_output.Write(m_end);
		}
	}

	public void WriteFieldValuePair(string fieldName, string value, bool isLast)
	{
		if (!isLast)
		{
			m_output.Write("\"" + fieldName + "\": \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(value) + "\",\n");
		}
		else
		{
			m_output.Write("\"" + fieldName + "\": \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(value) + "\"\n");
		}
	}

	public void WriteFieldAsArray(string fieldName, SharedWithMeViewListObject[] value, bool isLast)
	{
		m_output.Write("\"" + fieldName + "\": [");
		checked
		{
			if (value.Length > 0)
			{
				for (int i = 0; i < value.Length - 1; i++)
				{
					m_output.Write("{");
					value[i].Write(this);
					m_output.Write("},");
				}
				m_output.Write("{");
				value[value.Length - 1].Write(this);
				m_output.Write("}");
			}
			m_output.Write(isLast ? "]\n" : "],\n");
		}
	}
}
