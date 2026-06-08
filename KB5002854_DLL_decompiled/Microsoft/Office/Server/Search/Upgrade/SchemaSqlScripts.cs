using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Upgrade;

internal static class SchemaSqlScripts
{
	private sealed class CrawledProperty
	{
		internal List<Mapping> mappings = new List<Mapping>();

		internal int CrawledPropertyId { get; private set; }

		internal Guid Propset { get; private set; }

		internal string Name { get; private set; }

		internal bool IsEnum { get; set; }

		internal bool IsMappedToContent { get; set; }

		internal string URI { get; set; }

		internal int SchemaId { get; private set; }

		public CrawledProperty(int crawledPropertyId, Guid propset, string name, bool isEnum, bool isMappedToContent, string uri, int schemaId)
		{
			CrawledPropertyId = crawledPropertyId;
			Propset = propset;
			Name = name;
			IsEnum = isEnum;
			IsMappedToContent = isMappedToContent;
			URI = uri;
			SchemaId = schemaId;
		}

		internal void AddMapping(int pid, int priority, int schemaId)
		{
			Mapping mapping = mappings.SingleOrDefault((Mapping m) => m.PID == pid && m.SchemaId == schemaId);
			if (mapping == null)
			{
				mapping = new Mapping(pid, priority, schemaId);
				mappings.Add(mapping);
			}
			mapping.Priority = Math.Min(priority, mapping.Priority);
		}

