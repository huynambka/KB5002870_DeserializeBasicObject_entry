using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "PropertyValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(IncorrectPasswordException))]
[KnownType(typeof(InvalidPasswordContainMemberNameException))]
[KnownType(typeof(InvalidPasswordException))]
[KnownType(typeof(InvalidPasswordWeakException))]
[KnownType(typeof(ItemCountValidationException))]
[KnownType(typeof(PropertyDomainValidationException))]
[KnownType(typeof(PropertyNotSettableException))]
[KnownType(typeof(ServicePrincipalCredentialNotSettableException))]
[KnownType(typeof(StringLengthValidationException))]
[KnownType(typeof(StringSyntaxValidationException))]
[KnownType(typeof(TooManyApplicationPasswordsException))]
[KnownType(typeof(TooManyMappedTenantsException))]
[KnownType(typeof(TooManySearchResultsException))]
[KnownType(typeof(TooManyUnverifiedDomainException))]
[KnownType(typeof(TooManyUserViewsException))]
[KnownType(typeof(TooManyVerifiedDomainException))]
[KnownType(typeof(UniquenessValidationException))]
internal class PropertyValidationException : MsolAdministrationException
{
	private string ParentObjectTypeField;

	private string PropertyNameField;

	[DataMember]
	public string ParentObjectType
	{
		get
		{
			return ParentObjectTypeField;
		}
		set
		{
			ParentObjectTypeField = value;
		}
	}

	[DataMember]
	public string PropertyName
	{
		get
		{
			return PropertyNameField;
		}
		set
		{
			PropertyNameField = value;
		}
	}
}
