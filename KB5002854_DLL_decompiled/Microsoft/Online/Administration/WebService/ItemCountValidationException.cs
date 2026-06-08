using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "ItemCountValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(TooManyApplicationPasswordsException))]
[KnownType(typeof(TooManyMappedTenantsException))]
[KnownType(typeof(TooManySearchResultsException))]
[KnownType(typeof(TooManyUnverifiedDomainException))]
[KnownType(typeof(TooManyUserViewsException))]
[KnownType(typeof(TooManyVerifiedDomainException))]
internal class ItemCountValidationException : PropertyValidationException
{
	private int? MaxCountField;

	private int? MinCountField;

	[DataMember]
	public int? MaxCount
	{
		get
		{
			return MaxCountField;
		}
		set
		{
			MaxCountField = value;
		}
	}

	[DataMember]
	public int? MinCount
	{
		get
		{
			return MinCountField;
		}
		set
		{
			MinCountField = value;
		}
	}
}
