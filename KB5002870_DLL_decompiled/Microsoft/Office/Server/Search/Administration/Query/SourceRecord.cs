using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration.Query;

[DataContract(Name = "Source")]
public class SourceRecord : ISource
{
	internal static class Members
	{
		public static readonly List<MemberDescription<SourceRecord>> List = new List<MemberDescription<SourceRecord>>
		{
			new MemberDescription<SourceRecord>("Id", SqlDbType.UniqueIdentifier, nullable: false, (SourceRecord source) => source.Id, null),
			new MemberDescription<SourceRecord>("Active", SqlDbType.Bit, nullable: false, (SourceRecord source) => source.Active, null),
			new MemberDescription<SourceRecord>("AuthInfoType", SqlDbType.TinyInt, nullable: false, AuthInfoTypeGetter, null),
			new MemberDescription<SourceRecord>("AuthInfoData", SqlDbType.NVarChar, nullable: true, AuthInfoDataGetter, null),
			new MemberDescription<SourceRecord>("BuiltIn", SqlDbType.Bit, nullable: false, (SourceRecord source) => source.BuiltIn, null),
			new MemberDescription<SourceRecord>("ConnectionUrlTemplate", SqlDbType.NVarChar, nullable: true, (SourceRecord source) => source.ConnectionUrlTemplate, null),
			new MemberDescription<SourceRecord>("CreatedDate", SqlDbType.DateTime, nullable: false, (SourceRecord source) => source.CreatedDate, null),
			new MemberDescription<SourceRecord>("Description", SqlDbType.NVarChar, nullable: true, (SourceRecord source) => source.Description, null)
			{
				MaxLength = 1024
			},
			new MemberDescription<SourceRecord>("LastModifiedDate", SqlDbType.DateTime, nullable: false, (SourceRecord source) => source.LastModifiedDate, null),
			new MemberDescription<SourceRecord>("Name", SqlDbType.NVarChar, nullable: false, (SourceRecord source) => source.Name, null)
			{
				MaxLength = 64
			},
			new MemberDescription<SourceRecord>("ProviderId", SqlDbType.UniqueIdentifier, nullable: false, (SourceRecord source) => source.ProviderId, null),
			new MemberDescription<SourceRecord>("ConnectionTimeout", SqlDbType.Int, nullable: false, (SourceRecord source) => source.ConnectionTimeout, null),
			new MemberDescription<SourceRecord>("MaximumResponseLength", SqlDbType.Int, nullable: false, (SourceRecord source) => source.MaximumResponseLength, null),
			new MemberDescription<SourceRecord>("IndexOffset", SqlDbType.Int, nullable: false, (SourceRecord source) => source.IndexOffset, null)
		};

		public static readonly MemberDescription<SourceRecord> Id = List[0];

		public static readonly MemberDescription<SourceRecord> Active = List[1];

		public static readonly MemberDescription<SourceRecord> AuthInfoType = List[2];

		public static readonly MemberDescription<SourceRecord> AuthInfoData = List[3];

		public static readonly MemberDescription<SourceRecord> BuiltIn = List[4];

		public static readonly MemberDescription<SourceRecord> ConnectionUrlTemplate = List[5];

		public static readonly MemberDescription<SourceRecord> CreatedDate = List[6];

		public static readonly MemberDescription<SourceRecord> Description = List[7];

		public static readonly MemberDescription<SourceRecord> LastModifiedDate = List[8];

		public static readonly MemberDescription<SourceRecord> Name = List[9];

		public static readonly MemberDescription<SourceRecord> ProviderId = List[10];

		public static readonly MemberDescription<SourceRecord> ConnectionTimeout = List[11];

		public static readonly MemberDescription<SourceRecord> MaximumResponseLength = List[12];

		public static readonly MemberDescription<SourceRecord> IndexOffset = List[13];

		public static readonly MemberDescription<SourceRecord> QueryTransform = new MemberDescription<SourceRecord>("QueryTransforms", SqlDbType.Structured, nullable: false, (SourceRecord source) => source.QueryTransform, null);

		public static readonly MemberDescription<SourceRecord> QueryPropertyExpressions = new MemberDescription<SourceRecord>("QueryPropertyExpressions", SqlDbType.Structured, nullable: false, (SourceRecord source) => source.QueryTransform.QueryPropertyExpressions, null);

		public static readonly MemberDescription<SourceRecord> HasPermissionToReadAuthInfo = new MemberDescription<SourceRecord>("HasPermissionToReadAuthInfoData", SqlDbType.Bit, nullable: false, (SourceRecord source) => source.HasPermissionToReadAuthInfo, null);
	}

	private Guid _Id = Guid.Empty;

	private bool _Active = true;

	private bool _HasPermissionToReadAuthInfo = true;

	private AuthenticationInformation _AuthInfo = new AuthenticationInformation(FederationAuthType.Anonymous);

	private bool _BuiltIn;

	private int _ConnectionTimeout = Source.DefaultConnectionTimeout;

	private string _ConnectionUrlTemplate;

	private DateTime _CreatedDate = DateTime.MinValue;

	private string _Description;

	private int _IndexOffset = Source.DefaultIndexOffset;

	private DateTime _LastModifiedDate = DateTime.MinValue;

