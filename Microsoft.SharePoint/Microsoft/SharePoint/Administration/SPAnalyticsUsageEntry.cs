using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB1 RID: 2993
	[DataContract]
	[ClientCallableType(Name = "AnalyticsUsageEntry", ServerTypeId = "47228DF5-E073-47CA-97A8-A0537B77A1DF", ManagedClientNamespace = "Microsoft.SharePoint.Client.Analytics", ScriptClientNamespace = "SP.Analytics")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPAnalyticsUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007E9F RID: 32415 RVA: 0x0039BA96 File Offset: 0x00399C96
		public static bool IsValidEventTypeId(int eventTypeId)
		{
			return (eventTypeId >= 1 && eventTypeId <= 3) || (eventTypeId >= 256 && eventTypeId <= 267) || (eventTypeId >= 512 && eventTypeId <= 544);
		}

		// Token: 0x170024E4 RID: 9444
		// (get) Token: 0x06007EA0 RID: 32416 RVA: 0x0039BAC7 File Offset: 0x00399CC7
		// (set) Token: 0x06007EA1 RID: 32417 RVA: 0x0039BACF File Offset: 0x00399CCF
		[DataMember]
		public int EventTypeId
		{
			get
			{
				return this.m_eventTypeId;
			}
			set
			{
				if (!SPAnalyticsUsageEntry.IsValidEventTypeId(value))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_eventTypeId = value;
			}
		}

		// Token: 0x170024E5 RID: 9445
		// (get) Token: 0x06007EA2 RID: 32418 RVA: 0x0039BAEB File Offset: 0x00399CEB
		// (set) Token: 0x06007EA3 RID: 32419 RVA: 0x0039BAF3 File Offset: 0x00399CF3
		[DataMember]
		public Guid AppEventTypeId
		{
			get
			{
				return this.m_appEventTypeId;
			}
			set
			{
				this.m_appEventTypeId = value;
			}
		}

		// Token: 0x170024E6 RID: 9446
		// (get) Token: 0x06007EA4 RID: 32420 RVA: 0x0039BAFC File Offset: 0x00399CFC
		// (set) Token: 0x06007EA5 RID: 32421 RVA: 0x0039BB04 File Offset: 0x00399D04
		[DataMember]
		public Guid WebApplicationId
		{
			get
			{
				return this.m_webApplicationId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					throw new ArgumentNullException("value");
				}
				this.m_webApplicationId = value;
			}
		}

		// Token: 0x170024E7 RID: 9447
		// (get) Token: 0x06007EA6 RID: 32422 RVA: 0x0039BB25 File Offset: 0x00399D25
		// (set) Token: 0x06007EA7 RID: 32423 RVA: 0x0039BB2D File Offset: 0x00399D2D
		[DataMember]
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					throw new ArgumentNullException("value");
				}
				this.m_siteId = value;
			}
		}

		// Token: 0x170024E8 RID: 9448
		// (get) Token: 0x06007EA8 RID: 32424 RVA: 0x0039BB4E File Offset: 0x00399D4E
		// (set) Token: 0x06007EA9 RID: 32425 RVA: 0x0039BB56 File Offset: 0x00399D56
		[DataMember]
		public Guid ScopeId
		{
			get
			{
				return this.m_scopeId;
			}
			set
			{
				this.m_scopeId = value;
			}
		}

		// Token: 0x170024E9 RID: 9449
		// (get) Token: 0x06007EAA RID: 32426 RVA: 0x0039BB5F File Offset: 0x00399D5F
		// (set) Token: 0x06007EAB RID: 32427 RVA: 0x0039BB67 File Offset: 0x00399D67
		[DataMember]
		public string ItemId
		{
			get
			{
				return this.m_itemId;
			}
			set
			{
				SPAnalyticsUsageEntry.SetStringValue(value, 1000, false, out this.m_itemId);
			}
		}

		// Token: 0x170024EA RID: 9450
		// (get) Token: 0x06007EAC RID: 32428 RVA: 0x0039BB7B File Offset: 0x00399D7B
		// (set) Token: 0x06007EAD RID: 32429 RVA: 0x0039BB84 File Offset: 0x00399D84
		[DataMember]
		public override string User
		{
			get
			{
				return base.User;
			}
			set
			{
				string text;
				SPAnalyticsUsageEntry.SetStringValue(value, 100, true, out text);
				base.User = text;
			}
		}

		// Token: 0x170024EB RID: 9451
		// (get) Token: 0x06007EAE RID: 32430 RVA: 0x0039BBA3 File Offset: 0x00399DA3
		// (set) Token: 0x06007EAF RID: 32431 RVA: 0x0039BBAB File Offset: 0x00399DAB
		[DataMember]
		public string SessionId
		{
			get
			{
				return this.m_sessionId;
			}
			set
			{
				SPAnalyticsUsageEntry.SetStringValue(value, 100, true, out this.m_sessionId);
			}
		}

		// Token: 0x170024EC RID: 9452
		// (get) Token: 0x06007EB0 RID: 32432 RVA: 0x0039BBBC File Offset: 0x00399DBC
		// (set) Token: 0x06007EB1 RID: 32433 RVA: 0x0039BBC4 File Offset: 0x00399DC4
		[DataMember]
		public int Weight
		{
			get
			{
				return this.m_weight;
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_weight = value;
			}
		}

		// Token: 0x170024ED RID: 9453
		// (get) Token: 0x06007EB2 RID: 32434 RVA: 0x0039BBDC File Offset: 0x00399DDC
		// (set) Token: 0x06007EB3 RID: 32435 RVA: 0x0039BBE4 File Offset: 0x00399DE4
		[DataMember]
		public string CustomData
		{
			get
			{
				return this.m_customData;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_customData = string.Empty;
					return;
				}
				UTF8Encoding utf8Encoding = new UTF8Encoding();
				int byteCount = utf8Encoding.GetByteCount(value);
				if (byteCount > 500)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_customData = value;
			}
		}

		// Token: 0x170024EE RID: 9454
		// (get) Token: 0x06007EB4 RID: 32436 RVA: 0x0039BC2D File Offset: 0x00399E2D
		public override Type ParentType
		{
			get
			{
				return typeof(SPAnalyticsUsageDefinition);
			}
		}

		// Token: 0x06007EB5 RID: 32437 RVA: 0x0039BC3C File Offset: 0x00399E3C
		public SPAnalyticsUsageEntry(int eventTypeId, string itemId, SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.EventTypeId = eventTypeId;
			this.AppEventTypeId = Guid.Empty;
			this.WebApplicationId = site.WebApplication.Id;
			if (site.SiteSubscription != null)
			{
				this.SiteSubscriptionId = site.SiteSubscription.Id;
			}
			this.SiteId = site.ID;
			this.ItemId = itemId;
		}

		// Token: 0x06007EB6 RID: 32438 RVA: 0x0039BCB8 File Offset: 0x00399EB8
		public SPAnalyticsUsageEntry(Guid appEventTypeId, string itemId, SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_eventTypeId = 0;
			this.AppEventTypeId = appEventTypeId;
			this.WebApplicationId = site.WebApplication.Id;
			if (site.SiteSubscription != null)
			{
				this.SiteSubscriptionId = site.SiteSubscription.Id;
			}
			this.SiteId = site.ID;
			this.ItemId = itemId;
		}

		// Token: 0x06007EB7 RID: 32439 RVA: 0x0039BD30 File Offset: 0x00399F30
		internal SPAnalyticsUsageEntry(int eventTypeId, string itemId, Guid siteId, Guid webApplicationId, Guid siteSubscriptionId)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("siteId");
			}
			if (webApplicationId == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("webApplicationId");
			}
			this.SiteId = siteId;
			this.WebApplicationId = webApplicationId;
			this.EventTypeId = eventTypeId;
			this.AppEventTypeId = Guid.Empty;
			this.SiteSubscriptionId = siteSubscriptionId;
			this.ItemId = itemId;
		}

		// Token: 0x06007EB8 RID: 32440 RVA: 0x0039BDAC File Offset: 0x00399FAC
		internal SPAnalyticsUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<int>("EventTypeId", out this.m_eventTypeId);
			info.TryGetValue<Guid>("AppEventTypeId", out this.m_appEventTypeId);
			info.TryGetValue<Guid>("WebApplicationId", out this.m_webApplicationId);
			info.TryGetValue<Guid>("SiteId", out this.m_siteId);
			info.TryGetValue<Guid>("ScopeId", out this.m_scopeId);
			info.TryGetValue<string>("ItemId", out this.m_itemId);
			info.TryGetValue<string>("SessionId", out this.m_sessionId);
			info.TryGetValue<int>("Weight", out this.m_weight);
			info.TryGetValue<string>("CustomData", out this.m_customData);
		}

		// Token: 0x06007EB9 RID: 32441 RVA: 0x0039BE6C File Offset: 0x0039A06C
		public SPAnalyticsUsageEntry(object[] value)
			: base(value)
		{
			this.m_eventTypeId = (int)value[SPUsageEntry.CommonColumnCount];
			this.m_appEventTypeId = (Guid)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_webApplicationId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_scopeId = (Guid)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_itemId = (string)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_sessionId = (string)value[SPUsageEntry.CommonColumnCount + 6];
			this.m_weight = (int)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_customData = (string)value[SPUsageEntry.CommonColumnCount + 8];
		}

		// Token: 0x06007EBA RID: 32442 RVA: 0x0039BF3C File Offset: 0x0039A13C
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			base.GetBaseObjectData(info);
			info.AddValue("EventTypeId", this.m_eventTypeId);
			info.AddValue("AppEventTypeId", this.m_appEventTypeId);
			info.AddValue("WebApplicationId", this.m_webApplicationId);
			info.AddValue("SiteId", this.m_siteId);
			info.AddValue("ScopeId", this.m_scopeId);
			info.AddValue("ItemId", this.m_itemId);
			info.AddValue("SessionId", this.m_sessionId);
			info.AddValue("Weight", this.m_weight);
			info.AddValue("CustomData", this.m_customData);
		}

		// Token: 0x06007EBB RID: 32443 RVA: 0x0039C007 File Offset: 0x0039A207
		private static void SetStringValue(string value, int maxLength, bool allowEmpty, out string member)
		{
			if (string.IsNullOrEmpty(value))
			{
				if (!allowEmpty)
				{
					throw new ArgumentNullException("value");
				}
			}
			else if (value.Length > maxLength)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			member = value;
		}

		// Token: 0x06007EBC RID: 32444 RVA: 0x0039C036 File Offset: 0x0039A236
		private static void LogAnalyticsEventHelperForAnonCsom(int eventTypeId, Action<SPContext> code)
		{
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(eventTypeId))
			{
				throw new ArgumentOutOfRangeException("eventTypeId");
			}
			SPAnalyticsUsageEntry.LogAnalyticsEventHelperForAnonCsomCore(code);
		}

		// Token: 0x06007EBD RID: 32445 RVA: 0x0039C054 File Offset: 0x0039A254
		private static void LogAnalyticsEventHelperForAnonCsomCore(Action<SPContext> code)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage", new object[0]);
					throw new InvalidOperationException(@string);
				}
				code(spcontext);
			}
		}

		// Token: 0x06007EBE RID: 32446 RVA: 0x0039C0F8 File Offset: 0x0039A2F8
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public static void LogAnalyticsEvent(int eventTypeId, string itemId)
		{
			try
			{
				SPAnalyticsUsageEntry.LogAnalyticsEventHelperForAnonCsom(eventTypeId, delegate(SPContext context)
				{
					SPAnalyticsUsageEntry.LogAnalyticsEvent(eventTypeId, itemId, (context.Web == null) ? Guid.Empty : context.Web.ID, context.Site);
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7090626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("Encountered an Exception when attempting to log analytics event. Exception:{0}", ex));
			}
		}

		// Token: 0x06007EBF RID: 32447 RVA: 0x0039C168 File Offset: 0x0039A368
		public static void LogAnalyticsEvent(int eventTypeId, string itemId, Guid rollupScopeId)
		{
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(eventTypeId))
			{
				throw new ArgumentOutOfRangeException("eventTypeId");
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage", new object[0]);
				throw new InvalidOperationException(@string);
			}
			SPAnalyticsUsageEntry.LogAnalyticsEvent(eventTypeId, itemId, rollupScopeId, spcontext.Site);
		}

		// Token: 0x06007EC0 RID: 32448 RVA: 0x0039C214 File Offset: 0x0039A414
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public static void LogAnalyticsEvent2(int eventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
		{
			SPAnalyticsUsageEntry.LogAnalyticsEventHelperForAnonCsom(eventTypeId, delegate(SPContext context)
			{
				SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, itemId, context.Site)
				{
					ScopeId = rollupScopeId,
					SiteId = siteId,
					User = userId
				});
			});
		}

		// Token: 0x06007EC1 RID: 32449 RVA: 0x0039C262 File Offset: 0x0039A462
		public static void LogAnalyticsEvent(int eventTypeId, string itemId, SPSite site)
		{
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(eventTypeId))
			{
				throw new ArgumentOutOfRangeException("eventTypeId");
			}
			SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, itemId, site));
		}

		// Token: 0x06007EC2 RID: 32450 RVA: 0x0039C284 File Offset: 0x0039A484
		public static void LogAnalyticsEvent(int eventTypeId, string itemId, Guid rollupScopeId, SPSite site)
		{
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(eventTypeId))
			{
				throw new ArgumentOutOfRangeException("eventTypeId");
			}
			SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, itemId, site)
			{
				ScopeId = rollupScopeId
			});
		}

		// Token: 0x06007EC3 RID: 32451 RVA: 0x0039C2F8 File Offset: 0x0039A4F8
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public static void LogAnalyticsAppEvent(Guid appEventTypeId, string itemId)
		{
			SPAnalyticsUsageEntry.LogAnalyticsEventHelperForAnonCsomCore(delegate(SPContext context)
			{
				SPAnalyticsUsageEntry.LogAnalyticsEvent(appEventTypeId, itemId, (context.Web == null) ? Guid.Empty : context.Web.ID, context.Site);
			});
		}

		// Token: 0x06007EC4 RID: 32452 RVA: 0x0039C32C File Offset: 0x0039A52C
		public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, Guid rollupScopeId)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentCulture, "AnalyticsEventMissingContextExceptionMessage", new object[0]);
				throw new InvalidOperationException(@string);
			}
			SPAnalyticsUsageEntry.LogAnalyticsEvent(appEventTypeId, itemId, rollupScopeId, spcontext.Site);
		}

		// Token: 0x06007EC5 RID: 32453 RVA: 0x0039C3C8 File Offset: 0x0039A5C8
		[ClientCallableMethod(RequiredRight = ResourceRight.None)]
		public static void LogAnalyticsAppEvent2(Guid appEventTypeId, string itemId, Guid rollupScopeId, Guid siteId, string userId)
		{
			SPAnalyticsUsageEntry.LogAnalyticsEventHelperForAnonCsomCore(delegate(SPContext context)
			{
				SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(appEventTypeId, itemId, context.Site)
				{
					ScopeId = rollupScopeId,
					SiteId = siteId,
					User = userId
				});
			});
		}

		// Token: 0x06007EC6 RID: 32454 RVA: 0x0039C410 File Offset: 0x0039A610
		public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, SPSite site)
		{
			SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(appEventTypeId, itemId, site));
		}

		// Token: 0x06007EC7 RID: 32455 RVA: 0x0039C420 File Offset: 0x0039A620
		public static void LogAnalyticsEvent(Guid appEventTypeId, string itemId, Guid rollupScopeId, SPSite site)
		{
			SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(appEventTypeId, itemId, site)
			{
				ScopeId = rollupScopeId
			});
		}

		// Token: 0x06007EC8 RID: 32456 RVA: 0x0039C444 File Offset: 0x0039A644
		public static void LogGlobalAnalyticsEvent(int eventTypeId, Guid globalItemId, SPSite site)
		{
			if (!SPAnalyticsUsageEntry.IsValidEventTypeId(eventTypeId))
			{
				throw new ArgumentOutOfRangeException("eventTypeId");
			}
			SPAnalyticsUsageEntry.LogAnalyticsEvent(new SPAnalyticsUsageEntry(eventTypeId, globalItemId.ToString("N"), site)
			{
				SiteSubscriptionId = globalItemId,
				SiteId = globalItemId
			});
		}

		// Token: 0x06007EC9 RID: 32457 RVA: 0x0039C48C File Offset: 0x0039A68C
		public static void LogAnalyticsEvent(SPAnalyticsUsageEntry analyticsUsageEntry)
		{
			try
			{
				if (analyticsUsageEntry == null)
				{
					throw new ArgumentNullException("analyticsUsageEntry");
				}
				if (analyticsUsageEntry.SiteId == Guid.Empty)
				{
					throw new ArgumentException("analyticsUsageEntry.SiteId");
				}
				if (string.IsNullOrEmpty(analyticsUsageEntry.User))
				{
					analyticsUsageEntry.User = SPUtility.GetCurrentThreadUserLogin();
				}
				else if (!analyticsUsageEntry.User.Equals(SPUtility.GetCurrentThreadUserLogin(), StringComparison.OrdinalIgnoreCase))
				{
					analyticsUsageEntry.CustomData = "userId_mismatch";
					ULS.SendTraceTag(4072788U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Encountered User ID mismatch for analytics event");
				}
				if (SPUtility.IsUserAnonymous)
				{
					if (string.IsNullOrEmpty(analyticsUsageEntry.User))
					{
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null)
						{
							analyticsUsageEntry.User = SPRequestModule.GetUsageIdCookie(httpContext);
						}
					}
					analyticsUsageEntry.User = "anon:" + analyticsUsageEntry.User;
				}
				SPUsageManager local = SPUsageManager.Local;
				if (local == null)
				{
					throw new InvalidOperationException();
				}
				local.LogUsage(analyticsUsageEntry);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7090627U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("Encountered an Exception when attempting to log analytics event. Exception:{0}", ex));
			}
		}

		// Token: 0x06007ECA RID: 32458 RVA: 0x0039C5A0 File Offset: 0x0039A7A0
		public static string RemapEventToDefaultZone(Guid siteId, string itemId)
		{
			SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
			if (spsiteLookupInfo != null)
			{
				if (spsiteLookupInfo.HostHeaderIsSiteName)
				{
					Uri uri = null;
					Uri.TryCreate(itemId, UriKind.Absolute, out uri);
					if (uri != null)
					{
						Uri uri2 = null;
						Uri.TryCreate(SPHostHeaderSiteUri.GetSchemeString(((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + spsiteLookupInfo.Path, UriKind.Absolute, out uri2);
						if (uri2 != null)
						{
							return SPUrlUtility.CombineUrl(SPHostHeaderSiteUri.GetSchemeString(((ISPSiteLookupInfo)spsiteLookupInfo).HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + uri2.Authority, uri.PathAndQuery);
						}
					}
				}
				else
				{
					Uri uri3 = null;
					Uri.TryCreate(itemId, UriKind.Absolute, out uri3);
					if (uri3 != null)
					{
						SPAlternateUrl spalternateUrl = SPAlternateUrl.Lookup(uri3);
						if (spalternateUrl != null)
						{
							SPAlternateUrl responseUrl = spalternateUrl.Collection.GetResponseUrl(SPUrlZone.Default);
							if (responseUrl != null)
							{
								return SPUrlUtility.CombineUrl(responseUrl.Uri.AbsoluteUri, uri3.PathAndQuery);
							}
						}
					}
				}
			}
			return itemId;
		}

		// Token: 0x040047B2 RID: 18354
		internal const int MaxItemIdLength = 1000;

		// Token: 0x040047B3 RID: 18355
		internal const int MaxCustomDataSize = 500;

		// Token: 0x040047B4 RID: 18356
		internal const int MaxStringLength = 100;

		// Token: 0x040047B5 RID: 18357
		internal const int MinEventWeight = 1;

		// Token: 0x040047B6 RID: 18358
		internal const int MinEventId = 1;

		// Token: 0x040047B7 RID: 18359
		private int m_eventTypeId;

		// Token: 0x040047B8 RID: 18360
		private Guid m_appEventTypeId;

		// Token: 0x040047B9 RID: 18361
		private Guid m_webApplicationId;

		// Token: 0x040047BA RID: 18362
		private Guid m_siteId;

		// Token: 0x040047BB RID: 18363
		private Guid m_scopeId;

		// Token: 0x040047BC RID: 18364
		private string m_itemId;

		// Token: 0x040047BD RID: 18365
		private string m_sessionId;

		// Token: 0x040047BE RID: 18366
		private int m_weight = 1;

		// Token: 0x040047BF RID: 18367
		private string m_customData;
	}
}
