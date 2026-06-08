using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200055A RID: 1370
	[KnownType(typeof(LicenseQuotaExceededException))]
	[KnownType(typeof(TenantNotTakeoverTargetException))]
	[DebuggerStepThrough]
	[KnownType(typeof(InvalidLicenseConfigurationException))]
	[KnownType(typeof(InvalidUserLicenseException))]
	[KnownType(typeof(InvalidSubscriptionStatusException))]
	[KnownType(typeof(InvalidUserLicenseOptionException))]
	[KnownType(typeof(InvalidServicePlanException))]
	[KnownType(typeof(RightsManagementVersionOutOfDateException))]
	[KnownType(typeof(TenantNotPartnerTypeException))]
	[KnownType(typeof(ServiceIsNotOfferedException))]
	[DataContract(Name = "InvalidParameterException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class InvalidParameterException : MsolAdministrationException
	{
		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003352 RID: 13138 RVA: 0x001F75C8 File Offset: 0x001F57C8
		// (set) Token: 0x06003353 RID: 13139 RVA: 0x001F75D0 File Offset: 0x001F57D0
		[DataMember]
		public string ParameterName
		{
			get
			{
				return this.ParameterNameField;
			}
			set
			{
				this.ParameterNameField = value;
			}
		}

		// Token: 0x040022F4 RID: 8948
		private string ParameterNameField;
	}
}
