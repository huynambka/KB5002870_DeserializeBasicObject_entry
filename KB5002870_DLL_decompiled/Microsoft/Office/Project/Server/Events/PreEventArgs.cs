using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Events;

[DataContract]
[Serializable]
public abstract class PreEventArgs : SerializableEventArgs, IPreEventArgs
{
	[XmlSerializedField]
	private bool _cancel;

	[XmlSerializedField]
	private string _cancelReason;

	[DataMember]
	public bool Cancel
	{
		get
		{
			return _cancel;
		}
		set
		{
			_cancel = value;
		}
	}

	[DataMember]
	public string CancelReason
	{
		get
		{
			return _cancelReason;
		}
		set
		{
			_cancelReason = value;
		}
	}

	public void CancelEvent(string reason)
	{
		_cancel = true;
		_cancelReason = reason;
	}
}
