using System;

namespace Microsoft.SharePoint.Portal.Search;

internal class Defaults
{
	public const int SizeQueryMultiplier = 9;

	public static int MaxHits;

	public static int MaxRowsLimit;

	public static int AggressiveTHold;

	public static float AggressiveFactor;

	public static string SecurityURI;

	public static string DocIdColumn;

	public static string URIColumn;

	public static string ValueColumn;

	public static string LastModifiedURI;

	public static string HrefURI;

	public static string TitleURI;

	public static string ContentClassURI;

	public static string DisplayNameURI;

	public static string EntityPropURI;

	public static string EntityPropValue;

	public static string EntityIdColumn;

	public static string SiteNameURI;

	public static string ParentNameURI;

	public static string CategoryNavigationURLURI;

	public static string DSStringPrefix;

	public static string Property_Maximum_Rows;

	public static string Property_Defer_Catalog_Verification;

	public static string Property_Always_Use_Content_Index;

	public static string Property_Catalog_List_ID;

	public static int MaxCatUpdateRetry;

	public static int MaxRoundTrips;

	public static int QueryTimeOutSec;

	public static int MaxMachineRetrySec;

	public static int MachineRetrySec;

	public static int UpdateMachineListSec;

	public static string RegKey_SPS_QueryProvider;

	public static string RegValue_QueryTimeOut;

	public static string RegValue_MaxMachineRetry;

	public static string RegValue_MachineRetry;

	public static string RegValue_UpdateMachineListSec;

	public static int MultiplierWindow;

	public static readonly float[] QueryMultipliers;

	public static readonly float IncMultiplierThreshold;

	public static readonly float DcrMultiplierThreshold;

	public static readonly TimeSpan tsQueryTimeOut;

	public static readonly TimeSpan tsMaxMachineRetry;

	public static readonly TimeSpan tsMachineRetry;

	public static readonly TimeSpan tsUpdateMachineList;

	static Defaults()
	{
		MaxHits = 50;
		MaxRowsLimit = 1000;
		AggressiveTHold = 3;
		AggressiveFactor = 1.5f;
		SecurityURI = "urn:schemas.microsoft.com:fulltextqueryinfo:sdid";
		DocIdColumn = "docid";
		URIColumn = "uri";
		ValueColumn = "value";
		LastModifiedURI = "DAV:getlastmodified";
		HrefURI = "DAV:href";
		TitleURI = "urn:schemas-microsoft-com:office:office#Title";
		ContentClassURI = "DAV:contentclass";
		DisplayNameURI = "DAV:displayname";
		EntityPropURI = "EntityPropURI";
		EntityPropValue = "Text";
		EntityIdColumn = "EntityId";
		SiteNameURI = "urn:schemas.microsoft.com:fulltextqueryinfo:sitename";
		ParentNameURI = "DAV:ParentName";
		CategoryNavigationURLURI = "urn:schemas-microsoft-com:sharepoint:portal:area:CategoryUrlNavigation";
		DSStringPrefix = "provider=SPSSearch.CollatorDSO.1;EXTENDED PROPERTIES=";
		Property_Maximum_Rows = "Maximum Rows";
		Property_Defer_Catalog_Verification = "Defer catalog verification";
		Property_Always_Use_Content_Index = "Always use content index";
		Property_Catalog_List_ID = "Catalog List ID";
		MaxCatUpdateRetry = 2;
		MaxRoundTrips = 20;
		QueryTimeOutSec = 90;
		MaxMachineRetrySec = 300;
		MachineRetrySec = 30;
		UpdateMachineListSec = 300;
		RegKey_SPS_QueryProvider = "SOFTWARE\\Microsoft\\Office Server\\16.0\\QueryProvider";
		RegValue_QueryTimeOut = "QueryTimeOutSec";
		RegValue_MaxMachineRetry = "MaxMachineRetrySec";
		RegValue_MachineRetry = "MachineRetrySec";
		RegValue_UpdateMachineListSec = "UpdateMachineListSec";
		MultiplierWindow = 100;
		QueryMultipliers = new float[9] { 1.1f, 1.25f, 1.5f, 1.75f, 2f, 2.25f, 2.5f, 2.75f, 3f };
		IncMultiplierThreshold = (float)MultiplierWindow * 0.2f;
		DcrMultiplierThreshold = (float)MultiplierWindow * 0.01f;
	}

	internal static bool FAILED(long lhr)
	{
		return lhr < 0;
	}
}
