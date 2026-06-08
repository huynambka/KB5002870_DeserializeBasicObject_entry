using System.Collections.Generic;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.DelveApi.DataModel;

[DataContract]
public class UserFullProperties : User, IVersionable<UserFullProperties>
{
	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual bool HasEditPermission { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string AboutMe { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string AboutMeTruncated { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string PastProjects { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Skills { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Schools { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Interest { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string OneDriveUrl { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string PointPublishingPersonalSiteUrl { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual User Assistant { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string MobilePhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Fax { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string HomePhone { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual ProfileDateTime BirthDate { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual ProfileDateTime HireDate { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string Responsibilities { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string SpsJobTitle { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string SpsDepartment { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual string SpsLocation { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual Dictionary<string, string> StringCustomProperties { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual Dictionary<string, ProfileDateTime> DateTimeCustomProperties { get; set; }

	[DataMember]
	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public virtual Dictionary<string, User> PersonTypeCustomProperties { get; set; }

	public new UserFullProperties ToVersion(int version)
	{
		if (version == 1)
		{
			return this;
		}
		throw new MiddleTierException(DelveApiErrorCode.UnsupportedVersionRequested, "Unsupported version requested.", HttpStatusCode.NotAcceptable);
	}
}
