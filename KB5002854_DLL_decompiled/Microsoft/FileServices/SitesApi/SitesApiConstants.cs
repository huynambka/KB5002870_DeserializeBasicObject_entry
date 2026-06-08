namespace Microsoft.FileServices.SitesApi;

internal static class SitesApiConstants
{
	public static class CalculatedColumn
	{
		public const string Boolean = "boolean";

		public const string Currency = "currency";

		public const string DateTime = "dateTime";

		public const string Number = "number";

		public const string Text = "text";
	}

	public static class ChoiceColumn
	{
		public const string CheckBoxes = "checkBoxes";

		public const string DropDownMenu = "dropDownMenu";

		public const string RadioButtons = "radioButtons";
	}

	public static class ColumnDefinition
	{
		public const string Boolean = "boolean";

		public const string Calculated = "calculated";

		public const string Choice = "choice";

		public const string ColumnGroup = "columnGroup";

		public const string Currency = "currency";

		public const string CustomFormatter = "customFormatter";

		public const string DateTime = "dateTime";

		public const string DefaultValue = "defaultValue";

		public const string Description = "description";

		public const string DisplayName = "displayName";

		public const string EnforceUniqueValues = "enforceUniqueValues";

		public const string Hidden = "hidden";

		public const string Id = "id";

		public const string Indexed = "indexed";

		public const string Lookup = "lookup";

		public const string Name = "name";

		public const string Number = "number";

		public const string PersonOrGroup = "personOrGroup";

		public const string ReadOnly = "readOnly";

		public const string Required = "required";

		public const string Text = "text";
	}

	public static class ColumnLink
	{
		public const string Id = "id";

		public const string Name = "name";
	}

	public static class ContentClasses
	{
		public const string Site = "STS_Site";

		public const string Web = "STS_Web";
	}

	public static class CurrencyColumn
	{
		public const string Locale = "locale";
	}

	public static class ContentType
	{
		public const string ColumnLinks = "columnLinks";

		public const string Description = "description";

		public const string Group = "group";

		public const string Hidden = "hidden";

		public const string Id = "id";

		public const string InheritedFrom = "inheritedFrom";

		public const string Name = "name";

		public const string Order = "order";

		public const string ParentId = "parentId";

		public const string ReadOnly = "readOnly";

		public const string Sealed = "sealed";
	}

	public static class DateTimeColumn
	{
		public const string DateOnly = "dateOnly";

		public const string DateTime = "dateTime";

		public const string Default = "default";

		public const string Friendly = "friendly";

		public const string Standard = "standard";
	}

	public static class List
	{
		public const string Columns = "columns";

		public const string ContentTypes = "contentTypes";

		public const string DisplayName = "displayName";

		public const string ListInfo = "list";
	}

	public static class ListItem
	{
		public const string ContentType = "contentType";

		public const string Fields = "fields";
	}

	public static class Namespaces
	{
		public const string SharePoint = "oneDrive";
	}

	public static class NumberColumn
	{
		public const string Automatic = "automatic";

		public const string Five = "five";

		public const string Four = "four";

		public const string None = "none";

		public const string Number = "number";

		public const string One = "one";

		public const string Percentage = "percentage";

		public const string Three = "three";

		public const string Two = "two";
	}

	public static class ObjectNames
	{
		public const string Site = "site";

		public const string SiteCollectionFacet = "siteCollection";
	}

	public static class PersonOrGroupColumn
	{
		public const string Account = "account";

		public const string AccountFieldName = "Name";

		public const string ContentType = "contentType";

		public const string ContentTypeFieldName = "ContentTypeDisp";

		public const string Created = "created";

		public const string CreatedFieldName = "Created";

		public const string Department = "department";

		public const string DepartmentFieldName = "Department";

		public const string FirstName = "firstName";

		public const string FirstNameFieldName = "FirstName";

		public const string Id = "id";

		public const string IdFieldName = "ID";

		public const string LastName = "lastName";

		public const string LastNameFieldName = "LastName";

		public const string MobilePhone = "mobilePhone";

		public const string MobilePhoneFieldName = "MobilePhone";

		public const string Modified = "modified";

		public const string ModifiedFieldName = "Modified";

		public const string Name = "name";

		public const string NameFieldName = "Title";

		public const string NameWithPictureAndDetails = "nameWithPictureAndDetails";

		public const string NameWithPictureAndDetailsFieldName = "NameWithPictureAndDetails";

		public const string NameWithPresence = "nameWithPresence";

		public const string NameWithPresenceFieldName = "ImnName";

		public const string Office = "office";

		public const string OfficeFieldName = "Office";

		public const string PeopleAndGroups = "peopleAndGroups";

		public const string PeopleOnly = "peopleOnly";

		public const string PictureOnly36 = "pictureOnly36x36";

		public const string PictureOnly36FieldName = "PictureOnly_Size_36px";

		public const string PictureOnly48 = "pictureOnly48x48";

		public const string PictureOnly48FieldName = "PictureOnly_Size_48px";

		public const string PictureOnly72 = "pictureOnly72x72";

		public const string PictureOnly72FieldName = "PictureOnly_Size_72px";

		public const string SipAddress = "sipAddress";

		public const string SipAddressFieldName = "SipAddress";

		public const string Title = "title";

		public const string TitleFieldName = "JobTitle";

		public const string UserName = "userName";

		public const string UserNameFieldName = "UserName";

		public const string WorkEmail = "workEmail";

		public const string WorkEmailFieldName = "EMail";

		public const string WorkPhone = "workPhone";

		public const string WorkPhoneFieldName = "WorkPhone";
	}

	internal static class SiteSearchProperties
	{
		public const string ContentClass = "ContentClass";

		public const string Created = "Created";

		public const string DecodedWebUrl = "Path";

		public const string Description = "Description";

		public const string FileName = "FileName";

		public const string LastModifiedTime = "LastModifiedTime";

		public const string SiteId = "SiteId";

		public const string SiteTitle = "SiteTitle";

		public const string SiteUrl = "SPSiteUrl";

		public const string WebId = "WebId";
	}

	public static class TextColumn
	{
		public const string Plain = "plain";

		public const string RichText = "richText";
	}
}
