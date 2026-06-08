using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[ClientCallableType(Name = "SearchObjectOwner", ServerTypeId = "{E6834C69-54C1-4BFC-9805-4B88406C28BB}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DataContract]
public sealed class SearchObjectOwner : IEquatable<SearchObjectOwner>
{
	internal static class Members
	{
		public static readonly List<MemberDescription<SearchObjectOwner>> List = new List<MemberDescription<SearchObjectOwner>>
		{
			new MemberDescription<SearchObjectOwner>("SiteId", SqlDbType.UniqueIdentifier, nullable: false, (SearchObjectOwner owner) => owner.SPWebId, delegate(SearchObjectOwner owner, object value)
			{
				owner.SPWebId = (Guid)value;
			}),
			new MemberDescription<SearchObjectOwner>("SiteCollectionId", SqlDbType.UniqueIdentifier, nullable: false, (SearchObjectOwner owner) => owner.SPSiteId, delegate(SearchObjectOwner owner, object value)
			{
				owner.SPSiteId = (Guid)value;
			}),
			new MemberDescription<SearchObjectOwner>("TenantId", SqlDbType.UniqueIdentifier, nullable: false, (SearchObjectOwner owner) => owner.SPSiteSubscriptionId, delegate(SearchObjectOwner owner, object value)
			{
				owner.SPSiteSubscriptionId = (Guid)value;
			}),
			new MemberDescription<SearchObjectOwner>("FarmId", SqlDbType.UniqueIdentifier, nullable: false, (SearchObjectOwner owner) => owner.SPFarmId, delegate(SearchObjectOwner owner, object value)
			{
				owner.SPFarmId = (Guid)value;
			}),
			new MemberDescription<SearchObjectOwner>("DisableInheritance", SqlDbType.Bit, nullable: false, (SearchObjectOwner owner) => owner.DisableInheritance, delegate(SearchObjectOwner owner, object value)
			{
				owner.DisableInheritance = (bool)value;
			})
		};

		public static readonly MemberDescription<SearchObjectOwner> SPWebId = List[0];

		public static readonly MemberDescription<SearchObjectOwner> SPSiteId = List[1];

		public static readonly MemberDescription<SearchObjectOwner> SPSiteSubscriptionId = List[2];

		public static readonly MemberDescription<SearchObjectOwner> SPFarmId = List[3];

		public static readonly MemberDescription<SearchObjectOwner> DisableInheritance = List[4];
	}

	internal const string MockWebOwnerGuid = "10000000-0000-0000-0000-0000000FF1CE";

	internal const string MockSiteOwnerGuid = "20000000-0000-0000-0000-0000000FF1CE";

	internal const string MockSiteSubscriptionOwnerGuid = "30000000-0000-0000-0000-0000000FF1CE";

	internal const string MockFarmOwnerGuid = "40000000-0000-0000-0000-0000000FF1CE";

	internal const string OOBOwnerGuid = "487477CC-E580-40B1-A057-0FE89DF972B8";

	private static SearchObjectOwner _EmptyOwner = new SearchObjectOwner
	{
		SPWebId = Guid.Empty
	};

	internal static readonly Guid LocalSPFarmId = Guid.Parse("{BAA1B08F-CBCA-4AF8-95FE-67BA9526F9B6}");

	internal static readonly Guid DefaultTenantId = new Guid("0C37852B-34D0-418E-91C6-2AC25AF4BE5B");

	private Guid guid;

	[DataMember]
	public Guid SPWebId { get; private set; }

	[DataMember]
	public Guid SPSiteId { get; private set; }

	[DataMember]
	public Guid SPSiteSubscriptionId { get; private set; }

	[DataMember]
	public Guid SPFarmId { get; private set; }

	[DataMember]
	internal bool DisableInheritance { get; private set; }

	public SearchObjectLevel Level
	{
		get
		{
			if (SPWebId != Guid.Empty)
			{
				return SearchObjectLevel.SPWeb;
			}
			if (SPSiteId != Guid.Empty)
			{
				return SearchObjectLevel.SPSite;
			}
			if (SPSiteSubscriptionId != Guid.Empty)
			{
				return SearchObjectLevel.SPSiteSubscription;
			}
			return SearchObjectLevel.Ssa;
		}
	}

	public static SearchObjectOwner EmptyOwner => _EmptyOwner;

	internal SPContext Context { get; private set; }

	[DataMember]
	internal Guid DatabaseId { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public SearchObjectOwner(SearchObjectLevel lowestCurrentLevelToUse)
	{
		Initialize(SPContext.Current, lowestCurrentLevelToUse);
	}

	public SearchObjectOwner(SearchObjectLevel lowestLevelToUse, SPWeb contextWeb)
	{
		if (contextWeb == null)
		{
			throw new ArgumentNullException("contextWeb");
		}
		SPContext context = SPContext.GetContext(contextWeb);
		Initialize(context, lowestLevelToUse);
	}

	internal SearchObjectOwner(Guid webId, Guid siteId, Guid siteSubscriptionId, Guid farmId)
	{
		SPWebId = webId;
		SPSiteId = siteId;
		SPSiteSubscriptionId = siteSubscriptionId;
		SPFarmId = farmId;
		if (SPSiteSubscriptionId == Guid.Empty && SPFarmId != Guid.Empty)
		{
			SPSiteSubscriptionId = DefaultTenantId;
		}
		else if (SPSiteSubscriptionId == DefaultTenantId && SPFarmId == Guid.Empty)
		{
			SPSiteSubscriptionId = Guid.Empty;
		}
	}

	internal SearchObjectOwner(IDataReader reader)
	{
		SPWebId = (reader.IsDBNull(reader.GetOrdinal(Members.SPWebId.Name)) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal(Members.SPWebId.Name)));
		SPSiteId = (reader.IsDBNull(reader.GetOrdinal(Members.SPSiteId.Name)) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal(Members.SPSiteId.Name)));
		SPSiteSubscriptionId = (reader.IsDBNull(reader.GetOrdinal(Members.SPSiteSubscriptionId.Name)) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal(Members.SPSiteSubscriptionId.Name)));
		SPFarmId = (reader.IsDBNull(reader.GetOrdinal(Members.SPFarmId.Name)) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal(Members.SPFarmId.Name)));
		DisableInheritance = !reader.IsDBNull(reader.GetOrdinal(Members.DisableInheritance.Name)) && reader.GetBoolean(reader.GetOrdinal(Members.DisableInheritance.Name));
		if (SPSiteSubscriptionId == Guid.Empty && SPFarmId != Guid.Empty)
		{
			SPSiteSubscriptionId = DefaultTenantId;
		}
		else if (SPSiteSubscriptionId == DefaultTenantId && SPFarmId == Guid.Empty)
		{
			SPSiteSubscriptionId = Guid.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Level switch
		{
			SearchObjectLevel.Ssa => "SSA", 
			SearchObjectLevel.SPWeb => "SPWeb {" + SPWebId.ToString() + "}", 
			SearchObjectLevel.SPSite => "SPSite {" + SPSiteId.ToString() + "}", 
			SearchObjectLevel.SPSiteSubscription => "SPSiteSubscription {" + SPSiteSubscriptionId.ToString() + "}", 
			_ => string.Empty, 
		};
	}

	public bool Equals(SearchObjectOwner other)
	{
		if (other == null)
		{
			return false;
		}
		if (SPWebId == other.SPWebId && SPSiteId == other.SPSiteId && SPSiteSubscriptionId == other.SPSiteSubscriptionId)
		{
			return SPFarmId == other.SPFarmId;
		}
		return false;
	}

	public override bool Equals(object other)
	{
		return Equals(other as SearchObjectOwner);
	}

	public override int GetHashCode()
	{
		return SPWebId.GetHashCode() ^ SPSiteId.GetHashCode() ^ SPSiteSubscriptionId.GetHashCode() ^ SPFarmId.GetHashCode();
	}

	internal void GetContextFrom(SearchObjectOwner other)
	{
		if (other.Context == null)
		{
			ULS.SendTraceTag(2389889u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchObjectAccessOwner.GetContextFrom - Cannot apply a context from an owner. The value is NULL. This: {0}, other: {1}", ToString(), other.ToString());
			return;
		}
		if (!ValidateContextWeb(other.Context) || !ValidateContextSite(other.Context) || !ValidateContextSiteSubscription(other.Context) || !ValidateContextFarm(other.Context))
		{
			ULS.SendTraceTag(632711u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchObjectAccessOwner.GetContextFrom - Tried to apply a context from an incompatible owner! This implies that when we tried to fetch a SearchObject for an owner the returned object belonged to another owner instead. That is a bug!This: {0}, other: {1}", ToString(), other.ToString());
			throw new InvalidOperationException();
		}
		Context = other.Context;
	}

	private bool ValidateContextWeb(SPContext context)
	{
		if (SPWebId == Guid.Empty)
		{
			return true;
		}
		if (context == null || context.Web == null)
		{
			return false;
		}
		return context.Web.ID == SPWebId;
	}

	private bool ValidateContextSite(SPContext context)
	{
		if (SPSiteId == Guid.Empty)
		{
			return true;
		}
		if (context == null || context.Site == null)
		{
			return false;
		}
		return context.Site.ID == SPSiteId;
	}

	private bool ValidateContextSiteSubscription(SPContext context)
	{
		if (SPSiteSubscriptionId == DefaultTenantId || SPSiteSubscriptionId == Guid.Empty)
		{
			return true;
		}
		if (context == null || context.Web == null || context.SiteSubscription == null)
		{
			return false;
		}
		return SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscription.Id) == SPSiteSubscriptionId;
	}

	private bool ValidateContextFarm(SPContext context)
	{
		if (SPFarmId == Guid.Empty)
		{
			return true;
		}
		return LocalSPFarmId == SPFarmId;
	}

	internal SearchObjectOwner GetParentScope()
	{
		return Level switch
		{
			SearchObjectLevel.SPWeb => new SearchObjectOwner(Guid.Empty, SPSiteId, SPSiteSubscriptionId, SPFarmId), 
			SearchObjectLevel.SPSite => new SearchObjectOwner(Guid.Empty, Guid.Empty, SPSiteSubscriptionId, SPFarmId), 
			_ => this, 
		};
	}

	private SearchObjectOwner()
	{
	}

	public SearchObjectOwner(Guid webId, Guid siteId, Guid siteSubscriptionId, Guid farmId, Guid guid)
		: this(webId, siteId, siteSubscriptionId, farmId)
	{
		this.guid = guid;
	}

	private void Initialize(SPContext context, SearchObjectLevel lowestCurrentLevelToUse)
	{
		if (lowestCurrentLevelToUse <= SearchObjectLevel.SPWeb)
		{
			if (context == null || context.Web == null)
			{
				throw new InvalidOperationException("A SearchObjectOwner with a default SPWeb owner cannot be created without a valid SPWeb in the SPContext.");
			}
			SPWebId = context.Web.ID;
		}
		if (lowestCurrentLevelToUse <= SearchObjectLevel.SPSite)
		{
			if (context == null || context.Site == null)
			{
				throw new InvalidOperationException("A SearchObjectOwner with a default SPSite owner cannot be created without a valid SPSite in the SPContext.");
			}
			SPSiteId = context.Site.ID;
		}
		if (lowestCurrentLevelToUse == SearchObjectLevel.SPSiteSubscription && (context == null || context.SiteSubscription == null))
		{
			throw new InvalidOperationException("A SearchObjectOwner with a default SPSiteSubscription owner cannot be created without a valid SPSiteSubscription in the SPContext.");
		}
		if (lowestCurrentLevelToUse <= SearchObjectLevel.SPSiteSubscription && context.SiteSubscription != null)
		{
			SPSiteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscription.Id);
		}
		if (lowestCurrentLevelToUse < SearchObjectLevel.Ssa)
		{
			if (LocalSPFarmId == Guid.Empty)
			{
				throw new InvalidOperationException("A SearchObjectOwner with a non-SSA owner cannot be created at this time. Contact your Search Administrator.");
			}
			SPFarmId = LocalSPFarmId;
		}
		if (SPSiteSubscriptionId == Guid.Empty && SPFarmId != Guid.Empty)
		{
			SPSiteSubscriptionId = DefaultTenantId;
		}
		Context = context;
	}

	internal static SearchObjectOwner CreateMock(SearchObjectLevel level)
	{
		SearchObjectOwner searchObjectOwner = new SearchObjectOwner();
		if (level <= SearchObjectLevel.SPWeb)
		{
			searchObjectOwner.SPWebId = new Guid("10000000-0000-0000-0000-0000000FF1CE");
		}
		if (level <= SearchObjectLevel.SPSite)
		{
			searchObjectOwner.SPSiteId = new Guid("20000000-0000-0000-0000-0000000FF1CE");
		}
		if (level <= SearchObjectLevel.SPSiteSubscription)
		{
			searchObjectOwner.SPSiteSubscriptionId = new Guid("30000000-0000-0000-0000-0000000FF1CE");
		}
		if (level <= SearchObjectLevel.Ssa)
		{
			searchObjectOwner.SPFarmId = new Guid("40000000-0000-0000-0000-0000000FF1CE");
		}
		return searchObjectOwner;
	}

	internal void AddToCommand(SqlCommand command)
	{
		command.Parameters.Add(Members.SPWebId.Name, SqlDbType.UniqueIdentifier).Value = ((SPWebId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SPWebId));
		command.Parameters.Add(Members.SPSiteId.Name, SqlDbType.UniqueIdentifier).Value = ((SPSiteId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SPSiteId));
		command.Parameters.Add(Members.SPSiteSubscriptionId.Name, SqlDbType.UniqueIdentifier).Value = ((SPSiteSubscriptionId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SPSiteSubscriptionId));
		command.Parameters.Add(Members.SPFarmId.Name, SqlDbType.UniqueIdentifier).Value = ((SPFarmId == Guid.Empty) ? SqlGuid.Null : ((SqlGuid)SPFarmId));
	}

	private static Guid GetLocalSPFarmId()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		CodeToRunElevated val = null;
		Guid localFarmId = Guid.Empty;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPFarm local = SPFarm.Local;
					if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
					{
						localFarmId = ((SPPersistedObject)local).Id;
					}
					else
					{
						ULS.SendTraceTag(632712u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchObjectOwner::GetLocalSPFarmId - SPFarm.Local returned null!");
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(632713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SearchObjectOwner::GetLocalSPFarmId - Can't get a reference to the Local farm. Exception: {0}", ex.ToString());
		}
		return localFarmId;
	}
}
