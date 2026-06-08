using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public sealed class ProfileViewEditPolicies : IVersionable<ProfileViewEditPolicies>
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Assistant { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy DisplayName { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Skills { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Schools { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Projects { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy JobTitle { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy SpsJobTitle { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy PictureUrl { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Department { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy SpsDepartment { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy AboutMe { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy WorkEmail { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Email { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy SipAddress { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy OneDriveUrl { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy WorkPhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Office { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy PersonalSiteUrl { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy MobilePhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Fax { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy HomePhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy OfficeLocation { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy BirthDate { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy HireDate { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Interests { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public ProfilePropertyViewEditPolicy Responsibilities { get; set; }

	public ProfileViewEditPolicies ToVersion(int version)
	{
		if (version >= 1 && version <= 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
