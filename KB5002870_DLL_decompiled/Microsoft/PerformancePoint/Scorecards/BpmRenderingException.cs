using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class BpmRenderingException : BpmException
{
	private readonly string debugErrorText;

	private readonly string publicErrorText;

	public string DebugErrorText => debugErrorText;

	public string PublicErrorText => publicErrorText;

	public BpmRenderingException(string debugErrorText, ErrorCode errorCode)
		: this(debugErrorText, Helper.GetString("ErrorCode_Unknown", Helper.GetCurrentUICulture()), errorCode)
	{
	}

	public BpmRenderingException(string debugErrorText, string publicErrorText, ErrorCode errorCode)
		: base(publicErrorText)
	{
		this.debugErrorText = debugErrorText;
		this.publicErrorText = publicErrorText;
		base.ErrorCode = errorCode;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("PublicErrorText", PublicErrorText);
		info.AddValue("DebugErrorText", DebugErrorText);
	}
}
