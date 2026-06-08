using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming.Workbook;

[Serializable]
public class ShadowWorkbookException : Exception
{
	private string creationMessage;

	private string m_operation;

	private PublishingStatus m_status;

	private string m_location;

	private string m_etag;

	private string m_cluster;

	private Guid m_correlationId;

	public string Operation
	{
		get
		{
			return m_operation;
		}
		private set
		{
			m_operation = value;
		}
	}

	public PublishingStatus Status
	{
		get
		{
			return m_status;
		}
		private set
		{
			m_status = value;
		}
	}

	public string Location
	{
		get
		{
			return m_location;
		}
		private set
		{
			m_location = value;
		}
	}

	public string Etag
	{
		get
		{
			return m_etag;
		}
		private set
		{
			m_etag = value;
		}
	}

	public string Cluster
	{
		get
		{
			return m_cluster;
		}
		private set
		{
			m_cluster = value;
		}
	}

	public Guid CorrelationId
	{
		get
		{
			return m_correlationId;
		}
		private set
		{
			m_correlationId = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!string.IsNullOrEmpty(creationMessage))
			{
				return creationMessage;
			}
			return CreateMessageFromTemplate();
		}
	}

	public ShadowWorkbookException()
	{
		Constructor(deserializing: false);
	}

	public ShadowWorkbookException(string message)
		: base(message)
	{
		creationMessage = message;
		Constructor(deserializing: false);
	}

	public ShadowWorkbookException(string message, Exception innerException)
		: base(message, innerException)
	{
		creationMessage = message;
		Constructor(deserializing: false);
	}

	protected ShadowWorkbookException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		try
		{
			creationMessage = (string)info.GetValue("ShadowWorkbookException_creationMessage", typeof(string));
		}
		catch (SerializationException)
		{
			creationMessage = null;
		}
		try
		{
			Operation = (string)info.GetValue("ShadowWorkbookException_Operation", typeof(string));
		}
		catch (SerializationException)
		{
			Operation = null;
		}
		try
		{
			Status = (PublishingStatus)info.GetValue("ShadowWorkbookException_Status", typeof(PublishingStatus));
		}
		catch (SerializationException)
		{
			Status = PublishingStatus.NotPublished;
		}
		try
		{
			Location = (string)info.GetValue("ShadowWorkbookException_Location", typeof(string));
		}
		catch (SerializationException)
		{
			Location = null;
		}
		try
		{
			Etag = (string)info.GetValue("ShadowWorkbookException_Etag", typeof(string));
		}
		catch (SerializationException)
		{
			Etag = null;
		}
		try
		{
			Cluster = (string)info.GetValue("ShadowWorkbookException_Cluster", typeof(string));
		}
		catch (SerializationException)
		{
			Cluster = null;
		}
		try
		{
			CorrelationId = (Guid)info.GetValue("ShadowWorkbookException_CorrelationId", typeof(Guid));
		}
		catch (SerializationException)
		{
			CorrelationId = Guid.Empty;
		}
		Constructor(deserializing: true);
	}

	public ShadowWorkbookException(string operation, PublishingStatus status, string location, string etag, string cluster, Guid correlationId)
	{
		Operation = operation;
		Status = status;
		Location = location;
		Etag = etag;
		Cluster = cluster;
		CorrelationId = correlationId;
		Constructor(deserializing: false);
	}

	public ShadowWorkbookException(string operation, PublishingStatus status, string location, string etag, string cluster, Guid correlationId, string message)
		: base(message)
	{
		creationMessage = message;
		Operation = operation;
		Status = status;
		Location = location;
		Etag = etag;
		Cluster = cluster;
		CorrelationId = correlationId;
		Constructor(deserializing: false);
	}

	public ShadowWorkbookException(string operation, PublishingStatus status, string location, string etag, string cluster, Guid correlationId, string message, Exception innerException)
		: base(message, innerException)
	{
		creationMessage = message;
		Operation = operation;
		Status = status;
		Location = location;
		Etag = etag;
		Cluster = cluster;
		CorrelationId = correlationId;
		Constructor(deserializing: false);
	}

	private void Constructor(bool deserializing)
	{
		TraceConstructor();
	}

	private void TraceConstructor()
	{
		Type type = GetType();
		if (type == typeof(ShadowWorkbookException))
		{
			ServerPool.Diagnostics.LogError("Exception object created: {0}: {1}{2}", type, Message, (base.InnerException != null) ? string.Format(CultureInfo.InvariantCulture, "(wrapped: {0}/{1})", new object[2]
			{
				base.InnerException.GetType().Name,
				base.InnerException.Message
			}) : string.Empty);
			ServerPool.Diagnostics.LogError("StackTrace: {0}", new StackTrace(0, fNeedFileInfo: true));
		}
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("ShadowWorkbookException_creationMessage", creationMessage, typeof(string));
		if (Operation != null)
		{
			info.AddValue("ShadowWorkbookException_Operation", Operation, typeof(string));
		}
		_ = Status;
		info.AddValue("ShadowWorkbookException_Status", Status, typeof(PublishingStatus));
		if (Location != null)
		{
			info.AddValue("ShadowWorkbookException_Location", Location, typeof(string));
		}
		if (Etag != null)
		{
			info.AddValue("ShadowWorkbookException_Etag", Etag, typeof(string));
		}
		if (Cluster != null)
		{
			info.AddValue("ShadowWorkbookException_Cluster", Cluster, typeof(string));
		}
		_ = CorrelationId;
		info.AddValue("ShadowWorkbookException_CorrelationId", CorrelationId, typeof(Guid));
	}

	private string CreateMessageFromTemplate()
	{
		return string.Format(CultureInfo.CurrentCulture, "Operation={0} is invalid for workbook Status={1} Location={2} Etag={3} Hosting Cluster={4} CorrelationId={5}", (Operation != null) ? Operation.ToString() : string.Empty, Status.ToString(), (Location != null) ? Location.ToString() : string.Empty, (Etag != null) ? Etag.ToString() : string.Empty, (Cluster != null) ? Cluster.ToString() : string.Empty, CorrelationId.ToString());
	}

	public string GetPropertiesString()
	{
		string newLine = Environment.NewLine;
		newLine = (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "Operation={0}", new object[1] { (Operation != null) ? Operation.ToString() : string.Empty });
		newLine = (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "Status={0}", new object[1] { Status.ToString() });
		newLine = (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "Location={0}", new object[1] { (Location != null) ? Location.ToString() : string.Empty });
		newLine = (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "Etag={0}", new object[1] { (Etag != null) ? Etag.ToString() : string.Empty });
		newLine = (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "Cluster={0}", new object[1] { (Cluster != null) ? Cluster.ToString() : string.Empty });
		return (string.IsNullOrEmpty(newLine) ? newLine : (newLine + Environment.NewLine)) + string.Format(CultureInfo.CurrentCulture, "CorrelationId={0}", new object[1] { CorrelationId.ToString() });
	}

	public override string ToString()
	{
		string fullName = GetType().FullName;
		string text = fullName + ": " + Message;
		string text2 = CreateMessageFromTemplate();
		if (!string.IsNullOrEmpty(creationMessage) && !string.Equals(creationMessage, text2))
		{
			text = text + Environment.NewLine + "  TemplateMessage: " + text2;
		}
		text += GetPropertiesString();
		if (base.InnerException != null)
		{
			text = text + " --->" + Environment.NewLine + base.InnerException.ToString() + Environment.NewLine + "   --- End of inner exception stack trace ---" + Environment.NewLine + "  (" + fullName + ".StackTrace:)";
		}
		if (StackTrace != null)
		{
			text = text + Environment.NewLine + StackTrace;
		}
		return text;
	}
}
