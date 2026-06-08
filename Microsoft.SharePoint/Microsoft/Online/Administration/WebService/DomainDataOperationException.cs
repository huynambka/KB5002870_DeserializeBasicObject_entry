using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000535 RID: 1333
	[KnownType(typeof(DefaultDomainDeletionException))]
	[KnownType(typeof(DomainNotEmptyException))]
	[KnownType(typeof(DomainVerificationMissingDnsRecordException))]
	[KnownType(typeof(DomainVerificationWrongCnameTargetException))]
	[KnownType(typeof(DomainVerificationMissingCnameException))]
	[KnownType(typeof(DomainOverlappingOperationException))]
	[KnownType(typeof(DomainLiveNamespaceUnmanagedException))]
	[KnownType(typeof(InitialDomainUpdateException))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainDataOperationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[KnownType(typeof(DomainNotRootException))]
	[KnownType(typeof(DomainOperationNotAllowedException))]
	[KnownType(typeof(DomainLiveNamespaceExistsException))]
	[KnownType(typeof(DomainNameForbiddenWordException))]
	[KnownType(typeof(DomainCapabilitySetException))]
	[KnownType(typeof(DomainUnexpectedAuthenticationException))]
	[KnownType(typeof(NonWhitelistedServicePlanException))]
	[KnownType(typeof(DomainPendingDeletionException))]
	[KnownType(typeof(DomainCapabilityUnavailableException))]
	[KnownType(typeof(DomainLiveNamespaceAuthenticationException))]
	[KnownType(typeof(DomainLiveNamespaceUriConflictException))]
	[KnownType(typeof(DomainTakeoverNotScheduledException))]
	[KnownType(typeof(DomainNotEmailVerifiedException))]
	[KnownType(typeof(InitialDomainDeletionException))]
	[KnownType(typeof(DomainHasChildDomainException))]
	[KnownType(typeof(DomainCapabilityUnsetException))]
	[KnownType(typeof(DomainUsedInApplicationException))]
	[KnownType(typeof(SetUnverifiedDomainAsDefaultException))]
	[KnownType(typeof(DefaultDomainUnsetException))]
	[KnownType(typeof(DefaultDomainInvalidAuthenticationException))]
	internal class DomainDataOperationException : DataOperationException
	{
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003319 RID: 13081 RVA: 0x001F73F6 File Offset: 0x001F55F6
		// (set) Token: 0x0600331A RID: 13082 RVA: 0x001F73FE File Offset: 0x001F55FE
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x040022EA RID: 8938
		private string DomainNameField;
	}
}
