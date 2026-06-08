using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Tabular;

[Serializable]
public sealed class OutOfSyncException : AmoException
{
	private ObjectReference unknownReference;

	public ObjectReference UnknownReference => unknownReference;

	public OutOfSyncException(ObjectReference unknownReference)
		: base((unknownReference == null) ? string.Empty : SR.OutOfSyncException(unknownReference.Serialize()))
	{
		if (unknownReference == null)
		{
			throw new ArgumentNullException("unknownReference");
		}
		this.unknownReference = unknownReference;
	}

	private OutOfSyncException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		unknownReference = (ObjectReference)info.GetValue("ObjectReference", typeof(ObjectReference));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("ObjectReference", unknownReference, typeof(IObjectReference));
		((Exception)this).GetObjectData(info, context);
	}
}
