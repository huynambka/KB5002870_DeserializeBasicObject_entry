using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldGeolocation", ServerTypeId = "{D5A367F2-3B74-4984-AB50-9A700883C90B}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldGeolocation : SPField
{
	private const int Srid = 4326;

	private const string MicrosoftSqlServerTypesAssemblyV11 = "Microsoft.SqlServer.Types, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91";

	private const string MicrosoftSqlServerTypesAssemblyV10 = "Microsoft.SqlServer.Types, Version=10.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91";

	private const string SqlGeographyTypeName = "Microsoft.SqlServer.Types.SqlGeography";

	private const string SqlGeographyRead = "Read";

	private const string SqlGeographyWrite = "Write";

	private const string STGeomFromText = "STGeomFromText";

	private const string InstanceOf = "InstanceOf";

	private const string StrSPFieldGeolocationJSLink = "Geolocationfieldtemplate.js";

	private static Assembly s_sqlClrTypesAssembly = null;

	private static Type s_sqlGeographyType = null;

	private Dictionary<string, object> m_fieldSchema;

	private static bool s_sqlClrTypesAssemblyInitialized;

	private static Guid RemoveBlockedLocalesKillSwitch = new Guid("{b250656b-d637-46c2-bcca-45adb31fcad8}");

	private static Guid GeolocationWithWstrKillSwitch = new Guid("5d7dddb0-86c8-4db9-aee8-3fa43e757106");

	internal static Dictionary<string, bool> BlockedLocales = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase)
	{
		{ "es-AR", true },
		{ "hy-AM", true },
		{ "az-AZ", true },
		{ "zh-CN", true },
		{ "zh-HK", true },
		{ "as-IN", true },
		{ "bn-IN", true },
		{ "en-IN", true },
		{ "kok-IN", true },
		{ "mr-IN", true },
		{ "hi-IN", true },
		{ "pa-IN", true },
		{ "gu-IN", true },
		{ "or-IN", true },
		{ "ta-IN", true },
		{ "te-IN", true },
		{ "kn-IN", true },
		{ "ml-IN", true },
		{ "sa-IN", true },
		{ "he-IL", true },
		{ "ko-KR", true },
		{ "zh-MO", true },
		{ "ar-MA", true },
		{ "pa-PK", true },
		{ "sd-PK", true },
		{ "ur-PK", true },
		{ "sr-RS", true },
		{ "es-VE", true }
	};

	public override Type FieldValueType => typeof(SPFieldGeolocationValue);

	public override bool Filterable => false;

	public override bool Sortable => false;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new GeolocationFieldControl();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			return "Geolocationfieldtemplate.js";
		}
		set
		{
			base.JSLink = value;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileGeolocationField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileGeolocationField();

	internal static string GeographyType => "Point";

	public SPFieldGeolocation(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldGeolocation(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldGeolocation(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	internal SPFieldGeolocation(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}

	public override object GetFieldValue(string value)
	{
		object result = null;
		if (string.IsNullOrEmpty(value))
		{
			return result;
		}
		return GetValidatedGeolocationValue(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		return GetValidatedString(value);
	}

	public override string GetValidatedString(object value)
	{
		if (value != null)
		{
			value = GetValidatedGeolocationValue(value);
		}
		if (value == null)
		{
			return string.Empty;
		}
		return value.ToString();
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return null;
		}
		object obj = ((mode == SPControlMode.New) ? DefaultValueTyped : item[base.InternalName]);
		if (obj is SPFieldGeolocationValue sPFieldGeolocationValue)
		{
			obj = sPFieldGeolocationValue.ToString();
		}
		return obj;
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["BingMapsKey"] = GetBingMapsKey(base.Fields.Web);
			m_fieldSchema["IsBingMapBlockedInCurrentRegion"] = IsBingMapBlockedInCurrentRegion();
		}
		return m_fieldSchema;
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		CheckRequiredValue(value);
		if (!IsSqlClrTypesAssemblyInstalled())
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			SPFieldGeolocationValue validatedGeolocationValue = GetValidatedGeolocationValue(value);
			value = validatedGeolocationValue.ToString();
		}
		return value;
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	private SPFieldGeolocationValue GetValidatedGeolocationValue(object value)
	{
		if (value == null)
		{
			return null;
		}
		if (!IsSqlClrTypesAssemblyInstalled())
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
		}
		SPFieldGeolocationValue sPFieldGeolocationValue = null;
		string text = value as string;
		if (text != null)
		{
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			sPFieldGeolocationValue = new SPFieldGeolocationValue(text);
		}
		else
		{
			sPFieldGeolocationValue = value as SPFieldGeolocationValue;
			if (sPFieldGeolocationValue == null)
			{
				throw new ArgumentNullException("value");
			}
			text = sPFieldGeolocationValue.ToString();
		}
		object geography = null;
		if (!TryCreateSqlGeographyFromWellKnownText(text, GeographyType, out geography))
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt"));
		}
		return sPFieldGeolocationValue;
	}

	internal static bool ValidateGeographyType(object geography, string type)
	{
		bool result = false;
		Type sqlGeographyType = GetSqlGeographyType();
		if (geography != null && sqlGeographyType != null)
		{
			SqlBoolean sqlBoolean = SqlBoolean.Null;
			try
			{
				sqlBoolean = (SqlBoolean)sqlGeographyType.InvokeMember("InstanceOf", BindingFlags.InvokeMethod, null, geography, new object[1] { type }, CultureInfo.InvariantCulture);
				result = ((sqlBoolean == SqlBoolean.True) ? true : false);
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(832855u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "ValidateGeographyType for type:" + type + "Exception:" + ex.InnerException.ToString());
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (MethodAccessException)
			{
			}
			catch (MissingFieldException)
			{
			}
			catch (MissingMethodException)
			{
			}
			catch (TargetException)
			{
			}
			catch (AmbiguousMatchException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return result;
	}

	private static bool TryCreateGeographyFromHex(string hexValue, string geographyType, out object geography)
	{
		bool result = false;
		geography = null;
		Type sqlGeographyType = GetSqlGeographyType();
		if (!string.IsNullOrWhiteSpace(hexValue) && sqlGeographyType != null)
		{
			try
			{
				object obj = s_sqlClrTypesAssembly.CreateInstance("Microsoft.SqlServer.Types.SqlGeography");
				sqlGeographyType.InvokeMember("Read", BindingFlags.InvokeMethod, null, obj, new object[1]
				{
					new BinaryReader(new MemoryStream(SPUtility.HexStringToByteArray(hexValue)))
				}, CultureInfo.InvariantCulture);
				if (ValidateGeographyType(obj, geographyType))
				{
					geography = obj;
					result = true;
				}
			}
			catch (TargetInvocationException)
			{
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (MethodAccessException)
			{
			}
			catch (MissingFieldException)
			{
			}
			catch (MissingMethodException)
			{
			}
			catch (TargetException)
			{
			}
			catch (AmbiguousMatchException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return result;
	}

	internal static Type GetSqlGeographyType()
	{
		if (IsSqlClrTypesAssemblyInstalled() && null == s_sqlGeographyType)
		{
			try
			{
				s_sqlGeographyType = s_sqlClrTypesAssembly.GetType("Microsoft.SqlServer.Types.SqlGeography", throwOnError: true);
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (TypeLoadException)
			{
			}
			catch (FileNotFoundException)
			{
			}
			catch (FileLoadException)
			{
			}
			catch (BadImageFormatException)
			{
			}
		}
		return s_sqlGeographyType;
	}

	internal static bool TryCreateSqlGeographyFromWellKnownText(string wellKnownText, string type, out object geography)
	{
		geography = null;
		bool result = false;
		Type sqlGeographyType = GetSqlGeographyType();
		if (!string.IsNullOrWhiteSpace(wellKnownText) && sqlGeographyType != null)
		{
			try
			{
				geography = sqlGeographyType.InvokeMember("STGeomFromText", BindingFlags.InvokeMethod, null, null, new object[2]
				{
					new SqlChars(wellKnownText.ToCharArray()),
					4326
				}, CultureInfo.InvariantCulture);
				if (geography != null)
				{
					if (ValidateGeographyType(geography, type))
					{
						result = true;
					}
					else
					{
						geography = null;
						ULS.SendTraceTag(832908u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Type mismatch for Well-Known Text:" + wellKnownText + "against:" + type);
					}
				}
			}
			catch (TargetInvocationException ex)
			{
				ULS.SendTraceTag(832909u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "TryCreateSqlGeographyFromWellKnownText failed for type:" + wellKnownText + "Exception:" + ex.InnerException.ToString());
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (MethodAccessException)
			{
			}
			catch (MissingFieldException)
			{
			}
			catch (MissingMethodException)
			{
			}
			catch (TargetException)
			{
			}
			catch (AmbiguousMatchException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return result;
	}

	internal static string ConvertHexToWellKnownText(string hexValue)
	{
		if (!IsSqlClrTypesAssemblyInstalled())
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
		}
		if (string.IsNullOrEmpty(hexValue))
		{
			return string.Empty;
		}
		if (!SPKillSwitch.IsActivated(GeolocationWithWstrKillSwitch, "12/15/2017", "SOX_GeolocationWithWstr") && !hexValue.StartsWith("0x"))
		{
			try
			{
				ULS.SendTraceTag(34481187u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "It tries to workaround the base64 string as geolocation hex value.");
				byte[] array = Convert.FromBase64String(hexValue);
				hexValue = "0x" + BitConverter.ToString(array).Replace("-", string.Empty);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(34481216u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "It fails to convert the base64 string to HEX string. Returns empty string.");
				return string.Empty;
			}
		}
		object geography = null;
		if (TryCreateGeographyFromHex(hexValue, GeographyType, out geography))
		{
			return geography.ToString();
		}
		return string.Empty;
	}

	internal static bool IsSqlClrTypesAssemblyInstalled()
	{
		if (!s_sqlClrTypesAssemblyInitialized)
		{
			s_sqlClrTypesAssembly = LoadSqlClrTypesAssembly("Microsoft.SqlServer.Types, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
			if (s_sqlClrTypesAssembly == null)
			{
				s_sqlClrTypesAssembly = LoadSqlClrTypesAssembly("Microsoft.SqlServer.Types, Version=10.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
			}
			s_sqlClrTypesAssemblyInitialized = true;
		}
		if (s_sqlClrTypesAssembly != null)
		{
			return true;
		}
		ULS.SendTraceTag(1966618u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "A required component for using a geolocation field is not installed: Microsoft SQL Server System CLR Types.");
		return false;
	}

	internal static bool IsBingMapBlockedInCurrentRegion()
	{
		if (SPKillSwitch.IsActivated(RemoveBlockedLocalesKillSwitch, "1/5/2018", "SOX_RemoveBlockedLocalesKillSwitch"))
		{
			BingMapsLocales child = SPFarm.Local.GetChild<BingMapsLocales>("SPBingMapsBlock");
			if (child != null && child.BlockBingMapsInAllLocales)
			{
				return true;
			}
			SPLanguageCollection clientLanguages = SPUtility.GetClientLanguages(HttpContext.Current);
			string name = Thread.CurrentThread.CurrentCulture.Name;
			if (BlockedLocales.ContainsKey(name))
			{
				return true;
			}
			if (clientLanguages != null)
			{
				foreach (SPLanguage item in clientLanguages)
				{
					if (BlockedLocales.ContainsKey(item.LanguageTag))
					{
						return true;
					}
				}
			}
			return false;
		}
		BingMapsLocales child2 = SPFarm.Local.GetChild<BingMapsLocales>("SPBingMapsBlock");
		return child2 != null && child2.BlockBingMapsInAllLocales;
	}

	private static Assembly LoadSqlClrTypesAssembly(string microsoftSqlServerTypesAssembly)
	{
		Assembly result = null;
		try
		{
			result = Assembly.Load(microsoftSqlServerTypesAssembly);
		}
		catch (ArgumentNullException ex)
		{
			ULS.SendTraceTag(832918u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Failed to Load Microsoft.SqlServer.Types.dll" + ex.ToString());
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(832919u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll not found" + ex2.ToString());
		}
		catch (FileLoadException ex3)
		{
			ULS.SendTraceTag(832920u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll could not be loaded" + ex3.ToString());
		}
		catch (BadImageFormatException ex4)
		{
			ULS.SendTraceTag(832921u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll has bad format" + ex4.ToString());
		}
		return result;
	}

	internal static string ConvertWellKnownTextToHex(string wellKnownText)
	{
		if (!IsSqlClrTypesAssemblyInstalled())
		{
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent"));
		}
		if (string.IsNullOrEmpty(wellKnownText))
		{
			return string.Empty;
		}
		object geography = null;
		if (wellKnownText.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && TryCreateGeographyFromHex(wellKnownText, GeographyType, out geography))
		{
			return wellKnownText;
		}
		geography = null;
		if (TryCreateSqlGeographyFromWellKnownText(wellKnownText, GeographyType, out geography))
		{
			return HexFromSqlGeography(geography);
		}
		throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt"));
	}

	private static string HexFromSqlGeography(object geography)
	{
		string result = string.Empty;
		Type sqlGeographyType = GetSqlGeographyType();
		if (geography != null && sqlGeographyType != null)
		{
			MemoryStream output = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(output);
			try
			{
				sqlGeographyType.InvokeMember("Write", BindingFlags.InvokeMethod, null, geography, new object[1] { binaryWriter }, CultureInfo.InvariantCulture);
				binaryWriter.Seek(0, SeekOrigin.Begin);
				byte[] array = new byte[binaryWriter.BaseStream.Length];
				binaryWriter.BaseStream.Read(array, 0, (int)binaryWriter.BaseStream.Length);
				result = SPUtility.HexStringFromBytes(array);
			}
			catch (TargetInvocationException)
			{
			}
			catch (ArgumentNullException)
			{
			}
			catch (ArgumentException)
			{
			}
			catch (MethodAccessException)
			{
			}
			catch (MissingFieldException)
			{
			}
			catch (MissingMethodException)
			{
			}
			catch (TargetException)
			{
			}
			catch (AmbiguousMatchException)
			{
			}
			catch (InvalidOperationException)
			{
			}
		}
		return result;
	}

	internal static string GetBingMapsKey(SPWeb web)
	{
		string empty = string.Empty;
		if (web.AllProperties.Contains("BING_MAPS_KEY"))
		{
			return web.AllProperties["BING_MAPS_KEY"].ToString();
		}
		BingMapsKey child = SPFarm.Local.GetChild<BingMapsKey>("SPBingMapsKey");
		return (child != null) ? child.BingKey : string.Empty;
	}
}
