using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.AadGraphEntities;

[DataContract]
internal sealed class AadGraphUser
{
	[DataMember(Name = "userPrincipalName")]
	public string UserPrincipalName { get; set; }

	[DataMember(Name = "displayName")]
	public string DisplayName { get; set; }

	[DataMember(Name = "objectId")]
	public Guid ObjectId { get; set; }

	[DataMember(Name = "objectType")]
	public string ObjectType { get; set; }

	[DataMember(Name = "accountEnabled")]
	public bool AccountEnabled { get; set; }

	[DataMember(Name = "userType")]
	public string UserType { get; set; }

	[DataMember(Name = "mail")]
	public string Mail { get; set; }

	[DataMember(Name = "jobTitle")]
	public string JobTitle { get; set; }

	[DataMember(Name = "assignedLicenses")]
	public List<AadGraphAssignedLicense> AssignedLicenses { get; set; }

	[DataMember(Name = "assignedPlans")]
	public List<AadGraphAssignedPlan> AssignedPlans { get; set; }

	[DataMember(Name = "proxyAddresses")]
	public List<string> ProxyAddresses { get; set; }

	[DataMember(Name = "preferredLanguage")]
	public string PreferredLanguage { get; set; }

	[DataMember(Name = "physicalDeliveryOfficeName")]
	public string OfficeLocation { get; set; }

	[DataMember(Name = "department")]
	public string Department { get; set; }

	[DataMember(Name = "sipProxyAddress")]
	public string SipAddress { get; set; }

	[DataMember(Name = "telephoneNumber")]
	public string TelephoneNumber { get; set; }
}
