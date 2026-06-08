using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[DataContract]
public class ReplaceObjectResponseItem
{
	[DataMember]
	public int ItemIdx;

	[DataMember]
	public uint ShapeId;

	[DataMember]
	public string ItemLabel;

	[DataMember]
	public byte[] ImageStream;
}