		internal bool IsSamePropertyWithoutVariantType(CrawledProperty obj)
		{
			if (Propset == obj.Propset && SchemaId == obj.SchemaId)
			{
				return Name.Equals(obj.Name, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	private sealed class Mapping
	{
		internal int PID { get; private set; }

		internal int Priority { get; set; }

		internal int SchemaId { get; set; }

		public Mapping(int pid, int priority, int schemaId)
		{
			PID = pid;
			Priority = priority;
			SchemaId = schemaId;
		}
	}

	internal static readonly string SQLAddMultipleValuesColumn = "\r\nIF NOT EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSCrawledPropCategory' AND COLUMN_NAME = 'MultipleValues')\r\nBEGIN\r\n    ALTER TABLE dbo.MSSCrawledPropCategory ADD [MultipleValues] [bit] NOT NULL CONSTRAINT DF_MSSCrawledPropCategory_MultipleValues DEFAULT (0)\r\nEND\r\n";

	internal static readonly string SQLSetMultipleValuesBitTaxonomyCategory = "\r\nIF EXISTS (SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSCrawledPropCategory' AND COLUMN_NAME = 'MultipleValues')\r\nBEGIN\r\n    UPDATE dbo.MSSCrawledPropCategory\r\n    SET MultipleValues = 1\r\n    WHERE PropSet = '158D7563-AEFF-4DBF-BF16-4A1445F0366C' AND MultipleValues = 0\r\nEND";

	internal static readonly string SQLCheckForVariantTypeColumn = "\r\nSELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSCrawledProperties' AND COLUMN_NAME = 'VariantType'\r\n";

	internal static readonly string SQLSelectCrawledPropertiesWithDifferentType = "\r\nSELECT a.CrawledPropertyId, a.PropertyName, a.Propset,\r\n       a.PropertyNameIsEnum, a.IsMappedToContent, a.URI, a.SchemaId\r\nFROM dbo.MSSCrawledProperties a, dbo.MSSCrawledProperties b\r\nWHERE a.PropertyName = b.PropertyName\r\n    AND a.Propset = b.Propset\r\n    AND a.SchemaId = b.SchemaId\r\n    AND a.VariantType <> b.VariantType";

	internal static readonly string SQLGetMappingsForCrawledProperty = "\r\nSELECT PID, MappingOrder, SchemaId\r\nFROM dbo.MSSSchemaPropertyMappings\r\nWHERE CrawledPropertyId = @CrawledPropertyId";

	internal static readonly string SQLAddCrawledPropertyMapping = "\r\nINSERT INTO dbo.MSSSchemaPropertyMappings VALUES(@PID, @Priority, @CrawledPropertyId, @SchemaId)\r\n";

	internal static readonly string SQLDropVariantTypeColumn = "\r\nIF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS where TABLE_NAME = 'MSSCrawledProperties' AND CONSTRAINT_TYPE = 'PRIMARY KEY' AND CONSTRAINT_NAME = 'PK_MSSCrawledProperties') \r\nBEGIN\r\n    ALTER TABLE dbo.MSSCrawledProperties \r\n    DROP CONSTRAINT PK_MSSCrawledProperties\r\nEND\r\n\r\nALTER TABLE dbo.MSSCrawledProperties ADD CONSTRAINT\r\nPK_MSSCrawledProperties PRIMARY KEY CLUSTERED\r\n(\r\n    [Propset],\r\n    [PropertyName],\r\n    [SchemaId]\r\n) ON [PRIMARY]\r\n\r\nIF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS where TABLE_NAME = 'MSSCrawledProperties' AND COLUMN_NAME = 'VariantType')\r\nBEGIN\r\n    ALTER TABLE dbo.MSSCrawledProperties \r\n    DROP COLUMN [VariantType]\r\nEND\r\n";

	internal static readonly string SQLMoveCrawledPropertyMapping = "\r\nUPDATE dbo.MSSSchemaPropertyMappings\r\n  SET CrawledPropertyId = @NewCrawledPropertyId\r\n  WHERE CrawledPropertyId = @CrawledPropertyId AND PID = @PID AND MappingOrder = @Priority\r\n";

	internal static readonly string SQLDeleteCrawledPropertyMapping = "\r\nDELETE FROM dbo.MSSSchemaPropertyMappings \r\n  WHERE CrawledPropertyId = @CrawledPropertyId AND PID = @PID AND MappingOrder = @Priority\r\n";

	internal static readonly string SQLRemoveCrawledProperty = "\r\nDELETE FROM dbo.MSSCrawledProperties WHERE CrawledPropertyId = @CrawledPropertyId";

	internal static readonly string SQLUpdateCrawledProperty = "\r\nUPDATE dbo.MSSCrawledProperties \r\nSET PropertyNameIsEnum = @PropertyNameIsEnum, \r\n    IsMappedToContent = @IsMappedToContent, \r\n    URI = @URI\r\nWHERE CrawledPropertyId = @CrawledPropertyId\r\n";

	internal static readonly string SQLAddMappingForCrawledProperty = "\r\nINSERT INTO dbo.MSSSchemaPropertyMappings VALUES(@PID, @Priority, @CrawledPropertyId, @SchemaId)\r\n";

	internal static readonly string AddIncludeInAlertSignatureToMSSManagedProperties = "\r\nIF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSManagedProperties' AND COLUMN_NAME = 'IncludeInAlertSignature')\r\nBEGIN\r\n  ALTER TABLE [dbo].[MSSManagedProperties] ADD [IncludeInAlertSignature] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_IncludeInAlertSignature default 0\r\nEND\r\nGO";

	internal static readonly string AddSafeForAnonymousToMSSManagedProperties = "\r\nIF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSManagedProperties' AND COLUMN_NAME = 'SafeForAnonymous')\r\nBEGIN\r\n  ALTER TABLE [dbo].[MSSManagedProperties] ADD [SafeForAnonymous] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_SafeForAnonymous default 0\r\nEND\r\nGO";

	internal static readonly string AddLanguageNeutralWordBreakerToMSSManagedProperties = "\r\nIF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSManagedProperties' AND COLUMN_NAME = 'LanguageNeutralWordBreaker')\r\nBEGIN\r\n  ALTER TABLE [dbo].[MSSManagedProperties] ADD [LanguageNeutralWordBreaker] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_LanguageNeutralWordBreaker default 0\r\nEND\r\nGO";

	internal static readonly string AddExpandSegmentsToMSSManagedProperties = "\r\nIF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'MSSManagedProperties' AND COLUMN_NAME = 'ExpandSegments')\r\nBEGIN\r\n  ALTER TABLE [dbo].[MSSManagedProperties] ADD [ExpandSegments] bit NOT NULL CONSTRAINT DF_MSSManagedProperties_ExpandSegments default 0\r\nEND\r\nGO";

	internal static void RemoveVariantTypeColumn(ISqlSession session)
	{
		if (HasVariantTypeColumn(session))
		{
			MergeDuplicateCrawledProperties(session);
			DropVariantTypeColumn(session);
		}
	}

	private static bool HasVariantTypeColumn(ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLCheckForVariantTypeColumn);
		sqlCommand.CommandType = CommandType.Text;
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
		return sqlDataReader.Read();
	}

	private static void MergeDuplicateCrawledProperties(ISqlSession session)
	{
		List<CrawledProperty> list = new List<CrawledProperty>();
		using (SqlCommand sqlCommand = new SqlCommand(SQLSelectCrawledPropertiesWithDifferentType))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string name = (string)sqlDataReader["PropertyName"];
				Guid propset = (Guid)sqlDataReader["Propset"];
				string uri = ((sqlDataReader["URI"] != DBNull.Value) ? ((string)sqlDataReader["URI"]) : null);
				bool isEnum = (bool)sqlDataReader["PropertyNameIsEnum"];
				bool isMappedToContent = (bool)sqlDataReader["IsMappedToContent"];
				int schemaId = (int)sqlDataReader["SchemaId"];
				int crawledPropertyId = (int)sqlDataReader["CrawledPropertyId"];
				list.Add(new CrawledProperty(crawledPropertyId, propset, name, isEnum, isMappedToContent, uri, schemaId));
			}
		}
		foreach (CrawledProperty item in list)
		{
			FillInMappingsForCrawledProperty(item, session);
		}
		List<CrawledProperty> list2 = new List<CrawledProperty>();
		foreach (CrawledProperty item2 in list)
		{
			CrawledProperty dupCopy = item2;
			CrawledProperty crawledProperty = list2.SingleOrDefault((CrawledProperty cp) => cp.IsSamePropertyWithoutVariantType(dupCopy));
			if (crawledProperty == null)
			{
				list2.Add(item2);
			}
			else if (item2.CrawledPropertyId != crawledProperty.CrawledPropertyId)
			{
				crawledProperty.IsMappedToContent |= item2.IsMappedToContent;
				crawledProperty.IsEnum |= item2.IsEnum;
				crawledProperty.URI = (string.IsNullOrEmpty(crawledProperty.URI) ? item2.URI : crawledProperty.URI);
				UpdateCrawledProperty(crawledProperty, session);
				MergeMappingsForCrawledProperty(crawledProperty, item2, session);
				DeleteCrawledProperty(item2.CrawledPropertyId, session);
			}
		}
	}

