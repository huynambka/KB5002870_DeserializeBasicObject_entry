using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal abstract class ExchangeUrlCacheManager : IDisposable
{
	private class DisabledExchangeUrlCacheManager : ExchangeUrlCacheManager
	{
		internal override bool IsCacheEnabled => false;

		internal override bool CacheEwsUrl(string emailAddress, string ewsUrl)
		{
			ULS.SendTraceTag(6890439u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "EWS URL cache is disabled.  This function is a no-op.");
			return false;
		}

		internal override string GetEwsUrl(string emailAddress)
		{
			ULS.SendTraceTag(6890440u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "EWS URL cache is disabled.  This function is a no-op.");
			return null;
		}

		protected override void Dispose(bool disposing)
		{
		}
	}

	private class TenantExchangeUrlCacheManager : ExchangeUrlCacheManager
	{
		private ExchangeUrlCacheListAccessor m_ListAccessor;

		internal override bool IsCacheEnabled => ExchangeUrlsList != null;

		private SPList ExchangeUrlsList
		{
			get
			{
				if (m_ListAccessor == null)
				{
					return null;
				}
				return m_ListAccessor.ExchangeUrlsList;
			}
		}

		private string EmailAddressFieldInternalName
		{
			get
			{
				if (m_ListAccessor == null)
				{
					return null;
				}
				return m_ListAccessor.EmailAddressFieldInternalName;
			}
		}

		public TenantExchangeUrlCacheManager(Guid siteSubscriptionId)
		{
			m_ListAccessor = ExchangeUrlCacheListAccessor.GetExchangeUrlCacheListAccessor(siteSubscriptionId);
		}

		internal override bool CacheEwsUrl(string emailAddress, string ewsUrl)
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected O, but got Unknown
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Expected O, but got Unknown
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Expected O, but got Unknown
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Expected O, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Expected O, but got Unknown
			emailAddress = emailAddress.ToUpperInvariant();
			bool result = false;
			string text = string.Format(CultureInfo.InvariantCulture, "TenantExchangeUrlCacheManager.CacheEwsUrl: Caching EWS URL '{0}' for email address '{1}'", new object[2] { ewsUrl, emailAddress });
			SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
			});
			try
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TenantExchangeUrlCacheManager.CacheEwsUrl", TaggingUtilities.ReserveTag(6890441u), TaggingUtilities.ReserveTag(6890442u), TaggingUtilities.ReserveTag(6890443u), (SPLogType)0);
				try
				{
					if (ExchangeUrlsList == null)
					{
						string text2 = "Backing list does not exist.  Will not cache EWS URL.";
						ULS.SendTraceTag(6890444u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, text2);
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6890445u), text2);
					}
					else
					{
						bool allowUnsafeUpdates = ExchangeUrlsList.ParentWeb.AllowUnsafeUpdates;
						try
						{
							ExchangeUrlsList.ParentWeb.AllowUnsafeUpdates = true;
							SPMonitoredScope val2 = new SPMonitoredScope("TenantExchangeUrlCacheManager.CacheEwsUrl: Writing cached item.", (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
							{
								(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
								(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
							});
							try
							{
								GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)65543);
								try
								{
									SPListItem val4 = FetchExchangeUrlsListItem(emailAddress);
									if (val4 == null)
									{
										ULS.SendTraceTag(6890446u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "No list item matching this email address.  Creating a new item.");
										val4 = ExchangeUrlsList.AddItem();
										ExchangeUrlsCleanupHelper.QueueCleanUpListWorkItemIfNeeded(ExchangeUrlsList);
									}
									((SPItem)val4)["EmailAddress"] = emailAddress;
									((SPItem)val4)["EwsUrl"] = ewsUrl;
									((SPItem)val4).Update();
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
								ULS.SendTraceTag(6890447u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Successfully cached EWS URL");
								sPReliabilityMonitor.Success();
								result = true;
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						}
						finally
						{
							ExchangeUrlsList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
						}
					}
				}
				catch (Exception ex)
				{
					string text3 = "Failed to cache EWS URL";
					ULS.SendExceptionTag(6890448u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, text3);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6890449u), text3);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return result;
		}

		internal override string GetEwsUrl(string emailAddress)
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Expected O, but got Unknown
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected O, but got Unknown
			emailAddress = emailAddress.ToUpperInvariant();
			string text = null;
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TenantExchangeUrlCacheManager.GetEwsUrl", TaggingUtilities.ReserveTag(6890450u), TaggingUtilities.ReserveTag(6890451u), TaggingUtilities.ReserveTag(6890452u), (SPLogType)0))
			{
				try
				{
					GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)65537);
					try
					{
						SPListItem val2 = FetchExchangeUrlsListItem(emailAddress);
						if (val2 == null)
						{
							ULS.SendTraceTag(6890453u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "List item is null.  Will result in a cache miss.");
						}
						else
						{
							string text2 = ((SPItem)val2)["EwsUrl"] as string;
							if (!string.IsNullOrEmpty(text2))
							{
								SPFieldUrlValue val3 = new SPFieldUrlValue(text2);
								if (val3 != null)
								{
									text = val3.Url;
								}
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					sPReliabilityMonitor.Success();
				}
				catch (Exception ex)
				{
					string text3 = "Failed to get EWS URL";
					ULS.SendExceptionTag(6890454u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, text3);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6890455u), text3);
				}
			}
			if (text == null)
			{
				ULS.SendTraceTag(6890456u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Cache miss for email address '{0}'", emailAddress);
			}
			else
			{
				ULS.SendTraceTag(6890457u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "Returning URL '{0}' for email address '{1}'", emailAddress, text);
			}
			return text;
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && m_ListAccessor != null)
			{
				m_ListAccessor.Dispose();
				m_ListAccessor = null;
			}
		}

		private SPListItem FetchExchangeUrlsListItem(string emailAddress)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			SPListItem result = null;
			string text = string.Format(CultureInfo.InvariantCulture, "TenantExchangeUrlCacheManager.FetchExchangeUrlsListItem: Looking up the following email address in the cache: {0}", new object[1] { emailAddress });
			SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
			});
			try
			{
				if (ExchangeUrlsList == null)
				{
					string output = "Backing list does not exist.  Will not retrieve EWS URL from cache.";
					ULS.SendTraceTag(6890458u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, output);
				}
				else
				{
					SPQuery val2 = new SPQuery();
					string text2 = SPEncode.HtmlEncode(emailAddress);
					val2.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n<Eq>\r\n    <FieldRef Name='{0}' />\r\n    <Value Type='Text'>{1}</Value>\r\n</Eq>\r\n</Where>\r\n<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />\r\n", new object[2] { EmailAddressFieldInternalName, text2 });
					val2.ViewFields = string.Format(CultureInfo.InvariantCulture, "\r\n<FieldRef Name='{0}' />\r\n", new object[1] { EmailAddressFieldInternalName });
					val2.RowLimit = 2u;
					SPListItemCollection items = ExchangeUrlsList.GetItems(val2);
					if (((SPBaseCollection)items).Count > 0)
					{
						result = items[0];
						if (((SPBaseCollection)items).Count > 1)
						{
							ULS.SendTraceTag(6890459u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "List item query returned more than one item.  Returning the first one.");
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return result;
		}
	}

	private abstract class ExchangeUrlCacheListAccessor : IDisposable
	{
		private sealed class TenantStoreListAccessor : ExchangeUrlCacheListAccessor
		{
			private Guid m_SiteSubscriptionId;

			private SPTenantStore m_TenantStore;

			internal TenantStoreListAccessor(Guid siteSubscriptionId)
			{
				m_SiteSubscriptionId = siteSubscriptionId;
			}

			protected override void InitializeListAccessor()
			{
				m_TenantStore = GetTenantStore(m_SiteSubscriptionId);
			}

			protected override SPList TryAddList(string listName, string listDescription)
			{
				SPList val = null;
				if (m_TenantStore != null)
				{
					val = m_TenantStore.AddGenericList(listName, listDescription);
					if (val != null)
					{
						ConfigureListFields(val);
					}
				}
				return val;
			}

			protected override SPList TryGetList(string listName)
			{
				SPList result = null;
				if (m_TenantStore != null)
				{
					result = m_TenantStore.TryGetList(listName);
				}
				return result;
			}

			protected override void Dispose(bool disposing)
			{
				if (disposing && m_TenantStore != null)
				{
					m_TenantStore.Dispose();
					m_TenantStore = null;
				}
			}

			private static SPTenantStore GetTenantStore(Guid siteSubscriptionId)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Expected O, but got Unknown
				SPTenantStore result = null;
				ULS.SendTraceTag(6890466u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Verbose, "Instantiating SPTenantStore for site subscription '{0}'", siteSubscriptionId);
				try
				{
					GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)65536);
					try
					{
						result = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, false);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendExceptionTag(6890467u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, "Site subscription '{0}' has no fundamental site so tenant store cannot be loaded.", siteSubscriptionId);
				}
				catch (Exception ex2)
				{
					ULS.SendExceptionTag(6890496u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex2, "Failure loading the tenant store for site subscription '{0}'.", siteSubscriptionId);
				}
				return result;
			}
		}

		private bool m_IsInitialized;

		private bool m_IsDisposed;

		private SPList m_ExchangeUrlsList;

		private string m_EmailAddressFieldInternalName;

		internal SPList ExchangeUrlsList
		{
			get
			{
				if (!m_IsInitialized && !m_IsDisposed)
				{
					Initialize();
				}
				return m_ExchangeUrlsList;
			}
		}

		internal string EmailAddressFieldInternalName
		{
			get
			{
				if (!m_IsInitialized && !m_IsDisposed)
				{
					Initialize();
				}
				return m_EmailAddressFieldInternalName;
			}
		}

		public static ExchangeUrlCacheListAccessor GetExchangeUrlCacheListAccessor(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			return new TenantStoreListAccessor(siteSubscriptionId);
		}

		protected abstract void InitializeListAccessor();

		protected abstract SPList TryAddList(string listName, string listDescription);

		protected abstract SPList TryGetList(string listName);

		protected abstract void Dispose(bool disposing);

		public void Dispose()
		{
			m_IsDisposed = true;
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private static void ConfigureListFields(SPList list)
		{
			EnsureField(list.Fields, "EmailAddress", (SPFieldType)2, required: true);
			EnsureField(list.Fields, "EwsUrl", (SPFieldType)11, required: true);
			EnsureUniqueIndexedColumn(list, "EmailAddress");
			list.Update();
		}

		private static bool EnsureField(SPFieldCollection fields, string name, SPFieldType type, bool required)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			bool result = false;
			if (!fields.ContainsField(name))
			{
				ULS.SendTraceTag(6890460u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Medium, "Adding field '{0}' of type '{1}' and required '{2}'.", name, type, required.ToString(CultureInfo.InvariantCulture));
				fields.Add(name, type, required);
				result = true;
			}
			return result;
		}

		private static bool EnsureUniqueIndexedColumn(SPList list, string fieldName)
		{
			bool flag = false;
			SPField val = list.Fields[fieldName];
			if (!val.EnforceUniqueValues)
			{
				val.EnforceUniqueValues = true;
				flag = true;
			}
			if (!val.Indexed)
			{
				val.Indexed = true;
				flag = true;
			}
			if (flag)
			{
				val.Update();
			}
			return flag;
		}

		private void Initialize()
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected O, but got Unknown
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Expected O, but got Unknown
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Expected O, but got Unknown
			m_IsInitialized = true;
			SPMonitoredScope val = new SPMonitoredScope("ExchangeUrlCacheListAccessor.Initialize", (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
			{
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter()
			});
			try
			{
				using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExchangeUrlCacheListAccessor.Initialize", TaggingUtilities.ReserveTag(6890461u), TaggingUtilities.ReserveTag(6890462u), TaggingUtilities.ReserveTag(6890463u), (SPLogType)0);
				try
				{
					InitializeListAccessor();
					GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)65537);
					try
					{
						m_ExchangeUrlsList = TryGetList("ExchangeUrls");
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					if (m_ExchangeUrlsList == null)
					{
						GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
						try
						{
							m_ExchangeUrlsList = TryAddList("ExchangeUrls", "Stores the Exchange URL's of each user in a subscription");
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					if (m_ExchangeUrlsList == null)
					{
						GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope((SPBasePermissions)65537);
						try
						{
							m_ExchangeUrlsList = TryGetList("ExchangeUrls");
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					if (m_ExchangeUrlsList != null)
					{
						GrantAdditionalPermissionsInScope val5 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
						try
						{
							SPField val6 = m_ExchangeUrlsList.Fields["EmailAddress"];
							m_EmailAddressFieldInternalName = val6.InternalName;
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(6890464u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ex, "Exception caught while finding or creating list.");
					m_ExchangeUrlsList = null;
					m_EmailAddressFieldInternalName = null;
				}
				if (m_ExchangeUrlsList == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6890465u), "Unable to find or create list.");
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal static class ExchangeUrlsCleanupHelper
	{
		private class ExchangeUrlsCleanupState
		{
			internal readonly string WebUrl;

			internal readonly Guid ListId;

			internal ExchangeUrlsCleanupState(string webUrl, Guid listId)
			{
				WebUrl = webUrl;
				ListId = listId;
			}
		}

		internal static void QueueCleanUpListWorkItemIfNeeded(SPList exchangeUrlsList)
		{
			if (exchangeUrlsList != null)
			{
				SPSite site = exchangeUrlsList.ParentWeb.Site;
				uint maxItemsPerThrottledOperation = site.WebApplication.MaxItemsPerThrottledOperation;
				if (exchangeUrlsList.ItemCount > checked((int)(0.9 * (double)maxItemsPerThrottledOperation)))
				{
					ExchangeUrlsCleanupState exchangeUrlsCleanupState = new ExchangeUrlsCleanupState(exchangeUrlsList.ParentWeb.Url, exchangeUrlsList.ID);
					SPThreadPool.QueueUserWorkItemWithUserToken((WaitCallback)CleanUpListIfNeeded, (object)exchangeUrlsCleanupState, site.UserToken);
				}
			}
		}

		private static void CleanUpListIfNeeded(object objInfo)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_01f3: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Expected O, but got Unknown
			SPTaskUsageMonitoredScope val = new SPTaskUsageMonitoredScope((SPDiagnosticsState)null, "ExchangeUrlsCleanupHelper List Clean Up Scope");
			checked
			{
				try
				{
					ExchangeUrlsCleanupState exchangeUrlsCleanupState = (ExchangeUrlsCleanupState)objInfo;
					SPSite val2 = new SPSite(exchangeUrlsCleanupState.WebUrl);
					try
					{
						SPWeb val3 = val2.OpenWeb();
						try
						{
							GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
							try
							{
								SPList val5 = val3.Lists[exchangeUrlsCleanupState.ListId];
								uint maxItemsPerThrottledOperation = val2.WebApplication.MaxItemsPerThrottledOperation;
								uint num = 0u;
								try
								{
									num = Convert.ToUInt32((double)val5.ItemCount - 0.7 * (double)maxItemsPerThrottledOperation);
								}
								catch (OverflowException ex)
								{
									ULS.SendTraceTag(6890499u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeUrlsCleanupHelper::CleanUpListIfNeeded Overflow exception when trying to find items to delete from list. Message was: " + ex.Message);
								}
								if (num == 0)
								{
									return;
								}
								ULS.SendTraceTag(6890500u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "ExchangeUrlsCleanupHelper::CleanUpListIfNeeded List clean up started. Trying to delete {0} old items (atmost {1} items at a time.)", num, maxItemsPerThrottledOperation);
								while (num != 0)
								{
									SPQuery val6 = new SPQuery();
									uint num2 = (val6.RowLimit = Math.Min(maxItemsPerThrottledOperation, num));
									num -= num2;
									string internalName = val5.Fields[SPBuiltInFieldId.ID].InternalName;
									val6.ViewFields = string.Format(CultureInfo.InvariantCulture, "\r\n<FieldRef Name='{0}' />\r\n", new object[1] { internalName });
									val6.ViewFieldsOnly = true;
									val6.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n<Gt>\r\n    <FieldRef Name='{0}' />\r\n    <Value Type='Counter'>0</Value>\r\n</Gt>\r\n</Where>\r\n<OrderBy>\r\n    <FieldRef Name='{0}' Ascending='TRUE' />\r\n</OrderBy>\r\n", new object[1] { internalName });
									SPListItemCollection val7 = null;
									int num4 = 0;
									try
									{
										val7 = val5.GetItems(val6);
										int count = ((SPBaseCollection)val7).Count;
										int[] array = new int[count];
										for (int i = 0; i < count; i++)
										{
											SPListItem val8 = val7[i];
											array[i] = ((SPItem)val8).ID;
										}
										for (int j = 0; j < count; j++)
										{
											SPListItem itemByIdSelectedFields = val5.GetItemByIdSelectedFields(array[j], new string[0]);
											((SPItem)itemByIdSelectedFields).Delete();
											num4++;
										}
										val5.Update();
									}
									catch (SPException ex2)
									{
										SPException ex3 = ex2;
										ULS.SendTraceTag(6890501u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeUrlsCleanupHelper::CleanUpListIfNeeded Exception while cleaning up list. {0}", ((Exception)(object)ex3).Message);
									}
									ULS.SendTraceTag(6890502u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.High, "ExchangeUrlsCleanupHelper::CleanUpListIfNeeded List cleaned up. Deleted {0} old items.", num4);
								}
								ULS.SendTraceTag(6890503u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "ExchangeUrlsCleanupHelper::CleanUpListIfNeeded List clean up finished.)", num, maxItemsPerThrottledOperation);
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
	}

	private const string ExchangeUrlsListName = "ExchangeUrls";

	private const string ExchangeUrlsListDescription = "Stores the Exchange URL's of each user in a subscription";

	private const string ExchangeUrlsQueryFormat = "\r\n<Where>\r\n<Eq>\r\n    <FieldRef Name='{0}' />\r\n    <Value Type='Text'>{1}</Value>\r\n</Eq>\r\n</Where>\r\n<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />\r\n";

	private const string ExchangeUrlsQueryViewFieldsFormat = "\r\n<FieldRef Name='{0}' />\r\n";

	private const string ExchangeUrlsCleanupQueryFormat = "\r\n<Where>\r\n<Gt>\r\n    <FieldRef Name='{0}' />\r\n    <Value Type='Counter'>0</Value>\r\n</Gt>\r\n</Where>\r\n<OrderBy>\r\n    <FieldRef Name='{0}' Ascending='TRUE' />\r\n</OrderBy>\r\n";

	private const string ExchangeUrlsCleanupQueryViewFieldsFormat = "\r\n<FieldRef Name='{0}' />\r\n";

	private const string EmailAddressFieldName = "EmailAddress";

	private const string EwsUrlFieldName = "EwsUrl";

	internal abstract bool IsCacheEnabled { get; }

	internal static ExchangeUrlCacheManager GetExchangeUrlCacheManager(Guid siteSubscriptionId)
	{
		if (!IsEwsUrlCacheEnabled())
		{
			ULS.SendTraceTag(6890437u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "EWS URL cache is disabled.  Return a dummy cache manager.");
			return new DisabledExchangeUrlCacheManager();
		}
		return new TenantExchangeUrlCacheManager(siteSubscriptionId);
	}

	internal abstract bool CacheEwsUrl(string emailAddress, string ewsUrl);

	internal abstract string GetEwsUrl(string emailAddress);

	protected abstract void Dispose(bool disposing);

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private static bool IsEwsUrlCacheEnabled()
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EwsUrlCache);
		if (!flag)
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.EwsUrlCache, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(6890438u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Monitorable, "ExchangeUrlCacheManager.IsEwsUrlCacheEnabled: Returning true - the EwsUrlCache flight is enabled.");
		}
		return flag;
	}
}
