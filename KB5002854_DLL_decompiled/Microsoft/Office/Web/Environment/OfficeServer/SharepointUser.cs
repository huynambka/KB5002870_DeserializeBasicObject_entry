using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Web.Environment.OfficeServer;

[DataContract]
[Serializable]
public class SharepointUser : BaseUser
{
	private const string BinaryIdHeader = "BINARYIDFOLLOWS";

	[DataMember]
	private string _userString = string.Empty;

	[DataMember]
	private string _displayName = string.Empty;

	[DataMember]
	private string _loginName = string.Empty;

	[DataMember]
	private bool _isAnonymous;

	[DataMember]
	private SPUserToken _spUserToken;

	[DataMember]
	private RegionalSettings _regionalSettings;

	[DataMember]
	private bool _editingDisabled;

	[DataMember]
	private SPUrlZone _accessZone;

	private static readonly Type[] ExpectedSerializationTypes = new Type[24]
	{
		typeof(bool),
		typeof(string),
		typeof(int),
		typeof(Guid),
		typeof(SharepointUser),
		typeof(BaseUser),
		typeof(SPUserToken),
		typeof(SPUrlZone),
		typeof(byte[]),
		typeof(char[]),
		typeof(RegionalSettings),
		typeof(CultureInfo),
		typeof(CompareInfo),
		typeof(TextInfo),
		typeof(NumberFormatInfo),
		typeof(DateTimeFormatInfo),
		Type.GetType("System.Globalization.DateTimeFormatFlags"),
		typeof(GregorianCalendar),
		typeof(GregorianCalendarTypes),
		typeof(UmAlQuraCalendar),
		typeof(HijriCalendar),
		typeof(ThaiBuddhistCalendar),
		Type.GetType("System.Globalization.GregorianCalendarHelper"),
		Type.GetType("System.Globalization.EraInfo")
	};

	internal bool EditingDisabled
	{
		get
		{
			return _editingDisabled;
		}
		set
		{
			_editingDisabled = value;
		}
	}

	internal string LoginName => _loginName;

	public override bool IsAuthenticated => !_isAnonymous;

	public override string UserString => _userString;

	internal SPUserToken UserToken => _spUserToken;

	public override string DisplayName => _displayName;

	public override RegionalSettings RegionalSettings => _regionalSettings;

	public SPUrlZone AccessZone => _accessZone;

	internal SharepointUser(SPUser spUser, HttpContext httpContext)
	{
		_isAnonymous = false;
		_loginName = ((SPPrincipal)spUser).LoginName;
		_userString = GetUserRep(spUser);
		_spUserToken = spUser.UserToken;
		_displayName = ((SPPrincipal)spUser).Name;
		if (string.Equals(_loginName, _displayName, StringComparison.Ordinal) && !string.IsNullOrEmpty(_displayName))
		{
			int num = _displayName.IndexOf('\\');
			if (num != -1)
			{
				string text = _displayName.Substring(0, num);
				string text2 = _displayName.Substring(checked(num + 1));
				_displayName = text2 + "@" + text;
			}
		}
		BuildRegionalSettings(httpContext);
		DetermineUrlZone(httpContext);
	}

	internal SharepointUser(SPUserToken token, HttpContext httpContext)
	{
		_isAnonymous = true;
		_spUserToken = token;
		_editingDisabled = true;
		BuildRegionalSettings(httpContext);
		DetermineUrlZone(httpContext);
	}

	internal static string GetUserRep(SPUser spUser)
	{
		if (!string.IsNullOrEmpty(spUser.Sid))
		{
			return spUser.Sid;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BINARYIDFOLLOWS");
		byte[] binaryId = spUser.GetBinaryId();
		for (int i = 0; i < binaryId.Length; i = checked(i + 1))
		{
			stringBuilder.Append(binaryId[i].ToString("x2", CultureInfo.InvariantCulture));
		}
		return stringBuilder.ToString();
	}

	public override bool IsSameUser(BaseUser user)
	{
		if (!(user is SharepointUser sharepointUser))
		{
			return false;
		}
		if (_isAnonymous != sharepointUser._isAnonymous)
		{
			return false;
		}
		if (_isAnonymous)
		{
			return true;
		}
		return _loginName.Equals(sharepointUser._loginName);
	}

	public override byte[] SerializeBaseUser()
	{
		using MemoryStream memoryStream = new MemoryStream();
		new BinaryFormatter().Serialize(memoryStream, this);
		return memoryStream.ToArray();
	}

	public static BaseUser DeserializeBaseUser(byte[] serializedBaseUser)
	{
		if (serializedBaseUser == null)
		{
			throw new ArgumentException("Invalid serializedBaseUser");
		}
		using MemoryStream serializationStream = new MemoryStream(serializedBaseUser);
		if (!Microsoft.Office.Server.Security.SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(serializationStream, ExpectedSerializationTypes, allowAllEnums: false, null, "DeserializeBaseUser"))
		{
			Log.ShipAssertTag(20506368u, (LogCategory)670, condition: false, "Unexpected types found in serialized blob.");
			if (Config.GetValue("DeserializationFailuresAreFatal", defaultValue: true))
			{
				throw new ArgumentException("Invalid serializedBaseUser");
			}
		}
		return (SharepointUser)new BinaryFormatter().Deserialize(serializationStream);
	}

	private void DetermineUrlZone(HttpContext httpContext)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (httpContext != null)
		{
			SPContext context = SPContext.GetContext(httpContext);
			_accessZone = context.Site.Zone;
		}
	}

	private void BuildRegionalSettings(HttpContext httpContext)
	{
		if (httpContext != null)
		{
			SPContext context = SPContext.GetContext(httpContext);
			if (context != null)
			{
				SPUtility.SetThreadCulture(context.Web);
				int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
				int num = lCID;
				SPRegionalSettings regionalSettings = context.RegionalSettings;
				if (regionalSettings != null)
				{
					num = (int)regionalSettings.LocaleId;
				}
				_regionalSettings = new RegionalSettings(lCID, num);
				Log.TraceTag(864730u, (LogCategory)395, Log.Level.Verbose, "Created regional settings with ui = {0} and data = {1}.", lCID, num);
			}
		}
		if (_regionalSettings == null)
		{
			_regionalSettings = new RegionalSettings("en-us", "en-us");
		}
	}
}
