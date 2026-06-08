using System.Collections.Generic;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class TaxonomyProtocolConstants
{
	private static class ColumnShortName
	{
		internal const string PartitionId = "a0";

		internal const string GroupId = "a1";

		internal const string PrincipalName = "a2";

		internal const string DisplayName = "a3";

		internal const string Rights = "a4";

		internal const string Action = "a5";

		internal const string Id = "a6";

		internal const string CreatedTime = "a7";

		internal const string LastModifiedTime = "a8";

		internal const string UniqueId = "a9";

		internal const string SourceId = "a10";

		internal const string Description = "a11";

		internal const string Name = "a12";

		internal const string Owner = "a14";

		internal const string Type = "a15";

		internal const string IsOpen = "a16";

		internal const string AvailableForTagging = "a17";

		internal const string Stakeholders = "a18";

		internal const string LastUsedTime = "a19";

		internal const string UseCount = "a20";

		internal const string IsDeprecated = "a21";

		internal const string IsDeleted = "a22";

		internal const string MergedIdList = "a23";

		internal const string TermSetId = "a24";

		internal const string ParentTermId = "a25";

		internal const string IsSource = "a26";

		internal const string AnyDefaultLabelChanged = "a27";

		internal const string MergeTargetTermId = "a28";

		internal const string TargetLastModifiedTime = "a29";

		internal const string AddToLog = "a30";

		internal const string IsDefault = "a31";

		internal const string Label = "a32";

		internal const string LCID = "a33";

		internal const string TermId = "a34";

		internal const string IsKeyword = "a35";

		internal const string PreviousLabel = "a36";

		internal const string PropertyName = "a37";

		internal const string PropertyValue = "a38";

		internal const string IdPath = "a39";

		internal const string Path = "a40";

		internal const string TermSetGuid = "a41";

		internal const string TermSetName = "a42";

		internal const string ParentTermGuid = "a43";

		internal const string GuidPath = "a45";

		internal const string SourceTermSetId = "a46";

		internal const string SourceParentTermId = "a47";

		internal const string GroupUniqueId = "a48";

		internal const string TermSetUniqueId = "a49";

		internal const string ObjectUniqueId = "a50";

		internal const string ObjectId = "a51";

		internal const string ObjectType = "a52";

		internal const string ChangeType = "a53";

		internal const string ChangeTime = "a54";

		internal const string ChangeData = "a55";

		internal const string ModifiedBy = "a56";

		internal const string ChildTermId = "a57";

		internal const string IsDefaultLanguage = "a58";

		internal const string WorkingLanguageId = "a59";

		internal const string SiteGuid = "a60";

		internal const string ClientId = "a61";

		internal const string Settings = "a62";

		internal const string SiteUrl = "a63";

		internal const string ObjectName = "a64";

		internal const string Stage = "a65";

		internal const string Message = "a66";

		internal const string CustomSortOrder = "a67";

		internal const string Contact = "a68";

		internal const string HasChildren = "a69";

		internal const string IsFirstOnly = "a70";

		internal const string FullGuidPath = "a71";

		internal const string IsReadOnly = "a72";

		internal const string WssIds = "a1000";

		internal const string AbsoluteCustomSortOrder = "a72";

		internal const string MaxChangeTime = "a73";

		internal const string PinSourceTermSetId = "a74";

		internal const string SkipDuplicateCheck = "a75";

		internal static Dictionary<string, string> NameMap;

		static ColumnShortName()
		{
			NameMap = new Dictionary<string, string>();
			Initialize(NameMap);
		}

		private static void Initialize(Dictionary<string, string> nameMap)
		{
			NameMap.Add("PartitionId", "a0");
			NameMap.Add("GroupId", "a1");
			NameMap.Add("PrincipalName", "a2");
			NameMap.Add("DisplayName", "a3");
			NameMap.Add("Rights", "a4");
			nameMap.Add("Id", "a6");
			nameMap.Add("CreatedTime", "a7");
			nameMap.Add("LastModifiedTime", "a8");
			nameMap.Add("UniqueId", "a9");
			nameMap.Add("Description", "a11");
			nameMap.Add("Name", "a12");
			nameMap.Add("Owner", "a14");
			nameMap.Add("CustomSortOrder", "a67");
			nameMap.Add("Type", "a15");
			nameMap.Add("IsOpen", "a16");
			nameMap.Add("AvailableForTagging", "a17");
			nameMap.Add("Stakeholders", "a18");
			nameMap.Add("Contact", "a68");
			nameMap.Add("LastUsedTime", "a19");
			nameMap.Add("UseCount", "a20");
			nameMap.Add("IsDeprecated", "a21");
			nameMap.Add("IsDeleted", "a22");
			nameMap.Add("MergedIdList", "a23");
			nameMap.Add("ClientId", "a61");
			nameMap.Add("TermSetId", "a24");
			nameMap.Add("ParentTermId", "a25");
			nameMap.Add("IsSource", "a26");
			nameMap.Add("IsDefault", "a31");
			nameMap.Add("Label", "a32");
			nameMap.Add("LCID", "a33");
			nameMap.Add("TermId", "a34");
			nameMap.Add("IsKeyword", "a35");
			nameMap.Add("PropertyName", "a37");
			nameMap.Add("PropertyValue", "a38");
			nameMap.Add("IdPath", "a39");
			nameMap.Add("Path", "a40");
			nameMap.Add("TermSetGuid", "a41");
			nameMap.Add("TermSetName", "a42");
			nameMap.Add("ParentTermGuid", "a43");
			nameMap.Add("FullGuidPath", "a71");
			nameMap.Add("GroupUniqueId", "a48");
			nameMap.Add("TermSetUniqueId", "a49");
			nameMap.Add("ObjectUniqueId", "a50");
			nameMap.Add("ObjectId", "a51");
			nameMap.Add("ObjectType", "a52");
			nameMap.Add("ChangeType", "a53");
			nameMap.Add("ChangeTime", "a54");
			nameMap.Add("MaxChangeTime", "a73");
			nameMap.Add("ChangeData", "a55");
			nameMap.Add("ModifiedBy", "a56");
			nameMap.Add("ChildTermId", "a57");
			nameMap.Add("IsDefaultLanguage", "a58");
			nameMap.Add("WorkingLanguageId", "a59");
			nameMap.Add("SiteGuid", "a60");
			nameMap.Add("Settings", "a62");
			nameMap.Add("SiteUrl", "a63");
			nameMap.Add("ObjectName", "a64");
			nameMap.Add("Stage", "a65");
			nameMap.Add("Message", "a66");
			nameMap.Add("IsFirstOnly", "a70");
			nameMap.Add("WssIds", "a1000");
			nameMap.Add("PinSourceTermSetId", "a74");
			nameMap.Add("IsReadOnly", "a72");
		}
	}

	internal static class LanguageColumnShortName
	{
		internal const string IsDefaultLanguage = "a58";

		internal const string PartitionId = "a0";

		internal const string WorkingLanguageId = "a59";
	}

	internal static class UsedTerms
	{
		internal const string SiteGuid = "a60";

		internal const string PartitionId = "a0";

		internal const string TermSetId = "a24";

		internal const string TermId = "a34";
	}

	internal static class TableShortName
	{
		internal const string Group = "G";

		internal const string Language = "L";

		internal const string Permission = "P";

		internal const string TermSet = "TS";

		internal const string Term = "T";

		internal const string TermLabel = "TL";

		internal const string TermDescription = "TD";

		internal const string TermProperty = "TP";

		internal const string TermSetMembership = "TM";

		internal const string ChangeLog = "CL";

		internal const string UsedTerms = "UT";

		internal const string ServiceSettings = "SS";

		internal const string ApplicationLog = "AL";

		internal const string ChildTerm = "CT";

		internal const string GroupTermSetIds = "GTSIds";

		internal const string RootTerm = "RT";

		internal const string GroupIds = "GIds";

		internal const string KeywordTermSetId = "KTSId";

		internal const string SystemGroupId = "SGId";

		internal const string OrphanedTermSetId = "OTSId";

		internal const string MergedId = "MI";
	}

	internal static class PermissionsColumnShortName
	{
		internal const string PartitionId = "a0";

		internal const string GroupId = "a1";

		internal const string PrincipalName = "a2";

		internal const string DisplayName = "a3";

		internal const string Rights = "a4";
	}

	internal class TaxonomyItemColumnShortName
	{
		internal const string Action = "a5";

		internal const string Id = "a6";

		internal const string PartitionId = "a0";

		internal const string CreatedTime = "a7";

		internal const string LastModifiedTime = "a8";

		internal const string UniqueId = "a9";

		internal const string SourceId = "a10";

		internal TaxonomyItemColumnShortName()
		{
		}
	}

	internal class GroupColumnShortName : TaxonomyItemColumnShortName
	{
		internal const string Description = "a11";

		internal const string Name = "a12";

		internal const string Type = "a15";

		internal GroupColumnShortName()
		{
		}
	}

	internal class ServiceSettingsShortName
	{
		internal const string PartitionId = "a0";

		internal const string Settings = "a62";

		internal ServiceSettingsShortName()
		{
		}
	}

	internal static class ApplicationLogColumnShortName
	{
		internal const string PartitionId = "a0";

		internal const string SiteUrl = "a63";

		internal const string ObjectName = "a64";

		internal const string Stage = "a65";

		internal const string Message = "a66";

		internal const string CreatedTime = "a7";
	}

	internal class TermSetColumnShortName : TaxonomyItemColumnShortName
	{
		internal const string Owner = "a14";

		internal const string CustomSortOrder = "a67";

		internal const string Name = "a12";

		internal const string Description = "a11";

		internal const string Type = "a15";

		internal const string IsOpen = "a16";

		internal const string AvailableForTagging = "a17";

		internal const string Stakeholders = "a18";

		internal const string Contact = "a68";

		internal const string GroupId = "a1";

		internal TermSetColumnShortName()
		{
		}
	}

	internal class TermColumnShortName : TaxonomyItemColumnShortName
	{
		internal const string Owner = "a14";

		internal const string LastUsedTime = "a19";

		internal const string UseCount = "a20";

		internal const string IsDeprecated = "a21";

		internal const string IsDeleted = "a22";

		internal const string MergedIdList = "a23";

		internal const string ClientId = "a61";

		internal const string AbsoluteCustomSortOrder = "a72";

		internal const string TermSetId = "a24";

		internal const string ParentTermId = "a25";

		internal const string AvailableForTagging = "a17";

		internal const string CustomSortOrder = "a67";

		internal const string IsSource = "a26";

		internal const string AnyDefaultLabelChanged = "a27";

		internal const string MergeTargetTermId = "a28";

		internal const string TargetLastModifiedTime = "a29";

		internal const string AddToLog = "a30";

		internal const string WssIds = "a1000";

		internal const string ChangeData = "a55";

		internal TermColumnShortName()
		{
		}
	}

	internal static class TermLabelColumnShortName
	{
		internal const string IsDefault = "a31";

		internal const string Label = "a32";

		internal const string LCID = "a33";

		internal const string TermId = "a34";

		internal const string IsKeyword = "a35";

		internal const string IsFirstOnly = "a70";

		internal const string PreviousLabel = "a36";

		internal const string SkipDuplicateCheck = "a75";
	}

	internal static class TermDescriptionColumnShortName
	{
		internal const string Description = "a11";

		internal const string LCID = "a33";

		internal const string TermId = "a34";
	}

	internal static class TermPropertyColumnShortName
	{
		internal const string TermId = "a34";

		internal const string TermSetId = "a24";

		internal const string PropertyName = "a37";

		internal const string PropertyValue = "a38";
	}

	internal static class TermSetMembershipColumnShortName
	{
		internal const string TermSetId = "a24";

		internal const string TermId = "a34";

		internal const string IdPath = "a39";

		internal const string ParentTermId = "a25";

		internal const string AvailableForTagging = "a17";

		internal const string CustomSortOrder = "a67";

		internal const string IsSource = "a26";

		internal const string PinSourceTermSetId = "a74";

		internal const string Path = "a40";

		internal const string TermSetGuid = "a41";

		internal const string TermSetName = "a42";

		internal const string ParentTermGuid = "a43";

		internal const string GuidPath = "a45";

		internal const string TermSetType = "a15";

		internal const string FullGuidPath = "a71";

		internal const string HasChildren = "a69";

		internal const string SourceTermSetId = "a46";

		internal const string SourceParentTermId = "a47";
	}

	internal static class ChangeLogColumnShortName
	{
		internal const string PartitionId = "a0";

		internal const string GroupUniqueId = "a48";

		internal const string TermSetUniqueId = "a49";

		internal const string ObjectUniqueId = "a50";

		internal const string ObjectId = "a51";

		internal const string ObjectType = "a52";

		internal const string ChangeType = "a53";

		internal const string ChangeTime = "a54";

		internal const string MaxChangeTime = "a73";

		internal const string ChangeData = "a55";

		internal const string ModifiedBy = "a56";
	}

	internal static class ChildTermColumnShortName
	{
		internal const string ParentTermId = "a25";

		internal const string ChildTermId = "a57";
	}

	internal static string GetColumnShortName(string columnName)
	{
		return ColumnShortName.NameMap[columnName];
	}
}
