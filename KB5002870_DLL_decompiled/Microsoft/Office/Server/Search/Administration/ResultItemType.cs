using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResultItemType
{
	internal static class Members
	{
		public static readonly MemberDescription<ResultItemType> Id = new MemberDescription<ResultItemType>("Id", SqlDbType.Int, nullable: false, (ResultItemType type) => type.ID, null);

		public static readonly MemberDescription<ResultItemType> InternalID = new MemberDescription<ResultItemType>("InternalID", SqlDbType.UniqueIdentifier, nullable: false, (ResultItemType type) => type.InternalID, null);

		public static readonly MemberDescription<ResultItemType> Name = new MemberDescription<ResultItemType>("Name", SqlDbType.NVarChar, nullable: false, (ResultItemType type) => type.Name, null);

		public static readonly MemberDescription<ResultItemType> PropertyRules = new MemberDescription<ResultItemType>("Rules", SqlDbType.Xml, nullable: false, (ResultItemType type) => (type.Rules != null) ? type.Rules.ToXml() : Convert.DBNull, null);

		public static readonly MemberDescription<ResultItemType> RulePriority = new MemberDescription<ResultItemType>("RulePriority", SqlDbType.NVarChar, nullable: false, (ResultItemType type) => (!type.RulePriority.Equals(0)) ? ((object)type.RulePriority) : Convert.DBNull, null);

		public static readonly MemberDescription<ResultItemType> DisplayProperties = new MemberDescription<ResultItemType>("DisplayProperties", SqlDbType.NVarChar, nullable: true, (ResultItemType type) => type.DisplayProperties, null);

		public static readonly MemberDescription<ResultItemType> BuiltIn = new MemberDescription<ResultItemType>("BuiltIn", SqlDbType.Bit, nullable: false, (ResultItemType type) => type.BuiltIn, null);

		public static readonly MemberDescription<ResultItemType> SourceID = new MemberDescription<ResultItemType>("SourceID", SqlDbType.UniqueIdentifier, nullable: true, (ResultItemType type) => (!type.SourceID.Equals(Guid.Empty)) ? ((object)type.SourceID) : Convert.DBNull, null);

		public static readonly MemberDescription<ResultItemType> DisplayTemplateUrl = new MemberDescription<ResultItemType>("DisplayTemplateUrl", SqlDbType.NVarChar, nullable: false, (ResultItemType type) => (type.DisplayTemplateUrl != null) ? type.DisplayTemplateUrl : Convert.DBNull, null);

		public static readonly MemberDescription<ResultItemType> LastModifiedDate = new MemberDescription<ResultItemType>("LastModifiedDate", SqlDbType.DateTime, nullable: false, (ResultItemType type) => type.LastModifiedDate, null);

		public static readonly MemberDescription<ResultItemType> OptimizeForFrequentUse = new MemberDescription<ResultItemType>("OptimizeForFrequentUse", SqlDbType.Bit, nullable: false, (ResultItemType type) => type.OptimizeForFrequentUse, null);

		public static readonly List<MemberDescription<ResultItemType>> InsertList = new List<MemberDescription<ResultItemType>> { Id, InternalID, Name, PropertyRules, RulePriority, BuiltIn, DisplayProperties, SourceID, DisplayTemplateUrl, OptimizeForFrequentUse };

		public static readonly List<MemberDescription<ResultItemType>> UpdateList = new List<MemberDescription<ResultItemType>> { Id, InternalID, Name, PropertyRules, RulePriority, DisplayProperties, SourceID, DisplayTemplateUrl, OptimizeForFrequentUse };

		public static readonly List<MemberDescription<ResultItemType>> DeleteList = new List<MemberDescription<ResultItemType>> { Id };
	}

	private static readonly int MaxCharactersInName = 255;

	private int _ID;

	private Guid _InternalID;

	private string _Name;

	private PropertyRuleCollection _Rules;

	private int _RulePriority;

	private string _DisplayProperties;

	private bool _BuiltIn;

	private Guid _SourceID;

	private string _DisplayTemplateUrl;

	private DateTime _LastModifiedDate;

	private bool _OptimizeForFrequentUse;

	private bool _isDeleted;

	[DataMember]
	public int ID
	{
		get
		{
			return _ID;
		}
		internal set
		{
			_ID = value;
		}
	}

	[DataMember]
	public Guid InternalID
	{
		get
		{
			return _InternalID;
		}
		internal set
		{
			_InternalID = value;
		}
	}

	[DataMember]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	[DataMember]
	public PropertyRuleCollection Rules
	{
		get
		{
			return _Rules;
		}
		set
		{
			_Rules = value;
		}
	}

	[DataMember]
	public int RulePriority
	{
		get
		{
			return _RulePriority;
		}
		set
		{
			_RulePriority = value;
		}
	}

	[DataMember]
	public string DisplayProperties
	{
		get
		{
			return _DisplayProperties;
		}
		set
		{
			_DisplayProperties = value;
		}
	}

	[DataMember]
	public bool BuiltIn
	{
		get
		{
			return _BuiltIn;
		}
		internal set
		{
			_BuiltIn = value;
		}
	}

	[DataMember]
	public Guid SourceID
	{
		get
		{
			return _SourceID;
		}
		set
		{
			_SourceID = value;
		}
	}

	[DataMember]
	public string DisplayTemplateUrl
	{
		get
		{
			return _DisplayTemplateUrl;
		}
		set
		{
			_DisplayTemplateUrl = value;
		}
	}

	[DataMember]
	public DateTime LastModifiedDate
	{
		get
		{
			return _LastModifiedDate;
		}
		private set
		{
			_LastModifiedDate = value;
		}
	}

	[DataMember]
	internal bool IsDeleted
	{
		get
		{
			return _isDeleted;
		}
		private set
		{
			_isDeleted = value;
		}
	}

	[DataMember]
	public SearchObjectOwner Owner { get; private set; }

	public bool LogForQueryRules => !Rules.AlwaysMatches();

	[DataMember]
	public bool OptimizeForFrequentUse
	{
		get
		{
			return _OptimizeForFrequentUse;
		}
		internal set
		{
			_OptimizeForFrequentUse = value;
		}
	}

	public ResultItemType(SearchObjectOwner owner)
	{
		Initialize(owner);
	}

	public ResultItemType(ResultItemType type, SearchObjectOwner owner)
	{
		Initialize(owner);
		Name = type.Name;
		Rules = type.Rules;
		DisplayProperties = type.DisplayProperties;
		DisplayTemplateUrl = type.DisplayTemplateUrl;
		SourceID = type.SourceID;
		OptimizeForFrequentUse = type.OptimizeForFrequentUse;
	}

	internal ResultItemType(IDataReader reader)
	{
		ID = Members.Id.Read<int>(reader);
		InternalID = Members.InternalID.Read<Guid>(reader);
		Name = Members.Name.Read<string>(reader);
		string s = Members.PropertyRules.Read<string>(reader);
		using (StringReader input = new StringReader(s))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(PropertyRuleCollection));
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			Rules = dataContractSerializer.ReadObject(xmlTextReader) as PropertyRuleCollection;
		}
		RulePriority = Members.RulePriority.Read<int>(reader);
		DisplayProperties = Members.DisplayProperties.Read<string>(reader);
		BuiltIn = Members.BuiltIn.Read<bool>(reader);
		SourceID = Members.SourceID.Read<Guid>(reader);
		LastModifiedDate = Members.LastModifiedDate.Read<DateTime>(reader);
		DisplayTemplateUrl = Members.DisplayTemplateUrl.Read<string>(reader);
		OptimizeForFrequentUse = Members.OptimizeForFrequentUse.Read<bool>(reader);
		Owner = new SearchObjectOwner(reader);
		IsDeleted = false;
	}

	internal ResultItemType SaveToDatabase(ResultItemTypeDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		bool flag = ID <= 0;
		Validate(flag);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		List<MemberDescription<ResultItemType>> members = ((!flag) ? Members.UpdateList : Members.InsertList);
		RichResultsUtils.PopulateCommandParameters(sqlCommand, members, this);
		Owner.AddToCommand(sqlCommand);
		if (flag)
		{
			ULS.SendTraceTag(132168u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating new ResultItemType: [ID={0}]", ID);
			SqlParameter sqlParameter = sqlCommand.Parameters["@" + Members.Id.Name];
			sqlParameter.Direction = ParameterDirection.Output;
			database.Insert(sqlCommand, Owner);
			if (!int.TryParse(sqlCommand.Parameters["@" + Members.Id.Name].Value.ToString(), out var result))
			{
				ULS.SendTraceTag(132170u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Failed to retrieve ResultItemType ID");
				throw new DatabaseException("Unable to create new ResultItemType");
			}
			ULS.SendTraceTag(132169u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ResultItemType saved to admin database with id: " + result);
			ID = result;
		}
		else
		{
			RichResultsUtils.ThrowIfImmutable(BuiltIn);
			RichResultsUtils.ThrowIfDeleted(IsDeleted);
			database.Update(sqlCommand, Owner);
		}
		ResultItemType result2 = null;
		ICollection<ResultItemType> resultItemTypes = database.GetResultItemTypes(ID, null, Owner, IncludeHigherLevel: false);
		if (resultItemTypes != null && resultItemTypes.Count == 1)
		{
			result2 = resultItemTypes.ElementAt(0);
		}
		return result2;
	}

	internal bool DropFromDatabase(ResultItemTypeDatabase database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		RichResultsUtils.ThrowIfImmutable(BuiltIn);
		RichResultsUtils.ThrowIfDeleted(IsDeleted);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		RichResultsUtils.PopulateCommandParameters(sqlCommand, Members.DeleteList, this);
		Owner.AddToCommand(sqlCommand);
		database.Delete(sqlCommand, Owner);
		IsDeleted = true;
		return IsDeleted;
	}

	private void Validate(bool isNew)
	{
		if (isNew && ID > 0)
		{
			throw new InvalidOperationException();
		}
		if (!isNew && ID <= 0)
		{
			throw new InvalidOperationException();
		}
		if (InternalID.Equals(Guid.Empty))
		{
			throw new InvalidOperationException();
		}
		DataVerification.ThrowIfInvalidString(Name, Members.Name.Name, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, MaxCharactersInName);
		if (Rules == null)
		{
			throw new InvalidOperationException();
		}
		if (!Rules.Validate())
		{
			throw new InvalidOperationException();
		}
		DataVerification.ThrowIfInvalidString(DisplayTemplateUrl, Members.DisplayTemplateUrl.Name, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty, 0);
	}

	private void Initialize(SearchObjectOwner owner)
	{
		Owner = owner;
		BuiltIn = false;
		IsDeleted = false;
		InternalID = Guid.NewGuid();
		OptimizeForFrequentUse = false;
	}
}
