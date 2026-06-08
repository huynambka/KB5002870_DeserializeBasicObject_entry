using System;

namespace Microsoft.SharePoint.Internal;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
public sealed class PoundPercentUnsafeAttribute : Attribute
{
	public string Message { get; set; }

	public bool AlternateNotImplemented { get; set; }

	public string ID { get; set; }

	public PoundPercentUnsafeAttribute()
	{
	}

	public PoundPercentUnsafeAttribute(string message)
		: this(message, null)
	{
	}

	public PoundPercentUnsafeAttribute(string message, string id)
	{
		Message = message;
		ID = id;
	}
}
