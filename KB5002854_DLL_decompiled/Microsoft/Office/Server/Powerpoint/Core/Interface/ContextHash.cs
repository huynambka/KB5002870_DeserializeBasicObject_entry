using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[DataContract]
public class ContextHash
{
	[DataMember]
	public string partName;

	[DataMember]
	public byte[] hash;
}
