using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[KnownType(typeof(BpmDashboardItemNotFoundException))]
[KnownType(typeof(BpmDevException))]
[KnownType(typeof(BpmNoAccessException))]
[KnownType(typeof(BpmRenderingException))]
[KnownType(typeof(BpmServerExportException))]
[KnownType(typeof(BpmWarning))]
[KnownType(typeof(Exception))]
[KnownType(typeof(GridTooLargeForExportToExcelException))]
[KnownType(typeof(GridTooLargeForExportToPowerPointException))]
[Serializable]
public class BpmException : ApplicationException
{
	private ErrorCode errorCode;

	private readonly Exception nativeException;

	public bool EventLogged { get; set; }

	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode;
		}
		set
		{
			errorCode = value;
		}
	}

	[XmlIgnore]
	public Exception NativeException => nativeException;

	public BpmException()
	{
	}

	public BpmException(string msg)
		: base(msg)
	{
	}

	public BpmException(string msg, ErrorCode errorCode)
		: base(msg)
	{
		this.errorCode = errorCode;
	}

	public BpmException(string msg, Exception exception)
		: base(msg)
	{
		nativeException = exception;
	}

	public BpmException(string msg, Exception exception, ErrorCode errorCode)
		: base(msg)
	{
		this.errorCode = errorCode;
		nativeException = exception;
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("ErrorCode", (int)ErrorCode, typeof(int));
		info.AddValue("EventLogged", EventLogged, typeof(bool));
	}

	protected BpmException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		ErrorCode = (ErrorCode)info.GetInt32("ErrorCode");
		EventLogged = info.GetBoolean("EventLogged");
	}

	public XmlNode ToXml()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "BpmException", "https://www.microsoft.com/performancepoint/scorecards");
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "ErrorCode", "https://www.microsoft.com/performancepoint/scorecards");
		xmlNode2.InnerText = ErrorCode.ToString();
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "EventLogged", "https://www.microsoft.com/performancepoint/scorecards");
		xmlNode3.InnerText = EventLogged.ToString();
		xmlNode.AppendChild(xmlNode3);
		XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "Message", "https://www.microsoft.com/performancepoint/scorecards");
		xmlNode4.InnerText = Message;
		xmlNode.AppendChild(xmlNode4);
		return xmlNode;
	}
}
