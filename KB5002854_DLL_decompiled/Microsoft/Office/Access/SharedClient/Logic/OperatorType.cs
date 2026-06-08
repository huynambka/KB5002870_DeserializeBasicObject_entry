using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.SharedClient.Logic;

[DataContract]
[Imported]
public enum OperatorType
{
	[EnumMember]
	Equal,
	[EnumMember]
	IsChanged,
	[EnumMember]
	NotEqual,
	[EnumMember]
	GreaterThan,
	[EnumMember]
	LessThan,
	[EnumMember]
	IsBefore,
	[EnumMember]
	IsAfter,
	[EnumMember]
	Contains,
	[EnumMember]
	NotContains
}
