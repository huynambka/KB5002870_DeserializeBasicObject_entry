using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.AnalysisServices.Xmla;

[Serializable]
public sealed class XmlaException : Exception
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

	internal XmlaException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_results = (XmlaResultCollection)info.GetValue("m_results", typeof(XmlaResultCollection));
		message = (string)info.GetValue("message", typeof(string));
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("m_results", m_results, typeof(XmlaResultCollection));
		info.AddValue("message", message, typeof(string));
		base.GetObjectData(info, context);
	}
}
