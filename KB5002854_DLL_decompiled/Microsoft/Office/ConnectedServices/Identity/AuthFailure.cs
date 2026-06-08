using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.ConnectedServices.Identity;

[DataContract]
[Serializable]
public class AuthFailure
{
	private const string ToStringFormat = "{0}: {1}";

	[DataMember]
	public FailureReason Reason { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public object Info { get; set; }

	public AuthFailure(FailureReason reason, string message = "", object info = null)
	{
		Reason = reason;
		Message = message;
		Info = info;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { Reason, Message });
	}
}
