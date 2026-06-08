using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "CalendarType", ServerTypeId = "{CD94D520-94F8-4bed-84A2-EA49EEDA9B93}")]
[SubsetCallableType]
public enum SPCalendarType
{
	None = 0,
	Gregorian = 1,
	Japan = 3,
	Taiwan = 4,
	Korea = 5,
	Hijri = 6,
	Thai = 7,
	Hebrew = 8,
	GregorianMEFrench = 9,
	GregorianArabic = 10,
	GregorianXLITEnglish = 11,
	GregorianXLITFrench = 12,
	KoreaJapanLunar = 14,
	ChineseLunar = 15,
	SakaEra = 16,
	UmAlQura = 23
}
