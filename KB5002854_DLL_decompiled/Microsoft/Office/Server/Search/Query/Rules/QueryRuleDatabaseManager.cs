using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Rules;

internal class QueryRuleDatabaseManager : IQueryRuleOperations
{
	private class StoreProcedureConstants
	{
		public const string StoreProcedureName_GetQueryRules = "proc_MSS_GetQueryRules";

		public const string StoreProcedureName_AddQueryRule = "proc_MSS_AddQueryRule";

		public const string StoreProcedureName_UpdateQueryRule = "proc_MSS_UpdateQueryRule";

		public const string StoreProcedureName_RemoveQueryRule = "proc_MSS_RemoveQueryRule";

		public const string StoreProcedureName_ChangeQueryRuleActiveForOwner = "proc_MSS_ChangeQueryRuleActiveStatusForOwner";

		public const string StoreProcedureName_GetQueryRuleGroupById = "proc_MSS_GetQueryRuleGroupById";

		public const string StoreProcedureName_GetQueryRuleGroups = "proc_MSS_GetQueryRuleGroups";

		public const string StoreProcedureName_AddQueryRuleGroup = "proc_MSS_AddQueryRuleGroup";

		public const string StoreProcedureName_UpdateQueryRuleGroup = "proc_MSS_UpdateQueryRuleGroup";

		public const string StoreProcedureName_RemoveQueryRuleGroup = "proc_MSS_RemoveQueryRuleGroup";

		public const string StoreProcedureName_ExistingResultTableTypes = "proc_MSS_GetExistingResultTableTypes";

		public const string StoreProcedureName_GetBestBets = "proc_MSS_GetBestBetResults";

		public const string StoreProcedureName_AddBestBet = "proc_MSS_AddBestBetResult";

		public const string StoreProcedureName_UpdateBestBet = "proc_MSS_UpdateBestBetResult";

		public const string StoreProcedureName_RemoveBestBet = "proc_MSS_RemoveBestBetResult";

		public const string StoreProcedureName_GetUserSegments = "proc_MSS_GetUserSegments";

		public const string StoreProcedureName_AddUserSegment = "proc_MSS_AddUserSegment";

		public const string StoreProcedureName_UpdateUserSegment = "proc_MSS_UpdateUserSegment";

		public const string StoreProcedureName_RemoveUserSegment = "proc_MSS_RemoveUserSegment";

		public const string StoreProcedureName_UpdateOwner = "proc_MSS_UpdateOwner";

		public const string ParameterName_Id = "@Id";

		public const string ParameterName_FarmId = "@FarmId";

		public const string ParameterName_TenantId = "@TenantId";

		public const string ParameterName_SiteCollectionId = "@SiteCollectionId";

		public const string ParameterName_SiteId = "@SiteId";

		public const string ParameterName_DisplayName = "@DisplayName";

		public const string ParameterName_IsSystem = "@IsSystem";

		public const string ParameterName_IsActive = "@IsActive";

		public const string ParameterName_StartDate = "@StartDate";

		public const string ParameterName_EndDate = "@EndDate";

		public const string ParameterName_ReviewDate = "@ReviewDate";

		public const string ParameterName_Contact = "@Contact";

		public const string ParameterName_QueryConditions = "@QueryConditions";

		public const string ParameterName_ContextConditions = "@ContextConditions";

		public const string ParameterName_Keywords = "@Keywords";

		public const string ParameterName_QueryActions = "@QueryActions";

		public const string ParameterName_QueryTransforms = "@QueryTransforms";

		public const string ParameterName_QueryPropertyExpressions = "@QueryPropertyExpressions";

		public const string ParameterName_QueryParameters = "@QueryParameters";

		public const string ParameterName_BestBets = "@BestBets";

		public const string ParameterName_QueryRuleBestBetMapping = "@QueryRuleBestBetMapping";

		public const string ParameterName_OwnerId = "@OwnerId";

		public const string ParameterName_LastModified = "@LastModified";

		public const string ParameterName_SeenLastModified = "@SeenLastModified";

		public const string ParameterName_IncludeInheritedRules = "@IncludeInheritedRules";

		public const string ParameterName_IncludeRulesFromLowerLevels = "@IncludeRulesFromLowerLevels";

		public const string ParameterName_ReturnValue = "@ReturnValue";

		public const string ParameterName_Name = "@Name";

		public const string ParameterName_QueryRules = "@QueryRules";

		public const string ParameterName_IncludeInheritedGroups = "@IncludeInheritedGroups";

		public const string ParameterName_IncludeGroupsForLowerLevels = "@IncludeGroupsForLowerLevels";

		public const string ParameterName_IsBestBetOnly = "@IsBestBetOnly";

		public const string ParameterName_QueryRuleId = "@QueryRuleId";

		public const string ParameterName_ConsumerId = "@ConsumerId";

		public const string ParameterName_BestBetId = "@Id";

		public const string ParameterName_BestBetTitle = "@Title";

		public const string ParameterName_BestBetUrl = "@Url";

		public const string ParameterName_BestBetDescription = "@Description";

		public const string ParameterName_IsVisualBestBet = "@IsVisualBestBet";

		public const string ParameterName_BestBetDeleteIfUnused = "@DeleteIfUnused";

		public const string ParameterName_UserSegmentId = "@UserSegmentId";

		public const string ParameterName_UserSegmentDisplayName = "@DisplayName";

		public const string ParameterName_UserSegmentDescription = "@Description";

		public const string ParameterName_UserSegmentDeleteIfUnused = "@DeleteIfUnused";

		public const string ParameterName_UserSegmentTermId = "@TermId";

		public const string ParameterName_UserSegmentTerms = "@Terms";

		public const string ParameterName_DisableInheritance = "@DisableInheritance";
	}

	private static class ReadQueryRules
	{
		public const int Id = 0;

		public const int DisplayName = 1;

		public const int IsSystem = 2;

		public const int OwnerId = 3;

		public const int StartDate = 4;

		public const int EndDate = 5;

		public const int LastModified = 6;

		public const int IsActive = 7;

		public const int ReviewDate = 8;

		public const int Contact = 9;

		public const int IsBestBetOnly = 10;

		public const int CreationDate = 11;

