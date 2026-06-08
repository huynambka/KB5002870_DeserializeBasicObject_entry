using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server;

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
		AccessDataServer,
		AccessDataSourceControl,
		AccessFull,
		Access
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

	public static readonly string AccessDataServer = BrandStringDictionary[StringId.AccessDataServer];

	public static readonly string AccessDataSourceControl = BrandStringDictionary[StringId.AccessDataSourceControl];

	public static readonly string AccessFull = BrandStringDictionary[StringId.AccessFull];

	public static readonly string Access = BrandStringDictionary[StringId.Access];

	private static Dictionary<StringId, string> s_brandStringDictionary;

	internal static BrandStrings Singleton => s_singleton;

	private static Dictionary<StringId, string> BrandStringDictionary
	{
		get
		{
			if (s_brandStringDictionary == null)
			{
				Dictionary<StringId, string> dictionary = new Dictionary<StringId, string>();
				dictionary.Add(StringId.OfficeServer, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServer, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.OfficeServerFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServerFull, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.OfficeServerSharedServicesDatabase, StringManager.GetString(StringManager.StringId.BrandString_Moss_OfficeServerSharedServicesDatabase, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.Copyright, StringManager.GetString(StringManager.StringId.BrandString_Moss_Copyright, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.Wss, StringManager.GetString(StringManager.StringId.BrandString_Moss_Wss, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.WssFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_WssFull, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.AccessServices, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessServices, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.AccessDataServer, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessDataServer, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.AccessDataSourceControl, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessDataSourceControl, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.AccessFull, StringManager.GetString(StringManager.StringId.BrandString_Moss_AccessFull, false, StringManager.EncodingType.NoEncoding));
				dictionary.Add(StringId.Access, StringManager.GetString(StringManager.StringId.BrandString_Moss_Access, false, StringManager.EncodingType.NoEncoding));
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
		return format switch
		{
			"OfficeServer" => OfficeServer, 
			"OfficeServerFull" => OfficeServerFull, 
			"OfficeServerSharedServicesDatabase" => OfficeServerSharedServicesDatabase, 
			"Copyright" => Copyright, 
			"Wss" => Wss, 
			"WssFull" => WssFull, 
			"AccessServices" => AccessServices, 
			"AccessDataServer" => AccessDataServer, 
			"AccessDataSourceControl" => AccessDataSourceControl, 
			"AccessFull" => AccessFull, 
			"Access" => Access, 
			_ => string.Empty, 
		};
	}
}
