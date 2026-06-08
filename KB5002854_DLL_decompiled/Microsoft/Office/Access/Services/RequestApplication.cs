using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[DataContract]
[KnownType(typeof(ChineseLunisolarCalendar))]
[KnownType(typeof(DayOfWeek))]
[KnownType(typeof(EastAsianLunisolarCalendar))]
[KnownType(typeof(GregorianCalendar))]
[KnownType(typeof(HebrewCalendar))]
[KnownType(typeof(HijriCalendar))]
[KnownType(typeof(JapaneseCalendar))]
[KnownType(typeof(JapaneseLunisolarCalendar))]
[KnownType(typeof(JulianCalendar))]
[KnownType(typeof(KoreanCalendar))]
[KnownType(typeof(KoreanLunisolarCalendar))]
[KnownType(typeof(PersianCalendar))]
[KnownType(typeof(TaiwanCalendar))]
[KnownType(typeof(TaiwanLunisolarCalendar))]
[KnownType(typeof(ThaiBuddhistCalendar))]
[KnownType(typeof(TimeZoneInfo.AdjustmentRule))]
[KnownType(typeof(TimeZoneInfo.AdjustmentRule[]))]
[KnownType(typeof(TimeZoneInfo.TransitionTime))]
[KnownType(typeof(UmAlQuraCalendar))]
internal sealed class RequestApplication
{
	[DataMember]
	private string UrlString;

	[DataMember]
	private string ServerRelativeUrlString;

	[DataMember]
	private string AlternateUrlString;

	[DataMember]
	private string StaticPageBaseUrlString;

	[DataMember]
	private int CultureLcid;

	[DataMember]
	private int UiCultureLcid;

	[DataMember]
	public Guid Id { get; private set; }

	[DataMember]
	public Guid SiteId { get; private set; }

	public Uri Url
	{
		get
		{
			return new Uri(UrlString);
		}
		private set
		{
			UrlString = value.AbsoluteUri;
		}
	}

	public Uri ServerRelativeUrl
	{
		get
		{
			return new Uri(ServerRelativeUrlString, UriKind.Relative);
		}
		private set
		{
			ServerRelativeUrlString = value.OriginalString;
		}
	}

	public Uri AlternateUrl
	{
		get
		{
			return new Uri(AlternateUrlString);
		}
		private set
		{
			AlternateUrlString = value.AbsoluteUri;
		}
	}

	public Uri StaticPageBaseUrl
	{
		get
		{
			return new Uri(StaticPageBaseUrlString, UriKind.Relative);
		}
		private set
		{
			StaticPageBaseUrlString = value.OriginalString;
		}
	}

	[DataMember]
	public string Name { get; private set; }

	[DataMember]
	public string Title { get; private set; }

	public CultureInfo Culture
	{
		get
		{
			return new CultureInfo(CultureLcid);
		}
		private set
		{
			CultureLcid = value.LCID;
		}
	}

	[DataMember]
	public uint LocaleId { get; private set; }

	public CultureInfo UICulture
	{
		get
		{
			return new CultureInfo(UiCultureLcid);
		}
		private set
		{
			UiCultureLcid = value.LCID;
		}
	}

	[DataMember]
	public uint UserLocaleId { get; private set; }

	[DataMember]
	public int UIVersion { get; private set; }

	[DataMember]
	public TimeZoneInfo TimeZoneInfo { get; private set; }

	[DataMember]
	public string LayoutsFolder { get; private set; }

	[DataMember]
	public Guid ServerReferenceId { get; private set; }

	[DataMember]
	public string DatabaseName { get; private set; }

	[DataMember]
	public string ApplicationSecretId { get; private set; }

	[DataMember]
	public DateTime? LastAccessedDate { get; private set; }

	[DataMember]
	public string StorageState { get; private set; }

	[DataMember]
	public bool ReadOnly { get; private set; }

	[DataMember]
	public DateTimeFormatInfo DateTimeFormatInfo { get; private set; }

	[DataMember]
	public AnonymousAccessMode? CachedAnonymousAccessMode { get; private set; }

	public RequestApplication(Guid id, Guid siteId, Uri url, Uri serverRelativeUrl, Uri alternateUrl, Uri staticPageBaseUrl, string name, string title, CultureInfo culture, uint localeId, CultureInfo uiCulture, uint userLocaleId, int uiVersion, TimeZoneInfo timeZoneInfo, string layoutsFolder, Guid serverReferenceId, string databaseName, string applicationSecretId, DateTime? lastAccessedDate, string storageState, bool readOnly, DateTimeFormatInfo dateTimeFormatInfo, AnonymousAccessMode? cachedAnonymousAccessMode)
	{
		Id = id;
		SiteId = siteId;
		Url = url;
		ServerRelativeUrl = serverRelativeUrl;
		AlternateUrl = alternateUrl;
		StaticPageBaseUrl = staticPageBaseUrl;
		Name = name;
		Title = title;
		Culture = culture;
		LocaleId = localeId;
		UICulture = uiCulture;
		UserLocaleId = userLocaleId;
		UIVersion = uiVersion;
		TimeZoneInfo = timeZoneInfo;
		LayoutsFolder = layoutsFolder;
		ServerReferenceId = serverReferenceId;
		DatabaseName = databaseName;
		ApplicationSecretId = applicationSecretId;
		LastAccessedDate = lastAccessedDate;
		StorageState = storageState;
		ReadOnly = readOnly;
		DateTimeFormatInfo = dateTimeFormatInfo;
		CachedAnonymousAccessMode = cachedAnonymousAccessMode;
	}
}
