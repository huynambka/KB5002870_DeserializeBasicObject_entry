using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.ProfileResult;

[DataContract]
internal sealed class PersonMagazineUserProfile
{
	[DataMember]
	internal string AadObjectId { get; set; }

	[DataMember]
	internal string DisplayName { get; set; }

	[DataMember]
	internal string PictureUrl { get; set; }

	[DataMember]
	internal string Title { get; set; }

	[DataMember]
	internal string DepartmentName { get; set; }

	[DataMember]
	internal bool HasEditPermission { get; set; }

	[DataMember]
	internal string AboutMe { get; set; }

	[DataMember]
	internal string AboutMeTruncated { get; set; }

	[DataMember]
	internal string Email { get; set; }

	[DataMember]
	internal string Lync { get; set; }

	[DataMember]
	internal string Phone { get; set; }

	[DataMember]
	internal string Office { get; set; }

	[DataMember]
	internal string PastProjects { get; set; }

	[DataMember]
	internal string Skills { get; set; }

	[DataMember]
	internal string Schools { get; set; }

	[DataMember]
	internal string Birthday { get; set; }

	[DataMember]
	internal string Interest { get; set; }

	[DataMember]
	internal string OneDriveUrl { get; set; }

	[DataMember]
	internal string UserName { get; set; }

	[DataMember]
	internal string PointPublishingPersonalSiteUrl { get; set; }

	[DataMember]
	internal PersonIdentity Assistant { get; set; }

	[DataMember]
	internal string MobilePhone { get; set; }

	[DataMember]
	internal string Fax { get; set; }

	[DataMember]
	internal string HomePhone { get; set; }

	[DataMember]
	internal string OfficeLocation { get; set; }

	[DataMember]
	internal ProfileDateTime BirthDate { get; set; }

	[DataMember]
	internal ProfileDateTime HireDate { get; set; }

	[DataMember]
	public UserProfileResults<SPKeyValuePair<string, string>[]> StringCustomProperties { get; set; }

	[DataMember]
	public UserProfileCollection<DateTimeCustomProperty> DateTimeCustomProperties { get; set; }

	[DataMember]
	public UserProfileCollection<CustomPropertyPerson> PersonTypeCustomProperties { get; set; }
}
