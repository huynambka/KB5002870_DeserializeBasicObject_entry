using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.Library;

[DataContract]
[Serializable]
[XmlRoot("psci")]
public class PSContextInfo : IPSContextInfo, ITextConvCultureProvider
{
	internal static readonly string XmlPrefix = "<?xml version=\"1.0\" encoding=\"utf-16\"?><psci xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"";

	internal static readonly string XmlPostfix = "/>";

	internal static readonly int XmlPrefixLength = XmlPrefix.Length;

	internal static readonly int XmlPostfixLength = XmlPostfix.Length;

	[XmlIgnore]
	private CultureInfo _languageCulture;

	[XmlIgnore]
	private CultureInfo _localeCulture;

	internal static readonly XmlSerializer P14Formatter = new XmlSerializer(typeof(PSContextInfoV14), new Type[3]
	{
		typeof(string),
		typeof(bool),
		typeof(Guid)
	});

	internal static readonly XmlSerializer P15Formatter = new XmlSerializer(typeof(PSContextInfo), new Type[3]
	{
		typeof(string),
		typeof(bool),
		typeof(Guid)
	});

	[DataMember]
	[XmlAttribute("un")]
	public string UserName { get; set; }

	[DataMember]
	[XmlAttribute("ug")]
	public Guid UserGuid { get; set; }

	[DataMember]
	[XmlAttribute("tg")]
	public Guid TrackingGuid { get; set; }

	[DataMember]
	[XmlAttribute("sg")]
	public Guid SiteGuid { get; set; }

	[DataMember]
	[XmlAttribute("ln")]
	public string LanguageCultureName
	{
		get
		{
			if (LanguageCulture == null)
			{
				return null;
			}
			return LanguageCulture.Name;
		}
		set
		{
			LanguageCulture = GetCultureInfo(value);
		}
	}

	[XmlIgnore]
	public CultureInfo LanguageCulture
	{
		get
		{
			if (_languageCulture != null)
			{
				return _languageCulture;
			}
			return null;
		}
		set
		{
			_languageCulture = value;
		}
	}

	[DataMember]
	[XmlAttribute("cn")]
	public string LocaleCultureName
	{
		get
		{
			if (LocaleCulture == null)
			{
				return null;
			}
			return LocaleCulture.Name;
		}
		set
		{
			LocaleCulture = GetCultureInfo(value);
		}
	}

	[XmlIgnore]
	public CultureInfo LocaleCulture
	{
		get
		{
			return _localeCulture ?? LanguageCulture;
		}
		set
		{
			_localeCulture = value;
		}
	}

	[DataMember]
	[XmlAttribute("wu")]
	public bool IsWindowsUser { get; set; }

	[DataMember]
	[XmlAttribute("uz")]
	public int UrlZone { get; set; }

	[DataMember]
	[XmlAttribute("dn")]
	public string DelegateName { get; set; }

	[DataMember]
	[XmlAttribute("dg")]
	public Guid DelegateGuid { get; set; }

	[DataMember]
	[XmlAttribute("ci")]
	public Guid UlsCorrelationUid { get; set; }

	public PSContextInfo()
	{
		UserName = string.Empty;
		DelegateName = string.Empty;
	}

	[Obsolete("This constructor exists for Project Server 2010 backward-compatibility.")]
	public PSContextInfo(bool isWindowsUser, string userName, Guid userGuid, Guid trackingGuid, Guid siteGuid, CultureInfo languageCulture, CultureInfo localeCulture)
		: this(isWindowsUser, userName, userGuid, trackingGuid, siteGuid, 0, languageCulture, localeCulture, Guid.Empty, string.Empty)
	{
	}

	[Obsolete("This constructor exists for Project Server 2010 backward-compatibility.")]
	public PSContextInfo(bool isWindowsUser, string userName, Guid userGuid, Guid trackingGuid, Guid siteGuid, CultureInfo languageCulture, CultureInfo localeCulture, Guid delegateGuid, string delegateName)
		: this(isWindowsUser, userName, userGuid, trackingGuid, siteGuid, 0, languageCulture, localeCulture, delegateGuid, delegateName)
	{
	}

	private PSContextInfo(PSContextInfoV14 psContextInfoV14)
	{
		UserName = psContextInfoV14.UserName;
		UserGuid = psContextInfoV14.UserGuid;
		TrackingGuid = psContextInfoV14.TrackingGuid;
		SiteGuid = psContextInfoV14.SiteGuid;
		IsWindowsUser = psContextInfoV14.IsWindowsUser;
		UrlZone = psContextInfoV14.UrlZone;
		LanguageCultureName = psContextInfoV14.LanguageCultureName;
		LocaleCultureName = psContextInfoV14.LocaleCultureName;
		DelegateGuid = psContextInfoV14.DelegateGuid;
		DelegateName = psContextInfoV14.DelegateName;
		UlsCorrelationUid = psContextInfoV14.TrackingGuid;
	}

	public PSContextInfo(bool isWindowsUser, string userName, Guid userGuid, Guid trackingGuid, Guid siteGuid, int urlZone, CultureInfo languageCulture, CultureInfo localeCulture, Guid delegateGuid, string delegateName)
	{
		IsWindowsUser = isWindowsUser;
		UserName = userName;
		UserGuid = userGuid;
		TrackingGuid = trackingGuid;
		SiteGuid = siteGuid;
		UrlZone = urlZone;
		LanguageCulture = languageCulture;
		LocaleCulture = localeCulture;
		DelegateGuid = delegateGuid;
		DelegateName = delegateName;
	}

	public static string SerializeToString(PSContextInfo ci)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = null;
		try
		{
			stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			using XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter);
			stringWriter = null;
			P15Formatter.Serialize(xmlWriter, ci);
		}
		finally
		{
			stringWriter?.Dispose();
		}
		string text = stringBuilder.ToString();
		string text2 = text.Remove(text.Length - XmlPostfixLength);
		text2 = text2.Remove(0, XmlPrefixLength + 1);
		return HttpUtility.UrlEncodeUnicode(text2);
	}

	private static T StringTo<T>(string inputStr, Func<XmlTextReader, object> fnct) where T : class
	{
		T result = null;
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(inputStr);
			using XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			result = fnct(xmlTextReader) as T;
			return result;
		}
		catch (InvalidOperationException)
		{
		}
		finally
		{
			stringReader?.Dispose();
		}
		return result;
	}

	public static PSContextInfo DeserializeFromString(string serialized)
	{
		string inputStr = string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", new object[3]
		{
			XmlPrefix,
			HttpUtility.UrlDecode(serialized),
			XmlPostfix
		});
		PSContextInfo pSContextInfo = StringTo<PSContextInfo>(inputStr, P15Formatter.Deserialize);
		if (pSContextInfo == null)
		{
			PSContextInfoV14 pSContextInfoV = StringTo<PSContextInfoV14>(inputStr, P14Formatter.Deserialize);
			if (pSContextInfoV != null)
			{
				pSContextInfo = new PSContextInfo(pSContextInfoV);
			}
		}
		return pSContextInfo;
	}

	private static CultureInfo GetCultureInfo(string cultureName)
	{
		try
		{
			return CultureInfo.GetCultureInfo(cultureName);
		}
		catch (ArgumentNullException)
		{
		}
		catch (ArgumentException)
		{
		}
		return null;
	}
}
