using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000570 RID: 1392
	[KnownType(typeof(TooManyVerifiedDomainException))]
	[KnownType(typeof(InvalidPasswordContainMemberNameException))]
	[DebuggerStepThrough]
	[KnownType(typeof(PropertyNotSettableException))]
	[DataContract(Name = "PropertyValidationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[KnownType(typeof(ItemCountValidationException))]
	[KnownType(typeof(TooManyApplicationPasswordsException))]
	[KnownType(typeof(TooManyUserViewsException))]
	[KnownType(typeof(TooManySearchResultsException))]
	[KnownType(typeof(TooManyMappedTenantsException))]
	[KnownType(typeof(TooManyUnverifiedDomainException))]
	[KnownType(typeof(StringLengthValidationException))]
	[KnownType(typeof(UniquenessValidationException))]
	[KnownType(typeof(ServicePrincipalCredentialNotSettableException))]
	[KnownType(typeof(PropertyDomainValidationException))]
	[KnownType(typeof(StringSyntaxValidationException))]
	[KnownType(typeof(InvalidPasswordException))]
	[KnownType(typeof(IncorrectPasswordException))]
	[KnownType(typeof(InvalidPasswordWeakException))]
	internal class PropertyValidationException : MsolAdministrationException
	{
		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003394 RID: 13204 RVA: 0x001F77EE File Offset: 0x001F59EE
		// (set) Token: 0x06003395 RID: 13205 RVA: 0x001F77F6 File Offset: 0x001F59F6
		[DataMember]
		public string ParentObjectType
		{
			get
			{
				return this.ParentObjectTypeField;
			}
			set
			{
				this.ParentObjectTypeField = value;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003396 RID: 13206 RVA: 0x001F77FF File Offset: 0x001F59FF
		// (set) Token: 0x06003397 RID: 13207 RVA: 0x001F7807 File Offset: 0x001F5A07
		[DataMember]
		public string PropertyName
		{
			get
			{
				return this.PropertyNameField;
			}
			set
			{
				this.PropertyNameField = value;
			}
		}

		// Token: 0x0400230A RID: 8970
		private string ParentObjectTypeField;

		// Token: 0x0400230B RID: 8971
		private string PropertyNameField;
	}
}
