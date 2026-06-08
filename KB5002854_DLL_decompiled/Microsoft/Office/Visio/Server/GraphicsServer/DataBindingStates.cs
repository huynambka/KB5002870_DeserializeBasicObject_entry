using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[DataContract]
[Flags]
public enum DataBindingStates
{
	[EnumMember]
	None = 0,
	[EnumMember]
	ColumnDeleted = 1,
	[EnumMember]
	ColumnTypeChanged = 2,
	[EnumMember]
	RowDeleted = 4,
	[EnumMember]
	RowDuplicated = 8,
	[EnumMember]
	PrimaryKeyColumnDeleted = 0x10,
	[EnumMember]
	UnexpectedFailure = 0x40000000
}
