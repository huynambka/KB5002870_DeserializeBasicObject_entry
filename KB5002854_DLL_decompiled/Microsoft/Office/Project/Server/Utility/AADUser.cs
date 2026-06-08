using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.Utility;

[DataContract]
public class AADUser
{
	[DataMember]
	internal List<assignedLicense> assignedLicenses;

	[DataMember]
	internal string userPrincipalName { get; set; }

	[DataMember]
	internal string displayName { get; set; }

	[DataMember]
	internal string objectId { get; set; }

	[DataMember]
	internal string objectType { get; set; }

	[DataMember]
	internal bool accountEnabled { get; set; }

	[DataMember]
	internal List<assignedPlan> assignedPlans { get; set; }

	[DataMember]
	internal string city { get; set; }

	[DataMember]
	internal string country { get; set; }

	[DataMember]
	internal string department { get; set; }

	[DataMember]
	internal bool? dirSyncEnabled { get; set; }

	[DataMember]
	internal string facsimileTelephoneNumber { get; set; }

	[DataMember]
	internal string givenName { get; set; }

	[DataMember]
	internal string jobTitle { get; set; }

	[DataMember]
	internal string lastDirSyncTime { get; set; }

	[DataMember]
	internal string mail { get; set; }

	[DataMember]
	internal string mailNickname { get; set; }

	[DataMember]
	internal string mobile { get; set; }

	[DataMember]
	internal string[] otherMails { get; set; }

	[DataMember]
	internal string passwordPolicies { get; set; }

	[DataMember]
	internal passwordProfile passwordProfile { get; set; }

	[DataMember]
	internal string physicalDeliveryOfficeName { get; set; }

	[DataMember]
	internal string postalCode { get; set; }

	[DataMember]
	internal string preferredLanguage { get; set; }

	[DataMember]
	internal List<provisionedPlan> provisionPlans { get; set; }

	[DataMember]
	internal List<provisioningError> provisioningErrors { get; set; }

	[DataMember]
	internal string[] proxyAddresses { get; set; }

	[DataMember]
	internal string state { get; set; }

	[DataMember]
	internal string streetAddress { get; set; }

	[DataMember]
	internal string surname { get; set; }

	[DataMember]
	internal string telephoneNumber { get; set; }

	[DataMember]
	internal Stream thumbnailPhoto { get; set; }

	[DataMember]
	internal string usageLocation { get; set; }
}
