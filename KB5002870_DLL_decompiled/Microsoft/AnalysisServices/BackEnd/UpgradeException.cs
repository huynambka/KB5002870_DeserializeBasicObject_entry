using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public sealed class UpgradeException : Exception
{
	public string Stage { get; private set; }

	public UpgradeException(Exception ex, string stage)
		: base(ex.Message, ex)
	{
		Stage = stage;
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
