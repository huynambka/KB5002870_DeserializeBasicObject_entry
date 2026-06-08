using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.AnalysisServices;

[Serializable]
public sealed class OperationException : AmoException
{
	private XmlaResultCollection m_results;

	private string message;

	public string XmlaRequest { get; private set; }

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

	public OperationException(XmlaResultCollection results)
	{
		if (results == null)
		{
			throw new ArgumentNullException("results");
		}
		m_results = results;
	}

	internal OperationException(XmlaResult result)
	{
		m_results = new XmlaResultCollection();
		m_results.Add(result);
	}

	internal OperationException(XmlaError error)
		: this(new XmlaResult(error))
	{
	}

	internal OperationException(XmlaException ex)
		: this(ex.Results)
	{
	}

	private OperationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_results = (XmlaResultCollection)info.GetValue("Results", typeof(XmlaResultCollection));
	}

	internal OperationException(string message)
	{
		this.message = message;
	}

	internal OperationException(string message, XmlaResultCollection results = null, string xmlaRequest = null)
		: base(message)
	{
		this.message = message;
		m_results = results;
		XmlaRequest = xmlaRequest;
	}

	internal OperationException(string message, Exception innerException, XmlaResultCollection results = null, string xmlaRequest = null)
		: base(message, innerException)
	{
		this.message = message;
		m_results = results;
		XmlaRequest = xmlaRequest;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("Results", m_results, typeof(XmlaResultCollection));
		base.GetObjectData(info, context);
	}
}