	private static void FillInMappingsForCrawledProperty(CrawledProperty crawledProperty, ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLGetMappingsForCrawledProperty);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledProperty.CrawledPropertyId;
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
		while (sqlDataReader.Read())
		{
			int pid = (int)sqlDataReader["PID"];
			int priority = (int)sqlDataReader["MappingOrder"];
			int schemaId = (int)sqlDataReader["SchemaId"];
			crawledProperty.AddMapping(pid, priority, schemaId);
		}
	}

	private static void UpdateCrawledProperty(CrawledProperty property, ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLUpdateCrawledProperty);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = property.CrawledPropertyId;
		sqlCommand.Parameters.Add("@PropertyNameIsEnum", SqlDbType.Bit).Value = property.IsEnum;
		sqlCommand.Parameters.Add("@IsMappedToContent", SqlDbType.Bit).Value = property.IsMappedToContent;
		sqlCommand.Parameters.Add("@URI", SqlDbType.NVarChar).Value = ((property.URI != null) ? ((IConvertible)property.URI) : ((IConvertible)DBNull.Value));
		session.ExecuteNonQuery(sqlCommand);
	}

	private static void MergeMappingsForCrawledProperty(CrawledProperty property, CrawledProperty sourceCrawledProperty, ISqlSession session)
	{
		foreach (Mapping mapping in sourceCrawledProperty.mappings)
		{
			int pid = mapping.PID;
			int priority = mapping.Priority;
			int schemaId = mapping.SchemaId;
			if (!property.mappings.Any((Mapping m) => m.PID == pid && m.SchemaId == schemaId))
			{
				MoveMappingForCrawledProperty(pid, priority, schemaId, sourceCrawledProperty.CrawledPropertyId, property.CrawledPropertyId, session);
				property.AddMapping(pid, priority, schemaId);
			}
			else
			{
				DeleteCrawledPropertyMappings(pid, priority, schemaId, sourceCrawledProperty.CrawledPropertyId, session);
			}
		}
	}

	private static void MoveMappingForCrawledProperty(int pid, int priority, int schemaId, int crawledPropertyId, int newCrawledPropertyId, ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLMoveCrawledPropertyMapping);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@Priority", SqlDbType.Int).Value = priority;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledPropertyId;
		sqlCommand.Parameters.Add("@NewCrawledPropertyId", SqlDbType.Int).Value = newCrawledPropertyId;
		session.ExecuteNonQuery(sqlCommand);
	}

	private static void DeleteCrawledPropertyMappings(int pid, int priority, int schemaId, int crawledPropertyId, ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLDeleteCrawledPropertyMapping);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledPropertyId;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@Priority", SqlDbType.Int).Value = priority;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		session.ExecuteNonQuery(sqlCommand);
	}

	private static void DeleteCrawledProperty(int crawledPropertyId, ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLRemoveCrawledProperty);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledPropertyId;
		session.ExecuteNonQuery(sqlCommand);
	}

	private static void DropVariantTypeColumn(ISqlSession session)
	{
		using SqlCommand sqlCommand = new SqlCommand(SQLDropVariantTypeColumn);
		sqlCommand.CommandType = CommandType.Text;
		session.ExecuteNonQuery(sqlCommand);
	}

	internal static string SetCrawledPropertyMapToContents(Guid propset, string propertyName, bool isMappedToContents)
	{
		return string.Format(CultureInfo.InvariantCulture, "UPDATE dbo.MSSCrawledProperties SET IsMappedToContent = {0} WHERE PropSet = '{1}' AND PropertyName = '{2}'", new object[3]
		{
			isMappedToContents ? "0" : "1",
			propset.ToString(),
			propertyName
		});
	}

	internal static void RemoveCrawledPropertiesWithControlCodes(ISqlSession session)
	{
		List<int> list = new List<int>();
		using (SqlCommand sqlCommand = new SqlCommand("SELECT PropertyName, CrawledPropertyId FROM dbo.MSSCrawledProperties"))
		{
			sqlCommand.CommandType = CommandType.Text;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string source = (string)sqlDataReader["PropertyName"];
				if (!((IEnumerable<char>)source).All((Func<char, bool>)FriendlyString.IsNotControlCharacter))
				{
					int item = (int)sqlDataReader["CrawledPropertyId"];
					list.Add(item);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		using (SqlCommand sqlCommand2 = new SqlCommand("DELETE FROM dbo.MSSSchemaPropertyMappings WHERE CrawledPropertyId = @CrawledPropertyId"))
		{
			sqlCommand2.CommandType = CommandType.Text;
			sqlCommand2.Parameters.Add("@CrawledPropertyId", SqlDbType.Int);
			foreach (int item2 in list)
			{
				sqlCommand2.Parameters["@CrawledPropertyId"].Value = item2;
				session.ExecuteNonQuery(sqlCommand2);
			}
		}
		using SqlCommand sqlCommand3 = new SqlCommand("DELETE FROM dbo.MSSCrawledProperties WHERE CrawledPropertyId = @CrawledPropertyId");
		sqlCommand3.CommandType = CommandType.Text;
		sqlCommand3.Parameters.Add("@CrawledPropertyId", SqlDbType.Int);
		foreach (int item3 in list)
		{
			sqlCommand3.Parameters["@CrawledPropertyId"].Value = item3;
			session.ExecuteNonQuery(sqlCommand3);
		}
	}

	internal static void ProvisionExchangeSearchProvider(ISqlSession sqlSession)
	{
		StringBuilder stringBuilder = new StringBuilder();
		QueryPipelineSqlScripts.ProvisionStatementForProvider(stringBuilder, SearchProvider.ExchangeSearchProviderId, SearchProvider.ExchangeSearchProviderFlow, SearchProvider.ExchangeSearchProviderName, LocStringId.Search_Federation_Provider_ExchangeSearch, isRemote: false);
		using SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
		sqlCommand.CommandType = CommandType.Text;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal static void ProvsionInvariantPeopleScope(ISqlSession sqlSession)
	{
		string sanitizedStringForSql = SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetInvariantCultureString(LocStringId.PeopleSearch_Scope));
		string cmdText = "IF ((SELECT COUNT(*) FROM dbo.MSSScopes WHERE Name = '" + sanitizedStringForSql + "') = 0)BEGIN      DECLARE @id int, @id2 int      EXEC dbo.proc_MSS_AddScope N'" + sanitizedStringForSql + "', N'" + SearchAdminUtils.GetSanitizedStringForSql(StringResourceManager.GetInvariantCultureString(LocStringId.Search_DatabaseManage_SearchForPeople)) + "', N'shared', 1, N'peopleresults.aspx', 1, N'system', @id OUTPUT      EXEC dbo.proc_MSS_AddScopeRule @id, 0, 2, 0, 261, N'urn:content-class:SPSPeople', N'system', @id2 OUTPUT  END  ";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}
}
