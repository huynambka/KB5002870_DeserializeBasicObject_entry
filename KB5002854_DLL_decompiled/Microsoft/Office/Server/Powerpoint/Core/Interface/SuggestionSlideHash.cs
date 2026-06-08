using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[DataContract]
public class SuggestionSlideHash
{
	[DataMember]
	public int slideSid;

	[DataMember]
	public byte[] imageStream;
}
