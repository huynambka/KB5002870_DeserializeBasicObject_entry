using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Mobile;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class DeviceChannel
{
	private const string HttpContextItemsMobileChannelKey = "MobileChannel";

	private const string HttpContextItemsEffectiveMobileChannelKey = "EffectiveMobileChannel";

	internal const string FallbackMobileUserAgentsToken = "$FALLBACKMOBILEUSERAGENTS;";

	private DeviceChannelCollection parentMobileChannelCollection;

	private SPListItem baseListItem;

	internal static int DefaultChannelId => 1;

	internal static string DefaultChannelAlias => "Default";

	internal DateTime CreatedDate
	{
		get
		{
			DateTime date = (DateTime)baseListItem[FieldId.CreatedDate];
			return ScheduledItem.ConvertDateToUtc(date, baseListItem.Web, isUtcListItem: false);
		}
	}

	internal int ID => ((SPItem)baseListItem).ID;

	internal string Name
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(baseListItem, FieldId.Title);
		}
		set
		{
			CommonUtilities.SetTextFieldValue(baseListItem, FieldId.Title, value);
		}
	}

	internal string Alias
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(baseListItem, FieldId.ChannelAlias);
		}
		set
		{
			CommonUtilities.SetTextFieldValue(baseListItem, FieldId.ChannelAlias, value);
		}
	}

	internal string Description
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(baseListItem, FieldId.ChannelDescription);
		}
		set
		{
			CommonUtilities.SetTextFieldValue(baseListItem, FieldId.ChannelDescription, value);
		}
	}

	internal string UserAgentSubstrings
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(baseListItem, FieldId.UserAgentSubstrings);
		}
		set
		{
			CommonUtilities.SetTextFieldValue(baseListItem, FieldId.UserAgentSubstrings, value);
		}
	}

	internal bool IsActive
	{
		get
		{
			return CommonUtilities.GetBoolProperty(baseListItem[FieldId.ChannelIsActive], defaultVal: false);
		}
		set
		{
			baseListItem[FieldId.ChannelIsActive] = value;
		}
	}

	internal int Priority
	{
		get
		{
			return CommonUtilities.GetIntFieldValue(baseListItem, FieldId.ChannelPriority, Utilities.DefaultChannelPriority);
		}
		set
		{
			CommonUtilities.SetIntFieldValue(baseListItem, FieldId.ChannelPriority, value);
		}
	}

	internal static string DesiredDeviceChannel
	{
		get
		{
			if (HttpContext.Current == null)
			{
				ThrowInvalidOperationException();
			}
			return HttpContext.Current.Items["MobileChannel"] as string;
		}
		set
		{
			if (HttpContext.Current == null)
			{
				ThrowInvalidOperationException();
			}
			HttpContext.Current.Items["MobileChannel"] = value;
		}
	}

	internal static string EffectiveDeviceChannel
	{
		get
		{
			if (HttpContext.Current == null)
			{
				ThrowInvalidOperationException();
			}
			if (HttpContext.Current.Items["EffectiveMobileChannel"] == null)
			{
				HttpContext.Current.Items["EffectiveMobileChannel"] = DetermineCurrentChannel(inVaryByCustom: false, useMappingsDataToDetermineIfDefaultChannel: false);
			}
			return HttpContext.Current.Items["EffectiveMobileChannel"] as string;
		}
	}

	internal DeviceChannel(DeviceChannelCollection mobileChannelCollection, SPListItem listItem)
	{
		CommonUtilities.ConfirmNotNull(listItem, "listItem");
		baseListItem = listItem;
		parentMobileChannelCollection = mobileChannelCollection;
	}

	internal void Delete()
	{
		string alias = Alias;
		((SPItem)baseListItem).Delete();
		parentMobileChannelCollection.InternalDelete(alias);
	}

	internal void Update()
	{
		bool flag = false;
		if (((SPItem)baseListItem).ID == 0)
		{
			flag = true;
		}
		((SPItem)baseListItem).Update();
		if (flag)
		{
			parentMobileChannelCollection.InternalAdd(this);
		}
	}

	internal MasterPageMapping GetMasterPageMapping(SPWeb web)
	{
		return new MasterPageMapping(parentMobileChannelCollection.GetMasterPageMappingsFile(web), web, Alias, ID);
	}

	private static void ThrowInvalidOperationException()
	{
		ULS.SendTraceTag(647325u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Operation cannot be completed; HttpContext is null.");
		throw new InvalidOperationException(Resources.GetString("CacheManagerHttpContextIsNull"));
	}

	internal static string GetEffectiveDeviceChannelSafely()
	{
		string result = DefaultChannelAlias;
		try
		{
			result = EffectiveDeviceChannel;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1857160u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected error occurred when trying to determine the current device channel for page '{0}': '{1}' at {2}", CommonUtilities.GetRealCurrentAbsoluteUriOrEmptyString(), ex.Message, ex.StackTrace);
		}
		return result;
	}

	internal static string GetEffectiveMobileChannelSafelyToSetMasterPage()
	{
		string result = DefaultChannelAlias;
		try
		{
			result = DetermineCurrentChannel(inVaryByCustom: false, useMappingsDataToDetermineIfDefaultChannel: true);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2365467u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unexpected error occurred when trying to determine the current device channel for page '{0}': '{1}' at {2}", CommonUtilities.GetRealCurrentAbsoluteUriOrEmptyString(), ex.Message, ex.StackTrace);
		}
		return result;
	}

	private static bool IsDefaultChannelRegardlessOfChannelDeterminationLogic(bool useMappingsDataToDetermineIfDefaultChannel)
	{
		bool flag = false;
		flag = Utilities.IsmSPXFeatureEnabled(SPContext.Current.Web) || !Utilities.IsPublishingMobileFeatureEnabled(SPContext.Current.Site);
		if (!flag)
		{
			flag = ((!useMappingsDataToDetermineIfDefaultChannel) ? Utilities.HasSingleChannelForCurrentRequest(useActiveChannels: false) : Utilities.IsSingleMappingForCurrentRequest());
		}
		return flag;
	}

	internal static string DetermineCurrentChannel(bool inVaryByCustom, bool useMappingsDataToDetermineIfDefaultChannel)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		string result = DefaultChannelAlias;
		SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Determine current channel.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (!inVaryByCustom && IsDefaultChannelRegardlessOfChannelDeterminationLogic(useMappingsDataToDetermineIfDefaultChannel))
			{
				return result;
			}
			IMobileCache mobileCacheForContextUri = CacheManagerFactory.GetMobileCacheForContextUri(inVaryByCustom);
			if (mobileCacheForContextUri == null)
			{
				return result;
			}
			Dictionary<string, CachedMobileChannelBase> allMobileChannels = mobileCacheForContextUri.AllMobileChannels;
			CachedMobileChannelBase cachedMobileChannelBase = DetermineChannelFromQueryString(HttpContext.Current, allMobileChannels);
			if (cachedMobileChannelBase == null)
			{
				cachedMobileChannelBase = DetermineChannelFromCookie(HttpContext.Current, allMobileChannels);
				if (cachedMobileChannelBase == null)
				{
					cachedMobileChannelBase = GetCustomChannelPreference(allMobileChannels);
					if (cachedMobileChannelBase == null)
					{
						cachedMobileChannelBase = DetermineChannelFromUserAgent(HttpContext.Current, mobileCacheForContextUri.ActiveMobileChannels);
					}
				}
			}
			if (cachedMobileChannelBase != null)
			{
				result = cachedMobileChannelBase.Alias;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	private static CachedMobileChannelBase DetermineChannelFromUserAgent(HttpContext currentContext, CachedMobileChannelBase[] cachedMobileChannels)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		string userAgent = currentContext.Request.UserAgent;
		SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Determine current channel from user agent.", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (userAgent != null)
			{
				string text = userAgent.ToUpperInvariant();
				foreach (CachedMobileChannelBase cachedMobileChannelBase in cachedMobileChannels)
				{
					if (cachedMobileChannelBase.IsAnyMobileDevice && HttpContext.Current.Request.Browser.IsMobileDevice)
					{
						return cachedMobileChannelBase;
					}
					string[] userAgentSubstrings = cachedMobileChannelBase.UserAgentSubstrings;
					foreach (string value in userAgentSubstrings)
					{
						if (text.Contains(value))
						{
							return cachedMobileChannelBase;
						}
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}

	private static CachedMobileChannelBase GetCustomChannelPreference(Dictionary<string, CachedMobileChannelBase> cachedAllMobileChannels)
	{
		string desiredDeviceChannel = DesiredDeviceChannel;
		return DetermineChannelFromAlias(cachedAllMobileChannels, desiredDeviceChannel, returnOnlyIfActive: true);
	}

	private static CachedMobileChannelBase DetermineChannelFromCookie(HttpContext currentContext, Dictionary<string, CachedMobileChannelBase> cachedAllMobileChannels)
	{
		CachedMobileChannelBase result = null;
		HttpCookie httpCookie = currentContext.Request.Cookies[Constants.QueryStringAndCookieKey];
		if (httpCookie != null)
		{
			string value = httpCookie.Value;
			result = DetermineChannelFromAlias(cachedAllMobileChannels, value, returnOnlyIfActive: false);
		}
		return result;
	}

	private static CachedMobileChannelBase DetermineChannelFromQueryString(HttpContext currentContext, Dictionary<string, CachedMobileChannelBase> cachedAllMobileChannels)
	{
		string channelAlias = currentContext.Request.QueryString[Constants.QueryStringAndCookieKey];
		return DetermineChannelFromAlias(cachedAllMobileChannels, channelAlias, returnOnlyIfActive: false);
	}

	private static CachedMobileChannelBase DetermineChannelFromAlias(Dictionary<string, CachedMobileChannelBase> cachedAllMobileChannels, string channelAlias, bool returnOnlyIfActive)
	{
		CachedMobileChannelBase cachedMobileChannelBase = null;
		if (channelAlias != null)
		{
			channelAlias = channelAlias.ToUpperInvariant();
			if (cachedAllMobileChannels.ContainsKey(channelAlias))
			{
				cachedMobileChannelBase = cachedAllMobileChannels[channelAlias];
				if (returnOnlyIfActive && !cachedMobileChannelBase.IsActive)
				{
					cachedMobileChannelBase = null;
				}
			}
		}
		return cachedMobileChannelBase;
	}
}
