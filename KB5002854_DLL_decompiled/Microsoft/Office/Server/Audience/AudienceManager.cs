using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Audience;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceManager : IRuntimeFilter2, IRuntimeFilter
{
	public static readonly Guid GUID_AllPortalUser;

	internal bool AccountNameLookupDisabled
	{
		set
		{
		}
	}

	public ArrayList AudienceLeftContentList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ArrayList AudienceOperatorList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal AudienceSiteCollection AudienceSites
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public AudienceCollection Audiences
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use SPServiceContext instead.")]
	public ServerContext CurrentServerContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("SiteGuid property is obsolete")]
	public Guid SiteGuid
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("SiteURL property is obsolete")]
	public string SiteURL
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UserProfileApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Hashtable GetAudienceOperatorHashList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Hashtable GetAudienceLeftContentHashList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal AudienceLeftContent CheckPropertyVal(AudienceLeftContent LeftContentItem, string PropertyName, ref string PropertyValue, bool bReload, bool bCheckAccountFormat)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ConvertPropertyVal(AudienceLeftContent LeftContentItem, string PropertyName, CultureInfo CultureSource, CultureInfo CultureDestination, ref string PropertyValue)
	{
	}

	[Obsolete("ServerContext parameter is obsolete, use SPServiceContext instead.")]
	public AudienceManager(ServerContext serverContext)
	{
	}

	public AudienceManager(SPServiceContext serviceContext)
	{
	}

	public AudienceManager()
	{
	}

	internal AudienceManager(Microsoft.Office.Server.Administration.UserProfileApplication userProfileServiceApplication, Guid partitionID)
	{
	}

	internal AudienceManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	public ArrayList GetAudienceOperator(string LeftContent)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList GetUserAudienceIDs(bool needAudienceName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList GetUserAudienceIDs(string accountName, bool needAudienceName, SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal ArrayList GetUserAudienceIDs(string accountName, SPWeb web, bool loadAudiences, bool loadSharePointGroups, bool loadMemberships)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static int GetAudienceIDsFromText(string audienceTextRepresentation, out string[] globalAudienceIDs, out string[] dlDistinguishedNames, out string[] sharePointGroupNames)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static string GetAudienceIDsAsText(string[] globalAudienceIDs, string[] dlDistinguishedNames, string[] sharePointGroupIDs)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsMemberOfAudience(string AccountNameOrg, Guid AudienceGuid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsMemberOfAudience(string AccountNameOrg, string AudienceName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[Obsolete("Use GetAudience(string AudienceNameOrg) to retrieve Audience.AudienceID instead")]
	public ArrayList GetAudienceIDs(ArrayList AudienceNameList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList GetAudienceNames(ArrayList AudienceIDList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Audience GetAudience(string AudienceNameOrg)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Audience GetAudience(Guid AudienceID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int SearchFromGC(string strFilter, string[] rgstrProp, int nTimeout, bool fSortResult, string strSortProp, out ArrayList rgResults)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int SearchFromGC(string strFilter, string[] rgstrProp, int nTimeout, int nSizeLimit, bool fSortResult, string strSortProp, out ArrayList rgResults)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	internal static int _SearchFromGC(string strFilter, string[] rgstrProp, int nTimeout, int nSizeLimit, bool fSortResult, string strSortProp, out ArrayList rgResults)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Audience[] Search(string searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Audience[] Search(string[] searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Audience[] Resolve(string searchPattern)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool IsCurrentUserInAudienceOf(string audienceTextRepresentation, bool showUntargetedAudience)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool IsCurrentUserInAudienceOf(AudienceLoader audienceLoader, string audienceTextRepresentation, bool showUntargetedAudience)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool CheckRuntimeRender(string isIncludedFilter)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public string ValidateIsIncludedFilter(string PersistedString)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList InitializeStrings(CultureInfo ci)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsFilterActive()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public IToolPaneControl GetToolPaneControl()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
