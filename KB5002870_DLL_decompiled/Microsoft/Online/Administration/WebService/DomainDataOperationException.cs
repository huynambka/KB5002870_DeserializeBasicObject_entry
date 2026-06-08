using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService;

[DataContract(Name = "DomainDataOperationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[KnownType(typeof(DefaultDomainDeletionException))]
[KnownType(typeof(DefaultDomainInvalidAuthenticationException))]
[KnownType(typeof(DefaultDomainUnsetException))]
[KnownType(typeof(DomainCapabilitySetException))]
[KnownType(typeof(DomainCapabilityUnavailableException))]
[KnownType(typeof(DomainCapabilityUnsetException))]
[KnownType(typeof(DomainHasChildDomainException))]
[KnownType(typeof(DomainLiveNamespaceAuthenticationException))]
[KnownType(typeof(DomainLiveNamespaceExistsException))]
[KnownType(typeof(DomainLiveNamespaceUnmanagedException))]
[KnownType(typeof(DomainLiveNamespaceUriConflictException))]
[KnownType(typeof(DomainNameForbiddenWordException))]
[KnownType(typeof(DomainNotEmailVerifiedException))]
[KnownType(typeof(DomainNotEmptyException))]
[KnownType(typeof(DomainNotRootException))]
[KnownType(typeof(DomainOperationNotAllowedException))]
[KnownType(typeof(DomainOverlappingOperationException))]
[KnownType(typeof(DomainPendingDeletionException))]
[KnownType(typeof(DomainTakeoverNotScheduledException))]
[KnownType(typeof(DomainUnexpectedAuthenticationException))]
[KnownType(typeof(DomainUsedInApplicationException))]
[KnownType(typeof(DomainVerificationMissingCnameException))]
[KnownType(typeof(DomainVerificationMissingDnsRecordException))]
[KnownType(typeof(DomainVerificationWrongCnameTargetException))]
[KnownType(typeof(InitialDomainDeletionException))]
[KnownType(typeof(InitialDomainUpdateException))]
[KnownType(typeof(NonWhitelistedServicePlanException))]
[KnownType(typeof(SetUnverifiedDomainAsDefaultException))]
internal class DomainDataOperationException : DataOperationException
{
	private string DomainNameField;

	[DataMember]
	public string DomainName
	{
		get
		{
			return DomainNameField;
		}
		set
		{
			DomainNameField = value;
		}
	}
}
