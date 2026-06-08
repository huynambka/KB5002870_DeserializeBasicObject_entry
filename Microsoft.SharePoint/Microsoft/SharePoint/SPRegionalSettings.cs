using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C2 RID: 5570
	[ClientCallableType(Name = "RegionalSettings", ServerTypeId = "84c424a9-a1d6-46ba-8398-c46257ecd25b", SampleUrl = "{apiroot}/web/RegionalSettings")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPRegionalSettings
	{
		// Token: 0x0600E350 RID: 58192 RVA: 0x0059727C File Offset: 0x0059547C
		internal SPRegionalSettings(SPWeb web, int lcid, ushort nTimeZoneID, bool bTime24, short nCalType, short nAdjHijriDays, short nCollation, uint lcidCollation, short nAltCalType, bool nShowWeeks, short nFirstWeekOfYear, uint nFirstDayOfWeek, short nWorkDays, short nWorkDayStartHour, short nWorkDayEndHour, bool bIsUserRegionalSetting)
		{
			this.m_web = web;
			this.m_lcid = lcid;
			this.m_nTimeZoneID = nTimeZoneID;
			this.m_bTime24 = bTime24;
			this.m_nCalendarType = nCalType;
			this.m_nAdjustHijriDays = nAdjHijriDays;
			this.m_nCollation = nCollation;
			this.m_lcidCollation = lcidCollation;
			this.m_nAltCalendarType = nAltCalType;
			this.m_bShowWeeks = nShowWeeks;
			this.m_nFirstWeekOfYear = nFirstWeekOfYear;
			this.m_nFirstDayOfWeek = nFirstDayOfWeek;
			this.m_nWorkDays = nWorkDays;
			this.m_nWorkDayStartHour = nWorkDayStartHour;
			this.m_nWorkDayEndHour = nWorkDayEndHour;
			this.m_bIsUserRegionalSetting = bIsUserRegionalSetting;
		}

		// Token: 0x0600E351 RID: 58193 RVA: 0x0059731C File Offset: 0x0059551C
		public SPRegionalSettings(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException();
			}
			this.m_web = web;
			this.m_lcid = (int)web.RegionalSettings.LocaleId;
			this.m_nTimeZoneID = web.RegionalSettings.TimeZone.ID;
			this.m_bTime24 = web.RegionalSettings.Time24;
			this.m_nCalendarType = web.RegionalSettings.CalendarType;
			this.m_nAdjustHijriDays = web.RegionalSettings.AdjustHijriDays;
			this.m_nCollation = web.RegionalSettings.Collation;
			this.m_lcidCollation = web.RegionalSettings.CollationLCID;
			this.m_nAltCalendarType = web.RegionalSettings.AlternateCalendarType;
			this.m_bShowWeeks = web.RegionalSettings.ShowWeeks;
			this.m_nFirstWeekOfYear = web.RegionalSettings.FirstWeekOfYear;
			this.m_nFirstDayOfWeek = web.RegionalSettings.FirstDayOfWeek;
			this.m_nWorkDays = web.RegionalSettings.WorkDays;
			this.m_nWorkDayStartHour = web.RegionalSettings.WorkDayStartHour;
			this.m_nWorkDayEndHour = web.RegionalSettings.WorkDayEndHour;
			this.m_bIsDirty = true;
		}

		// Token: 0x0600E352 RID: 58194 RVA: 0x00597448 File Offset: 0x00595648
		public SPRegionalSettings(SPWeb web, bool bIsUserRegionalSetting)
			: this(web)
		{
			this.m_bIsUserRegionalSetting = bIsUserRegionalSetting;
		}

		// Token: 0x0600E353 RID: 58195 RVA: 0x00597458 File Offset: 0x00595658
		[ClientCallable]
		internal void Update()
		{
			this.m_web.Update();
		}

		// Token: 0x0600E354 RID: 58196 RVA: 0x00597468 File Offset: 0x00595668
		private static bool IsValidLcid(int lcid)
		{
			CultureInfo cultureInfo = null;
			try
			{
				cultureInfo = CultureInfo.GetCultureInfo(lcid);
			}
			catch
			{
				ULS.SendTraceTag(22369434U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LCID value is invalid and should be ignored: {0}", new object[] { lcid });
			}
			return cultureInfo != null;
		}

		// Token: 0x1700455F RID: 17759
		// (get) Token: 0x0600E355 RID: 58197 RVA: 0x005974C4 File Offset: 0x005956C4
		// (set) Token: 0x0600E356 RID: 58198 RVA: 0x005974CC File Offset: 0x005956CC
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint LocaleId
		{
			get
			{
				return (uint)this.m_lcid;
			}
			set
			{
				if (SPRegionalSettings.IsValidLcid((int)value))
				{
					this.m_bIsDirty = true;
					this.m_lcid = (int)value;
					if (this.m_web != null && !this.m_bIsUserRegionalSetting)
					{
						this.m_web.SetWebLocaleId(this.m_lcid);
					}
				}
			}
		}

		// Token: 0x17004560 RID: 17760
		// (get) Token: 0x0600E357 RID: 58199 RVA: 0x00597505 File Offset: 0x00595705
		// (set) Token: 0x0600E358 RID: 58200 RVA: 0x00597526 File Offset: 0x00595726
		[ClientCallableProperty]
		public SPTimeZone TimeZone
		{
			get
			{
				if (this.m_TimeZone == null)
				{
					this.m_TimeZone = new SPTimeZone(this.m_nTimeZoneID);
				}
				return this.m_TimeZone;
			}
			internal set
			{
				if (value == null)
				{
					this.m_nTimeZoneID = 0;
				}
				else
				{
					this.m_nTimeZoneID = value.ID;
				}
				this.m_bIsDirty = true;
			}
		}

		// Token: 0x17004561 RID: 17761
		// (get) Token: 0x0600E359 RID: 58201 RVA: 0x00597548 File Offset: 0x00595748
		internal DateOptions DateOptions
		{
			get
			{
				if (this.m_DateOptions == null)
				{
					this.m_DateOptions = new DateOptions(this.LocaleId.ToString(CultureInfo.InvariantCulture), (SPCalendarType)this.CalendarType, null, null, this.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), null, null);
				}
				return this.m_DateOptions;
			}
		}

		// Token: 0x17004562 RID: 17762
		// (get) Token: 0x0600E35A RID: 58202 RVA: 0x005975A0 File Offset: 0x005957A0
		internal DateOptions UIDateOptions
		{
			get
			{
				if (this.m_UIDateOptions == null)
				{
					this.m_UIDateOptions = new DateOptions(CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)this.CalendarType, null, null, this.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), null, null);
				}
				return this.m_UIDateOptions;
			}
		}

		// Token: 0x17004563 RID: 17763
		// (get) Token: 0x0600E35B RID: 58203 RVA: 0x005975FA File Offset: 0x005957FA
		// (set) Token: 0x0600E35C RID: 58204 RVA: 0x00597602 File Offset: 0x00595802
		[ClientCallableProperty]
		public short CalendarType
		{
			get
			{
				return this.m_nCalendarType;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nCalendarType = value;
			}
		}

		// Token: 0x17004564 RID: 17764
		// (get) Token: 0x0600E35D RID: 58205 RVA: 0x00597612 File Offset: 0x00595812
		// (set) Token: 0x0600E35E RID: 58206 RVA: 0x0059761A File Offset: 0x0059581A
		[ClientCallableProperty]
		public bool Time24
		{
			get
			{
				return this.m_bTime24;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_bTime24 = value;
			}
		}

		// Token: 0x17004565 RID: 17765
		// (get) Token: 0x0600E35F RID: 58207 RVA: 0x0059762A File Offset: 0x0059582A
		// (set) Token: 0x0600E360 RID: 58208 RVA: 0x00597632 File Offset: 0x00595832
		[ClientCallableProperty]
		public short AdjustHijriDays
		{
			get
			{
				return this.m_nAdjustHijriDays;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nAdjustHijriDays = value;
			}
		}

		// Token: 0x17004566 RID: 17766
		// (get) Token: 0x0600E361 RID: 58209 RVA: 0x00597642 File Offset: 0x00595842
		// (set) Token: 0x0600E362 RID: 58210 RVA: 0x0059764A File Offset: 0x0059584A
		[ClientCallableProperty]
		public short Collation
		{
			get
			{
				return this.m_nCollation;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nCollation = value;
			}
		}

		// Token: 0x17004567 RID: 17767
		// (get) Token: 0x0600E363 RID: 58211 RVA: 0x0059765A File Offset: 0x0059585A
		[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
		public uint CollationLCID
		{
			get
			{
				return this.m_lcidCollation;
			}
		}

		// Token: 0x17004568 RID: 17768
		// (get) Token: 0x0600E364 RID: 58212 RVA: 0x00597662 File Offset: 0x00595862
		internal CultureInfo CollationCultureInfo
		{
			get
			{
				if (this.m_ciCollation == null)
				{
					this.m_ciCollation = new CultureInfo((int)this.m_lcidCollation);
				}
				return this.m_ciCollation;
			}
		}

		// Token: 0x17004569 RID: 17769
		// (get) Token: 0x0600E365 RID: 58213 RVA: 0x00597683 File Offset: 0x00595883
		// (set) Token: 0x0600E366 RID: 58214 RVA: 0x0059768B File Offset: 0x0059588B
		[ClientCallableProperty]
		public short AlternateCalendarType
		{
			get
			{
				return this.m_nAltCalendarType;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nAltCalendarType = value;
			}
		}

		// Token: 0x1700456A RID: 17770
		// (get) Token: 0x0600E367 RID: 58215 RVA: 0x0059769B File Offset: 0x0059589B
		// (set) Token: 0x0600E368 RID: 58216 RVA: 0x005976A3 File Offset: 0x005958A3
		[ClientCallableProperty]
		public bool ShowWeeks
		{
			get
			{
				return this.m_bShowWeeks;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_bShowWeeks = value;
			}
		}

		// Token: 0x1700456B RID: 17771
		// (get) Token: 0x0600E369 RID: 58217 RVA: 0x005976B3 File Offset: 0x005958B3
		// (set) Token: 0x0600E36A RID: 58218 RVA: 0x005976BB File Offset: 0x005958BB
		[ClientCallableProperty]
		public short FirstWeekOfYear
		{
			get
			{
				return this.m_nFirstWeekOfYear;
			}
			set
			{
				if (value >= 0 && value <= 2)
				{
					this.m_bIsDirty = true;
					this.m_nFirstWeekOfYear = value;
					return;
				}
				throw new ArgumentException("FirstWeekOfYearOutOfRange");
			}
		}

		// Token: 0x1700456C RID: 17772
		// (get) Token: 0x0600E36B RID: 58219 RVA: 0x005976DE File Offset: 0x005958DE
		// (set) Token: 0x0600E36C RID: 58220 RVA: 0x005976E6 File Offset: 0x005958E6
		[ClientCallableProperty]
		public short WorkDays
		{
			get
			{
				return this.m_nWorkDays;
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nWorkDays = value;
			}
		}

		// Token: 0x1700456D RID: 17773
		// (get) Token: 0x0600E36D RID: 58221 RVA: 0x005976F6 File Offset: 0x005958F6
		// (set) Token: 0x0600E36E RID: 58222 RVA: 0x00597704 File Offset: 0x00595904
		[ClientCallableProperty]
		public short WorkDayStartHour
		{
			get
			{
				return this.CheckConvertWorkDayHour(this.m_nWorkDayStartHour);
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nWorkDayStartHour = this.CheckConvertWorkDayHour(value);
			}
		}

		// Token: 0x1700456E RID: 17774
		// (get) Token: 0x0600E36F RID: 58223 RVA: 0x0059771A File Offset: 0x0059591A
		// (set) Token: 0x0600E370 RID: 58224 RVA: 0x00597728 File Offset: 0x00595928
		[ClientCallableProperty]
		public short WorkDayEndHour
		{
			get
			{
				return this.CheckConvertWorkDayHour(this.m_nWorkDayEndHour);
			}
			set
			{
				this.m_bIsDirty = true;
				this.m_nWorkDayEndHour = this.CheckConvertWorkDayHour(value);
			}
		}

		// Token: 0x0600E371 RID: 58225 RVA: 0x00597740 File Offset: 0x00595940
		private short CheckConvertWorkDayHour(short nWorkDayHour)
		{
			if (!SPKillSwitch.IsActivated(SPRegionalSettings.TimeAdjustmentKillSwitch, "3/15/2016", "TimeAdjustmentKillSitch") && nWorkDayHour > 0 && nWorkDayHour < 24)
			{
				ULS.SendTraceTag(18404429U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WorkDayStartHour value is invalid and will be converted to minutes: {0}.", new object[] { nWorkDayHour });
				nWorkDayHour *= 60;
			}
			return nWorkDayHour;
		}

		// Token: 0x0600E372 RID: 58226 RVA: 0x0059779B File Offset: 0x0059599B
		internal void SetCollationLCID(uint lcidCollation)
		{
			this.m_lcidCollation = lcidCollation;
		}

		// Token: 0x0600E373 RID: 58227 RVA: 0x005977A4 File Offset: 0x005959A4
		private string GetLocaleInfo(ushort LCType)
		{
			if (this.m_LocaleInfoObj == null)
			{
				this.m_LocaleInfoObj = (object[,])this.m_web.Request.ListRegionalOptions(3U, 50U, this.m_web.Site.CompatibilityLevel, this.m_web.Url);
			}
			int length = this.m_LocaleInfoObj.GetLength(1);
			int num = 0;
			for (int i = 0; i < length; i++)
			{
				if (Convert.ToUInt16(this.m_LocaleInfoObj[0, i], CultureInfo.InvariantCulture) == LCType)
				{
					num = i;
					break;
				}
			}
			return (string)this.m_LocaleInfoObj[1, num];
		}

		// Token: 0x1700456F RID: 17775
		// (get) Token: 0x0600E374 RID: 58228 RVA: 0x0059783D File Offset: 0x00595A3D
		[ClientCallableProperty]
		public string AM
		{
			get
			{
				return this.GetLocaleInfo(40);
			}
		}

		// Token: 0x17004570 RID: 17776
		// (get) Token: 0x0600E375 RID: 58229 RVA: 0x00597847 File Offset: 0x00595A47
		[ClientCallableProperty]
		public string PM
		{
			get
			{
				return this.GetLocaleInfo(41);
			}
		}

		// Token: 0x17004571 RID: 17777
		// (get) Token: 0x0600E376 RID: 58230 RVA: 0x00597851 File Offset: 0x00595A51
		[ClientCallableProperty]
		public string DateSeparator
		{
			get
			{
				return this.GetLocaleInfo(29);
			}
		}

		// Token: 0x17004572 RID: 17778
		// (get) Token: 0x0600E377 RID: 58231 RVA: 0x0059785C File Offset: 0x00595A5C
		[ClientCallableProperty]
		public string TimeSeparator
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPRegionalSettings.s_guidSupportNewTimeSeparator, "09/26/2018", "Support new TimeSeparator ."))
				{
					string text = this.GetLocaleInfo(30);
					if ((SPKillSwitch.IsActivated(SPRegionalSettings.s_guidLimitToLocale, "09/26/2018", "Support new TimeSeparator .") || this.m_lcid == 1035 || this.m_lcid == 1044 || this.m_lcid == 6170 || this.m_lcid == 9242 || this.m_lcid == 11290) && text == "." && text == this.DateSeparator)
					{
						text = ":";
					}
					return text;
				}
				return this.GetLocaleInfo(30);
			}
		}

		// Token: 0x17004573 RID: 17779
		// (get) Token: 0x0600E378 RID: 58232 RVA: 0x0059790D File Offset: 0x00595B0D
		[ClientCallableProperty]
		public string DecimalSeparator
		{
			get
			{
				return this.GetLocaleInfo(14);
			}
		}

		// Token: 0x17004574 RID: 17780
		// (get) Token: 0x0600E379 RID: 58233 RVA: 0x00597917 File Offset: 0x00595B17
		[ClientCallableProperty]
		public string ThousandSeparator
		{
			get
			{
				return this.GetLocaleInfo(15);
			}
		}

		// Token: 0x17004575 RID: 17781
		// (get) Token: 0x0600E37A RID: 58234 RVA: 0x00597921 File Offset: 0x00595B21
		[ClientCallableProperty]
		public string ListSeparator
		{
			get
			{
				return this.GetLocaleInfo(12);
			}
		}

		// Token: 0x17004576 RID: 17782
		// (get) Token: 0x0600E37B RID: 58235 RVA: 0x0059792B File Offset: 0x00595B2B
		[ClientCallableProperty]
		public string DigitGrouping
		{
			get
			{
				return this.GetLocaleInfo(16);
			}
		}

		// Token: 0x17004577 RID: 17783
		// (get) Token: 0x0600E37C RID: 58236 RVA: 0x00597935 File Offset: 0x00595B35
		[ClientCallableProperty]
		public string PositiveSign
		{
			get
			{
				return this.GetLocaleInfo(80);
			}
		}

		// Token: 0x17004578 RID: 17784
		// (get) Token: 0x0600E37D RID: 58237 RVA: 0x0059793F File Offset: 0x00595B3F
		[ClientCallableProperty]
		public string NegativeSign
		{
			get
			{
				return this.GetLocaleInfo(81);
			}
		}

		// Token: 0x17004579 RID: 17785
		// (get) Token: 0x0600E37E RID: 58238 RVA: 0x00597949 File Offset: 0x00595B49
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint NegNumberMode
		{
			get
			{
				return (uint)Convert.ToUInt16(this.GetLocaleInfo(4112));
			}
		}

		// Token: 0x1700457A RID: 17786
		// (get) Token: 0x0600E37F RID: 58239 RVA: 0x0059795B File Offset: 0x00595B5B
		[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
		public uint DateFormat
		{
			get
			{
				return (uint)Convert.ToUInt16(this.GetLocaleInfo(33));
			}
		}

		// Token: 0x1700457B RID: 17787
		// (get) Token: 0x0600E380 RID: 58240 RVA: 0x0059796A File Offset: 0x00595B6A
		// (set) Token: 0x0600E381 RID: 58241 RVA: 0x005979A3 File Offset: 0x00595BA3
		[ClientCallableProperty(RESTfulPropertyType = typeof(int))]
		public uint FirstDayOfWeek
		{
			get
			{
				if (this.m_nFirstDayOfWeek < 0U || this.m_nFirstDayOfWeek > 6U)
				{
					this.m_nFirstDayOfWeek = (uint)((Convert.ToInt16(this.GetLocaleInfo(4108), CultureInfo.InvariantCulture) + 1) % 7);
				}
				return this.m_nFirstDayOfWeek;
			}
			set
			{
				if (value >= 0U && value <= 6U)
				{
					this.m_bIsDirty = true;
					this.m_nFirstDayOfWeek = value;
					return;
				}
				throw new ArgumentException("FirstDayOfWeekOutOfRange");
			}
		}

		// Token: 0x1700457C RID: 17788
		// (get) Token: 0x0600E382 RID: 58242 RVA: 0x005979C6 File Offset: 0x00595BC6
		[ClientCallableProperty(SetProperty = false, RESTfulPropertyType = typeof(int))]
		public uint TimeMarkerPosition
		{
			get
			{
				return (uint)Convert.ToUInt16(this.GetLocaleInfo(4101));
			}
		}

		// Token: 0x1700457D RID: 17789
		// (get) Token: 0x0600E383 RID: 58243 RVA: 0x005979D8 File Offset: 0x00595BD8
		[ClientCallableProperty]
		public SPLanguageCollection InstalledLanguages
		{
			get
			{
				return SPLanguageSettings.GetInstalledLanguages(this.m_web.Request, this.m_web.Url, this.m_web.Site.CompatibilityLevel, (uint)CultureInfo.CurrentUICulture.LCID);
			}
		}

		// Token: 0x1700457E RID: 17790
		// (get) Token: 0x0600E384 RID: 58244 RVA: 0x00597A0F File Offset: 0x00595C0F
		[Obsolete("Use SPLanguageSettings::GetGlobalInstalledLanguages instead")]
		[SubsetCallableIncludeObsoleteMember]
		public static SPLanguageCollection GlobalInstalledLanguages
		{
			get
			{
				return SPLanguageSettings.GetGlobalInstalledLanguages(SPUtility.ContextCompatibilityLevel);
			}
		}

		// Token: 0x1700457F RID: 17791
		// (get) Token: 0x0600E385 RID: 58245 RVA: 0x00597A1C File Offset: 0x00595C1C
		public static SPLanguage GlobalServerLanguage
		{
			get
			{
				SPLanguage serverLanguage;
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					serverLanguage = SPRegionalSettings.GetServerLanguage(requestAny.Request, null, 0U);
				}
				return serverLanguage;
			}
		}

		// Token: 0x17004580 RID: 17792
		// (get) Token: 0x0600E386 RID: 58246 RVA: 0x00597A5C File Offset: 0x00595C5C
		public static SPTimeZoneCollection GlobalTimeZones
		{
			get
			{
				object[,] regionalOptions;
				using (SPRequestAny requestAny = SPFarm.RequestAny)
				{
					regionalOptions = SPRegionalSettings.GetRegionalOptions(requestAny.Request, null, SPRegionalSettingsType.TimeZones, 0U);
				}
				return new SPTimeZoneCollection(regionalOptions);
			}
		}

		// Token: 0x0600E387 RID: 58247 RVA: 0x00597AA0 File Offset: 0x00595CA0
		internal object[,] GetCurrencyList()
		{
			return (object[,])this.m_web.Request.ListRegionalOptions(4U, 0U, this.m_web.Site.CompatibilityLevel, this.m_web.Url);
		}

		// Token: 0x0600E388 RID: 58248 RVA: 0x00597AE4 File Offset: 0x00595CE4
		internal static SPLanguage GetServerLanguage(SPRequest req, string url, uint language)
		{
			SPLanguage splanguage = SPRegionalSettings.s_serverLanguageCache[language];
			if (splanguage == null)
			{
				object[,] array = (object[,])req.ListRegionalOptions(2U, 3U, 15, url);
				int num = Convert.ToInt32(array[0, 0], CultureInfo.InvariantCulture);
				string text = Convert.ToString(array[1, 0], CultureInfo.InvariantCulture);
				string text2 = null;
				req.GetLanguageTag((uint)num, out text2);
				splanguage = new SPLanguage(num, text, text2);
				SPRegionalSettings.s_serverLanguageCache[language] = splanguage;
			}
			return splanguage;
		}

		// Token: 0x17004581 RID: 17793
		// (get) Token: 0x0600E389 RID: 58249 RVA: 0x00597B5A File Offset: 0x00595D5A
		public SPLanguage ServerLanguage
		{
			get
			{
				return SPRegionalSettings.GetServerLanguage(this.m_web.Request, this.m_web.Url, this.m_web.Language);
			}
		}

		// Token: 0x17004582 RID: 17794
		// (get) Token: 0x0600E38A RID: 58250 RVA: 0x00597B84 File Offset: 0x00595D84
		[ClientCallableProperty]
		public SPTimeZoneCollection TimeZones
		{
			get
			{
				object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(this.m_web, SPRegionalSettingsType.TimeZones, 0U);
				return new SPTimeZoneCollection(regionalOptions);
			}
		}

		// Token: 0x17004583 RID: 17795
		// (get) Token: 0x0600E38B RID: 58251 RVA: 0x00597BA8 File Offset: 0x00595DA8
		public SPLocaleCollection Locales
		{
			get
			{
				object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(this.m_web, SPRegionalSettingsType.Locales, 0U);
				return new SPLocaleCollection(regionalOptions);
			}
		}

		// Token: 0x17004584 RID: 17796
		// (get) Token: 0x0600E38C RID: 58252 RVA: 0x00597BC9 File Offset: 0x00595DC9
		[ClientCallableProperty]
		public bool IsRightToLeft
		{
			get
			{
				this.InitLanguageAttributes();
				return this.m_bIsRTL;
			}
		}

		// Token: 0x17004585 RID: 17797
		// (get) Token: 0x0600E38D RID: 58253 RVA: 0x00597BD7 File Offset: 0x00595DD7
		[ClientCallableProperty]
		public bool IsUIRightToLeft
		{
			get
			{
				this.InitLanguageAttributes();
				return this.m_bIsUIRTL;
			}
		}

		// Token: 0x17004586 RID: 17798
		// (get) Token: 0x0600E38E RID: 58254 RVA: 0x00597BE5 File Offset: 0x00595DE5
		[ClientCallableProperty]
		public bool IsEastAsia
		{
			get
			{
				this.InitLanguageAttributes();
				return this.m_bIsEastAsia;
			}
		}

		// Token: 0x17004587 RID: 17799
		// (get) Token: 0x0600E38F RID: 58255 RVA: 0x00597BF3 File Offset: 0x00595DF3
		// (set) Token: 0x0600E390 RID: 58256 RVA: 0x00597C1F File Offset: 0x00595E1F
		internal bool IsDirty
		{
			get
			{
				return this.m_bIsDirty || (this.m_TimeZone != null && this.m_TimeZone.ID != this.m_nTimeZoneID);
			}
			set
			{
				this.m_bIsDirty = value;
				if (!value && this.m_TimeZone != null)
				{
					this.m_nTimeZoneID = this.m_TimeZone.ID;
				}
			}
		}

		// Token: 0x17004588 RID: 17800
		// (get) Token: 0x0600E391 RID: 58257 RVA: 0x00597C44 File Offset: 0x00595E44
		// (set) Token: 0x0600E392 RID: 58258 RVA: 0x00597C4C File Offset: 0x00595E4C
		internal bool IsUserRegionalSetting
		{
			get
			{
				return this.m_bIsUserRegionalSetting;
			}
			set
			{
				this.m_bIsUserRegionalSetting = value;
			}
		}

		// Token: 0x0600E393 RID: 58259 RVA: 0x00597C58 File Offset: 0x00595E58
		public int GetDefaultCollation(int lcid)
		{
			object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(this.m_web, SPRegionalSettingsType.Collations, (uint)lcid);
			return Convert.ToInt32(regionalOptions[0, 0], CultureInfo.InvariantCulture);
		}

		// Token: 0x0600E394 RID: 58260 RVA: 0x00597C88 File Offset: 0x00595E88
		public bool GetDefaultTime24(uint lcid)
		{
			int num;
			this.m_web.Request.GetLanguageAttributes(lcid, out num);
			return (num & 1) != 0;
		}

		// Token: 0x0600E395 RID: 58261 RVA: 0x00597CB0 File Offset: 0x00595EB0
		internal static bool GetDefaultTime24Static(uint lcid)
		{
			int num;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				requestAny.Request.GetLanguageAttributes(lcid, out num);
			}
			return (num & 1) != 0;
		}

		// Token: 0x0600E396 RID: 58262 RVA: 0x00597CF8 File Offset: 0x00595EF8
		public int GetDefaultCalendarType(int localeId)
		{
			object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(this.m_web, SPRegionalSettingsType.CalendarType, (uint)localeId);
			return Convert.ToInt32(regionalOptions[0, 0], CultureInfo.InvariantCulture);
		}

		// Token: 0x0600E397 RID: 58263 RVA: 0x00597D28 File Offset: 0x00595F28
		public static ushort GetTimeZoneIDByKeyName(string keyName)
		{
			if (SPRegionalSettings.s_timeZoneConversionCache == null)
			{
				using (SPRegionalSettings.s_tzKeyNameLock.AcquireWriterLock())
				{
					if (SPRegionalSettings.s_timeZoneConversionCache == null)
					{
						SPTimeZoneCollection globalTimeZones = SPRegionalSettings.GlobalTimeZones;
						Dictionary<string, ushort> dictionary = new Dictionary<string, ushort>(globalTimeZones.Count);
						foreach (object obj in globalTimeZones)
						{
							SPTimeZone sptimeZone = (SPTimeZone)obj;
							if (!string.IsNullOrEmpty(sptimeZone.KeyName))
							{
								dictionary[sptimeZone.KeyName] = sptimeZone.ID;
							}
						}
						SPRegionalSettings.s_timeZoneConversionCache = dictionary;
					}
				}
			}
			return SPRegionalSettings.s_timeZoneConversionCache[keyName];
		}

		// Token: 0x0600E398 RID: 58264 RVA: 0x00597DF4 File Offset: 0x00595FF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public ushort GetTimeZoneID(SPTimeZoneInformation tzi)
		{
			int[] array = new int[3];
			ushort[] array2 = new ushort[8];
			ushort[] array3 = new ushort[8];
			array[0] = tzi.Bias;
			array[1] = tzi.StandardBias;
			array[2] = tzi.DaylightBias;
			array2[0] = tzi.StandardDate.Year;
			array2[1] = tzi.StandardDate.Month;
			array2[2] = tzi.StandardDate.DayOfWeek;
			array2[3] = tzi.StandardDate.Day;
			array2[4] = tzi.StandardDate.Hour;
			array2[5] = tzi.StandardDate.Minute;
			array2[6] = tzi.StandardDate.Second;
			array2[7] = tzi.StandardDate.Milliseconds;
			array3[0] = tzi.DaylightDate.Year;
			array3[1] = tzi.DaylightDate.Month;
			array3[2] = tzi.DaylightDate.DayOfWeek;
			array3[3] = tzi.DaylightDate.Day;
			array3[4] = tzi.DaylightDate.Hour;
			array3[5] = tzi.DaylightDate.Minute;
			array3[6] = tzi.DaylightDate.Second;
			array3[7] = tzi.DaylightDate.Milliseconds;
			ushort maxValue = ushort.MaxValue;
			object obj = array;
			object obj2 = array2;
			object obj3 = array3;
			string text = null;
			this.m_web.Request.GetTimeZoneInfo((int)this.m_web.Language, ref maxValue, ref obj, ref obj2, ref obj3, out text, out text);
			return maxValue;
		}

		// Token: 0x0600E399 RID: 58265 RVA: 0x00597FA0 File Offset: 0x005961A0
		internal static object[,] GetLocaleInfo(SPWeb web)
		{
			return SPRegionalSettings.GetRegionalOptions(web, SPRegionalSettingsType.Locales, 50U);
		}

		// Token: 0x0600E39A RID: 58266 RVA: 0x00597FB8 File Offset: 0x005961B8
		private int GetLanguageAttributes(uint lcid)
		{
			int num;
			this.m_web.Request.GetLanguageAttributes(lcid, out num);
			return num;
		}

		// Token: 0x0600E39B RID: 58267 RVA: 0x00597FDC File Offset: 0x005961DC
		private void InitLanguageAttributes()
		{
			if (this.m_bLangAttribsInited)
			{
				return;
			}
			this.m_nLangAttributes = this.GetLanguageAttributes((uint)this.m_web.Locale.LCID);
			this.m_bIsRTL = (this.m_nLangAttributes & 2) != 0;
			this.m_bIsEastAsia = (this.m_nLangAttributes & 4) != 0;
			this.m_nUILangAttributes = ((this.m_web.Language == (uint)this.m_web.Locale.LCID) ? this.m_nLangAttributes : this.GetLanguageAttributes(this.m_web.Language));
			this.m_bIsUIRTL = (this.m_nUILangAttributes & 2) != 0;
			this.m_bLangAttribsInited = true;
		}

		// Token: 0x0600E39C RID: 58268 RVA: 0x00598090 File Offset: 0x00596290
		private static object[,] GetRegionalOptions(SPWeb web, SPRegionalSettingsType dwType, uint dwOption)
		{
			return (object[,])web.Request.ListRegionalOptions((uint)dwType, dwOption, web.Site.CompatibilityLevel, web.Url);
		}

		// Token: 0x0600E39D RID: 58269 RVA: 0x005980C4 File Offset: 0x005962C4
		internal static object[,] GetRegionalOptions(SPRequest req, string url, SPRegionalSettingsType dwType, uint dwOption)
		{
			return (object[,])req.ListRegionalOptions((uint)dwType, dwOption, 0, url);
		}

		// Token: 0x0600E39E RID: 58270 RVA: 0x005980E2 File Offset: 0x005962E2
		public static bool IsRightToLeftLocale(int LocaleId)
		{
			return LocaleId == 1025 || LocaleId == 1037;
		}

		// Token: 0x04008F1D RID: 36637
		private static SPVolatileCache<uint, SPLanguage> s_serverLanguageCache = new SPVolatileCache<uint, SPLanguage>();

		// Token: 0x04008F1E RID: 36638
		private static SPReaderWriterLock s_tzKeyNameLock = new SPReaderWriterLock("TimeZoneKeyNameToTzid");

		// Token: 0x04008F1F RID: 36639
		private static Dictionary<string, ushort> s_timeZoneConversionCache;

		// Token: 0x04008F20 RID: 36640
		private static readonly Guid TimeAdjustmentKillSwitch = new Guid("1703371C-FF07-47CE-B5D8-F570D91433B0");

		// Token: 0x04008F21 RID: 36641
		private static readonly Guid s_guidSupportNewTimeSeparator = new Guid("A47C03AF-0A2E-41A3-8612-3C5391B14F0A");

		// Token: 0x04008F22 RID: 36642
		private static readonly Guid s_guidLimitToLocale = new Guid("A47C03AF-0A2E-41A3-8612-3C5391B14F0A");

		// Token: 0x04008F23 RID: 36643
		private SPWeb m_web;

		// Token: 0x04008F24 RID: 36644
		private int m_lcid;

		// Token: 0x04008F25 RID: 36645
		private ushort m_nTimeZoneID;

		// Token: 0x04008F26 RID: 36646
		private SPTimeZone m_TimeZone;

		// Token: 0x04008F27 RID: 36647
		private DateOptions m_DateOptions;

		// Token: 0x04008F28 RID: 36648
		private DateOptions m_UIDateOptions;

		// Token: 0x04008F29 RID: 36649
		private bool m_bTime24;

		// Token: 0x04008F2A RID: 36650
		private short m_nCalendarType;

		// Token: 0x04008F2B RID: 36651
		private short m_nAdjustHijriDays;

		// Token: 0x04008F2C RID: 36652
		private short m_nCollation;

		// Token: 0x04008F2D RID: 36653
		private uint m_lcidCollation;

		// Token: 0x04008F2E RID: 36654
		private CultureInfo m_ciCollation;

		// Token: 0x04008F2F RID: 36655
		private short m_nAltCalendarType;

		// Token: 0x04008F30 RID: 36656
		private bool m_bShowWeeks;

		// Token: 0x04008F31 RID: 36657
		private short m_nFirstWeekOfYear;

		// Token: 0x04008F32 RID: 36658
		private uint m_nFirstDayOfWeek;

		// Token: 0x04008F33 RID: 36659
		private short m_nWorkDays;

		// Token: 0x04008F34 RID: 36660
		private short m_nWorkDayStartHour = 8;

		// Token: 0x04008F35 RID: 36661
		private short m_nWorkDayEndHour = 17;

		// Token: 0x04008F36 RID: 36662
		private object[,] m_LocaleInfoObj;

		// Token: 0x04008F37 RID: 36663
		private int m_nLangAttributes;

		// Token: 0x04008F38 RID: 36664
		private int m_nUILangAttributes;

		// Token: 0x04008F39 RID: 36665
		private bool m_bIsRTL;

		// Token: 0x04008F3A RID: 36666
		private bool m_bIsUIRTL;

		// Token: 0x04008F3B RID: 36667
		private bool m_bIsEastAsia;

		// Token: 0x04008F3C RID: 36668
		private bool m_bLangAttribsInited;

		// Token: 0x04008F3D RID: 36669
		private bool m_bIsDirty;

		// Token: 0x04008F3E RID: 36670
		private bool m_bIsUserRegionalSetting;
	}
}
