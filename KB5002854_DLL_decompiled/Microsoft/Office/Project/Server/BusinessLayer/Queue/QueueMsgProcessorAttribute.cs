using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueueMsgProcessorAttribute : Attribute
{
	private QueueConstants.QueueMsgType msgType;

	private QueueConstants.QueueID validType;

	private bool _needsReportingSchemaAccess;

	public QueueConstants.QueueMsgType MessageType => msgType;

	public QueueConstants.QueueID ValidType => validType;

	public bool NeedsReportingSchemaAccess => _needsReportingSchemaAccess;

	public QueueMsgProcessorAttribute(QueueConstants.QueueMsgType msgType, QueueConstants.QueueID validType)
	{
		this.msgType = msgType;
		this.validType = validType;
	}

	public QueueMsgProcessorAttribute(QueueConstants.QueueMsgType msgType, QueueConstants.QueueID validType, bool needsReportingSchemaAccess)
		: this(msgType, validType)
	{
		_needsReportingSchemaAccess = needsReportingSchemaAccess;
	}
}
