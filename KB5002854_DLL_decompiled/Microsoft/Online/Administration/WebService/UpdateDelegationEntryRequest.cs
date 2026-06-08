using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "UpdateDelegationEntryRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal class UpdateDelegationEntryRequest : Request
{
	private DelegationEntry DelegationEntryField;

	private byte[] NewDelegationScopeField;

	private DateTime? NewEndTimeField;

	[DataMember]
	public DelegationEntry DelegationEntry
	{
		get
		{
			return DelegationEntryField;
		}
		set
		{
			DelegationEntryField = value;
		}
	}

	[DataMember]
	public byte[] NewDelegationScope
	{
		get
		{
			return NewDelegationScopeField;
		}
		set
		{
			NewDelegationScopeField = value;
		}
	}

	[DataMember]
	public DateTime? NewEndTime
	{
		get
		{
			return NewEndTimeField;
		}
		set
		{
			NewEndTimeField = value;
		}
	}
}
