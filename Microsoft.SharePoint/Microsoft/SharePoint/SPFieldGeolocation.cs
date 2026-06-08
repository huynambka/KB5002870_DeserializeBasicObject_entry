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

namespace Microsoft.SharePoint
{
	// Token: 0x0200140D RID: 5133
	[ClientCallableType(Name = "FieldGeolocation", ServerTypeId = "{D5A367F2-3B74-4984-AB50-9A700883C90B}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldGeolocation : SPField
	{
		// Token: 0x0600CDC7 RID: 52679 RVA: 0x00522CE6 File Offset: 0x00520EE6
		public SPFieldGeolocation(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CDC8 RID: 52680 RVA: 0x00522CF0 File Offset: 0x00520EF0
		public SPFieldGeolocation(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CDC9 RID: 52681 RVA: 0x00522CFB File Offset: 0x00520EFB
		internal SPFieldGeolocation(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CDCA RID: 52682 RVA: 0x00522D05 File Offset: 0x00520F05
		internal SPFieldGeolocation(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x17003E5B RID: 15963
		// (get) Token: 0x0600CDCB RID: 52683 RVA: 0x00522D10 File Offset: 0x00520F10
		public override Type FieldValueType
		{
			get
			{
				return typeof(SPFieldGeolocationValue);
			}
		}

		// Token: 0x17003E5C RID: 15964
		// (get) Token: 0x0600CDCC RID: 52684 RVA: 0x00522D1C File Offset: 0x00520F1C
		public override bool Filterable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E5D RID: 15965
		// (get) Token: 0x0600CDCD RID: 52685 RVA: 0x00522D1F File Offset: 0x00520F1F
		public override bool Sortable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E5E RID: 15966
		// (get) Token: 0x0600CDCE RID: 52686 RVA: 0x00522D24 File Offset: 0x00520F24
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new GeolocationFieldControl
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E5F RID: 15967
		// (get) Token: 0x0600CDCF RID: 52687 RVA: 0x00522D44 File Offset: 0x00520F44
		// (set) Token: 0x0600CDD0 RID: 52688 RVA: 0x00522D67 File Offset: 0x00520F67
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				return "Geolocationfieldtemplate.js";
			}
			set
			{
				base.JSLink = value;
			}
		}

		// Token: 0x17003E60 RID: 15968
		// (get) Token: 0x0600CDD1 RID: 52689 RVA: 0x00522D70 File Offset: 0x00520F70
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileGeolocationField();
			}
		}

		// Token: 0x17003E61 RID: 15969
		// (get) Token: 0x0600CDD2 RID: 52690 RVA: 0x00522D77 File Offset: 0x00520F77
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileGeolocationField();
			}
		}

		// Token: 0x17003E62 RID: 15970
		// (get) Token: 0x0600CDD3 RID: 52691 RVA: 0x00522D7E File Offset: 0x00520F7E
		internal static string GeographyType
		{
			get
			{
				return "Point";
			}
		}

		// Token: 0x0600CDD4 RID: 52692 RVA: 0x00522D88 File Offset: 0x00520F88
		public override object GetFieldValue(string value)
		{
			object obj = null;
			if (string.IsNullOrEmpty(value))
			{
				return obj;
			}
			return this.GetValidatedGeolocationValue(value);
		}

		// Token: 0x0600CDD5 RID: 52693 RVA: 0x00522DAA File Offset: 0x00520FAA
		public override string GetFieldValueAsText(object value)
		{
			return this.GetValidatedString(value);
		}

		// Token: 0x0600CDD6 RID: 52694 RVA: 0x00522DB3 File Offset: 0x00520FB3
		public override string GetValidatedString(object value)
		{
			if (value != null)
			{
				value = this.GetValidatedGeolocationValue(value);
			}
			if (value == null)
			{
				return string.Empty;
			}
			return value.ToString();
		}

		// Token: 0x0600CDD7 RID: 52695 RVA: 0x00522DD0 File Offset: 0x00520FD0
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return null;
			}
			object obj = ((mode == SPControlMode.New) ? this.DefaultValueTyped : item[base.InternalName]);
			SPFieldGeolocationValue spfieldGeolocationValue = obj as SPFieldGeolocationValue;
			if (spfieldGeolocationValue != null)
			{
				obj = spfieldGeolocationValue.ToString();
			}
			return obj;
		}

		// Token: 0x0600CDD8 RID: 52696 RVA: 0x00522E10 File Offset: 0x00521010
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["BingMapsKey"] = SPFieldGeolocation.GetBingMapsKey(base.Fields.Web);
				this.m_fieldSchema["IsBingMapBlockedInCurrentRegion"] = SPFieldGeolocation.IsBingMapBlockedInCurrentRegion();
			}
			return this.m_fieldSchema;
		}

		// Token: 0x0600CDD9 RID: 52697 RVA: 0x00522E74 File Offset: 0x00521074
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.CheckRequiredValue(value);
			if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
			}
			if (!string.IsNullOrWhiteSpace(value))
			{
				SPFieldGeolocationValue validatedGeolocationValue = this.GetValidatedGeolocationValue(value);
				value = validatedGeolocationValue.ToString();
			}
			return value;
		}

		// Token: 0x0600CDDA RID: 52698 RVA: 0x00522ED6 File Offset: 0x005210D6
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CDDB RID: 52699 RVA: 0x00522EEC File Offset: 0x005210EC
		private SPFieldGeolocationValue GetValidatedGeolocationValue(object value)
		{
			if (value == null)
			{
				return null;
			}
			if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
			}
			string text = value as string;
			SPFieldGeolocationValue spfieldGeolocationValue;
			if (text != null)
			{
				if (string.IsNullOrEmpty(text))
				{
					return null;
				}
				spfieldGeolocationValue = new SPFieldGeolocationValue(text);
			}
			else
			{
				spfieldGeolocationValue = value as SPFieldGeolocationValue;
				if (spfieldGeolocationValue == null)
				{
					throw new ArgumentNullException("value");
				}
				text = spfieldGeolocationValue.ToString();
			}
			object obj = null;
			if (!SPFieldGeolocation.TryCreateSqlGeographyFromWellKnownText(text, SPFieldGeolocation.GeographyType, out obj))
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt", new object[0]));
			}
			return spfieldGeolocationValue;
		}

		// Token: 0x0600CDDC RID: 52700 RVA: 0x00522F94 File Offset: 0x00521194
		internal static bool ValidateGeographyType(object geography, string type)
		{
			bool flag = false;
			Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
			if (geography != null && sqlGeographyType != null)
			{
				SqlBoolean sqlBoolean = SqlBoolean.Null;
				try
				{
					sqlBoolean = (SqlBoolean)sqlGeographyType.InvokeMember("InstanceOf", BindingFlags.InvokeMethod, null, geography, new object[] { type }, CultureInfo.InvariantCulture);
					flag = SqlBoolean.op_True(sqlBoolean == SqlBoolean.True);
				}
				catch (TargetInvocationException ex)
				{
					ULS.SendTraceTag(832855U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "ValidateGeographyType for type:" + type + "Exception:" + ex.InnerException.ToString());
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
			return flag;
		}

		// Token: 0x0600CDDD RID: 52701 RVA: 0x005230C0 File Offset: 0x005212C0
		private static bool TryCreateGeographyFromHex(string hexValue, string geographyType, out object geography)
		{
			bool flag = false;
			geography = null;
			Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
			if (!string.IsNullOrWhiteSpace(hexValue) && sqlGeographyType != null)
			{
				try
				{
					object obj = SPFieldGeolocation.s_sqlClrTypesAssembly.CreateInstance("Microsoft.SqlServer.Types.SqlGeography");
					sqlGeographyType.InvokeMember("Read", BindingFlags.InvokeMethod, null, obj, new object[]
					{
						new BinaryReader(new MemoryStream(SPUtility.HexStringToByteArray(hexValue)))
					}, CultureInfo.InvariantCulture);
					if (SPFieldGeolocation.ValidateGeographyType(obj, geographyType))
					{
						geography = obj;
						flag = true;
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
			return flag;
		}

		// Token: 0x0600CDDE RID: 52702 RVA: 0x005231C8 File Offset: 0x005213C8
		internal static Type GetSqlGeographyType()
		{
			if (SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled() && null == SPFieldGeolocation.s_sqlGeographyType)
			{
				try
				{
					SPFieldGeolocation.s_sqlGeographyType = SPFieldGeolocation.s_sqlClrTypesAssembly.GetType("Microsoft.SqlServer.Types.SqlGeography", true);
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
			return SPFieldGeolocation.s_sqlGeographyType;
		}

		// Token: 0x0600CDDF RID: 52703 RVA: 0x00523264 File Offset: 0x00521464
		internal static bool TryCreateSqlGeographyFromWellKnownText(string wellKnownText, string type, out object geography)
		{
			geography = null;
			bool flag = false;
			Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
			if (!string.IsNullOrWhiteSpace(wellKnownText) && sqlGeographyType != null)
			{
				try
				{
					geography = sqlGeographyType.InvokeMember("STGeomFromText", BindingFlags.InvokeMethod, null, null, new object[]
					{
						new SqlChars(wellKnownText.ToCharArray()),
						4326
					}, CultureInfo.InvariantCulture);
					if (geography != null)
					{
						if (SPFieldGeolocation.ValidateGeographyType(geography, type))
						{
							flag = true;
						}
						else
						{
							geography = null;
							ULS.SendTraceTag(832908U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Type mismatch for Well-Known Text:" + wellKnownText + "against:" + type);
						}
					}
				}
				catch (TargetInvocationException ex)
				{
					ULS.SendTraceTag(832909U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "TryCreateSqlGeographyFromWellKnownText failed for type:" + wellKnownText + "Exception:" + ex.InnerException.ToString());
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
			return flag;
		}

		// Token: 0x0600CDE0 RID: 52704 RVA: 0x005233C0 File Offset: 0x005215C0
		internal static string ConvertHexToWellKnownText(string hexValue)
		{
			if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
			}
			if (string.IsNullOrEmpty(hexValue))
			{
				return string.Empty;
			}
			if (!SPKillSwitch.IsActivated(SPFieldGeolocation.GeolocationWithWstrKillSwitch, "12/15/2017", "SOX_GeolocationWithWstr") && !hexValue.StartsWith("0x"))
			{
				try
				{
					ULS.SendTraceTag(34481187U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "It tries to workaround the base64 string as geolocation hex value.");
					byte[] array = Convert.FromBase64String(hexValue);
					hexValue = "0x" + BitConverter.ToString(array).Replace("-", string.Empty);
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(34481216U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "It fails to convert the base64 string to HEX string. Returns empty string.");
					return string.Empty;
				}
			}
			object obj = null;
			if (SPFieldGeolocation.TryCreateGeographyFromHex(hexValue, SPFieldGeolocation.GeographyType, out obj))
			{
				return obj.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0600CDE1 RID: 52705 RVA: 0x005234B8 File Offset: 0x005216B8
		internal static bool IsSqlClrTypesAssemblyInstalled()
		{
			if (!SPFieldGeolocation.s_sqlClrTypesAssemblyInitialized)
			{
				SPFieldGeolocation.s_sqlClrTypesAssembly = SPFieldGeolocation.LoadSqlClrTypesAssembly("Microsoft.SqlServer.Types, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
				if (SPFieldGeolocation.s_sqlClrTypesAssembly == null)
				{
					SPFieldGeolocation.s_sqlClrTypesAssembly = SPFieldGeolocation.LoadSqlClrTypesAssembly("Microsoft.SqlServer.Types, Version=10.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
				}
				SPFieldGeolocation.s_sqlClrTypesAssemblyInitialized = true;
			}
			if (SPFieldGeolocation.s_sqlClrTypesAssembly != null)
			{
				return true;
			}
			ULS.SendTraceTag(1966618U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "A required component for using a geolocation field is not installed: Microsoft SQL Server System CLR Types.");
			return false;
		}

		// Token: 0x0600CDE2 RID: 52706 RVA: 0x00523524 File Offset: 0x00521724
		internal static bool IsBingMapBlockedInCurrentRegion()
		{
			if (!SPKillSwitch.IsActivated(SPFieldGeolocation.RemoveBlockedLocalesKillSwitch, "1/5/2018", "SOX_RemoveBlockedLocalesKillSwitch"))
			{
				BingMapsLocales child = SPFarm.Local.GetChild<BingMapsLocales>("SPBingMapsBlock");
				return child != null && child.BlockBingMapsInAllLocales;
			}
			BingMapsLocales child2 = SPFarm.Local.GetChild<BingMapsLocales>("SPBingMapsBlock");
			if (child2 != null && child2.BlockBingMapsInAllLocales)
			{
				return true;
			}
			SPLanguageCollection clientLanguages = SPUtility.GetClientLanguages(HttpContext.Current);
			string name = Thread.CurrentThread.CurrentCulture.Name;
			if (SPFieldGeolocation.BlockedLocales.ContainsKey(name))
			{
				return true;
			}
			if (clientLanguages != null)
			{
				foreach (object obj in clientLanguages)
				{
					SPLanguage splanguage = (SPLanguage)obj;
					if (SPFieldGeolocation.BlockedLocales.ContainsKey(splanguage.LanguageTag))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600CDE3 RID: 52707 RVA: 0x00523628 File Offset: 0x00521828
		private static Assembly LoadSqlClrTypesAssembly(string microsoftSqlServerTypesAssembly)
		{
			Assembly assembly = null;
			try
			{
				assembly = Assembly.Load(microsoftSqlServerTypesAssembly);
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(832918U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Failed to Load Microsoft.SqlServer.Types.dll" + ex.ToString());
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(832919U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll not found" + ex2.ToString());
			}
			catch (FileLoadException ex3)
			{
				ULS.SendTraceTag(832920U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll could not be loaded" + ex3.ToString());
			}
			catch (BadImageFormatException ex4)
			{
				ULS.SendTraceTag(832921U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Microsoft.SqlServer.Types.dll has bad format" + ex4.ToString());
			}
			return assembly;
		}

		// Token: 0x0600CDE4 RID: 52708 RVA: 0x0052370C File Offset: 0x0052190C
		internal static string ConvertWellKnownTextToHex(string wellKnownText)
		{
			if (!SPFieldGeolocation.IsSqlClrTypesAssemblyInstalled())
			{
				throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "SqlClrTypesAssemblyNotPresent", new object[0]));
			}
			if (string.IsNullOrEmpty(wellKnownText))
			{
				return string.Empty;
			}
			object obj = null;
			if (wellKnownText.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && SPFieldGeolocation.TryCreateGeographyFromHex(wellKnownText, SPFieldGeolocation.GeographyType, out obj))
			{
				return wellKnownText;
			}
			obj = null;
			if (SPFieldGeolocation.TryCreateSqlGeographyFromWellKnownText(wellKnownText, SPFieldGeolocation.GeographyType, out obj))
			{
				return SPFieldGeolocation.HexFromSqlGeography(obj);
			}
			throw new SPFieldValidationException(SPResource.GetString(Thread.CurrentThread.CurrentCulture, "InvalidGeolocationWkt", new object[0]));
		}

		// Token: 0x0600CDE5 RID: 52709 RVA: 0x005237A8 File Offset: 0x005219A8
		private static string HexFromSqlGeography(object geography)
		{
			string text = string.Empty;
			Type sqlGeographyType = SPFieldGeolocation.GetSqlGeographyType();
			if (geography != null && sqlGeographyType != null)
			{
				MemoryStream memoryStream = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				try
				{
					sqlGeographyType.InvokeMember("Write", BindingFlags.InvokeMethod, null, geography, new object[] { binaryWriter }, CultureInfo.InvariantCulture);
					binaryWriter.Seek(0, SeekOrigin.Begin);
					byte[] array = new byte[binaryWriter.BaseStream.Length];
					binaryWriter.BaseStream.Read(array, 0, (int)binaryWriter.BaseStream.Length);
					text = SPUtility.HexStringFromBytes(array);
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
			return text;
		}

		// Token: 0x0600CDE6 RID: 52710 RVA: 0x005238D4 File Offset: 0x00521AD4
		internal static string GetBingMapsKey(SPWeb web)
		{
			string text = string.Empty;
			if (web.AllProperties.Contains("BING_MAPS_KEY"))
			{
				text = web.AllProperties["BING_MAPS_KEY"].ToString();
			}
			else
			{
				BingMapsKey child = SPFarm.Local.GetChild<BingMapsKey>("SPBingMapsKey");
				text = ((child != null) ? child.BingKey : string.Empty);
			}
			return text;
		}

		// Token: 0x040083CB RID: 33739
		private const int Srid = 4326;

		// Token: 0x040083CC RID: 33740
		private const string MicrosoftSqlServerTypesAssemblyV11 = "Microsoft.SqlServer.Types, Version=11.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91";

		// Token: 0x040083CD RID: 33741
		private const string MicrosoftSqlServerTypesAssemblyV10 = "Microsoft.SqlServer.Types, Version=10.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91";

		// Token: 0x040083CE RID: 33742
		private const string SqlGeographyTypeName = "Microsoft.SqlServer.Types.SqlGeography";

		// Token: 0x040083CF RID: 33743
		private const string SqlGeographyRead = "Read";

		// Token: 0x040083D0 RID: 33744
		private const string SqlGeographyWrite = "Write";

		// Token: 0x040083D1 RID: 33745
		private const string STGeomFromText = "STGeomFromText";

		// Token: 0x040083D2 RID: 33746
		private const string InstanceOf = "InstanceOf";

		// Token: 0x040083D3 RID: 33747
		private const string StrSPFieldGeolocationJSLink = "Geolocationfieldtemplate.js";

		// Token: 0x040083D4 RID: 33748
		private static Assembly s_sqlClrTypesAssembly = null;

		// Token: 0x040083D5 RID: 33749
		private static Type s_sqlGeographyType = null;

		// Token: 0x040083D6 RID: 33750
		private Dictionary<string, object> m_fieldSchema;

		// Token: 0x040083D7 RID: 33751
		private static bool s_sqlClrTypesAssemblyInitialized;

		// Token: 0x040083D8 RID: 33752
		private static Guid RemoveBlockedLocalesKillSwitch = new Guid("{b250656b-d637-46c2-bcca-45adb31fcad8}");

		// Token: 0x040083D9 RID: 33753
		private static Guid GeolocationWithWstrKillSwitch = new Guid("5d7dddb0-86c8-4db9-aee8-3fa43e757106");

		// Token: 0x040083DA RID: 33754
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
	}
}
