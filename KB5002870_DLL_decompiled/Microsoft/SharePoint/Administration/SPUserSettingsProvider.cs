using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPUserSettingsProvider
{
	internal SPUserSettingsProviderDefinition ProviderDefinition { get; set; }

	public abstract string Name { get; }

	public Guid ProviderIdentifier { get; internal set; }

	public string DisplayName => ProviderDefinition.DisplayName;

	protected abstract bool FillProviderContext(SPUser user, out object providerContext);

	protected abstract bool FillUserSettingsEditorUri(object providerContext, SPUser user, string source, out string userSettingsEditorUri);

	protected abstract bool FillIsUserSettingsInitialized(object providerContext, SPUser user, out bool isUserSettingsInitialized);

	protected abstract bool FillUserSettingsPropertyValue(object providerContext, SPUser user, SPUserSettingsProperty usProperty, out object value);

	protected abstract bool FillIsUserSettingsPropertyEditable(object providerContext, SPUser user, SPUserSettingsProperty usProperty, out bool isUserEditable);

	protected abstract bool UpdateUserSettingsProperties(object providerContext, SPUser user, SPUserSettingsProperty[] usProperty, object[] values);

	public abstract bool IsValid();

	public string GetUserSettingsEditorUri(object providerContext, SPUser user, Uri sourceUri)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		string userSettingsEditorUri;
		using (new SPMonitoredScope("SPUserSettingsProvider.FillUserSettingsEditorUri"))
		{
			try
			{
				if (!FillUserSettingsEditorUri(providerContext, user, (sourceUri != null) ? sourceUri.ToString() : null, out userSettingsEditorUri))
				{
					userSettingsEditorUri = string.Empty;
					return userSettingsEditorUri;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820577u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving User Settings Editor Uri from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
		return userSettingsEditorUri;
	}

	public bool IsUserSettingsInitialized(object providerContext, SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		bool isUserSettingsInitialized;
		using (new SPMonitoredScope("SPUserSettingsProvider.FillIsUserSettingsInitialized"))
		{
			try
			{
				if (!FillIsUserSettingsInitialized(providerContext, user, out isUserSettingsInitialized))
				{
					isUserSettingsInitialized = false;
					return isUserSettingsInitialized;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820578u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving IsUserSettingsInitialized from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
		return isUserSettingsInitialized;
	}

	public bool IsUserEditable(object providerContext, SPUser user, SPUserSettingsProperty property)
	{
		bool isUserEditable;
		using (new SPMonitoredScope("SPUserSettingsProvider.FillIsUserSettingsPropertyEditable"))
		{
			try
			{
				if (!FillIsUserSettingsPropertyEditable(providerContext, user, property, out isUserEditable))
				{
					isUserEditable = false;
					return isUserEditable;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1574095u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving IsUserSettingsPropertyEditable from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
		return isUserEditable;
	}

	public SPRegionalSettings GetUserRegionalSettings(object providerContext, SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!IsUserSettingsInitialized(providerContext, user))
		{
			return null;
		}
		SPRegionalSettings sPRegionalSettings = null;
		using (new SPMonitoredScope("FillUserRegionalSettings"))
		{
			try
			{
				if (!FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings, out var value) || (bool)value)
				{
					return sPRegionalSettings;
				}
				if (FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_TimeZone, out var value2) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_Use24HourFormat, out var value3) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_LocaleId, out var value4) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_AdjustHijriDays, out var value5) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_CalendarType, out var value6) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_AlternateCalendarType, out var value7) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_ShowWeekNumber, out var value8) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDays, out var value9) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDayStartHour, out var value10) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDayEndHour, out var value11) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FirstDayOfWeek, out var value12) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FirstWeekOfYear, out var value13))
				{
					sPRegionalSettings = ((user.RegionalSettings == null) ? new SPRegionalSettings(user.ParentWeb) : new SPRegionalSettings(user.ParentWeb, (int)user.RegionalSettings.LocaleId, user.RegionalSettings.TimeZone.ID, user.RegionalSettings.Time24, user.RegionalSettings.CalendarType, user.RegionalSettings.AdjustHijriDays, user.RegionalSettings.Collation, user.RegionalSettings.CollationLCID, user.RegionalSettings.AlternateCalendarType, user.RegionalSettings.ShowWeeks, user.RegionalSettings.FirstWeekOfYear, user.RegionalSettings.FirstDayOfWeek, user.RegionalSettings.WorkDays, user.RegionalSettings.WorkDayStartHour, user.RegionalSettings.WorkDayEndHour, user.RegionalSettings.IsUserRegionalSetting));
					if (value != null)
					{
						sPRegionalSettings.IsUserRegionalSetting = !(bool)value;
					}
					if (value2 != null)
					{
						sPRegionalSettings.TimeZone = (SPTimeZone)value2;
					}
					if (value3 != null)
					{
						sPRegionalSettings.Time24 = (bool)value3;
					}
					if (value4 != null)
					{
						sPRegionalSettings.LocaleId = Convert.ToUInt32(value4, CultureInfo.InvariantCulture);
					}
					if (value5 != null)
					{
						sPRegionalSettings.AdjustHijriDays = Convert.ToInt16(value5, CultureInfo.InvariantCulture);
					}
					if (value6 != null)
					{
						sPRegionalSettings.CalendarType = Convert.ToInt16(value6, CultureInfo.InvariantCulture);
					}
					if (value7 != null)
					{
						sPRegionalSettings.AlternateCalendarType = Convert.ToInt16(value7, CultureInfo.InvariantCulture);
					}
					if (value8 != null)
					{
						sPRegionalSettings.ShowWeeks = (bool)value8;
					}
					if (value9 != null)
					{
						sPRegionalSettings.WorkDays = Convert.ToInt16(value9, CultureInfo.InvariantCulture);
					}
					if (value10 != null)
					{
						sPRegionalSettings.WorkDayStartHour = Convert.ToInt16(value10, CultureInfo.InvariantCulture);
					}
					if (value11 != null)
					{
						sPRegionalSettings.WorkDayEndHour = Convert.ToInt16(value11, CultureInfo.InvariantCulture);
					}
					if (value12 != null)
					{
						sPRegionalSettings.FirstDayOfWeek = Convert.ToUInt32(value12, CultureInfo.InvariantCulture);
					}
					if (value13 != null)
					{
						sPRegionalSettings.FirstWeekOfYear = Convert.ToInt16(value13, CultureInfo.InvariantCulture);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820579u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving user's regional settings from provider '{0}'", ProviderDefinition.DisplayName, ex);
				throw;
			}
		}
		return sPRegionalSettings;
	}

	public SPLanguageSettings GetUserLanguageSettings(object providerContext, SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!IsUserSettingsInitialized(providerContext, user))
		{
			return null;
		}
		SPLanguageSettings sPLanguageSettings = null;
		using (new SPMonitoredScope("SPUserSettingsProvider.FillUserLanguageSettings"))
		{
			try
			{
				if (FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages, out var value) && FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages, out var value2))
				{
					sPLanguageSettings = new SPLanguageSettings();
					string text = value as string;
					string text2 = value2 as string;
					if (!string.IsNullOrEmpty(text))
					{
						sPLanguageSettings.MUILanguages = SPUtility.CreateLanguageCollectionFromBcp47String(text);
					}
					if (!string.IsNullOrEmpty(text2))
					{
						sPLanguageSettings.ContentLanguages = SPUtility.CreateLanguageCollectionFromBcp47String(text2);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(820608u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving user's language settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
		return sPLanguageSettings;
	}

	public void UpdateUserRegionalSettings(object providerContext, SPUser user, SPRegionalSettings regionalSettings)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserRegionalSettings"))
		{
			try
			{
				List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
				List<object> list2 = new List<object>();
				if (regionalSettings == null)
				{
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings))
					{
						list.Add(SPUserSettingsProperty.Regional_FollowWebSettings);
						list2.Add(true);
					}
				}
				else
				{
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings))
					{
						list.Add(SPUserSettingsProperty.Regional_FollowWebSettings);
						list2.Add(false);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_TimeZone))
					{
						list.Add(SPUserSettingsProperty.Regional_TimeZone);
						list2.Add(regionalSettings.TimeZone);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_Use24HourFormat))
					{
						list.Add(SPUserSettingsProperty.Regional_Use24HourFormat);
						list2.Add(regionalSettings.Time24);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_LocaleId))
					{
						list.Add(SPUserSettingsProperty.Regional_LocaleId);
						list2.Add(regionalSettings.LocaleId);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_AdjustHijriDays))
					{
						list.Add(SPUserSettingsProperty.Regional_AdjustHijriDays);
						list2.Add(regionalSettings.AdjustHijriDays);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_CalendarType))
					{
						list.Add(SPUserSettingsProperty.Regional_CalendarType);
						list2.Add(regionalSettings.CalendarType);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_AlternateCalendarType))
					{
						list.Add(SPUserSettingsProperty.Regional_AlternateCalendarType);
						list2.Add(regionalSettings.AlternateCalendarType);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_ShowWeekNumber))
					{
						list.Add(SPUserSettingsProperty.Regional_ShowWeekNumber);
						list2.Add(regionalSettings.ShowWeeks);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDays))
					{
						list.Add(SPUserSettingsProperty.Regional_WorkDays);
						list2.Add(regionalSettings.WorkDays);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDayStartHour))
					{
						list.Add(SPUserSettingsProperty.Regional_WorkDayStartHour);
						list2.Add(regionalSettings.WorkDayStartHour);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDayEndHour))
					{
						list.Add(SPUserSettingsProperty.Regional_WorkDayEndHour);
						list2.Add(regionalSettings.WorkDayEndHour);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FirstDayOfWeek))
					{
						list.Add(SPUserSettingsProperty.Regional_FirstDayOfWeek);
						list2.Add(regionalSettings.FirstDayOfWeek);
					}
					if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FirstWeekOfYear))
					{
						list.Add(SPUserSettingsProperty.Regional_FirstWeekOfYear);
						list2.Add(regionalSettings.FirstWeekOfYear);
					}
				}
				list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
				list2.Add(true);
				UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1574096u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's regional settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
	}

	public void UpdateUserDisplayLanguageSettings(object providerContext, SPUser user, string muiLanguages)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserDisplayLanguageSettings"))
		{
			try
			{
				muiLanguages = ValidateBcp47String(muiLanguages);
				List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
				List<object> list2 = new List<object>();
				if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages))
				{
					list.Add(SPUserSettingsProperty.Language_DisplayLanguages);
					list2.Add(muiLanguages);
					list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
					list2.Add(true);
					UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2127122u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
	}

	public void UpdateUserContentLanguageSettings(object providerContext, SPUser user, string contentLanguages)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserContentLanguageSettings"))
		{
			try
			{
				contentLanguages = ValidateBcp47String(contentLanguages);
				List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
				List<object> list2 = new List<object>();
				if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages))
				{
					list.Add(SPUserSettingsProperty.Language_ContentLanguages);
					list2.Add(contentLanguages);
					list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
					list2.Add(true);
					UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2127123u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
	}

	public void UpdateUserLanguageSettings(object providerContext, SPUser user, string muiLanguages, string contentLanguages)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserLanguageSettings"))
		{
			try
			{
				muiLanguages = ValidateBcp47String(muiLanguages);
				contentLanguages = ValidateBcp47String(contentLanguages);
				List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
				List<object> list2 = new List<object>();
				if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages))
				{
					list.Add(SPUserSettingsProperty.Language_DisplayLanguages);
					list2.Add(muiLanguages);
				}
				if (IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages))
				{
					list.Add(SPUserSettingsProperty.Language_ContentLanguages);
					list2.Add(contentLanguages);
				}
				if (list.Count > 0)
				{
					list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
					list2.Add(true);
					UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1574097u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
	}

	public object GetProviderContext(SPUser user)
	{
		object providerContext;
		using (new SPMonitoredScope("SPUserSettingsProvider.GetProviderContext"))
		{
			try
			{
				if (!FillProviderContext(user, out providerContext))
				{
					providerContext = null;
					return providerContext;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1574098u, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", DisplayName, ex);
				throw;
			}
		}
		return providerContext;
	}

	private static string ValidateBcp47String(string languages)
	{
		return SPUtility.Bcp47StringFromLanguageCollection(SPUtility.CreateLanguageCollectionFromBcp47String(languages));
	}
}