		public static void ReadQueryRule(SqlDataReader reader, QueryRuleRecord record)
		{
			record.Id = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.DisplayName = (reader.IsDBNull(1) ? string.Empty : reader.GetString(1));
			record.IsSystem = !reader.IsDBNull(2) && reader.GetBoolean(2);
			record.OwnerId = (reader.IsDBNull(3) ? Guid.Empty : reader.GetGuid(3));
			record.StartDate = (reader.IsDBNull(4) ? ((DateTime?)null) : new DateTime?(SPSearchUtility.ReadUtcTimeFromDb(reader, 4)));
			record.EndDate = (reader.IsDBNull(5) ? ((DateTime?)null) : new DateTime?(SPSearchUtility.ReadUtcTimeFromDb(reader, 5)));
			record.LastModified = (reader.IsDBNull(6) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 6));
			record.IsActive = reader.IsDBNull(7) || reader.GetByte(7) == 1;
			record.ReviewDate = (reader.IsDBNull(8) ? ((DateTime?)null) : new DateTime?(SPSearchUtility.ReadUtcTimeFromDb(reader, 8)));
			record.Contact = (reader.IsDBNull(9) ? string.Empty : reader.GetString(9));
			record.IsBestBetOnly = !reader.IsDBNull(10) && reader.GetBoolean(10);
			record.CreationDate = (reader.IsDBNull(11) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 11));
		}
	}

	private static class ReadOwners
	{
		public const int Id = 0;

		public const int FarmId = 1;

		public const int TenantId = 2;

		public const int SiteCollectionId = 3;

		public const int SiteId = 4;

		public static SearchObjectOwner ReadOwner(SqlDataReader reader)
		{
			Guid databaseId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			SearchObjectOwner searchObjectOwner = new SearchObjectOwner(reader);
			searchObjectOwner.DatabaseId = databaseId;
			return searchObjectOwner;
		}
	}

	private static class ReadQueryRuleGroupMembersTable
	{
		public const int GroupId = 0;

		public const int QueryRuleId = 1;

		public const int Order = 2;

		public const int ProcessingDirective = 3;

		public const int OwnerId = 4;

		public static void ReadQueryRuleGroupMemberships(SqlDataReader reader, QueryRuleGroupMembershipRecord record)
		{
			record.GroupId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.QueryRuleId = (reader.IsDBNull(1) ? Guid.Empty : reader.GetGuid(1));
			record.Order = (byte)(reader.IsDBNull(2) ? 1 : reader.GetByte(2));
			record.ProcessingDirective = (GroupProcessingDirective)((!reader.IsDBNull(3)) ? reader.GetByte(3) : 0);
			record.OwnerId = (reader.IsDBNull(4) ? Guid.Empty : reader.GetGuid(4));
		}
	}

	private static class ReadQueryRuleOptOutTable
	{
		public const int QueryRuleId = 0;

		public const int ConsumerId = 1;

		public static void ReadQueryRuleOptOut(SqlDataReader reader, QueryRuleOptOutRecord record)
		{
			record.QueryRuleId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.ConsumerId = (reader.IsDBNull(1) ? Guid.Empty : reader.GetGuid(1));
		}
	}

	private static class GroupMembersTable
	{
		public const string GroupId = "GroupId";

		public const string QueryRuleId = "QueryRuleId";

		public const string Order = "Order";

		public const string ProcessingDirective = "ProcessingDirective";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("GroupId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("QueryRuleId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("Order", Type.GetType("System.Byte"));
			dataTable.Columns.Add("ProcessingDirective", Type.GetType("System.Byte"));
			return dataTable;
		}

		public static DataTable WriteGroupMemberships(QueryRuleGroup queryRuleGroup)
		{
			DataTable dataTable = CreateDataTable();
			Guid id = queryRuleGroup.Id;
			int num = 0;
			foreach (QueryRule queryRule in queryRuleGroup.QueryRules)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["GroupId"] = id;
				dataRow["QueryRuleId"] = queryRule.Id;
				dataRow["ProcessingDirective"] = (byte)queryRule.ProcessingDirective;
				dataRow["Order"] = num;
				dataTable.Rows.Add(dataRow);
				num++;
			}
			return dataTable;
		}
	}

	private static class ReadQueryRuleGroupsTable
	{
		public const int Id = 0;

		public const int Name = 1;

		public const int OwnerId = 2;

		public const int LastModified = 3;

		public const int CreationDate = 4;

		public static void ReadQueryRuleGroup(SqlDataReader reader, QueryRuleGroupRecord record)
		{
			record.Id = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.Name = (reader.IsDBNull(1) ? string.Empty : reader.GetString(1));
			record.OwnerId = (reader.IsDBNull(2) ? Guid.Empty : reader.GetGuid(2));
			record.LastModified = (reader.IsDBNull(3) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 3));
			record.CreationDate = (reader.IsDBNull(4) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 4));
		}
	}

	private static class ReadBestBets
	{
		public const int Id = 0;

		public const int OwnerId = 1;

		public const int Title = 2;

		public const int Url = 3;

		public const int Description = 4;

		public const int IsVisualBestBet = 5;

		public const int DeleteIfUnused = 6;

		public const int LastModified = 7;

		public static void ReadBestBet(SqlDataReader reader, BestBetRecord record)
		{
			record.Id = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.OwnerId = (reader.IsDBNull(1) ? Guid.Empty : reader.GetGuid(1));
			record.Title = (reader.IsDBNull(2) ? string.Empty : reader.GetString(2));
			record.Url = (reader.IsDBNull(3) ? null : new Uri(reader.GetString(3)));
			record.Description = (reader.IsDBNull(4) ? string.Empty : reader.GetString(4));
			record.IsVisualBestBet = !reader.IsDBNull(5) && reader.GetBoolean(5);
			record.DeleteIfUnused = !reader.IsDBNull(6) && reader.GetBoolean(6);
			record.LastModified = (reader.IsDBNull(7) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 7));
		}
	}

	private static class ReadUserSegments
	{
		public const int Id = 0;

		public const int OwnerId = 1;

		public const int DisplayName = 2;

		public const int Description = 3;

		public const int DeleteIfUnused = 4;

		public const int LastModified = 5;

		public const int SiteId = 6;

		public const int SiteCollectionId = 7;

		public const int TenantId = 8;

		public const int FarmId = 9;

		public static void ReadUserSegment(SqlDataReader reader, UserSegmentRecord record)
		{
			record.Id = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.OwnerId = (reader.IsDBNull(1) ? Guid.Empty : reader.GetGuid(1));
			record.DisplayName = (reader.IsDBNull(2) ? string.Empty : reader.GetString(2));
			record.Description = (reader.IsDBNull(3) ? string.Empty : reader.GetString(3));
			record.DeleteIfUnused = !reader.IsDBNull(4) && reader.GetBoolean(4);
			record.LastModified = (reader.IsDBNull(5) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 5));
			record.Owner = new SearchObjectOwner(reader)
			{
				DatabaseId = record.OwnerId
			};
		}
	}

	private static class ReadUserSegmentTerms
	{
		public const int UserSegmentId = 0;

		public const int TermId = 1;

		public static void ReadUserSegmentTerm(SqlDataReader reader, UserSegmentTermRecord record)
		{
			record.UserSegmentId = (reader.IsDBNull(0) ? Guid.Empty : reader.GetGuid(0));
			record.TermId = (reader.IsDBNull(1) ? Guid.Empty : reader.GetGuid(1));
		}
	}

	private static class UserSegmentTermsTable
	{
		public const string UserSegmentId = "UserSegmentId";

		public const string TermId = "TermId";

		public static DataTable CreateDataTable()
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("UserSegmentId", Type.GetType("System.Guid"));
			dataTable.Columns.Add("TermId", Type.GetType("System.Guid"));
			return dataTable;
		}

		public static DataTable WriteUserSegmentTerms(UserSegment userSegment)
		{
			DataTable dataTable = CreateDataTable();
			Guid id = userSegment.Id;
			foreach (Guid term in userSegment.Terms)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["UserSegmentId"] = id;
				dataRow["TermId"] = term;
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}
	}

	internal static readonly string PeopleNameQueryRuleId = "8CFF80EE-701E-4B84-A49A-E0615521C3ED";

	internal static readonly string PeopleNamePeopleSourceQueryRuleId = "2C0B4357-8255-4b06-B1E5-C1484243B028";

	internal static readonly string SiteQueryRuleId = "8C2A29EB-C04D-44DD-92A9-95E3DA4E4836";

	internal static readonly string ImagesQueryRuleId = "6E7FEA4B-F419-4AA3-986A-71A0A95BACC9";

	internal static readonly string WordQueryRuleId = "3BF34AAF-5845-497E-81AC-305676984254";

	internal static readonly string PowerPointQueryRuleId = "B7A8363A-05DF-44A5-8900-DA28699E1DE8";

	internal static readonly string ExcelQueryRuleId = "54703272-E257-4562-AA26-019AA99BB240";

	internal static readonly string OneNoteQueryRuleId = "9DFBE9CB-5103-4DF2-B7A1-89B706B59157";

	internal static readonly string PdfQueryRuleId = "FE37A64D-E236-4915-B2C4-647A5024AB77";

	internal static readonly string VisioQueryRuleId = "52E37942-C5BB-4089-8CAD-35C0ADC2C904";

	internal static readonly string ZipQueryRuleId = "05645C01-C415-4EA4-8E34-CACF533A6971";

	internal static readonly string BlogQueryRuleId = "2CA210AD-FFEE-47C6-960C-9589A3398525";

	internal static readonly string WikiQueryRuleId = "9CBF0316-34FA-4BAF-A4AA-D1F4D0DA1F26";

	internal static readonly string JobTitleOrganicQueryRuleId = "CC05DE2B-8E59-4108-9E03-DF87F4B5DB77";

	internal static readonly string JobTitlePeopleQueryRuleId = "22CFD0DE-6DD7-4903-AE4B-1DCF2B34FA7A";

	internal static readonly string LocationOrganicQueryRuleId = "7BFC3634-A774-4069-8F5E-49A945D7D000";

	internal static readonly string LocationPeopleQueryRuleId = "7A4F01CA-EEDE-4BF8-AA16-3C2F5B2A06D0";

	internal static readonly string DepartmentOrganicQueryRuleId = "3A98156F-2A2B-4AD4-A64F-9D10ED5162CD";

	internal static readonly string DepartmentPeopleQueryRuleId = "5C485BB9-1486-4FBD-A603-B66366EC5258";

	internal static readonly string PhoneNumberOrganicQueryRuleId = "E0205660-4971-4574-AA40-AF6B4383CADE";

	internal static readonly string PhoneNumberPeopleQueryRuleId = "2185602E-B8EC-4E5A-B4D6-192E4CC6728B";

	internal static readonly string PeopleExpertisePeopleSourceQueryRuleId = "915BAFAA-12DA-492c-89B3-516F811DBF8C";

	internal static readonly string PopularPeopleSearchQueryRuleId = "0001C62B-A73D-4F59-B223-9928A3795411";

	internal static readonly string RecommendedForQueryRuleId = "345609A8-DA2C-4643-99B9-68DCFCE24D8B";

	internal static readonly string ConversationsQueryRuleId = "6209EC17-CF5C-4A58-B3F1-9524CF72459C";

	internal static readonly string TagsOrganicQueryRuleId = "E0F59C3E-8901-48E8-95DE-BC848BA6ACDA";

	internal static readonly string TagsConversationsQueryRuleId = "DE4245FD-8111-4AC9-BFE9-98821FCD198A";

	internal static readonly string PeopleNameConversationsSourceQueryRuleId = "9523D4E6-64FD-45D5-9BFA-3832B0057852";

	internal static readonly string PeopleNameQueryConditionId = "BC915893-95A2-4C4E-967F-5E1D8292E30E";

	internal static readonly string PeopleNamePeopleSourceQueryConditionId = "E924F612-EE21-4c8c-B1EA-26DA88BC01E7";

	internal static readonly string SiteQueryConditionKeywordId = "D3BD6976-C8FD-4DA0-8525-85AFAA7F459E";

	internal static readonly string SiteQueryConditionBeginKeywordId = "4D662ADC-8A68-4BC2-AC9D-0564937D7E05";

	internal static readonly string SiteQueryConditionPropertyId = "DA07D41D-9068-4146-84D6-43B25A16C907";

	internal static readonly string ImagesQueryConditionKeywordId = "D3C099B9-D801-4B7A-BC24-727ECC35949F";

	internal static readonly string ImagesQueryConditionBeginKeywordId = "4F5B98E6-0B15-45DF-88DB-55D86C725B87";

	internal static readonly string ImagesQueryConditionPropertyId = "8C5F2686-7696-46E1-944B-3BAC949D13C6";

	internal static readonly string WordQueryConditionKeywordId = "DC97C144-7634-4CC8-9E09-673FD57D6F95";

	internal static readonly string WordQueryConditionBeginKeywordId = "D8611088-A2B9-4DDD-9009-ACC0D6467B72";

	internal static readonly string WordQueryConditionPropertyId = "56FB4542-E2F6-4C5F-B35F-6056B196D0A6";

	internal static readonly string PowerPointQueryConditionKeywordId = "7552D2E7-C0F2-44CC-BDCE-5E4B4C197BAA";

	internal static readonly string PowerPointQueryConditionBeginKeywordId = "748CA47D-5E96-4F67-A5A7-5E1230687F04";

	internal static readonly string PowerPointQueryConditionPropertyId = "80048648-A83E-481A-A933-49C21329A967";

	internal static readonly string ExcelQueryConditionKeywordId = "D8CF7710-1C28-445B-A75B-9F2BD74E64D7";

	internal static readonly string ExcelQueryConditionBeginKeywordId = "1AA0E0E7-3AF8-487D-A3AC-5050AD03915C";

	internal static readonly string ExcelQueryConditionPropertyId = "4D06805A-A24A-4869-AD5B-AD46D0F27086";

	internal static readonly string OneNoteQueryConditionKeywordId = "7BFDB6CC-C7B9-49B1-B656-3DDAAA826CBF";

	internal static readonly string OneNoteQueryConditionBeginKeywordId = "96080F9B-348F-4163-A66A-3ACA0AE7DDBA";

	internal static readonly string OneNoteQueryConditionPropertyId = "F94370A6-4C51-4D36-9E7C-7CC8E04C3C38";

	internal static readonly string PdfQueryConditionKeywordId = "B2EC1037-545F-4B38-9CD1-D9A701B34757";

	internal static readonly string PdfQueryConditionBeginKeywordId = "B622B041-AD16-4F3C-A6A8-D5BFAE96691E";

	internal static readonly string PdfQueryConditionPropertyId = "62F40B72-28E8-478B-8388-750D9A550B68";

	internal static readonly string VisioQueryConditionKeywordId = "2268A707-081C-4B29-9D62-4F2499DA85D6";

	internal static readonly string VisioQueryConditionBeginKeywordId = "15259772-15CA-4E14-A5FF-7E2CBCE0FCD9";

	internal static readonly string VisioQueryConditionPropertyId = "89C40F1A-53E4-45A8-A174-B55DF4A984FF";

	internal static readonly string ZipQueryConditionKeywordId = "83D3FFE0-FD47-4574-B5F5-273850E16977";

	internal static readonly string ZipQueryConditionBeginKeywordId = "C4753FFF-D7AB-486A-8FCD-D4B2CC4C85CD";

	internal static readonly string ZipQueryConditionPropertyId = "2A21F396-B086-4641-8FD1-CC972A6753D4";

	internal static readonly string BlogQueryConditionKeywordId = "BD2F741A-7F77-4827-9F3E-52244A35FA02";

	internal static readonly string BlogQueryConditionBeginKeywordId = "FF4ACD6C-44D2-4123-AD4A-C9C1886A7B00";

	internal static readonly string BlogQueryConditionPropertyId = "65C05BAD-8C4D-4D29-9AEC-7E50EC12E04A";

	internal static readonly string WikiQueryConditionKeywordId = "14557596-C0F9-4DA1-ABA1-DC5BEAE68D34";

	internal static readonly string WikiQueryConditionBeginKeywordId = "8F735444-FA2A-4156-86CE-417DA25112D2";

	internal static readonly string WikiQueryConditionPropertyId = "4CE1859B-99B6-41C2-AC82-C255BEB69E59";

	internal static readonly string ConversationsQueryConditionPopularId = "59B50718-09A1-4D3A-845C-E5E09FE9E4C5";

	internal static readonly string ConversationsQueryConditionKeywordId = "93CCADE4-F923-4B38-86F6-AD2F662F0703";

	internal static readonly string ConversationsQueryConditionPropertyMicroBlogId = "DB72C865-D715-46E4-910B-401B4EED23C0";

	internal static readonly string ConversationsQueryConditionPropertyDiscussionId = "6C06AB35-FAEB-4A66-BF5E-E9A289CEDACB";

	internal static readonly string ConversationsQueryConditionPropertyReplyId = "00609EEE-4F28-478E-A561-EC62D625108C";

	internal static readonly string JobTitleOrganicQueryConditionId = "aa921042-d5bc-4c12-9b26-2022b05904e0";

	internal static readonly string JobTitlePeopleQueryConditionId = "248A7F82-B940-49F9-A006-F735C0591EEF";

	internal static readonly string LocationOrganicQueryConditionId = "EBA23AF5-DA2D-4677-BD18-9EB17909D8DE";

	internal static readonly string LocationPeopleQueryConditionId = "38981030-954F-4DAA-A7A7-65ABBE964C45";

	internal static readonly string DepartmentOrganicQueryConditionId = "10387DF6-AFE2-44E2-B77D-79187A1EE27D";

	internal static readonly string DepartmentPeopleQueryConditionId = "124C5BC5-97CA-4F01-BF63-7D8D09990919";

	internal static readonly string PhoneNumberOrganicQueryConditionId = "2E31ABAF-80D9-4636-918C-E163ACA525B5";

	internal static readonly string PhoneNumberPeopleQueryConditionId = "91F013AC-79AD-44A4-B3B3-DFED3C3C6CAB";

	internal static readonly string PeopleExpertisePeopleSourceQueryConditionId = "AD868554-7269-4f81-93BA-14F6DD1F3DED";

	internal static readonly string PopularPeopleSearchQueryConditionId = "01DC3B9E-DFFF-4447-B584-F63495B176AA";

	internal static readonly string TagsOrganicQueryConditionId = "2BC796AC-8417-4461-8DB1-6201952843FE";

	internal static readonly string TagsConversationsQueryConditionId = "E3406089-1BF3-4D83-A3B1-16069BA581AB";

	internal static readonly string PeopleNameConversationsSourceQueryConditionId = "4742E2DF-83E1-4399-B97F-0AD5B2A48350";

	internal static readonly string PeopleNameContextConditionId = "53F68B56-CD97-4710-A02D-D6D1C530A0DF";

	internal static readonly string PeopleNamePeopleSourceContextConditionId = "E26C8050-82CD-477a-B22D-3D09FD9214F0";

	internal static readonly string SiteContextConditionId = "FEE513AE-DABF-42F7-932F-5C1A68A95907";

	internal static readonly string ImagesContextConditionId = "71ABA147-3175-416F-962E-E1F2CC378CD5";

	internal static readonly string WordContextConditionId = "1FA1E7F6-DF87-4D0A-82E4-1DFA592C80C2";

	internal static readonly string PowerPointContextConditionId = "9AED8A49-0D8C-474F-826B-2B2D0908ED8A";

	internal static readonly string ExcelContextConditionId = "B554BD89-7271-4D9A-A034-2EC7A2496C39";

	internal static readonly string OneNoteContextConditionId = "7B7A2137-0CC6-4CAE-AB0A-3F5821DF1FD7";

	internal static readonly string PdfContextConditionId = "D7FE4CC4-A6FF-41B2-ABEB-3AD3D3106B4A";

	internal static readonly string VisioContextConditionId = "ED82B8BB-7A1B-463B-9E91-5C7060E51D79";

	internal static readonly string ZipContextConditionId = "6A867437-85EC-4293-B380-4E480BE94EA3";

	internal static readonly string BlogContextConditionId = "FD12AF5A-3873-4E03-ABAB-21CEDDFDDF8F";

	internal static readonly string WikiContextConditionId = "19488E25-4112-43DC-AF6F-42DA13EC5ACA";

	internal static readonly string JobTitleOrganicContextConditionId = "F2E6B0EF-338F-4794-8184-504892782125";

	internal static readonly string JobTitlePeopleContextConditionId = "0E9722B0-F87F-4018-9C73-5D06DF9BBD67";

	internal static readonly string LocationOrganicContextConditionId = "5103B95F-631F-4397-827B-1BA5B45EA5AA";

	internal static readonly string LocationPeopleContextConditionId = "EFE24E55-0BB1-471F-8711-7785FD146040";

	internal static readonly string DepartmentOrganicContextConditionId = "F637F39A-7087-4715-8DF8-2625FBBC7608";

	internal static readonly string DepartmentPeopleContextConditionId = "153A97AF-85A6-44E3-9D40-5D634C012C23";

	internal static readonly string PhoneNumberOrganicContextConditionId = "FC82DCAD-C37A-4B88-9723-037D0E8A8989";

	internal static readonly string PhoneNumberPeopleContextConditionId = "4C37E77E-6475-422A-BA4A-92BFEDF71220";

	internal static readonly string PeopleExpertisePeopleSourceContextConditionId = "820FC05E-B71C-4163-9D61-2A25B0D2AE67";

	internal static readonly string PopularPeopleSearchContextConditionId = "5CAFE8EB-0D45-4401-8F5E-7B16F545F1D9";

	internal static readonly string RecommendedForContextConditionId = "D07BE0AA-1B3B-4C15-AE87-94AE2AE8F131";

	internal static readonly string ConversationsContextConditionId = "A99A7AC1-A65F-4A3A-BFB7-40A0E1017B98";

	internal static readonly string TagsOrganicContextConditionId = "0ED26116-DB86-47E9-B65F-9FF8BCE70120";

	internal static readonly string TagsConversationsContextConditionId = "70902210-7724-44C1-AEA0-9E03CF62A8EE";

	internal static readonly string PeopleNameConversationsSourceContextConditionId = "8EA14FF4-7C22-4ADD-857E-0E2FA18DAF0C";

	internal static readonly string PeopleNameResultBlockId = "8C0B4D9F-13E2-4006-B348-3BF2D856BDC3";

	internal static readonly string PeopleNamePeopleSourceResultBlockId = "F0FB24B1-E305-4A7C-9A8C-37841DC12CB1";

	internal static readonly string DocumentsByPeopleResultBlockId = "F12102ED-9C4F-4C72-8BB9-80CF6084C7DA";

	internal static readonly string SiteResultBlockId = "19A375C6-9680-4017-9A19-7E8DB65BFC13";

	internal static readonly string ImagesResultBlockId = "BC949C61-8426-4F4B-BC92-5A75CC8055BE";

	internal static readonly string WordResultBlockId = "26BC9ABC-B979-4205-B365-E6C6DFDB998F";

	internal static readonly string PowerPointResultBlockId = "CC34F4A8-ADBE-4033-94EC-B477174EB201";

	internal static readonly string ExcelResultBlockId = "4F92494D-1E5B-491C-A159-45AFA4128C34";

	internal static readonly string OneNoteResultBlockId = "47531FBC-1BAE-4FD8-8F33-92010AA04843";

	internal static readonly string PdfResultBlockId = "8DBF2474-7CFC-49E5-8FCE-7BB12C32A354";

	internal static readonly string VisioResultBlockId = "D8C4D96A-CA53-4F1E-9608-F11B5685D73C";

	internal static readonly string ZipResultBlockId = "CC90AE28-391A-42D2-B678-D94785C2EEA3";

	internal static readonly string BlogResultBlockId = "C62D7E12-4283-45B4-BBC6-F766D97B2AF9";

	internal static readonly string WikiResultBlockId = "EFDE70E1-EC22-42D3-B657-20480DF36EBF";

	internal static readonly string JobTitleOrganicResultBlockId = "EA4DAD83-B6F6-4DD4-8A26-697241AAB69D";

	internal static readonly string JobTitlePeopleResultBlockId = "60E76428-8BC6-4F3C-8CC3-235B598F1852";

	internal static readonly string LocationOrganicResultBlockId = "12076E59-B9ED-4B35-93C5-385BE5375086";

	internal static readonly string LocationPeopleResultBlockId = "06F50DA4-B0F0-448D-8CBD-35CD5625B907";

	internal static readonly string DepartmentOrganicResultBlockId = "059A24CD-45E6-4BA8-899C-79A3FB722D7D";

	internal static readonly string DepartmentPeopleResultBlockId = "EC543B4B-E5C3-41B4-A10B-2B6C72A8F199";

	internal static readonly string PhoneNumberOrganicResultBlockId = "5BA70DFF-18E6-43BF-9DEE-42056F07F154";

	internal static readonly string PhoneNumberPeopleResultBlockId = "2BCC03EE-9E45-471D-86FB-3FB24C9D697D";

	internal static readonly string PeopleExpertisePeopleSourceResultBlockId = "DB723493-668D-45f1-84ED-FDDB3B1E52CE";

	internal static readonly string PopularPeopleSearchResultBlockId = "135719AC-D0B6-4959-86FB-4126919A7CFE";

	internal static readonly string RecommendedForResultBlockId = "8FF260FE-30BB-4A89-A3D5-937995AF29C5";

	internal static readonly string ConversationsResultBlockId = "615DA8F1-CAEB-4C8C-8CE4-F050F1DC0585";

	internal static readonly string TagsOrganicResultBlockId = "2D9179EE-F7A6-455A-8565-F59164FB7F92";

	internal static readonly string TagsConversationsResultBlockId = "7B72C721-21AA-4543-A3B4-C2910199EA37";

	internal static readonly string PeopleNameConversationsSourceResultBlockId = "3CB51C3E-04A5-4C23-AB78-E0B1ADB5A54B";

	internal static readonly string PeopleNameQueryTransformId = "789385E6-A276-4EC6-9330-73A53743FC08";

	internal static readonly string PeopleNamePeopleSourceQueryTransformId = "2574364E-3B1C-4FA3-A7DC-96211E52D604";

	internal static readonly string DocumentsByPeopleQueryTransformId = "B63D75CA-40B4-43FA-AF97-198220CE6F2F";

	internal static readonly string SiteQueryTransformId = "A043E32E-6598-4A4E-8874-9E003438970D";

	internal static readonly string ImagesQueryTransformId = "C0A37C44-223B-48C0-84A6-CF7094C1B5BD";

	internal static readonly string WordQueryTransformId = "E510996B-4485-46CD-8E8F-DF3F82BC6130";

	internal static readonly string PowerPointQueryTransformId = "2DB9D6B8-12EB-4221-9631-70FA4D1A7E9E";

	internal static readonly string ExcelQueryTransformId = "35804988-9F30-46F5-AE81-2FFEA1BE2A2D";

	internal static readonly string OneNoteQueryTransformId = "7205008C-6531-440D-BC06-142156CCCD8B";

	internal static readonly string PdfQueryTransformId = "3B4556A5-E45F-46A4-8F7D-10E1424BD001";

	internal static readonly string VisioQueryTransformId = "5620502A-9684-4DF6-A71E-C1AC206574B4";

	internal static readonly string ZipQueryTransformId = "9D983E75-DC75-45DC-878C-C097E2D1837D";

	internal static readonly string BlogQueryTransformId = "CFAF8844-1AB9-40C2-B24E-D083C70BDAFA";

	internal static readonly string WikiQueryTransformId = "25AFF3ED-20CF-471A-8DAD-E764248BA46F";

	internal static readonly string JobTitleOrganicQueryTransformId = "F4BE0D5C-4B6F-4938-96A2-88F3A9141E72";

	internal static readonly string JobTitlePeopleQueryTransformId = "B99C5682-B813-4C73-9C83-47C267B6FDEB";

	internal static readonly string LocationOrganicQueryTransformId = "F6AAC503-88BA-4343-ABF2-6A798A35E892";

	internal static readonly string LocationPeopleQueryTransformId = "65AA1C77-3495-4E6A-BEEB-7CD32E780607";

	internal static readonly string DepartmentOrganicQueryTransformId = "CD2E4D8B-2351-4FA8-9607-663E078B54FA";

	internal static readonly string DepartmentPeopleQueryTransformId = "0B6E97A7-D14F-4E3D-A979-7537F1FAEBDC";

	internal static readonly string PhoneNumberOrganicQueryTransformId = "3701AB0B-1821-4409-B423-2B755BA8080B";

	internal static readonly string PhoneNumberPeopleQueryTransformId = "8A89DE34-0004-433E-B4FB-33B052E5F6F4";

	internal static readonly string PeopleExpertisePeopleSourceQueryTransformId = "5ABCECDE-EAF6-4916-9368-A4A9BA7325B7";

	internal static readonly string PopularPeopleSearchQueryTransformId = "E306ECC6-C92B-4708-9A4E-97A17BCC0E85";

	internal static readonly string FillInQueryTransformId = "F4AC6500-12EB-46AA-86D4-DF3F82BC6130";

	internal static readonly string QueryTransformForRecommendationsFillInId = "8479BF85-E257-4318-B5A8-81A180F5FAA2";

	internal static readonly string ConversationsQueryTransformId = "40B883E0-D5A1-42A4-8F4E-104538E96CAA";

	internal static readonly string TagsOrganicQueryTransformId = "CF982C4C-2F89-4EDC-B266-5970FD604F12";

	internal static readonly string TagsConversationsQueryTransformId = "5C7AE03A-12FE-4198-A035-8D9FFA3A2A7C";

	internal static readonly string PeopleNameConversationsSourceQueryTransformId = "2DCE04E9-9C89-4CAD-889E-8C66AB5CD97F";

	internal static readonly string VideoSourceQueryTransformId = "B58902BF-29A1-493F-9ACB-AD2F8CB420D1";

	internal static readonly string SharePointSourceQueryTransformId = "3B945A71-14F9-4A4F-9BE6-43EC79022F17";

	internal static readonly string PeopleSourceQueryTransformId = "B264F07A-2138-4de5-AE5D-DBD92C9D92B3";

	internal static readonly string ReportsAndDataSourceQueryTransformId = "45A7ACEF-F875-4A84-A34C-6F67B2DB2B27";

	internal static readonly string RecentlyChangedItemsSourceQueryTransformId = "5D581E66-C2B5-4060-BAE9-51C3F4641FBA";

	internal static readonly string ItemsMatchingATagSourceQueryTransformId = "45629592-7F2E-41F8-B2BE-2F89ED5724B1";

	internal static readonly string ItemsMatchingAContentTypeSourceQueryTransformId = "154881C3-87E2-4515-8383-5B2CA0C90B72";

	internal static readonly string ItemsRelatedToCurrentUserQueryTransformId = "5BC4CC22-9935-45A5-B71C-D4E7EB0C29B8";

	internal static readonly string RecommendedItemsQueryTransformId = "87C01DFC-888B-4E59-BBF9-73BEEAB45525";

	internal static readonly string ItemsWithSameKeywordsSourceQueryTransformId = "27D1BCB1-144F-49DE-9743-7DC14EFB7597";

	internal static readonly string PopularItemsSourceQueryTransformId = "3ABE04D4-642A-471D-A4C5-B65A7300D650";

	internal static readonly string VideoItemsSourceQueryTransformId = "70F38511-19E8-4194-9B71-62D9B0C1C0B7";

	internal static readonly string PictureItemsSourceQueryTransformId = "00260F01-78EB-43D2-9842-DB51DD19D3A0";

	internal static readonly string PagesItemsSourceQueryTransformId = "68FB0839-9347-4C37-989A-81F60C244525";

	internal static readonly string DocumentItemsSourceQueryTransformId = "F97FBB31-7C4E-432F-A05E-81609337E29E";

	internal static readonly string WikiItemsSourceQueryTransformId = "46D2D44F-213D-466B-8DA7-1B112315EA8E";

	internal static readonly string ConversationsSourceQueryTransformId = "BE826E28-09BD-448E-B879-55C72C02BE11";

	internal static readonly string GraphSourceQueryTransformId = "57FE59CD-D319-4AAD-9B5E-E77AE8B22BDE";

	internal static readonly string PeopleSourceNameExpertiseQueryRuleGroupId = "5DD57B19-EB10-417b-A167-E14136BE91E7";

	internal static readonly string OrganicSourceNamePopularQueryRuleGroupId = "59368890-3681-4A78-B4A1-08CD8CD889D1";

	internal static readonly string FillInQueryPropertyExpressionId = "70E26E11-5ACA-4D89-ADF1-464574BAC02A";

	internal static readonly string PhoneNumberRegex = "((^(?!(([\\d-\\.\\s\\(\\)+]*([a-df-su-wyzA-DF-SU-WYZ]+|[tT]|[eE](?![xX][tT])|[xX][a-zA-Z]+))|(\\d{1,3}$)|((\\+|00|0)(\\d+)$)))(\")?(((\\+|00|0)|(?=(\\d*\\s*\\()))[0]*(?<country>\\d+))?[\\.\\s-]?(\\(?(?<area>\\d+)\\)?)?[\\.\\s-]?(?<number1>\\d+)?[\\.\\s-]?(?<number2>\\d+)\\s?([eExXtT]*\\.?\\s?(?<extension>\\d+))?(\")?)$)|(^(?![tT]|[eE](?![xX][tT])|[xX][a-zA-Z]+)[eExXtT]+\\.?\\s?(?<extension>\\d+)?$)|(^(?=(\\+|00|0)(\\d{4,-})$)(\")?(\\+|00|0)(?<area>\\d+)(\")?$)";

	internal static readonly string ConversationsTagsRegex = "(?<before>^|[^#]*[\\s])#(([\\[](?<tagname>[^\\]]*)[\\]])|(['](?<tagname>[^']*)['])|(?<tagname>[\\w]*))(?<after>.*)";

	internal static readonly int JobTitleTaxonomyDictionaryId = 1;

	internal static readonly int LocationTaxonomyDictionaryId = 2;

	internal static readonly int DepartmentTaxonomyDictionaryId = 3;

	internal static readonly int DeadlockErrorNumber = 1205;

	internal static readonly int WcfDefaultTimeout = 60;

	private ISSADbSession SqlSession { get; set; }

	internal IInternalSearchServiceApplication SearchServiceApplication { get; set; }

	public QueryRuleDatabaseManager(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		SearchServiceApplication = searchApplication;
		SqlSession = new SSASqlSessionWrapper(searchApplication.SearchSettingsDatabaseConnectionString);
	}

	public QueryRuleDatabaseManager(IInternalSearchServiceApplication searchApplication, ISSADbSession dbSession)
	{
		if (searchApplication == null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		if (dbSession == null)
		{
			throw new ArgumentNullException("dbSession");
		}
		SearchServiceApplication = searchApplication;
		SqlSession = dbSession;
	}

	public void UpdateQueryRuleActiveStatus(QueryRule queryRule)
	{
		if (queryRule == null)
		{
			throw new ArgumentNullException("queryRule");
		}
		ULS.SendTraceTag(1623566u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UpdateQueryRuleActiveStatus() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", queryRule.Owner.SPFarmId, queryRule.Owner.SPSiteSubscriptionId, queryRule.Owner.SPSiteId, queryRule.Owner.SPWebId);
		SearchObjectOwner consumer = queryRule.Consumer;
		bool isActive = queryRule.IsActive;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_ChangeQueryRuleActiveStatusForOwner");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@QueryRuleId", SqlDbType.UniqueIdentifier).Value = queryRule.Id;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((consumer.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)consumer.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((consumer.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)consumer.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((consumer.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)consumer.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((consumer.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)consumer.SPWebId));
			sqlCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = new SqlBoolean(isActive);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void CommitQueryRule(ref QueryRule queryRule)
	{
		if (queryRule == null)
		{
			throw new ArgumentNullException("queryRule");
		}
		ULS.SendTraceTag(1380368u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CommitQueryRule() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", queryRule.Owner.SPFarmId, queryRule.Owner.SPSiteSubscriptionId, queryRule.Owner.SPSiteId, queryRule.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRule.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		string cmdText = "proc_MSS_AddQueryRule";
		if (queryRule.IsStoredInSql)
		{
			cmdText = "proc_MSS_UpdateQueryRule";
		}
		bool flag = false;
		int num = 1;
		SqlException ex = null;
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = DateTime.UtcNow.Subtract(utcNow);
		while (!flag && timeSpan.TotalSeconds <= (double)WcfDefaultTimeout)
		{
			flag = true;
			try
			{
				using SqlCommand sqlCommand = new SqlCommand(cmdText);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				if (queryRule.IsStoredInSql)
				{
					ULS.SendTraceTag(1650719u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating query rule [queryRule.Id={0}]", queryRule.Id);
					AddCommandParametersForUpdateQueryRule(sqlCommand, queryRule);
				}
				else
				{
					ULS.SendTraceTag(1650720u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Adding query rule [queryRule.Id={0}]", queryRule.Id);
					AddCommandParametersForAddQueryRule(sqlCommand, queryRule);
				}
				SqlSession.ExecuteNonQuery(sqlCommand);
				queryRule.LastModified = Convert.ToDateTime(sqlCommand.Parameters["@LastModified"].Value);
				queryRule.Owner.DatabaseId = (Guid)sqlCommand.Parameters["@OwnerId"].Value;
				queryRule.Owner.DatabaseId = (Guid)sqlCommand.Parameters["@OwnerId"].Value;
			}
			catch (SqlException ex2)
			{
				if (ex2.Number == DeadlockErrorNumber)
				{
					flag = false;
					Thread.Sleep(TimeSpan.FromSeconds(num));
					num *= 2;
					ex = ex2;
				}
				else
				{
					QueryPipelineErrorHandler.TranslateSqlException(ex2);
				}
			}
			timeSpan = DateTime.UtcNow.Subtract(utcNow);
		}
		if (!flag)
		{
			ULS.SendTraceTag(4321411u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Microsoft.Office.Server.Search.Query.Rules: Deadlock on resources");
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
		else
		{
			ULS.SendTraceTag(4321412u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Microsoft.Office.Server.Search.Query.Rules: SUCCESS after sleep of " + timeSpan.TotalSeconds + " seconds.");
		}
	}

	public void RemoveQueryRule(QueryRule queryRule)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRule.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveQueryRule");
			ULS.SendTraceTag(1650721u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting {0}", queryRule.ToString());
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRule.Id;
			sqlCommand.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = queryRule.Owner.DatabaseId;
			sqlCommand.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = queryRule.LastModified;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public QueryRuleCollection GetQueryRules(SearchObjectFilter queryRuleFilter)
	{
		if (queryRuleFilter == null)
		{
			throw new ArgumentNullException("queryRuleFilter");
		}
		ULS.SendTraceTag(1086429u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetQueryRules() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", queryRuleFilter.Owner.SPFarmId, queryRuleFilter.Owner.SPSiteSubscriptionId, queryRuleFilter.Owner.SPSiteId, queryRuleFilter.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRuleFilter.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryRules");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPWebId));
			sqlCommand.Parameters.Add("@IncludeInheritedRules", SqlDbType.Bit).Value = queryRuleFilter.IncludeHigherLevel;
			sqlCommand.Parameters.Add("@IncludeRulesFromLowerLevels", SqlDbType.Bit).Value = queryRuleFilter.IncludeLowerLevels;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			int num = Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value);
			if (num != 0)
			{
				ULS.SendTraceTag(644626u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading query rules from the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
				QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, "GetQueryRules");
				return null;
			}
			return QueryRuleCollectionBuilder(reader, queryRuleFilter.Owner, queryRuleFilter.IncludeLowerLevels);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public QueryRuleCollection GetQueryRulesBatched(SearchObjectFilter queryRuleFilter, int batchSize, int start, out int totalRules)
	{
		if (queryRuleFilter == null)
		{
			throw new ArgumentNullException("queryRuleFilter");
		}
		QueryRuleCollection queryRules = GetQueryRules(queryRuleFilter);
		totalRules = queryRules.Count;
		if (start > queryRules.Count)
		{
			return null;
		}
		queryRules.SortByCreationDate();
		IEnumerable<QueryRule> enumerable = queryRules.Where((QueryRule qr, int index) => index >= start && index < start + batchSize);
		QueryRuleCollection queryRuleCollection = new QueryRuleCollection(SearchServiceApplication, queryRuleFilter.Owner);
		queryRuleCollection.IsReadOnly = queryRules.IsReadOnly;
		queryRuleCollection.DefaultLanguageLCID = queryRules.DefaultLanguageLCID;
		QueryRuleCollection queryRuleCollection2 = queryRuleCollection;
		foreach (QueryRule item in enumerable)
		{
			queryRuleCollection2.AddInternal(item);
		}
		return queryRuleCollection2;
	}

	public void CommitQueryRuleGroup(ref QueryRuleGroup queryRuleGroup)
	{
		if (queryRuleGroup == null)
		{
			throw new ArgumentNullException("queryRuleGroup");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRuleGroup.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		string cmdText = "proc_MSS_AddQueryRuleGroup";
		if (queryRuleGroup.IsStoredInSql)
		{
			cmdText = "proc_MSS_UpdateQueryRuleGroup";
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (queryRuleGroup.IsStoredInSql)
			{
				AddCommandParametersForUpdateQueryRuleGroup(sqlCommand, queryRuleGroup);
			}
			else
			{
				AddCommandParametersForAddQueryRuleGroup(sqlCommand, queryRuleGroup);
			}
			SqlSession.ExecuteNonQuery(sqlCommand);
			queryRuleGroup.LastModified = Convert.ToDateTime(sqlCommand.Parameters["@LastModified"].Value);
			if (!queryRuleGroup.IsStoredInSql)
			{
				queryRuleGroup.Owner.DatabaseId = (Guid)sqlCommand.Parameters["@OwnerId"].Value;
			}
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void RemoveQueryRuleGroup(QueryRuleGroup queryRuleGroup)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRuleGroup.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveQueryRuleGroup");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRuleGroup.Id;
			sqlCommand.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = queryRuleGroup.Owner.DatabaseId;
			sqlCommand.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = queryRuleGroup.LastModified;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public QueryRuleGroupCollection GetQueryRuleGroups(SearchObjectFilter queryRuleGroupFilter)
	{
		if (queryRuleGroupFilter == null)
		{
			throw new ArgumentNullException("queryRuleGroupFilter");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRuleGroupFilter.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryRuleGroups");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroupFilter.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroupFilter.Owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroupFilter.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroupFilter.Owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroupFilter.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroupFilter.Owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroupFilter.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroupFilter.Owner.SPWebId));
			sqlCommand.Parameters.Add("@IncludeInheritedGroups", SqlDbType.Bit).Value = queryRuleGroupFilter.IncludeHigherLevel;
			sqlCommand.Parameters.Add("@IncludeGroupsForLowerLevels", SqlDbType.Bit).Value = queryRuleGroupFilter.IncludeLowerLevels;
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			int num = Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value);
			if (num != 0)
			{
				ULS.SendTraceTag(644627u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading query rule groups from the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
				QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, "GetQueryRuleGroups");
				return null;
			}
			return QueryRuleGroupCollectionBuilder(reader, queryRuleGroupFilter.Owner, queryRuleGroupFilter.IncludeLowerLevels);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public QueryRuleGroupCollection GetQueryRuleGroupsBatched(SearchObjectFilter queryRuleGroupFilter, int batchSize, int start, out int totalRules)
	{
		if (queryRuleGroupFilter == null)
		{
			throw new ArgumentNullException("queryRuleGroupFilter");
		}
		QueryRuleGroupCollection queryRuleGroups = GetQueryRuleGroups(queryRuleGroupFilter);
		totalRules = queryRuleGroups.Count;
		if (start > queryRuleGroups.Count)
		{
			return null;
		}
		queryRuleGroups.SortByCreationDate();
		IEnumerable<QueryRuleGroup> enumerable = queryRuleGroups.Where((QueryRuleGroup group, int index) => index >= start && index < start + batchSize);
		QueryRuleGroupCollection queryRuleGroupCollection = new QueryRuleGroupCollection(SearchServiceApplication, queryRuleGroupFilter.Owner);
		queryRuleGroupCollection.IsReadOnly = queryRuleGroups.IsReadOnly;
		QueryRuleGroupCollection queryRuleGroupCollection2 = queryRuleGroupCollection;
		foreach (QueryRuleGroup item in enumerable)
		{
			queryRuleGroupCollection2.AddInternal(item);
		}
		return queryRuleGroupCollection2;
	}

	public BestBetCollection GetBestBets(SearchObjectFilter bestBetFilter)
	{
		if (bestBetFilter == null)
		{
			throw new ArgumentNullException("bestBetFilter");
		}
		ULS.SendTraceTag(1978374u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetBestBets() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", bestBetFilter.Owner.SPFarmId, bestBetFilter.Owner.SPSiteSubscriptionId, bestBetFilter.Owner.SPSiteId, bestBetFilter.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, bestBetFilter.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetBestBetResults");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((bestBetFilter.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBetFilter.Owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((bestBetFilter.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBetFilter.Owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((bestBetFilter.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBetFilter.Owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((bestBetFilter.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBetFilter.Owner.SPWebId));
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			int num = Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value);
			if (num != 0)
			{
				ULS.SendTraceTag(1978375u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading query rules from the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
				QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, "GetQueryRules");
				return null;
			}
			return BestBetCollectionBuilder(reader, bestBetFilter.Owner, isReadOnly: false);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void CommitBestBet(ref BestBet bestBet)
	{
		if (bestBet == null)
		{
			throw new ArgumentNullException("bestBet");
		}
		ULS.SendTraceTag(1978376u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CommitBestBet() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", bestBet.Owner.SPFarmId, bestBet.Owner.SPSiteSubscriptionId, bestBet.Owner.SPSiteId, bestBet.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, bestBet.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		string cmdText = "proc_MSS_AddBestBetResult";
		if (bestBet.IsStoredInSql)
		{
			cmdText = "proc_MSS_UpdateBestBetResult";
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (bestBet.IsStoredInSql)
			{
				ULS.SendTraceTag(1978377u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating bestBet");
				AddCommandParametersForUpdateBestBet(sqlCommand, bestBet);
			}
			else
			{
				ULS.SendTraceTag(1978378u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Adding bestBet");
				AddCommandParametersForAddBestBet(sqlCommand, bestBet);
			}
			SqlSession.ExecuteNonQuery(sqlCommand);
			bestBet.LastModified = Convert.ToDateTime(sqlCommand.Parameters["@LastModified"].Value);
			bestBet.Owner.DatabaseId = (Guid)sqlCommand.Parameters["@OwnerId"].Value;
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void RemoveBestBet(BestBet bestBet)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, bestBet.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveBestBetResult");
			ULS.SendTraceTag(1978379u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting {0}", bestBet.ToString());
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = bestBet.Id;
			sqlCommand.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = bestBet.Owner.DatabaseId;
			sqlCommand.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = bestBet.LastModified;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public UserSegmentCollection GetUserSegments(SearchObjectFilter userSegmentFilter)
	{
		if (userSegmentFilter == null)
		{
			throw new ArgumentNullException("userSegmentFilter");
		}
		ULS.SendTraceTag(1978380u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetBestBets() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", userSegmentFilter.Owner.SPFarmId, userSegmentFilter.Owner.SPSiteSubscriptionId, userSegmentFilter.Owner.SPSiteId, userSegmentFilter.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, userSegmentFilter.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetUserSegments");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((userSegmentFilter.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegmentFilter.Owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((userSegmentFilter.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegmentFilter.Owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((userSegmentFilter.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegmentFilter.Owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((userSegmentFilter.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegmentFilter.Owner.SPWebId));
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			int num = Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value);
			if (num != 0)
			{
				ULS.SendTraceTag(1978381u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading query rules from the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
				QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, "GetQueryRules");
				return null;
			}
			return UserSegmentCollectionBuilder(reader, userSegmentFilter.Owner, isReadOnly: false);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void CommitUserSegment(ref UserSegment userSegment)
	{
		if (userSegment == null)
		{
			throw new ArgumentNullException("userSegment");
		}
		ULS.SendTraceTag(1978382u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "CommitBestBet() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", userSegment.Owner.SPFarmId, userSegment.Owner.SPSiteSubscriptionId, userSegment.Owner.SPSiteId, userSegment.Owner.SPWebId);
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, userSegment.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		string cmdText = "proc_MSS_AddUserSegment";
		if (userSegment.IsStoredInSql)
		{
			cmdText = "proc_MSS_UpdateUserSegment";
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (userSegment.IsStoredInSql)
			{
				ULS.SendTraceTag(1978383u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating userSegment");
				AddCommandParametersForUpdateUserSegment(sqlCommand, userSegment);
			}
			else
			{
				ULS.SendTraceTag(1978384u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Adding userSegment");
				AddCommandParametersForAddUserSegment(sqlCommand, userSegment);
			}
			SqlSession.ExecuteNonQuery(sqlCommand);
			userSegment.LastModified = Convert.ToDateTime(sqlCommand.Parameters["@LastModified"].Value);
			userSegment.Owner.DatabaseId = (Guid)sqlCommand.Parameters["@OwnerId"].Value;
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public void RemoveUserSegment(UserSegment userSegment)
	{
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, userSegment.Consumer.Level, SearchObjectRight.Manage, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_RemoveUserSegment");
			ULS.SendTraceTag(1978385u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Deleting {0}", userSegment.ToString());
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = userSegment.Id;
			sqlCommand.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = userSegment.Owner.DatabaseId;
			sqlCommand.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = userSegment.LastModified;
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private IEnumerable<string> ReadExistingResultTableTypes(SqlDataReader reader)
	{
		List<string> list = new List<string>();
		while (reader.Read())
		{
			if (!reader.IsDBNull(0))
			{
				string item = reader.GetString(0);
				list.Add(item);
			}
		}
		return list;
	}

	internal QueryRuleCollection QueryRuleCollectionBuilder(SqlDataReader reader, SearchObjectOwner consumer, bool isReadOnly, Dictionary<Guid, SearchObjectOwner> ownersDictionary = null, bool ignoreDisableInheritance = false)
	{
		bool flag = false;
		if (ownersDictionary == null)
		{
			ownersDictionary = new Dictionary<Guid, SearchObjectOwner>();
		}
		Dictionary<Guid, QueryRule> dictionary = new Dictionary<Guid, QueryRule>();
		int installLanguageLCID = SearchServiceApplication.GetSearchServiceApplicationInfo().InstallLanguageLCID;
		while (reader.Read())
		{
			SearchObjectOwner searchObjectOwner = ReadOwners.ReadOwner(reader);
			ownersDictionary.Add(searchObjectOwner.DatabaseId, searchObjectOwner);
			if (!ignoreDisableInheritance && consumer.Level == SearchObjectLevel.SPWeb && searchObjectOwner.Level == SearchObjectLevel.SPWeb && searchObjectOwner.DisableInheritance)
			{
				flag = true;
			}
		}
		reader.NextResult();
		QueryRuleCollection queryRuleCollection = new QueryRuleCollection(SearchServiceApplication, consumer);
		queryRuleCollection.IsReadOnly = isReadOnly;
		queryRuleCollection.DefaultLanguageLCID = installLanguageLCID;
		QueryRuleCollection queryRuleCollection2 = queryRuleCollection;
		while (reader.Read())
		{
			QueryRuleRecord queryRuleRecord = new QueryRuleRecord();
			queryRuleRecord.IsStoredInSql = true;
			QueryRuleRecord queryRuleRecord2 = queryRuleRecord;
			ReadQueryRules.ReadQueryRule(reader, queryRuleRecord2);
			queryRuleRecord2.Owner = ownersDictionary[queryRuleRecord2.OwnerId];
			if (!flag || queryRuleRecord2.Owner.Level == SearchObjectLevel.SPWeb || queryRuleRecord2.IsSystem)
			{
				QueryRule queryRule = new QueryRule(SearchServiceApplication, consumer, queryRuleRecord2, isReadOnly, installLanguageLCID);
				dictionary.Add(queryRule.Id, queryRule);
				queryRuleCollection2.AddInternal(queryRule);
			}
		}
		reader.NextResult();
		QueryConditionDatabaseHelper.ReadQueryConditions(dictionary, reader);
		reader.NextResult();
		QueryActionDatabaseHelper.ReadQueryActions(dictionary, reader);
		reader.NextResult();
		while (reader.Read())
		{
			QueryRuleGroupMembershipRecord queryRuleGroupMembershipRecord = new QueryRuleGroupMembershipRecord();
			ReadQueryRuleGroupMembersTable.ReadQueryRuleGroupMemberships(reader, queryRuleGroupMembershipRecord);
			if (dictionary.ContainsKey(queryRuleGroupMembershipRecord.QueryRuleId))
			{
				QueryRule queryRule2 = dictionary[queryRuleGroupMembershipRecord.QueryRuleId];
				if (!(queryRule2.Owner.DatabaseId != queryRuleGroupMembershipRecord.OwnerId))
				{
					queryRule2.GroupId = queryRuleGroupMembershipRecord.GroupId;
					queryRule2._ProcessingDirective = queryRuleGroupMembershipRecord.ProcessingDirective;
					queryRule2.OrderInGroup = queryRuleGroupMembershipRecord.Order;
				}
			}
		}
		reader.NextResult();
		ContextConditionDatabaseHelper.ReadContextConditions(dictionary, reader);
		reader.NextResult();
		ReadQueryRulesOptOut(reader, consumer, dictionary, ownersDictionary);
		return queryRuleCollection2;
	}

	internal QueryRuleGroupCollection QueryRuleGroupCollectionBuilder(SqlDataReader reader, SearchObjectOwner consumer, bool isReadOnly)
	{
		bool flag = false;
		Dictionary<Guid, SearchObjectOwner> dictionary = new Dictionary<Guid, SearchObjectOwner>();
		Dictionary<Guid, QueryRuleGroup> dictionary2 = new Dictionary<Guid, QueryRuleGroup>();
		Dictionary<Guid, QueryRule> dictionary3 = new Dictionary<Guid, QueryRule>();
		new Dictionary<Guid, QueryRuleGroupMembersCollection>();
		int installLanguageLCID = SearchServiceApplication.GetSearchServiceApplicationInfo().InstallLanguageLCID;
		while (reader.Read())
		{
			SearchObjectOwner searchObjectOwner = ReadOwners.ReadOwner(reader);
			dictionary.Add(searchObjectOwner.DatabaseId, searchObjectOwner);
			if (consumer.Level == SearchObjectLevel.SPWeb && searchObjectOwner.Level == SearchObjectLevel.SPWeb && searchObjectOwner.DisableInheritance)
			{
				flag = true;
			}
		}
		reader.NextResult();
		QueryRuleGroupCollection queryRuleGroupCollection = new QueryRuleGroupCollection(SearchServiceApplication, consumer);
		queryRuleGroupCollection.IsReadOnly = isReadOnly;
		QueryRuleGroupCollection queryRuleGroupCollection2 = queryRuleGroupCollection;
		while (reader.Read())
		{
			QueryRuleGroupRecord queryRuleGroupRecord = new QueryRuleGroupRecord();
			queryRuleGroupRecord.IsStoredInSql = true;
			QueryRuleGroupRecord queryRuleGroupRecord2 = queryRuleGroupRecord;
			ReadQueryRuleGroupsTable.ReadQueryRuleGroup(reader, queryRuleGroupRecord2);
			queryRuleGroupRecord2.Owner = dictionary[queryRuleGroupRecord2.OwnerId];
			QueryRuleGroup queryRuleGroup = new QueryRuleGroup(SearchServiceApplication, consumer, queryRuleGroupRecord2, isReadOnly);
			dictionary2.Add(queryRuleGroup.Id, queryRuleGroup);
			queryRuleGroupCollection2.AddInternal(queryRuleGroup);
		}
		reader.NextResult();
		while (reader.Read())
		{
			QueryRuleRecord queryRuleRecord = new QueryRuleRecord();
			queryRuleRecord.IsStoredInSql = true;
			QueryRuleRecord queryRuleRecord2 = queryRuleRecord;
			ReadQueryRules.ReadQueryRule(reader, queryRuleRecord2);
			queryRuleRecord2.Owner = dictionary[queryRuleRecord2.OwnerId];
			if (!flag || queryRuleRecord2.Owner.Level == SearchObjectLevel.SPWeb || queryRuleRecord2.IsSystem)
			{
				QueryRule queryRule = new QueryRule(SearchServiceApplication, consumer, queryRuleRecord2, isReadOnly, installLanguageLCID);
				dictionary3.Add(queryRule.Id, queryRule);
			}
		}
		reader.NextResult();
		QueryConditionDatabaseHelper.ReadQueryConditions(dictionary3, reader);
		reader.NextResult();
		QueryActionDatabaseHelper.ReadQueryActions(dictionary3, reader);
		reader.NextResult();
		while (reader.Read())
		{
			QueryRuleGroupMembershipRecord queryRuleGroupMembershipRecord = new QueryRuleGroupMembershipRecord();
			ReadQueryRuleGroupMembersTable.ReadQueryRuleGroupMemberships(reader, queryRuleGroupMembershipRecord);
			QueryRuleGroup queryRuleGroup2 = dictionary2[queryRuleGroupMembershipRecord.GroupId];
			QueryRule queryRule2 = dictionary3[queryRuleGroupMembershipRecord.QueryRuleId];
			queryRuleGroup2.QueryRules.AddInternal(queryRule2);
			queryRule2.GroupId = queryRuleGroup2.Id;
			queryRule2._ProcessingDirective = queryRuleGroupMembershipRecord.ProcessingDirective;
		}
		reader.NextResult();
		ContextConditionDatabaseHelper.ReadContextConditions(dictionary3, reader);
		reader.NextResult();
		ReadQueryRulesOptOut(reader, consumer, dictionary3, dictionary);
		return queryRuleGroupCollection2;
	}

	internal BestBetCollection BestBetCollectionBuilder(SqlDataReader reader, SearchObjectOwner consumer, bool isReadOnly)
	{
		Dictionary<Guid, SearchObjectOwner> dictionary = new Dictionary<Guid, SearchObjectOwner>();
		while (reader.Read())
		{
			SearchObjectOwner searchObjectOwner = ReadOwners.ReadOwner(reader);
			dictionary.Add(searchObjectOwner.DatabaseId, searchObjectOwner);
		}
		reader.NextResult();
		BestBetCollection bestBetCollection = new BestBetCollection(SearchServiceApplication, consumer);
		bestBetCollection.IsReadOnly = isReadOnly;
		BestBetCollection bestBetCollection2 = bestBetCollection;
		while (reader.Read())
		{
			BestBetRecord bestBetRecord = new BestBetRecord();
			bestBetRecord.IsStoredInSql = true;
			BestBetRecord bestBetRecord2 = bestBetRecord;
			ReadBestBets.ReadBestBet(reader, bestBetRecord2);
			bestBetRecord2.Owner = dictionary[bestBetRecord2.OwnerId];
			BestBet bestBet = new BestBet(SearchServiceApplication, consumer, bestBetRecord2, isReadOnly);
			bestBetCollection2.AddInternal(bestBet);
		}
		return bestBetCollection2;
	}

	private bool IsBestBetOnly(QueryRule queryRule)
	{
		if (queryRule.GroupId.HasValue)
		{
			return false;
		}
		if (queryRule.CreateResultBlockActions.Count > 0 || queryRule.ChangeQueryAction != null)
		{
			return false;
		}
		if (queryRule.QueryConditions.Count((QueryCondition i) => i.Type != QueryConditionType.Keyword) > 0)
		{
			return false;
		}
		if (queryRule.ContextConditions.Count((ContextCondition i) => i.Type == ContextConditionType.Category || i.Type == ContextConditionType.UserSegment || i.Type == ContextConditionType.Generic) > 0)
		{
			return false;
		}
		if (queryRule.AssignBestBetsAction != null && queryRule.AssignBestBetsAction._EnableOnClickThroughOptions != QueryActionEnableOnClickThroughOptions.None)
		{
			return false;
		}
		return true;
	}

	internal UserSegmentCollection UserSegmentCollectionBuilder(SqlDataReader reader, SearchObjectOwner consumer, bool isReadOnly)
	{
		UserSegmentCollection userSegmentCollection = new UserSegmentCollection(SearchServiceApplication, consumer);
		userSegmentCollection.IsReadOnly = isReadOnly;
		UserSegmentCollection userSegmentCollection2 = userSegmentCollection;
		while (reader.Read())
		{
			UserSegmentRecord userSegmentRecord = new UserSegmentRecord();
			userSegmentRecord.IsStoredInSql = true;
			UserSegmentRecord record = userSegmentRecord;
			ReadUserSegments.ReadUserSegment(reader, record);
			UserSegment userSegment = new UserSegment(SearchServiceApplication, consumer, record, isReadOnly);
			userSegmentCollection2.AddInternal(userSegment);
		}
		reader.NextResult();
		while (reader.Read())
		{
			UserSegmentTermRecord userSegmentTermRecord = new UserSegmentTermRecord();
			ReadUserSegmentTerms.ReadUserSegmentTerm(reader, userSegmentTermRecord);
			if (userSegmentCollection2.Contains(userSegmentTermRecord.UserSegmentId))
			{
				UserSegment userSegment2 = userSegmentCollection2[userSegmentTermRecord.UserSegmentId];
				userSegment2.Terms.AddInternal(userSegmentTermRecord.TermId);
			}
		}
		return userSegmentCollection2;
	}

	internal void UpdateOwner(SearchObjectOwner owner, bool disableInheritance)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		ULS.SendTraceTag(2466520u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "UpdateOwner() is called, SPFarmId={0}, SPSiteSubscriptionId={1}, SPSiteId={2}, SPWebId={3}", owner.SPFarmId, owner.SPSiteSubscriptionId, owner.SPSiteId, owner.SPWebId);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_UpdateOwner");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)owner.SPWebId));
			sqlCommand.Parameters.Add("@DisableInheritance", SqlDbType.Bit).Value = new SqlBoolean(disableInheritance);
			SqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void AddCommandParametersForAddQueryRule(SqlCommand command, QueryRule queryRule)
	{
		DataTable dataTable = QueryTransformDatabaseHelper.CreateQueryParametersDataTable();
		QueryConditionDatabaseHelper.WriteQueryConditions(queryRule, out var queryConditionsTable, out var keywordsTable);
		ContextConditionDatabaseHelper.WriteContextConditions(queryRule, dataTable, out var ContextConditionsTable);
		QueryActionDatabaseHelper.WriteQueryActions(queryRule, dataTable, out var queryActionsTable, out var queryTransformsTable, out var queryPropertyExpressionsTable, out var queryRuleBestBetMappingTable);
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRule.Id;
		command.Parameters.Add("@DisplayName", SqlDbType.NVarChar).Value = queryRule.DisplayName;
		command.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((queryRule.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRule.Owner.SPFarmId));
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((queryRule.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRule.Owner.SPSiteSubscriptionId));
		command.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((queryRule.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRule.Owner.SPSiteId));
		command.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((queryRule.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRule.Owner.SPWebId));
		command.Parameters.Add("@IsSystem", SqlDbType.Bit).Value = new SqlBoolean(queryRule.IsSystem);
		command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = new SqlBoolean(queryRule.IsActive);
		command.Parameters.Add("@IsBestBetOnly", SqlDbType.Bit).Value = new SqlBoolean(IsBestBetOnly(queryRule));
		command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (queryRule.StartDate.HasValue ? ((SqlDateTime)queryRule.StartDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (queryRule.EndDate.HasValue ? ((SqlDateTime)queryRule.EndDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@ReviewDate", SqlDbType.DateTime).Value = (queryRule.ReviewDate.HasValue ? ((SqlDateTime)queryRule.ReviewDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@Contact", SqlDbType.NVarChar).Value = (string.IsNullOrEmpty(queryRule.Contact) ? SqlString.Null : ((SqlString)queryRule.Contact));
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@QueryConditions", queryConditionsTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter2 = command.Parameters.AddWithValue("@Keywords", keywordsTable);
		sqlParameter2.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter3 = command.Parameters.AddWithValue("@ContextConditions", ContextConditionsTable);
		sqlParameter3.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter4 = command.Parameters.AddWithValue("@QueryActions", queryActionsTable);
		sqlParameter4.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter5 = command.Parameters.AddWithValue("@QueryTransforms", queryTransformsTable);
		sqlParameter5.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter6 = command.Parameters.AddWithValue("@QueryPropertyExpressions", queryPropertyExpressionsTable);
		sqlParameter6.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter7 = command.Parameters.AddWithValue("@QueryParameters", dataTable);
		sqlParameter7.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter8 = command.Parameters.AddWithValue("@QueryRuleBestBetMapping", queryRuleBestBetMappingTable);
		sqlParameter8.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Direction = ParameterDirection.Output;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForUpdateQueryRule(SqlCommand command, QueryRule queryRule)
	{
		DataTable dataTable = QueryTransformDatabaseHelper.CreateQueryParametersDataTable();
		QueryConditionDatabaseHelper.WriteQueryConditions(queryRule, out var queryConditionsTable, out var keywordsTable);
		ContextConditionDatabaseHelper.WriteContextConditions(queryRule, dataTable, out var ContextConditionsTable);
		QueryActionDatabaseHelper.WriteQueryActions(queryRule, dataTable, out var queryActionsTable, out var queryTransformsTable, out var queryPropertyExpressionsTable, out var queryRuleBestBetMappingTable);
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRule.Id;
		command.Parameters.Add("@DisplayName", SqlDbType.NVarChar).Value = queryRule.DisplayName;
		command.Parameters.Add("@IsSystem", SqlDbType.Bit).Value = new SqlBoolean(queryRule.IsSystem);
		command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = new SqlBoolean(queryRule.IsActive);
		command.Parameters.Add("@IsBestBetOnly", SqlDbType.Bit).Value = new SqlBoolean(IsBestBetOnly(queryRule));
		command.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = (queryRule.StartDate.HasValue ? ((SqlDateTime)queryRule.StartDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = (queryRule.EndDate.HasValue ? ((SqlDateTime)queryRule.EndDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@ReviewDate", SqlDbType.DateTime).Value = (queryRule.ReviewDate.HasValue ? ((SqlDateTime)queryRule.ReviewDate.Value) : SqlDateTime.Null);
		command.Parameters.Add("@Contact", SqlDbType.NVarChar).Value = (string.IsNullOrEmpty(queryRule.Contact) ? SqlString.Null : ((SqlString)queryRule.Contact));
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@QueryConditions", queryConditionsTable);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter2 = command.Parameters.AddWithValue("@Keywords", keywordsTable);
		sqlParameter2.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter3 = command.Parameters.AddWithValue("@ContextConditions", ContextConditionsTable);
		sqlParameter3.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter4 = command.Parameters.AddWithValue("@QueryActions", queryActionsTable);
		sqlParameter4.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter5 = command.Parameters.AddWithValue("@QueryTransforms", queryTransformsTable);
		sqlParameter5.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter6 = command.Parameters.AddWithValue("@QueryPropertyExpressions", queryPropertyExpressionsTable);
		sqlParameter6.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter7 = command.Parameters.AddWithValue("@QueryParameters", dataTable);
		sqlParameter7.SqlDbType = SqlDbType.Structured;
		SqlParameter sqlParameter8 = command.Parameters.AddWithValue("@QueryRuleBestBetMapping", queryRuleBestBetMappingTable);
		sqlParameter8.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = queryRule.LastModified;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = queryRule.Owner.DatabaseId;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForAddQueryRuleGroup(SqlCommand command, QueryRuleGroup queryRuleGroup)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRuleGroup.Id;
		command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = queryRuleGroup.Name;
		command.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroup.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroup.Owner.SPFarmId));
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroup.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroup.Owner.SPSiteSubscriptionId));
		command.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroup.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroup.Owner.SPSiteId));
		command.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((queryRuleGroup.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleGroup.Owner.SPWebId));
		DataTable value = GroupMembersTable.WriteGroupMemberships(queryRuleGroup);
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@QueryRules", value);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Direction = ParameterDirection.Output;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForUpdateQueryRuleGroup(SqlCommand command, QueryRuleGroup queryRuleGroup)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = queryRuleGroup.Id;
		command.Parameters.Add("@Name", SqlDbType.NVarChar).Value = queryRuleGroup.Name;
		DataTable value = GroupMembersTable.WriteGroupMemberships(queryRuleGroup);
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@QueryRules", value);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = queryRuleGroup.LastModified;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = queryRuleGroup.Owner.DatabaseId;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForAddBestBet(SqlCommand command, BestBet bestBet)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = bestBet.Id;
		command.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((bestBet.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBet.Owner.SPFarmId));
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((bestBet.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBet.Owner.SPSiteSubscriptionId));
		command.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((bestBet.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBet.Owner.SPSiteId));
		command.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((bestBet.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)bestBet.Owner.SPWebId));
		command.Parameters.Add("@Title", SqlDbType.NVarChar).Value = bestBet.Title;
		command.Parameters.Add("@Url", SqlDbType.NVarChar).Value = ((bestBet.Url != null) ? ((SqlString)bestBet.Url.ToString()) : SqlString.Null);
		command.Parameters.Add("@Description", SqlDbType.NVarChar).Value = ((bestBet.Description != null) ? ((SqlString)bestBet.Description) : SqlString.Null);
		command.Parameters.Add("@IsVisualBestBet", SqlDbType.Bit).Value = new SqlBoolean(bestBet.IsVisualBestBet);
		command.Parameters.Add("@DeleteIfUnused", SqlDbType.Bit).Value = new SqlBoolean(bestBet.DeleteIfUnused);
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Direction = ParameterDirection.Output;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForUpdateBestBet(SqlCommand command, BestBet bestBet)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = bestBet.Id;
		command.Parameters.Add("@Title", SqlDbType.NVarChar).Value = bestBet.Title;
		command.Parameters.Add("@Url", SqlDbType.NVarChar).Value = ((bestBet.Url != null) ? ((SqlString)bestBet.Url.ToString()) : SqlString.Null);
		command.Parameters.Add("@Description", SqlDbType.NVarChar).Value = ((bestBet.Description != null) ? ((SqlString)bestBet.Description) : SqlString.Null);
		command.Parameters.Add("@IsVisualBestBet", SqlDbType.Bit).Value = new SqlBoolean(bestBet.IsVisualBestBet);
		command.Parameters.Add("@DeleteIfUnused", SqlDbType.Bit).Value = new SqlBoolean(bestBet.DeleteIfUnused);
		command.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = bestBet.LastModified;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = bestBet.Owner.DatabaseId;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForAddUserSegment(SqlCommand command, UserSegment userSegment)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = userSegment.Id;
		command.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((userSegment.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegment.Owner.SPFarmId));
		command.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((userSegment.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegment.Owner.SPSiteSubscriptionId));
		command.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((userSegment.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegment.Owner.SPSiteId));
		command.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((userSegment.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)userSegment.Owner.SPWebId));
		command.Parameters.Add("@DisplayName", SqlDbType.NVarChar).Value = userSegment.DisplayName;
		command.Parameters.Add("@Description", SqlDbType.NVarChar).Value = userSegment.Description;
		command.Parameters.Add("@DeleteIfUnused", SqlDbType.Bit).Value = new SqlBoolean(userSegment.DeleteIfUnused);
		DataTable value = UserSegmentTermsTable.WriteUserSegmentTerms(userSegment);
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@Terms", value);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Direction = ParameterDirection.Output;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	private void AddCommandParametersForUpdateUserSegment(SqlCommand command, UserSegment userSegment)
	{
		command.Parameters.Add("@Id", SqlDbType.UniqueIdentifier).Value = userSegment.Id;
		command.Parameters.Add("@DisplayName", SqlDbType.NVarChar).Value = userSegment.DisplayName;
		command.Parameters.Add("@Description", SqlDbType.NVarChar).Value = userSegment.Description;
		command.Parameters.Add("@DeleteIfUnused", SqlDbType.Bit).Value = new SqlBoolean(userSegment.DeleteIfUnused);
		command.Parameters.Add("@SeenLastModified", SqlDbType.DateTime).Value = userSegment.LastModified;
		command.Parameters.Add("@OwnerId", SqlDbType.UniqueIdentifier).Value = userSegment.Owner.DatabaseId;
		DataTable value = UserSegmentTermsTable.WriteUserSegmentTerms(userSegment);
		SqlParameter sqlParameter = command.Parameters.AddWithValue("@Terms", value);
		sqlParameter.SqlDbType = SqlDbType.Structured;
		command.Parameters.Add("@LastModified", SqlDbType.DateTime).Direction = ParameterDirection.Output;
	}

	public IEnumerable<string> GetExistingResultTableTypes(SearchObjectFilter queryRuleFilter)
	{
		ULS.SendTraceTag(1380369u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "GetExistingResultTableTypes() is called");
		if (queryRuleFilter == null)
		{
			throw new ArgumentNullException("queryRuleFilter");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, queryRuleFilter.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetExistingResultTableTypes");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@FarmId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPFarmId));
			sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPSiteSubscriptionId));
			sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPSiteId));
			sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = ((queryRuleFilter.Owner.SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)queryRuleFilter.Owner.SPWebId));
			sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
			sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			int num = Convert.ToInt32(sqlCommand.Parameters["@ReturnValue"].Value);
			if (num != 0)
			{
				ULS.SendTraceTag(1380370u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while reading query rules from the database. Error Code: {0}", sqlCommand.Parameters["@ReturnValue"].Value as string);
				QueryPipelineErrorHandler.TranslateSqlErrorCodeToException(num, "GetQueryRules");
				return null;
			}
			return ReadExistingResultTableTypes(reader);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private void ReadQueryRulesOptOut(SqlDataReader reader, SearchObjectOwner consumer, Dictionary<Guid, QueryRule> rulesDictionary, Dictionary<Guid, SearchObjectOwner> ownersDictionary)
	{
		while (reader.Read())
		{
			QueryRuleOptOutRecord queryRuleOptOutRecord = new QueryRuleOptOutRecord();
			ReadQueryRuleOptOutTable.ReadQueryRuleOptOut(reader, queryRuleOptOutRecord);
			if (rulesDictionary.TryGetValue(queryRuleOptOutRecord.QueryRuleId, out var value) && !value.IsActive && ownersDictionary.TryGetValue(queryRuleOptOutRecord.ConsumerId, out var value2) && value2.Level > consumer.Level)
			{
				value.IsDeactivatedAtHigherLevel = true;
			}
		}
	}

	public List<QueryParameterSpecification> GetQueryParameterSpecification(SearchObjectFilter filter)
	{
		if (filter == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, filter.Owner.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryParameterSpecification");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			filter.Owner.AddToCommand(sqlCommand);
			sqlCommand.Parameters.Add("@IncludeHigherLevels", SqlDbType.Bit).Value = filter.IncludeHigherLevel;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			return ReadQueryParameters(reader);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public List<QueryParameterSpecification> GetQueryCertParameterSpecification(SearchObjectFilter filter)
	{
		ULS.SendTraceTag(36312264u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "GetQueryCertParameterSpecification() is called");
		if (filter == null)
		{
			throw new ArgumentNullException("owner");
		}
		SearchObjectAccessChecker.CheckParentFarmRights(SearchServiceApplication, filter.Owner.Level, SearchObjectRight.Read, throwException: true);
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetQueryCertParameterSpecification");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			filter.Owner.AddToCommand(sqlCommand);
			sqlCommand.Parameters.Add("@IncludeHigherLevels", SqlDbType.Bit).Value = filter.IncludeHigherLevel;
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			return ReadQueryCertParameters(reader);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(36312265u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "GetQueryCertParameterSpecification(): exception - " + ex.Message);
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	public List<QueryParameterSpecification> GetUpdatedQueryParameterSpecifications(List<Guid> owners, DateTime fromTimestamp)
	{
		if (owners == null || owners.Count == 0)
		{
			return new List<QueryParameterSpecification>();
		}
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetUpdatedQueryParameterSpecifications");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			DataTable dataTable = ReadQueryParametersConstants.QueryParameterOwnerTable.CreateDataTable();
			ReadQueryParametersConstants.QueryParameterOwnerTable.WriteOwnerIdTable(owners, dataTable);
			SqlParameter sqlParameter = sqlCommand.Parameters.AddWithValue("@OwnerIds", dataTable);
			sqlParameter.SqlDbType = SqlDbType.Structured;
			sqlCommand.Parameters.Add("@FromTimestamp", SqlDbType.DateTime).Value = ((fromTimestamp == DateTime.MinValue) ? DateTime.Parse("1/1/1900") : fromTimestamp);
			using SqlDataReader reader = SqlSession.ExecuteReader(sqlCommand);
			return ReadQueryParameters(reader);
		}
		catch (SqlException ex)
		{
			throw QueryPipelineErrorHandler.TranslateSqlException(ex);
		}
	}

	private List<QueryParameterSpecification> ReadQueryParameters(SqlDataReader reader)
	{
		Dictionary<Guid, QueryParameterSpecification> dictionary = new Dictionary<Guid, QueryParameterSpecification>();
		while (reader.Read())
		{
			SearchObjectOwner searchObjectOwner = ReadQueryParametersConstants.QueryParameterOwnerRecord.ReadOwner(reader);
			DateTime lastModified = (reader.IsDBNull(5) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 5));
			bool isDeleted = !reader.IsDBNull(6) && reader.GetBoolean(6);
			QueryParameterSpecification value = new QueryParameterSpecification(searchObjectOwner, lastModified, isDeleted);
			dictionary.Add(searchObjectOwner.DatabaseId, value);
		}
		reader.NextResult();
		Guid guid = Guid.Empty;
		QueryParameterSpecification value2 = null;
		while (reader.Read())
		{
			Guid guid2 = reader.GetGuid(0);
			if (guid != guid2)
			{
				dictionary.TryGetValue(guid2, out value2);
				if (value2 == null)
				{
					continue;
				}
				guid = guid2;
			}
			string text = (reader.IsDBNull(1) ? string.Empty : reader.GetString(1));
			if (!string.IsNullOrEmpty(text))
			{
				value2._Parameters.Add(text);
			}
		}
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, QueryParameterSpecification> item in dictionary)
		{
			if (item.Value._Parameters.Count == 0 && !item.Value.Owner.DisableInheritance)
			{
				list.Add(item.Key);
			}
		}
		foreach (Guid item2 in list)
		{
			dictionary.Remove(item2);
		}
		return new List<QueryParameterSpecification>(dictionary.Values);
	}

	private List<QueryParameterSpecification> ReadQueryCertParameters(SqlDataReader reader)
	{
		Dictionary<Guid, QueryParameterSpecification> dictionary = new Dictionary<Guid, QueryParameterSpecification>();
		while (reader.Read())
		{
			SearchObjectOwner searchObjectOwner = ReadQueryParametersConstants.QueryParameterOwnerRecord.ReadOwner(reader);
			DateTime lastModified = (reader.IsDBNull(5) ? DateTime.UtcNow : SPSearchUtility.ReadUtcTimeFromDb(reader, 5));
			bool isDeleted = !reader.IsDBNull(6) && reader.GetBoolean(6);
			QueryParameterSpecification value = new QueryParameterSpecification(searchObjectOwner, lastModified, isDeleted);
			dictionary.Add(searchObjectOwner.DatabaseId, value);
		}
		reader.NextResult();
		Guid guid = Guid.Empty;
		QueryParameterSpecification value2 = null;
		while (reader.Read())
		{
			Guid guid2 = reader.GetGuid(0);
			if (guid != guid2)
			{
				dictionary.TryGetValue(guid2, out value2);
				if (value2 == null)
				{
					continue;
				}
				guid = guid2;
			}
			string text = (reader.IsDBNull(1) ? string.Empty : reader.GetString(1));
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				try
				{
					ULS.SendTraceTag(36312266u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReadQueryCertParameters(): trying to deserialize AuthenticationData");
					SsoAuthData ssoAuthData = (SsoAuthData)AuthenticationData.DeserializeFromSql(text, (SearchServiceApplication)SearchServiceApplication);
					text2 = "certificate." + ssoAuthData.SsoAppId;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35414169u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReadQueryCertParameters(): exception caught while trying to deserialize AuthenticationData: " + ex.ToString());
				}
				ULS.SendTraceTag(36312267u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ReadQueryCertParameters(): adding parameter " + text2);
				value2._Parameters.Add(text2);
			}
		}
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, QueryParameterSpecification> item in dictionary)
		{
			if (item.Value._Parameters.Count == 0 && !item.Value.Owner.DisableInheritance)
			{
				list.Add(item.Key);
			}
		}
		foreach (Guid item2 in list)
		{
			dictionary.Remove(item2);
		}
		return new List<QueryParameterSpecification>(dictionary.Values);
	}
}
