using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[Serializable]
public class BulkSyncException : ReportException
{
	private readonly ExistingActions Act;

	public ExistingActions Action => Act;

	public BulkSyncException()
	{
		Act = ExistingActions.Undefined;
	}

	protected BulkSyncException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			Act = ExistingActions.Undefined;
		}
		else
		{
			Act = (ExistingActions)info.GetValue("BulkSyncException_Act", typeof(ExistingActions));
		}
	}

	public BulkSyncException(string message)
		: base(message)
	{
		Act = ExistingActions.Undefined;
	}

	public BulkSyncException(ExistingActions action, string message)
		: base(message)
	{
		Act = action;
	}

	public BulkSyncException(ExistingActions action, string message, Exception inner)
		: base(message, inner)
	{
		Act = action;
	}

	public BulkSyncException(string message, Exception inner)
		: base(message, inner)
	{
		Act = ExistingActions.Undefined;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info?.AddValue("BulkSyncException_Act", Act);
		((Exception)this).GetObjectData(info, context);
	}
}