	private int _MaximumResponseLength = Source.DefaultResponseLength;

	private string _Name;

	private SearchObjectOwner _Owner = SearchObjectOwner.EmptyOwner;

	private Guid _ProviderId = Guid.Empty;

	private QueryTransform _QueryTransform;

	[DataMember]
	public Guid Id
	{
		get
		{
			return _Id;
		}
		set
		{
			_Id = value;
		}
	}

	[DataMember]
	public bool Active
	{
		get
		{
			return _Active;
		}
		set
		{
			_Active = value;
		}
	}

	[DataMember]
	public bool HasPermissionToReadAuthInfo
	{
		get
		{
			return _HasPermissionToReadAuthInfo;
		}
		set
		{
			_HasPermissionToReadAuthInfo = value;
		}
	}

	[DataMember]
	public AuthenticationInformation AuthInfo
	{
		get
		{
			return _AuthInfo;
		}
		set
		{
			_AuthInfo = value;
		}
	}

	[DataMember]
	public bool BuiltIn
	{
		get
		{
			return _BuiltIn;
		}
		set
		{
			_BuiltIn = value;
		}
	}

	[DataMember]
	public int ConnectionTimeout
	{
		get
		{
			return _ConnectionTimeout;
		}
		set
		{
			_ConnectionTimeout = value;
		}
	}

	[DataMember]
	public string ConnectionUrlTemplate
	{
		get
		{
			return _ConnectionUrlTemplate;
		}
		set
		{
			_ConnectionUrlTemplate = value;
		}
	}

	[DataMember]
	public DateTime CreatedDate
	{
		get
		{
			return _CreatedDate;
		}
		set
		{
			_CreatedDate = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
		}
	}

	[DataMember]
	public int IndexOffset
	{
		get
		{
			return _IndexOffset;
		}
		set
		{
			_IndexOffset = value;
		}
	}

	[DataMember]
	public DateTime LastModifiedDate
	{
		get
		{
			return _LastModifiedDate;
		}
		set
		{
			_LastModifiedDate = value;
		}
	}

	[DataMember]
	public int MaximumResponseLength
	{
		get
		{
			return _MaximumResponseLength;
		}
		set
		{
			_MaximumResponseLength = value;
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
	public SearchObjectOwner Owner
	{
		get
		{
			return _Owner;
		}
		set
		{
			_Owner = value;
		}
	}

	[DataMember]
	public Guid ProviderId
	{
		get
		{
			return _ProviderId;
		}
		set
		{
			_ProviderId = value;
		}
	}

	[DataMember]
	public QueryTransform QueryTransform
	{
		get
		{
			return _QueryTransform;
		}
		internal set
		{
			_QueryTransform = value;
		}
	}

	internal SourceRecord()
	{
	}

	internal SourceRecord(IDataReader reader, SearchServiceApplication searchApp)
	{
		SetDefaultsFromDataReader(reader, searchApp);
	}

	internal void SetDefaultsFromDataReader(IDataReader reader, SearchServiceApplication searchApp)
	{
		Id = Members.Id.Read<Guid>(reader);
		Active = Members.Active.Read<bool>(reader);
		BuiltIn = Members.BuiltIn.Read<bool>(reader);
		ConnectionTimeout = Members.ConnectionTimeout.Read<int>(reader);
		ConnectionUrlTemplate = Members.ConnectionUrlTemplate.Read<string>(reader);
		CreatedDate = Members.CreatedDate.Read<DateTime>(reader);
		Description = Members.Description.Read<string>(reader);
		IndexOffset = Members.IndexOffset.Read<int>(reader);
		LastModifiedDate = Members.LastModifiedDate.Read<DateTime>(reader);
		MaximumResponseLength = Members.MaximumResponseLength.Read<int>(reader);
		Name = Members.Name.Read<string>(reader);
		ProviderId = Members.ProviderId.Read<Guid>(reader);
		try
		{
			HasPermissionToReadAuthInfo = Members.HasPermissionToReadAuthInfo.Read<bool>(reader);
		}
		catch
		{
			HasPermissionToReadAuthInfo = true;
		}
		if (HasPermissionToReadAuthInfo)
		{
			byte type = Members.AuthInfoType.Read<byte>(reader);
			string serializedXml = Members.AuthInfoData.Read<string>(reader);
			AuthInfo = new AuthenticationInformation((FederationAuthType)type);
			AuthInfo.Data = AuthenticationData.DeserializeFromSql(serializedXml, searchApp);
			AuthInfo.SearchApplication = searchApp;
		}
		else
		{
			AuthInfo = null;
		}
		Owner = new SearchObjectOwner(reader);
	}

	internal void ThrowIfNotPermittedToAccessAuthInfo()
	{
		if (!HasPermissionToReadAuthInfo)
		{
			throw new InvalidOperationException($"Current owner [{Owner}] does not have permission to access AuthInfo. Must check HasPermissionToReadAuthData before accessing AuthInfo.");
		}
	}

	private static object AuthInfoTypeGetter(SourceRecord source)
	{
		return (byte)(source.AuthInfo?.AuthenticationType ?? FederationAuthType.Anonymous);
	}

	private static string AuthInfoDataGetter(SourceRecord source)
	{
		return source.AuthInfo?.GetSerializedData();
	}
}
