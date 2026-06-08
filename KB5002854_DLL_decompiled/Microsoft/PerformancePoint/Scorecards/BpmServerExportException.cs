using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmServerExportException : BpmException
{
	private readonly string debugErrorText;

	private readonly string publicErrorText;

	public string DebugErrorText => debugErrorText;

	public string PublicErrorText => publicErrorText;

	public BpmServerExportException()
	{
	}

	public BpmServerExportException(string debugErrorText)
		: this(debugErrorText, Helper.GetString("ErrorCode_Unknown", Helper.GetCurrentUICulture()))
	{
	}

	public BpmServerExportException(string debugErrorText, string publicErrorText)
		: base(publicErrorText)
	{
		this.debugErrorText = debugErrorText;
		this.publicErrorText = publicErrorText;
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("DebugErrorText", DebugErrorText);
		info.AddValue("PublicErrorText", PublicErrorText);
	}
}
