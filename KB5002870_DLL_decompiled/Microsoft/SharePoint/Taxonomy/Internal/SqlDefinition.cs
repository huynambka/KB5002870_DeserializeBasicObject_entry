using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class SqlDefinition
{
	internal static class CommonParameters
	{
		internal const string PartitionId = "@PartitionId";
	}

	internal static class GetServiceSettings
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_GetServiceSettings";

		internal static string[] Tables = new string[1] { "SS" };
	}

	internal static class GetSessionData
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_GetSessionData";

		internal static string[] Tables = new string[7] { "L", "GIds", "P", "SGId", "KTSId", "OTSId", "CL" };
	}

	internal static class RetrieveTableNames
	{
		internal const string Command = "proc_ECM_RetrieveTableNames";
	}

	internal static class GetGroupByGuid
	{
		internal static class Parameters
		{
			internal const string GroupGuid = "@GroupGuid";

			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_GetGroupByGuid";

		internal static string[] Tables = GetGroups.Tables;
	}

	internal static class GetGroups
	{
		internal static class Parameters
		{
			internal const string GroupIdList = "@GroupIdList";

			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_GetGroups";

		internal static string[] Tables = new string[3] { "G", "P", "GTSIds" };
	}

	internal static class GetTermSets
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetIdList = "@TermSetIdList";

			internal const string IsGuidList = "@IsGuidList";

			internal const string GetGroup = "@GetGroup";
		}

		internal const string Command = "proc_ECM_GetTermSets";

		internal static string[] Tables = new string[3] { "TS", "RT", "TP" };
	}

	internal static class GetSortedChildTermIds
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetId = "@TermSetId";

			internal const string ParentTermId = "@ParentTermId";

			internal const string Locale = "@Locale";
		}

		internal const string Command = "proc_ECM_GetSortedChildTermIds";

		internal static string[] Tables = new string[1] { "T" };
	}

	internal static class GetTermSetAndAllTerms
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetId = "@TermSetId";

			internal const string LimitMembership = "@LimitMembership";
		}

		internal const string Command = "proc_ECM_GetAllTerms";

		internal static string[] Tables = GetTerms.Tables;
	}

	internal static class GetDescendentTerms
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetId = "@TermSetId";

			internal const string TermId = "@TermId";
		}

		internal const string Command = "proc_ECM_GetDescendentTerms";

		internal static string[] Tables = GetTerms.Tables;
	}

	internal static class GetChangesForListSync
	{
		internal static class Parameters
		{
			internal const string SinceTime = "@SinceTime";

			internal const string WebAppId = "@WebAppId";
		}

		internal const string Command = "proc_ECM_GetChangesForListSync";

		internal static string[] Tables = GetTerms.Tables;
	}

	internal static class CleanupChangeLog
	{
		internal const string Command = "proc_ECM_CleanupChangeLog";

		internal static string[] Tables = new string[1] { "CL" };
	}

	internal static class GetChangesForFullListSync
	{
		internal static class Parameters
		{
			internal const string SinceTime = "@SinceTime";
		}

		internal const string Command = "proc_ECM_GetChangesForFullListSync";

		internal static string[] Tables = new string[1] { "CL" };
	}

	internal static class GetSitesContainingTerms
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetTermIdList = "@TermSetTermIdList";
		}

		internal const string Command = "proc_ECM_GetSitesContainingTerms";

		internal static string[] Tables = new string[1] { "UT" };
	}

	internal static class GetTermInTermSetByGuid
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermGUID = "@TermGUID";

			internal const string TermSetId = "@TermSetId";
		}

		internal const string Command = "proc_ECM_GetTermInTermSetByGuid";

		internal static string[] Tables = GetTerms.Tables;
	}

	internal static class GetTerms
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermIdList = "@TermIdList";

			internal const string IsGuidList = "@IsGuidList";

			internal const string GetTermSet = "@GetTermSet";

			internal const string TermCount = "@TermCount";
		}

		internal const string Command = "proc_ECM_GetTerms";

		internal static string[] Tables = new string[6] { "T", "TL", "TD", "TM", "TP", "CT" };
	}

	internal static class GetChanges
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string GroupId = "@GroupId";

			internal const string TermSetId = "@TermSetId";

			internal const string SinceTime = "@SinceTime";

			internal const string ChangedItemType = "@ChangedItemType";

			internal const string ChangedOperationType = "@ChangedOperationType";
		}

		internal const string Command = "proc_ECM_GetChanges";

		internal static string[] Tables = new string[1] { "CL" };
	}

	internal static class GetChangeTime
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string GroupId = "@GroupId";

			internal const string TermSetId = "@TermSetId";

			internal const string ChangeTime = "@ChangeTime";
		}

		internal const string Command = "proc_ECM_GetChangeTime";

		internal static string[] Tables = new string[1] { "CL" };
	}

	internal static class LogChange
	{
		internal const string Command = "proc_ECM_LogChange";
	}

	internal static class SearchByLabel
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetId = "@TermSetId";

			internal const string AnchorId = "@AnchorId";

			internal const string Label = "@Label";

			internal const string Lcid = "@Lcid";

			internal const string DefaultLabelOnly = "@DefaultLabelOnly";

			internal const string IncludeIdPath = "@IncludeIdPath";

			internal const string MatchOption = "@MatchOption";

			internal const string ResultSize = "@ResultSize";

			internal const string GetFullPath = "@GetFullPath";

			internal const string DefaultLcid = "@DefaultLcid";

			internal const string IsOptimized = "@IsOptimized";

			internal const string GetAllLocalTermSets = "@GetAllLocalTermSets";

			internal const string SiteGroupId = "SiteGroupId";

			internal const string CollationForLcid = "@CollationForLcid";

			internal const string CollationForDefaultLcid = "@CollationForDefaultLcid";
		}

		internal const string Command = "proc_ECM_SearchByLabel";
	}

	internal static class SearchTermSetByName
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string TermSetName = "@TermSetName";

			internal const string Lcid = "@Lcid";
		}

		internal const string Command = "proc_ECM_SearchTermSetByName";
	}

	internal static class SearchTermSetsByProperty
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string ResultSize = "@ResultSize";

			internal const string PropertyName = "@PropertyName";

			internal const string PropertyValue = "@PropertyValue";

			internal const string GroupId = "@GroupId";

			internal const string MatchOption = "@MatchOption";
		}

		internal const string Command = "proc_ECM_SearchTermSetsByProperty";
	}

	internal static class GetTermSetsByLabel
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string Labels = "@Labels";

			internal const string Lcid = "@Lcid";
		}

		internal const string Command = "proc_ECM_GetTermSetsByLabel";
	}

	internal static class SearchAllTermSetsByProperty
	{
		internal static class Parameters
		{
			internal const string PropertyName = "@PropertyName";

			internal const string PropertyValue = "@PropertyValue";

			internal const string ResultSize = "@ResultSize";

			internal const string StartId = "@StartId";
		}

		internal const string Command = "proc_ECM_SearchAllTermSetsByProperty";

		internal static string[] Tables = new string[1] { "TP" };
	}

	internal static class SearchAllTermSetsByPropertyWithPartition
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string PropertyName = "@PropertyName";

			internal const string PropertyValue = "@PropertyValue";

			internal const string ResultSize = "@ResultSize";

			internal const string StartId = "@StartId";
		}

		internal const string Command = "proc_ECM_SearchAllTermSetsByPropertyWithPartition";

		internal static string[] Tables = new string[1] { "TP" };
	}

	internal static class GetChangedTermSets
	{
		internal static class Parameters
		{
			internal const string sinceTime = "@SinceTime";

			internal const string propertyName = "@PropertyName";

			internal const string propertyValue = "@PropertyValue";
		}

		internal const string Command = "proc_ECM_GetChangedTermsets";
	}

	internal static class SearchByProperty
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string ResultSize = "@ResultSize";

			internal const string PropertyName = "@PropertyName";

			internal const string PropertyValue = "@PropertyValue";

			internal const string TermSetId = "@TermSetId";

			internal const string MatchOption = "@MatchOption";
		}

		internal const string Command = "proc_ECM_SearchByProperty";
	}

	private static class ParameterFormats
	{
		internal const string PartitionId = "@PartitionId='{0}' ";

		internal const string WebAppId = "@WebAppId='{0}' ";

		internal const string ContentDatabaseId = "@ContentDatabaseId='{0}' ";

		internal const string WorkingLanguageId = "@WorkingLanguageId='{0}' ";

		internal const string IsDefaultLanguage = "@IsDefaultLanguage='{0}' ";

		internal const string UniqueId = "@UniqueId='{0}' ";

		internal const string Type = "@Type='{0}' ";

		internal const string IsOpen = "@IsOpen='{0}' ";

		internal const string IsAvailableForTagging = "@AvailableForTagging='{0}' ";

		internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

		internal const string GroupId = "@GroupId='{0}' ";

		internal const string SiteGuid = "@SiteGuid='{0}' ";

		internal const string Rights = "@Rights='{0}' ";

		internal const string TermSetId = "@TermSetId='{0}' ";

		internal const string ParentTermId = "@ParentTermId='{0}' ";

		internal const string IsRestrictedOpen = "@IsRestrictedOpen='{0}' ";

		internal const string IsSource = "@IsSource='{0}' ";

		internal const string TermId = "@TermId='{0}' ";

		internal const string LCID = "@LCID='{0}' ";

		internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";

		internal const string TargetLastModifiedTime = "@TargetLastModifiedTime='{0}' ";

		internal const string PinSourceTermSetId = "@PinSourceTermSetId='{0}' ";

		internal const string IsDefault = "@IsDefault='{0}' ";

		internal const string IsKeyword = "@IsKeyword='{0}' ";

		internal const string IsFirstOnly = "@IsFirstOnly='{0}' ";

		internal const string SkipDuplicateCheck = "@SkipDuplicateCheck='{0}' ";

		internal const string Id = "@Id='{0}' ";

		internal const string OldId = "@OldId='{0}' ";

		internal const string UseCount = "@UseCount='{0}' ";

		internal const string IsDeprecated = "@IsDeprecated='{0}' ";

		internal const string AnyDefaultLabelChanged = "@AnyDefaultLabelChanged='{0}' ";

		internal const string SourceId = "@SourceId='{0}' ";

		internal const string TargetId = "@TargetId='{0}' ";

		internal const string SourceGuid = "@SourceGuid='{0}' ";

		internal const string TargetGuid = "@TargetGuid='{0}' ";

		internal const string IncludeAllChildren = "@IncludeAllChildren='{0}' ";

		internal const string SourceTermSetId = "@SourceTermSetId='{0}' ";

		internal const string SourceParentTermId = "@SourceParentTermId='{0}' ";

		internal const string AddToLog = "@AddToLog='{0}' ";

		internal const string PreviousLabel = "@PreviousLabel={0} ";

		internal const string Label = "@Label={0} ";

		internal const string StakeHolders = "@Stakeholders={0} ";

		internal const string Contact = "@Contact={0} ";

		internal const string Name = "@Name={0} ";

		internal const string Description = "@Description={0} ";

		internal const string Owner = "@Owner={0} ";

		internal const string PrincipalName = "@PrincipalName={0} ";

		internal const string DisplayName = "@DisplayName={0} ";

		internal const string ChangeData = "@ChangeData={0} ";

		internal const string PropertyName = "@PropertyName={0} ";

		internal const string PropertyValue = "@PropertyValue={0} ";

		internal const string Settings = "@Settings=N{0} ";

		internal const string CustomSortOrderParameterized = "@CustomSortOrder={0} ";
	}

	internal static class AddLanguage
	{
		internal static class DefaultValue
		{
			internal const bool IsDefaultLanguage = false;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string WorkingLanguageId = "@WorkingLanguageId='{0}' ";

			internal const string IsDefaultLanguage = "@IsDefaultLanguage='{0}' ";
		}

		private const string Command = "proc_ECM_AddLanguage";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int lcid, bool isDefault)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_AddLanguage"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@WorkingLanguageId='{0}' ", lcid);
			if (isDefault)
			{
				builder.Append(',');
				builder.AppendFormat("@IsDefaultLanguage='{0}' ", Convert.ToInt32(isDefault));
			}
			builder.AppendLine();
		}
	}

	internal static class AddUsedTerm
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string WebAppId = "@WebAppId='{0}' ";

			internal const string ContentDatabaseId = "@ContentDatabaseId='{0}' ";

			internal const string SiteGuid = "@SiteGuid='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";
		}

		private const string Command = "proc_ECM_AddUsedTerm";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, Guid webAppId, Guid contentDatabaseId, Guid siteGuid, Guid termSetId, Guid termId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append("EXEC ");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_AddUsedTerm"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@WebAppId='{0}' ", webAppId);
			builder.Append(',');
			builder.AppendFormat("@ContentDatabaseId='{0}' ", contentDatabaseId);
			builder.Append(',');
			builder.AppendFormat("@SiteGuid='{0}' ", siteGuid);
			builder.Append(',');
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.AppendLine();
		}
	}

	internal static class ClearUsedTerms
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string WebAppId = "@WebAppId='{0}' ";

			internal const string ContentDatabaseId = "@ContentDatabaseId='{0}' ";

			internal const string SiteGuid = "@SiteGuid='{0}' ";
		}

		private const string Command = "proc_ECM_ClearUsedTerms";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, Guid webAppId, Guid contentDatabaseId, Guid siteGuid)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append("EXEC ");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_ClearUsedTerms"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@WebAppId='{0}' ", webAppId);
			builder.Append(',');
			builder.AppendFormat("@ContentDatabaseId='{0}' ", contentDatabaseId);
			builder.Append(',');
			builder.AppendFormat("@SiteGuid='{0}' ", siteGuid);
			builder.AppendLine();
		}
	}

	internal static class RemoveUsedTermSet
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";
		}

		private const string Command = "proc_ECM_RemoveUsedTermSets";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, Guid termSetId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append("EXEC ");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_RemoveUsedTermSets"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.AppendLine();
		}
	}

	internal static class CreateGroup
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string UniqueId = "@UniqueId='{0}' ";

			internal const string Name = "@Name={0} ";

			internal const string Description = "@Description={0} ";

			internal const string Type = "@Type='{0}' ";

			internal const string OldId = "@OldId='{0}' ";
		}

		private const string Command = "proc_ECM_CreateGroup";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, Guid uniqueId, string name, string description, GroupType type, int oldId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			CommonUtilities.ConfirmNotNull(parameters, "parameters");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_CreateGroup"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@UniqueId='{0}' ", uniqueId);
			AppendName(builder, parameters, name);
			if (description != null)
			{
				AppendDescription(builder, parameters, description);
			}
			builder.Append(',');
			builder.AppendFormat("@Type='{0}' ", (int)type);
			builder.Append(',');
			builder.AppendFormat("@OldId='{0}' ", oldId);
			builder.AppendLine();
		}
	}

	internal static class CreatePermission
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string GroupId = "@GroupId='{0}' ";

			internal const string PrincipalName = "@PrincipalName={0} ";

			internal const string DisplayName = "@DisplayName={0} ";

			internal const string Rights = "@Rights='{0}' ";

			internal const string AddToLog = "@AddToLog='{0}' ";
		}

		private const string Command = "proc_ECM_CreatePermission";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int groupId, string principalName, string displayName, ulong rights, bool addToLog)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_CreatePermission"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@GroupId='{0}' ", groupId);
			AppendPrincipalName(builder, parameters, principalName);
			AppendDisplayName(builder, parameters, displayName);
			builder.Append(',');
			builder.AppendFormat("@Rights='{0}' ", rights);
			if (addToLog)
			{
				builder.Append(',');
				builder.AppendFormat("@AddToLog='{0}' ", Convert.ToInt32(addToLog));
			}
			builder.AppendLine();
		}
	}

	internal static class CreateTermSet
	{
		internal static class DefaultValue
		{
			internal const TermSetType Type = TermSetType.Regular;

			internal const bool IsOpen = false;

			internal const bool IsAvailableForTagging = false;

			internal const int SourceId = 0;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string UniqueId = "@UniqueId='{0}' ";

			internal const string Name = "@Name={0} ";

			internal const string Description = "@Description={0} ";

			internal const string Owner = "@Owner={0} ";

			internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

			internal const string Type = "@Type='{0}' ";

			internal const string IsOpen = "@IsOpen='{0}' ";

			internal const string IsAvailableForTagging = "@AvailableForTagging='{0}' ";

			internal const string StakeHolders = "@Stakeholders={0} ";

			internal const string Contact = "@Contact={0} ";

			internal const string GroupId = "@GroupId='{0}' ";

			internal const string OldId = "@OldId='{0}' ";

			internal const string SourceId = "@SourceId='{0}' ";
		}

		private const string Command = "proc_ECM_CreateTermSet";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, Guid uniqueId, string name, string description, string owner, string customSortOrder, TermSetType type, bool isOpen, bool isAvailableForTagging, string stakeHolders, string contact, int groupId, int oldId, int? sourceId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_CreateTermSet"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@UniqueId='{0}' ", uniqueId);
			AppendTermSetName(builder, parameters, name);
			if (description != null)
			{
				AppendDescription(builder, parameters, description);
			}
			AppendOwner(builder, parameters, owner);
			if (!string.IsNullOrEmpty(customSortOrder))
			{
				AppendCustomSortOrder(builder, parameters, customSortOrder);
			}
			if (type != TermSetType.Regular)
			{
				builder.Append(',');
				builder.AppendFormat("@Type='{0}' ", (int)type);
			}
			if (isOpen)
			{
				builder.Append(',');
				builder.AppendFormat("@IsOpen='{0}' ", Convert.ToInt32(isOpen));
			}
			if (isAvailableForTagging)
			{
				builder.Append(',');
				builder.AppendFormat("@AvailableForTagging='{0}' ", Convert.ToInt32(isAvailableForTagging));
			}
			if (stakeHolders != null)
			{
				AppendStakeHolders(builder, parameters, stakeHolders);
			}
			if (contact != null)
			{
				AppendContact(builder, parameters, contact);
			}
			builder.Append(',');
			builder.AppendFormat("@GroupId='{0}' ", groupId);
			builder.Append(',');
			builder.AppendFormat("@OldId='{0}' ", oldId);
			int? num = sourceId;
			if (num.GetValueOrDefault() != 0 || !num.HasValue)
			{
				builder.Append(',');
				builder.AppendFormat("@SourceId='{0}' ", sourceId);
			}
			builder.AppendLine();
		}
	}

	internal static class CreateTerm
	{
		internal static class DefaultValue
		{
			internal const int UseCount = 0;

			internal const bool IsDeprecated = false;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string UniqueId = "@UniqueId='{0}' ";

			internal const string Owner = "@Owner={0} ";

			internal const string UseCount = "@UseCount='{0}' ";

			internal const string IsDeprecated = "@IsDeprecated='{0}' ";

			internal const string OldId = "@OldId='{0}' ";
		}

		private const string Command = "proc_ECM_CreateTerm";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, Guid uniqueId, string owner, int useCount, bool isDeprecated, int oldId, int termSetId, int parentTermId, bool availableForTagging, string customSortOrder, int sourceTermId, bool isRestrictedToOpenTermSets, int pinSourceTermSetId, int lcid, string label)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_CreateTerm"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@UniqueId='{0}' ", uniqueId);
			AppendOwner(builder, parameters, owner);
			if (useCount != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@UseCount='{0}' ", useCount);
			}
			if (isDeprecated)
			{
				builder.Append(',');
				builder.AppendFormat("@IsDeprecated='{0}' ", Convert.ToInt32(isDeprecated));
			}
			builder.Append(',');
			builder.AppendFormat("@OldId='{0}' ", oldId);
			builder.Append(',');
			AddTermSetMembership.CreateTermSetMembership(builder, termSetId, parentTermId, availableForTagging, customSortOrder, isSource: true, sourceTermId, isRestrictedToOpenTermSets, pinSourceTermSetId, lcid, label, parameters);
			builder.AppendLine();
		}
	}

	internal static class AddTermSetMembership
	{
		internal static class DefaultValue
		{
			internal const int ParentTermId = 0;

			internal const bool IsAvailableForTagging = false;

			internal const int SourceId = 0;

			internal const int PinSourceTermSetId = 0;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string ParentTermId = "@ParentTermId='{0}' ";

			internal const string IsAvailableForTagging = "@AvailableForTagging='{0}' ";

			internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

			internal const string IsSource = "@IsSource='{0}' ";

			internal const string SourceId = "@SourceId='{0}' ";

			internal const string IsRestrictedOpen = "@IsRestrictedOpen='{0}' ";

			internal const string PinSourceTermSetId = "@PinSourceTermSetId='{0}' ";
		}

		private const string Command = "proc_ECM_AddTermSetMembership";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int termSetId, int termId, int parentTermId, bool availableForTagging, string customSortOrder, bool isSource, bool isRestrictedToOpenTermSets, int pinSourceTermSetId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_AddTermSetMembership"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			CreateTermSetMembership(builder, termSetId, parentTermId, availableForTagging, customSortOrder, isSource, 0, isRestrictedToOpenTermSets, pinSourceTermSetId, 0, null, null);
			builder.AppendLine();
		}

		internal static void CreateTermSetMembership(StringBuilder builder, int termSetId, int parentTermId, bool availableForTagging, string customSortOrder, bool isSource, int sourceTermId, bool isRestrictedToOpenTermSets, int pinSourceTermSetId, int lcid, string label, List<SqlParameter> parameters)
		{
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.Append(',');
			if (parentTermId != 0)
			{
				builder.AppendFormat("@ParentTermId='{0}' ", parentTermId);
				builder.Append(',');
			}
			if (availableForTagging)
			{
				builder.AppendFormat("@AvailableForTagging='{0}' ", Convert.ToInt32(availableForTagging));
				builder.Append(',');
			}
			if (!string.IsNullOrEmpty(customSortOrder))
			{
				AppendCustomSortOrder(builder, parameters, customSortOrder);
			}
			builder.AppendFormat("@IsSource='{0}' ", Convert.ToInt32(isSource));
			if (sourceTermId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@SourceId='{0}' ", sourceTermId);
			}
			builder.Append(',');
			builder.AppendFormat("@IsRestrictedOpen='{0}' ", Convert.ToInt32(isRestrictedToOpenTermSets));
			if (pinSourceTermSetId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@PinSourceTermSetId='{0}' ", pinSourceTermSetId);
			}
			if (lcid != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@LCID='{0}' ", lcid);
				AppendLabel(builder, parameters, label);
			}
		}
	}

	internal static class AddTermLabel
	{
		internal static class DefaultValue
		{
			internal const bool IsDefault = false;

			internal const bool IsKeyword = false;

			internal const bool IsFirstOnly = false;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string LCID = "@LCID='{0}' ";

			internal const string Label = "@Label={0} ";

			internal const string IsDefault = "@IsDefault='{0}' ";

			internal const string IsKeyword = "@IsKeyword='{0}' ";

			internal const string IsFirstOnly = "@IsFirstOnly='{0}' ";

			internal const string SkipDuplicateCheck = "@SkipDuplicateCheck='{0}' ";
		}

		private const string Command = "proc_ECM_AddTermLabel";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int lcid, string label, bool isDefault, bool isKeyword, bool isFirstOnly, bool skipDuplicateCheck)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_AddTermLabel"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@LCID='{0}' ", lcid);
			AppendLabel(builder, parameters, label);
			if (isDefault)
			{
				builder.Append(',');
				builder.AppendFormat("@IsDefault='{0}' ", Convert.ToInt32(isDefault));
			}
			if (isKeyword)
			{
				builder.Append(',');
				builder.AppendFormat("@IsKeyword='{0}' ", Convert.ToInt32(isKeyword));
			}
			if (isFirstOnly)
			{
				builder.Append(',');
				builder.AppendFormat("@IsFirstOnly='{0}' ", Convert.ToInt32(isFirstOnly));
			}
			if (skipDuplicateCheck)
			{
				builder.Append(',');
				builder.AppendFormat("@SkipDuplicateCheck='{0}' ", Convert.ToInt32(skipDuplicateCheck));
			}
			builder.AppendLine();
		}
	}

	internal static class AddTermDescription
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string LCID = "@LCID='{0}' ";

			internal const string Description = "@Description={0} ";
		}

		private const string Command = "proc_ECM_AddTermDescription";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int lcid, string description)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_AddTermDescription"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@LCID='{0}' ", lcid);
			AppendDescription(builder, parameters, description);
			builder.AppendLine();
		}
	}

	internal static class AddTermProperty
	{
		private const string Command = "proc_ECM_AddTermProperty";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int termSetId, string propertyName, string propertyValue)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			CreatePropertyCommand(databaseAdapter, "proc_ECM_AddTermProperty", builder, parameters, partitionId, termId, termSetId, propertyName);
			AppendPropertyValue(builder, parameters, propertyValue);
			builder.AppendLine();
		}
	}

	internal static class SetDefaultLanguage
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string WorkingLanguageId = "@WorkingLanguageId='{0}' ";
		}

		private const string Command = "proc_ECM_SetDefaultLanguage";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int lcid)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_SetDefaultLanguage"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@WorkingLanguageId='{0}' ", lcid);
			builder.AppendLine();
		}
	}

	internal static class SetServiceSettings
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string Settings = "@Settings";
		}

		internal const string Command = "proc_ECM_SetServiceSettings";
	}

	internal static class UpdateGroup
	{
		internal static class DefaultValue
		{
			internal static readonly DateTime LastModifiedTime = DateTime.MaxValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string Id = "@Id='{0}' ";

			internal const string Name = "@Name={0} ";

			internal const string Description = "@Description={0} ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";
		}

		private const string Command = "proc_ECM_UpdateGroup";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int id, string name, string description, DateTime lastModifiedTime)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdateGroup"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@Id='{0}' ", id);
			AppendName(builder, parameters, name);
			if (description != null)
			{
				AppendDescription(builder, parameters, description);
			}
			if (lastModifiedTime != DefaultValue.LastModifiedTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			builder.AppendLine();
		}
	}

	internal static class UpdatePermission
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string GroupId = "@GroupId='{0}' ";

			internal const string PrincipalName = "@PrincipalName={0} ";

			internal const string DisplayName = "@DisplayName={0} ";

			internal const string Rights = "@Rights='{0}' ";

			internal const string AddToLog = "@AddToLog='{0}' ";
		}

		private const string Command = "proc_ECM_UpdatePermission";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int groupId, string principalName, string displayName, ulong rights, bool addToLog)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdatePermission"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@GroupId='{0}' ", groupId);
			AppendPrincipalName(builder, parameters, principalName);
			AppendDisplayName(builder, parameters, displayName);
			builder.Append(',');
			builder.AppendFormat("@Rights='{0}' ", rights);
			if (addToLog)
			{
				builder.Append(',');
				builder.AppendFormat("@AddToLog='{0}' ", Convert.ToInt32(addToLog));
			}
			builder.AppendLine();
		}
	}

	internal static class UpdateTermSet
	{
		internal static class DefaultValue
		{
			internal const bool IsOpen = false;

			internal const bool IsAvailableForTagging = false;

			internal static readonly DateTime LastModifiedTime = DateTime.MaxValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string Id = "@Id='{0}' ";

			internal const string Name = "@Name={0} ";

			internal const string Description = "@Description={0} ";

			internal const string Owner = "@Owner={0} ";

			internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

			internal const string IsOpen = "@IsOpen='{0}' ";

			internal const string IsAvailableForTagging = "@AvailableForTagging='{0}' ";

			internal const string StakeHolders = "@Stakeholders={0} ";

			internal const string Contact = "@Contact={0} ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";

			internal const string GroupId = "@GroupId='{0}' ";
		}

		private const string Command = "proc_ECM_UpdateTermSet";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int id, string name, string description, string owner, string customSortOrder, bool isOpen, bool isAvailableForTagging, string stakeHolders, string contact, DateTime lastModifiedTime, int groupId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdateTermSet"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@Id='{0}' ", id);
			AppendTermSetName(builder, parameters, name);
			if (description != null)
			{
				AppendDescription(builder, parameters, description);
			}
			AppendOwner(builder, parameters, owner);
			if (!string.IsNullOrEmpty(customSortOrder))
			{
				AppendCustomSortOrder(builder, parameters, customSortOrder);
			}
			if (isOpen)
			{
				builder.Append(',');
				builder.AppendFormat("@IsOpen='{0}' ", Convert.ToInt32(isOpen));
			}
			if (isAvailableForTagging)
			{
				builder.Append(',');
				builder.AppendFormat("@AvailableForTagging='{0}' ", Convert.ToInt32(isAvailableForTagging));
			}
			if (stakeHolders != null)
			{
				AppendStakeHolders(builder, parameters, stakeHolders);
			}
			if (contact != null)
			{
				AppendContact(builder, parameters, contact);
			}
			builder.Append(',');
			if (lastModifiedTime != DefaultValue.LastModifiedTime)
			{
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
				builder.Append(',');
			}
			builder.AppendFormat("@GroupId='{0}' ", groupId);
			builder.AppendLine();
		}
	}

	internal static class UpdateTerm
	{
		internal static class DefaultValue
		{
			internal const int UseCount = 0;

			internal const bool IsDeprecated = false;

			internal const bool AnyDefaultLabelChanged = false;

			internal const bool AddToLog = true;

			internal static readonly DateTime LastModifiedTime = DateTime.MaxValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string Id = "@Id='{0}' ";

			internal const string Owner = "@Owner={0} ";

			internal const string UseCount = "@UseCount='{0}' ";

			internal const string IsDeprecated = "@IsDeprecated='{0}' ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";

			internal const string AnyDefaultLabelChanged = "@AnyDefaultLabelChanged='{0}' ";

			internal const string AddToLog = "@AddToLog='{0}' ";

			internal const string ChangeData = "@ChangeData={0} ";
		}

		private const string Command = "proc_ECM_UpdateTerm";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int id, string owner, int useCount, bool isDeprecated, DateTime lastModifiedTime, bool anyDefaultLabelChanged, bool addToLog, string changeData)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdateTerm"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@Id='{0}' ", id);
			AppendOwner(builder, parameters, owner);
			if (useCount != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@UseCount='{0}' ", useCount);
			}
			if (isDeprecated)
			{
				builder.Append(',');
				builder.AppendFormat("@IsDeprecated='{0}' ", Convert.ToInt32(isDeprecated));
			}
			if (lastModifiedTime != DefaultValue.LastModifiedTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			if (anyDefaultLabelChanged)
			{
				builder.Append(',');
				builder.AppendFormat("@AnyDefaultLabelChanged='{0}' ", anyDefaultLabelChanged);
			}
			if (!addToLog)
			{
				builder.Append(',');
				builder.AppendFormat("@AddToLog='{0}' ", Convert.ToInt32(addToLog));
			}
			if (!string.IsNullOrEmpty(changeData))
			{
				AppendStringParameter(builder, parameters, "@ChangeData={0} ", changeData, int.MaxValue);
			}
			builder.AppendLine();
		}
	}

	internal static class UpdateTermSetMembership
	{
		internal static class DefaultValue
		{
			internal const bool AvailableForTagging = false;

			internal const int ParentTermId = 0;

			internal const int PinSourceTermSetId = 0;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string ParentTermId = "@ParentTermId='{0}' ";

			internal const string AvailableForTagging = "@AvailableForTagging='{0}' ";

			internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

			internal const string IsSource = "@IsSource='{0}' ";

			internal const string PinSourceTermSetId = "@PinSourceTermSetId='{0}' ";
		}

		private const string Command = "proc_ECM_UpdateTermSetMembership";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termSetId, int termId, int parentTermId, bool availableForTagging, string customSortOrder, bool isSource, int pinSourceTermSetId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdateTermSetMembership"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			if (parentTermId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@ParentTermId='{0}' ", parentTermId);
			}
			if (availableForTagging)
			{
				builder.Append(',');
				builder.AppendFormat("@AvailableForTagging='{0}' ", availableForTagging);
			}
			if (!string.IsNullOrEmpty(customSortOrder))
			{
				AppendCustomSortOrder(builder, parameters, customSortOrder);
			}
			builder.Append(',');
			builder.AppendFormat("@IsSource='{0}' ", Convert.ToInt32(isSource));
			if (pinSourceTermSetId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@PinSourceTermSetId='{0}' ", pinSourceTermSetId);
			}
			builder.AppendLine();
		}
	}

	internal static class UpdateTermDescription
	{
		private static class Parameters
		{
			internal const string Partitionid = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string LCID = "@LCID='{0}' ";

			internal const string Description = "@Description={0} ";
		}

		private const string Command = "proc_ECM_UpdateTermDescription";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int lcid, string description)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_UpdateTermDescription"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@LCID='{0}' ", lcid);
			AppendDescription(builder, parameters, description);
			builder.AppendLine();
		}
	}

	internal static class UpdateTermProperty
	{
		private const string Command = "proc_ECM_UpdateTermProperty";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int termSetId, string propertyName, string propertyValue)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			CreatePropertyCommand(databaseAdapter, "proc_ECM_UpdateTermProperty", builder, parameters, partitionId, termId, termSetId, propertyName);
			AppendPropertyValue(builder, parameters, propertyValue);
			builder.AppendLine();
		}
	}

	internal static class DeleteLanguage
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string WorkingLanguageId = "@WorkingLanguageId='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteLanguage";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int lcid)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteLanguage"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@WorkingLanguageId='{0}' ", lcid);
			builder.AppendLine();
		}
	}

	internal static class DeleteGroup
	{
		internal static class DefaultValue
		{
			internal static readonly DateTime LastModifiedTime = DateTime.MaxValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string Id = "@Id='{0}' ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteGroup";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int id, DateTime lastModifiedTime)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteGroup"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@Id='{0}' ", id);
			if (lastModifiedTime != DefaultValue.LastModifiedTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			builder.AppendLine();
		}
	}

	internal static class DeletePermission
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string GroupId = "@GroupId='{0}' ";

			internal const string PrincipalName = "@PrincipalName={0} ";

			internal const string AddToLog = "@AddToLog='{0}' ";
		}

		private const string Command = "proc_ECM_DeletePermission";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int groupId, string principalName, bool addToLog)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeletePermission"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@GroupId='{0}' ", groupId);
			AppendPrincipalName(builder, parameters, principalName);
			if (addToLog)
			{
				builder.Append(',');
				builder.AppendFormat("@AddToLog='{0}' ", Convert.ToInt32(addToLog));
			}
			builder.AppendLine();
		}
	}

	internal static class DeleteServiceSettings
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteServiceSettings";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append("EXEC ");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteServiceSettings"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.AppendLine();
		}
	}

	internal static class DeleteTermSet
	{
		internal static class DefaultValue
		{
			internal static readonly DateTime LastModifiedTime = DateTime.MaxValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string Id = "@Id='{0}' ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteTermSet";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int id, DateTime lastModifiedTime)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteTermSet"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@Id='{0}' ", id);
			if (lastModifiedTime != DefaultValue.LastModifiedTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			builder.AppendLine();
		}
	}

	internal static class DeleteTerm
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteTerm";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int termId, int termSetId)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteTerm"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.AppendLine();
		}
	}

	internal static class DeleteTermLabel
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string LCID = "@LCID='{0}' ";

			internal const string Label = "@Label={0} ";
		}

		private const string Command = "proc_ECM_DeleteTermLabel";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int lcid, string label)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteTermLabel"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@LCID='{0}' ", lcid);
			AppendLabel(builder, parameters, label);
			builder.AppendLine();
		}
	}

	internal static class DeleteTermDescription
	{
		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string LCID = "@LCID='{0}' ";
		}

		private const string Command = "proc_ECM_DeleteTermDescription";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int termId, int lcid)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_DeleteTermDescription"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@LCID='{0}' ", lcid);
			builder.AppendLine();
		}
	}

	internal static class DeleteTermProperty
	{
		private const string Command = "proc_ECM_DeleteTermProperty";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int termSetId, string propertyName)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			CreatePropertyCommand(databaseAdapter, "proc_ECM_DeleteTermProperty", builder, parameters, partitionId, termId, termSetId, propertyName);
			builder.AppendLine();
		}
	}

	internal static class LogRestore
	{
		internal static class Parameters
		{
			internal const string IsFullFarm = "@IsFullFarm";
		}

		internal const string Command = "proc_ECM_LogRestore";
	}

	internal static class AddChangeLog
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string ObjectType = "@ObjectType";

			internal const string ChangeType = "@ChangeType";
		}

		internal const string Command = "proc_ECM_AddChangeLog";
	}

	internal static class UnpublishAllPackages
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_UnpublishAllPackages";
	}

	internal static class MoveTermSetMembership
	{
		internal static class DefaultValue
		{
			internal const bool AvailableForTagging = false;

			internal const int ParentTermId = 0;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermSetId = "@TermSetId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string ParentTermId = "@ParentTermId='{0}' ";

			internal const string AvailableForTagging = "@AvailableForTagging='{0}' ";

			internal const string CustomSortOrder = "@CustomSortOrder='{0}' ";

			internal const string IsSource = "@IsSource='{0}' ";

			internal const string SourceTermSetId = "@SourceTermSetId='{0}' ";

			internal const string SourceParentTermId = "@SourceParentTermId='{0}' ";
		}

		private const string Command = "proc_ECM_MoveTermSetMembership";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termSetId, int termId, int parentTermId, bool availableForTagging, string customSortOrder, bool isSource, int sourceTermSetId, int sourceParentTermId)
		{
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_MoveTermSetMembership"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermSetId='{0}' ", termSetId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			if (parentTermId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@ParentTermId='{0}' ", parentTermId);
			}
			if (availableForTagging)
			{
				builder.Append(',');
				builder.AppendFormat("@AvailableForTagging='{0}' ", availableForTagging);
			}
			if (!string.IsNullOrEmpty(customSortOrder))
			{
				AppendCustomSortOrder(builder, parameters, customSortOrder);
			}
			builder.Append(',');
			builder.AppendFormat("@IsSource='{0}' ", isSource);
			builder.Append(',');
			builder.AppendFormat("@SourceTermSetId='{0}' ", sourceTermSetId);
			if (sourceParentTermId != 0)
			{
				builder.Append(',');
				builder.AppendFormat("@SourceParentTermId='{0}' ", sourceParentTermId);
			}
			builder.AppendLine();
		}
	}

	internal static class MergeTerm
	{
		internal static class DefaultValue
		{
			internal static DateTime NoDefaultTime = DateTime.MinValue;
		}

		private static class Parameters
		{
			internal const string PartitionId = "@PartitionId='{0}' ";

			internal const string TermId = "@TermId='{0}' ";

			internal const string TargetId = "@TargetId='{0}' ";

			internal const string LastModifiedTime = "@LastModifiedTime='{0}' ";

			internal const string TargetLastModifiedTime = "@TargetLastModifiedTime='{0}' ";
		}

		private const string Command = "proc_ECM_MergeTerm";

		internal static void CreateCommand(TaxonomyDatabaseAdapterBase databaseAdapter, StringBuilder builder, Guid partitionId, int termId, int targetTermId, DateTime lastModifiedTime, DateTime targetLastModifiedTime)
		{
			CommonUtilities.ConfirmNotNull(builder, "builder");
			builder.Append(databaseAdapter.GetScopedProcedureName("proc_ECM_MergeTerm"));
			builder.Append(" ");
			builder.AppendFormat("@PartitionId='{0}' ", partitionId);
			builder.Append(',');
			builder.AppendFormat("@TermId='{0}' ", termId);
			builder.Append(',');
			builder.AppendFormat("@TargetId='{0}' ", targetTermId);
			if (lastModifiedTime != DefaultValue.NoDefaultTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", lastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			if (targetLastModifiedTime != DefaultValue.NoDefaultTime)
			{
				builder.Append(',');
				builder.AppendFormat("@LastModifiedTime='{0}' ", targetLastModifiedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture));
			}
			builder.AppendLine();
		}
	}

	internal static class GetPartitionReadOnly
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_GetPartitionReadOnly";

		internal static string[] Tables = new string[1] { "SS" };
	}

	internal static class SetPartitionReadOnly
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string IsReadOnly = "@IsReadOnly";
		}

		internal const string Command = "proc_ECM_SetPartitionReadOnly";

		internal static string[] Tables = new string[1] { "SS" };
	}

	internal static class CheckPartitionReadOnly
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_CheckPartitionReadOnly";
	}

	internal static class GetPackage
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string Id = "@Id";

			internal const string Type = "@Type";
		}

		internal const string Command = "proc_ECM_GetPackage";
	}

	internal static class GetPackagesInformation
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string LastUpdateTime = "@LastUpdateTime";
		}

		internal static class Column
		{
			internal const int Id = 0;

			internal const int Type = 1;

			internal const int LastModifiedTime = 2;

			internal const int IsPublished = 3;
		}

		internal const string Command = "proc_ECM_GetPackagesInformation";
	}

	internal static class SetPackage
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string Id = "@Id";

			internal const string Type = "@Type";

			internal const string IsPublished = "@IsPublished";

			internal const string ContentSize = "@ContentSize";

			internal const string Content = "@Content";
		}

		internal const string Command = "proc_ECM_SetPackage";
	}

	internal static class RetrieveApplicationLog
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_RetrieveApplicationLog";

		internal static string[] Tables = new string[1] { "AL" };
	}

	internal static class AddApplicationLogEntry
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string SiteUrl = "@SiteUrl";

			internal const string ObjectName = "@ObjectName";

			internal const string Stage = "@Stage";

			internal const string Message = "@Message";
		}

		internal const string Command = "proc_ECM_AddApplicationLogEntry";
	}

	internal static class RemoveApplicationLog
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string EndTime = "@EndTime";
		}

		internal const string Command = "proc_ECM_RemoveApplicationLog";
	}

	internal static class PartitionQuota
	{
		internal static class Parameters
		{
			internal const string GroupsPerPartition = "@GroupsPerPartition";

			internal const string TermSetsPerPartition = "@TermSetsPerPartition";

			internal const string TermsPerPartition = "@TermsPerPartition";

			internal const string LabelsPerPartition = "@LabelsPerPartition";

			internal const string PropertiesPerPartition = "@PropertiesPerPartition";
		}

		internal const string UpdatePartitionQuota = "proc_ECM_UpdatePartitionQuota";

		internal const string DisablePartitionQuota = "proc_ECM_DisablePartitionQuota";
	}

	internal static class CheckPartitionData
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_DoesPartitionDataExist";
	}

	internal static class ImportPartitionData
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";

			internal const string FolderPath = "@FolderPath";
		}

		internal const string Command = "proc_ECM_ImportPartitionData";
	}

	internal static class ClearPartitionData
	{
		internal static class Parameters
		{
			internal const string PartitionId = "@PartitionId";
		}

		internal const string Command = "proc_ECM_ClearPartitionData";
	}

	private const char ParameterSeparator = ',';

	private const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fff";

	private const string ParameterPrefix = "@var";

	internal const int PackageIdLength = 512;

	internal const int UrlMaxLength = 2000;

	internal const int StageMaxLength = 100;

	internal static string[] Tables = new string[12]
	{
		"ECMUsedTerms", "ECMTermSetMembership", "ECMTermLabel", "ECMTermDescription", "ECMTermProperty", "ECMPermission", "ECMChangeLog", "ECMTermSet", "ECMMergedTerm", "ECMTerm",
		"ECMGroup", "ECMLanguage"
	};

	private static void AppendName(StringBuilder builder, List<SqlParameter> parameters, string name)
	{
		AppendName(builder, parameters, name, validateName: true);
	}

	private static void AppendName(StringBuilder builder, List<SqlParameter> parameters, string name, bool validateName)
	{
		AppendName(builder, parameters, name, validateName, 255);
	}

	private static void AppendTermSetName(StringBuilder builder, List<SqlParameter> parameters, string allNames)
	{
		AppendName(builder, parameters, allNames, validateName: false, int.MaxValue);
	}

	private static void AppendName(StringBuilder builder, List<SqlParameter> parameters, string name, bool validateName, int maximumLength)
	{
		if (validateName)
		{
			CommonValidator.ValidateName(name);
		}
		AppendStringParameter(builder, parameters, "@Name={0} ", name, maximumLength);
	}

	private static void AppendDescription(StringBuilder builder, List<SqlParameter> parameters, string description)
	{
		CommonValidator.ValidateDescription(description, "description");
		AppendStringParameter(builder, parameters, "@Description={0} ", description, 1000);
	}

	private static void AppendCustomSortOrder(StringBuilder builder, List<SqlParameter> parameters, string customSortOrder)
	{
		CommonValidator.ValidateCustomSortOrder(customSortOrder);
		AppendStringParameter(builder, parameters, "@CustomSortOrder={0} ", customSortOrder, int.MaxValue);
	}

	private static void AppendLabel(StringBuilder builder, List<SqlParameter> parameters, string label)
	{
		CommonValidator.ValidateLabel(label, "label");
		AppendStringParameter(builder, parameters, "@Label={0} ", label, 255);
	}

	private static void AppendOwner(StringBuilder builder, List<SqlParameter> parameters, string owner)
	{
		CommonValidator.DBValidateUserName(owner, "owner");
		AppendStringParameter(builder, parameters, "@Owner={0} ", owner, 255);
	}

	private static void AppendPrincipalName(StringBuilder builder, List<SqlParameter> parameters, string principalName)
	{
		AppendStringParameter(builder, parameters, "@PrincipalName={0} ", principalName, 255);
	}

	private static void AppendDisplayName(StringBuilder builder, List<SqlParameter> parameters, string displayName)
	{
		AppendStringParameter(builder, parameters, "@DisplayName={0} ", displayName, 255);
	}

	private static void AppendStakeHolders(StringBuilder builder, List<SqlParameter> parameters, string stakeholders)
	{
		CommonValidator.ValidateStakeholders(stakeholders, "stakeholders");
		AppendStringParameter(builder, parameters, "@Stakeholders={0} ", stakeholders, 1000);
	}

	private static void AppendContact(StringBuilder builder, List<SqlParameter> parameters, string contact)
	{
		AppendStringParameter(builder, parameters, "@Contact={0} ", contact, 320);
	}

	private static void AppendPropertyName(StringBuilder builder, List<SqlParameter> parameters, string propertyName)
	{
		CommonValidator.ValidatePropertyName(propertyName, "propertyName");
		AppendStringParameter(builder, parameters, "@PropertyName={0} ", propertyName, 255);
	}

	private static void AppendPropertyValue(StringBuilder builder, List<SqlParameter> parameters, string propertyValue)
	{
		CommonValidator.ValidatePropertyValue(propertyValue, "propertyValue");
		AppendStringParameter(builder, parameters, "@PropertyValue={0} ", propertyValue, 10240);
	}

	private static void AppendStringParameter(StringBuilder builder, List<SqlParameter> parameters, string parameterFormat, string parameterValue, int maximumLength)
	{
		builder.Append(',');
		int count = parameters.Count;
		string text = "@var" + count;
		builder.AppendFormat(CultureInfo.InvariantCulture, parameterFormat, new object[1] { text });
		SqlParameter sqlParameter = new SqlParameter(text, SqlDbType.NVarChar, maximumLength);
		sqlParameter.Value = parameterValue;
		parameters.Add(sqlParameter);
	}

	internal static void CreatePropertyCommand(TaxonomyDatabaseAdapterBase databaseAdapter, string baseCommand, StringBuilder builder, List<SqlParameter> parameters, Guid partitionId, int termId, int termSetId, string propertyName)
	{
		builder.Append(databaseAdapter.GetScopedProcedureName(baseCommand));
		builder.Append(" ");
		builder.AppendFormat("@PartitionId='{0}' ", partitionId);
		builder.Append(',');
		builder.AppendFormat("@TermId='{0}' ", termId);
		builder.Append(',');
		builder.AppendFormat("@TermSetId='{0}' ", termSetId);
		AppendPropertyName(builder, parameters, propertyName);
	}
}
