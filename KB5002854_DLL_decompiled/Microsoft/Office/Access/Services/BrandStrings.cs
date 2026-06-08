using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services;

internal class BrandStrings : IFormattable
{
	private enum StringId
	{
		OfficeServer,
		OfficeServerFull,
		OfficeServerSharedServicesDatabase,
		Copyright,
		Wss,
		WssFull,
		AccessServices,
		AccessDataSourceControl,
		AccessFull,
		Access,
		SQLAzure,
		SQLServer
	}

	private const string NotApplicable = "Not Applicable";

	private const string InstallTypeSettingKey = "InstallType";

	private const string OfficeLiveSettingValue = "OfficeLive";

	private static BrandStrings s_singleton = new BrandStrings();

	public static readonly string OfficeServer = BrandStringDictionary[StringId.OfficeServer];

	public static readonly string OfficeServerFull = BrandStringDictionary[StringId.OfficeServerFull];

	public static readonly string OfficeServerSharedServicesDatabase = BrandStringDictionary[StringId.OfficeServerSharedServicesDatabase];

	public static readonly string Copyright = BrandStringDictionary[StringId.Copyright];

	public static readonly string Wss = BrandStringDictionary[StringId.Wss];

	public static readonly string WssFull = BrandStringDictionary[StringId.WssFull];

	public static readonly string AccessServices = BrandStringDictionary[StringId.AccessServices];

	private static readonly string AccessDataSourceControl = BrandStringDictionary[StringId.AccessDataSourceControl];

	public static readonly string AccessFull = BrandStringDictionary[StringId.AccessFull];

	public static readonly string Access = BrandStringDictionary[StringId.Access];

	public static readonly string SQLAzure = BrandStringDictionary[StringId.SQLAzure];

	public static readonly string SQLServer = BrandStringDictionary[StringId.SQLServer];

	private static Dictionary<StringId, string> s_brandStringDictionary;

	internal static BrandStrings Singleton => s_singleton;

	private static Dictionary<StringId, string> BrandStringDictionary
	{
		get
		{
			if (s_brandStringDictionary == null)
			{
				Dictionary<StringId, string> dictionary = new Dictionary<StringId, string>();
				dictionary.Add(StringId.OfficeServer, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServer));
				dictionary.Add(StringId.OfficeServerFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServerFull));
				dictionary.Add(StringId.OfficeServerSharedServicesDatabase, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServerSharedServicesDatabase));
				dictionary.Add(StringId.Copyright, StringManager.GetString(StringManager.StringId.BrandString_Moss_Copyright));
				dictionary.Add(StringId.Wss, StringManager.GetString(StringManager.StringId.BrandString_Moss_Wss));
				dictionary.Add(StringId.WssFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_WssFull));
				dictionary.Add(StringId.AccessServices, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessServices));
				dictionary.Add(StringId.AccessDataSourceControl, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessDataSourceControl));
				dictionary.Add(StringId.AccessFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessFull));
				dictionary.Add(StringId.Access, StringManager.GetString(StringManager.StringId.BrandString_Moss_Access));
				dictionary.Add(StringId.SQLAzure, StringManager.GetString(StringManager.StringId.BrandString_Moss_SQLAzure));
				dictionary.Add(StringId.SQLServer, StringManager.GetString(StringManager.StringId.BrandString_Moss_SQLServer));
				s_brandStringDictionary = dictionary;
			}
			return s_brandStringDictionary;
		}
	}

	private BrandStrings()
	{
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		switch (format)
		{
		case "OfficeServer":
			return OfficeServer;
		case "OfficeServerFull":
			return OfficeServerFull;
		case "OfficeServerSharedServicesDatabase":
			return OfficeServerSharedServicesDatabase;
		case "Copyright":
			return Copyright;
		case "Wss":
			return Wss;
		case "WssFull":
			return WssFull;
		case "AccessServices":
		case "AccessServices2013":
		case "AccessDataServer":
		case "AccessDataServer2013":
			return AccessServices;
		case "AccessDataSourceControl":
			return AccessDataSourceControl;
		case "AccessFull":
			return AccessFull;
		case "Access":
			return Access;
		case "SQLAzure":
			return SQLAzure;
		case "SQLServer":
			return SQLServer;
		default:
			return string.Empty;
		}
	}
}
