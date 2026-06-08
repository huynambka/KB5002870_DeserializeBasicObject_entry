using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

[DataContract]
internal class AADUser
{
	[DataMember(Name = "userPrincipalName", IsRequired = true)]
	internal string UserPrincipalName { get; set; }

	[DataMember(Name = "onPremisesSecurityIdentifier", IsRequired = true)]
	internal string OnPremisesSecurityIdentifier { get; set; }

	[DataMember(Name = "sipProxyAddress")]
	internal string SipProxyAddress { get; set; }
}
