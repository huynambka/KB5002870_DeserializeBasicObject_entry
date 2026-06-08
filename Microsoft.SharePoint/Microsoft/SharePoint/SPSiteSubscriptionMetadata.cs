using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001681 RID: 5761
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPSiteSubscriptionMetadata
	{
		// Token: 0x0600E9F4 RID: 59892 RVA: 0x005B892A File Offset: 0x005B6B2A
		private SPSiteSubscriptionMetadata(Guid subscriptionId, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			this.Initialize(subscriptionId, null, proxy);
			this.m_exists = false;
		}

		// Token: 0x0600E9F5 RID: 59893 RVA: 0x005B8944 File Offset: 0x005B6B44
		private SPSiteSubscriptionMetadata(SPSubscriptionMetadata metadata, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			if (metadata == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(885847U, ULSCat.msoulscat_WSS_SiteSubscription, "metadata", typeof(ArgumentNullException));
			}
			string text = SPSiteSubscriptionMetadata.ValidateSubscriptionName(true, metadata.Name);
			this.Initialize(metadata.SubscriptionId, text, proxy);
			this.m_exists = true;
		}

		// Token: 0x0600E9F6 RID: 59894 RVA: 0x005B899C File Offset: 0x005B6B9C
		private SPSiteSubscriptionMetadata(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy, bool useTenantStore)
		{
			if (!useTenantStore)
			{
				throw new NotSupportedException("This constructor does not supported called by Non-UseTenantStore mode.");
			}
			this.m_UseTenantStore = true;
			if (string.IsNullOrEmpty(name))
			{
				this.m_exists = false;
				this.Initialize(subscriptionId, null, proxy);
				return;
			}
			this.m_exists = true;
			this.Initialize(subscriptionId, SPSiteSubscriptionMetadata.ValidateSubscriptionName(true, name), proxy);
		}

		// Token: 0x0600E9F7 RID: 59895 RVA: 0x005B89F4 File Offset: 0x005B6BF4
		internal static SPSiteSubscriptionMetadata CreateNew(Guid subscriptionId, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			return new SPSiteSubscriptionMetadata(subscriptionId, proxy);
		}

		// Token: 0x0600E9F8 RID: 59896 RVA: 0x005B89FD File Offset: 0x005B6BFD
		internal static SPSiteSubscriptionMetadata CreateExisting(SPSubscriptionMetadata metadata, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			return new SPSiteSubscriptionMetadata(metadata, proxy);
		}

		// Token: 0x0600E9F9 RID: 59897 RVA: 0x005B8A06 File Offset: 0x005B6C06
		internal static SPSiteSubscriptionMetadata CreateNewOrExistingWithTenantStore(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			return new SPSiteSubscriptionMetadata(subscriptionId, name, proxy, true);
		}

		// Token: 0x17004774 RID: 18292
		// (get) Token: 0x0600E9FA RID: 59898 RVA: 0x005B8A11 File Offset: 0x005B6C11
		// (set) Token: 0x0600E9FB RID: 59899 RVA: 0x005B8A1C File Offset: 0x005B6C1C
		internal string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				string text = SPSiteSubscriptionMetadata.ValidateSubscriptionName(true, value);
				if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OdpIDN, null, null))
				{
					if (text.StartsWith("xn--", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(5620483U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "SiteSubscription name {0} is not a Unicode string.", new object[] { text });
						throw new SPException(SPResource.GetString("IdnUrlNotInUnicodeString", new object[0]));
					}
					text = UrlConverter.ConvertHostToAscii(text, false);
					if (text == null)
					{
						ULS.SendTraceTag(5620484U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "Failed to convert host {0} to ascii.", new object[] { value });
						throw new SPException(SPResource.GetString("IdnUrlConversionFailed", new object[0]));
					}
				}
				if (this.CompareName(text) != 0)
				{
					this.m_name = text;
				}
			}
		}

		// Token: 0x17004775 RID: 18293
		// (get) Token: 0x0600E9FC RID: 59900 RVA: 0x005B8ADB File Offset: 0x005B6CDB
		internal Guid SubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
		}

		// Token: 0x17004776 RID: 18294
		// (get) Token: 0x0600E9FD RID: 59901 RVA: 0x005B8AE3 File Offset: 0x005B6CE3
		internal bool Exists
		{
			get
			{
				return this.m_exists;
			}
		}

		// Token: 0x0600E9FE RID: 59902 RVA: 0x005B8AEC File Offset: 0x005B6CEC
		internal void Update(bool shouldForceUpdate)
		{
			if (string.IsNullOrEmpty(this.m_name))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2380610U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
			}
			this.TransactUpdateMetadata(shouldForceUpdate);
			this.m_oldName = this.m_name;
			this.m_exists = true;
		}

		// Token: 0x0600E9FF RID: 59903 RVA: 0x005B8B50 File Offset: 0x005B6D50
		internal void Delete()
		{
			if (this.m_exists)
			{
				if (this.m_UseTenantStore)
				{
					using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.SubscriptionId, false))
					{
						sptenantStore.RemoveProperty("SubscriptionName");
					}
				}
				if (!this.m_BypassSubscriptionSettingsServiceOnWrite)
				{
					this.m_proxy.DeleteSubscriptionMetadata(this.m_subscriptionId, true);
				}
			}
			this.m_exists = false;
			this.m_oldName = null;
		}

		// Token: 0x0600EA00 RID: 59904 RVA: 0x005B8BCC File Offset: 0x005B6DCC
		internal int CompareName(string compareTo)
		{
			return string.Compare(this.m_name, compareTo, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600EA01 RID: 59905 RVA: 0x005B8BDC File Offset: 0x005B6DDC
		internal static string ValidateSubscriptionName(bool shouldThrow, string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				if (shouldThrow)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885850U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
				}
				return null;
			}
			string text = name.Trim();
			if (string.IsNullOrEmpty(text))
			{
				if (shouldThrow)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885851U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
				}
				return null;
			}
			int length = text.Length;
			if (48 < length)
			{
				if (shouldThrow)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(885852U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
				}
				return null;
			}
			for (int i = 0; i < length; i++)
			{
				if (!char.IsLetterOrDigit(text[i]) && text[i] != '-')
				{
					if (shouldThrow)
					{
						SPUtility.ThrowSPExceptionWithTraceTag(885853U, ULSCat.msoulscat_WSS_SiteSubscription, "ContainsIllegalChar", new object[]
						{
							text,
							text[i]
						});
					}
					return null;
				}
			}
			return text;
		}

		// Token: 0x0600EA02 RID: 59906 RVA: 0x005B8D10 File Offset: 0x005B6F10
		private void Initialize(Guid subscriptionId, string name, SPSubscriptionSettingsServiceApplicationProxy proxy)
		{
			if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(subscriptionId))
			{
				if (null == proxy)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(885854U, ULSCat.msoulscat_WSS_SiteSubscription, "proxy", typeof(ArgumentNullException));
				}
			}
			else
			{
				ULS.SendTraceTag(36501154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSiteSubscriptionMetadata:Initialize - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
			}
			this.m_subscriptionId = subscriptionId;
			this.m_name = name;
			this.m_oldName = name;
			this.m_proxy = proxy;
			if (this.m_UseTenantStore)
			{
				this.InitializeTenantStore(this.m_subscriptionId);
			}
		}

		// Token: 0x0600EA03 RID: 59907 RVA: 0x005B8D94 File Offset: 0x005B6F94
		private void InitializeTenantStore(Guid siteSubscriptionId)
		{
			this.m_subscriptionId = siteSubscriptionId;
			if (this.m_subscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(4745378U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionMetadata: SubscriptionId is empty, postponing tenant store initialization...");
				this.m_UseTenantStore = false;
				return;
			}
			this.m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(this.m_subscriptionId, ref this.m_BypassSubscriptionSettingsServiceOnWrite, ref this.m_ShouldReadFromTenantStore, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing);
		}

		// Token: 0x0600EA04 RID: 59908 RVA: 0x005B8E04 File Offset: 0x005B7004
		private void TransactUpdateMetadata(bool shouldForceUpdate)
		{
			if (string.IsNullOrEmpty(this.m_name))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2380611U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
			}
			try
			{
				this.UpdateMetadata(shouldForceUpdate);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2380612U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Unexpected, "Failed to update the tenant name to {0}. Exception: {1}", new object[]
				{
					this.m_name,
					ex.ToString()
				});
				ULS.SendTraceTag(2380613U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.High, "Failed to update the tenant name to {0}. Will attempt to rollback the tenant name to the old tenant name {1}", new object[] { this.m_name, this.m_oldName });
				if (!this.m_exists)
				{
					throw;
				}
				string oldName = this.m_oldName;
				this.m_oldName = this.m_name;
				this.m_name = oldName;
				this.UpdateMetadata(shouldForceUpdate);
				throw;
			}
		}

		// Token: 0x0600EA05 RID: 59909 RVA: 0x005B8F00 File Offset: 0x005B7100
		private void UpdateMetadata(bool shouldForceUpdate)
		{
			if (string.IsNullOrEmpty(this.m_name))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(2380614U, ULSCat.msoulscat_WSS_SiteSubscription, "SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) });
			}
			if (this.CompareName(this.m_oldName) == 0 && !shouldForceUpdate)
			{
				return;
			}
			if (this.m_UseTenantStore)
			{
				using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.SubscriptionId, false))
				{
					sptenantStore.AddOrUpdateProperty("SubscriptionName", this.Name);
				}
			}
			if (!this.m_BypassSubscriptionSettingsServiceOnWrite)
			{
				this.m_proxy.PutSubscriptionMetadata(this, true);
			}
			if (!this.m_exists)
			{
				return;
			}
			List<Guid> list = new List<Guid>();
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = SPFarm.Local.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				list = ispsiteLookupProviderSiteSubscription.GetContentDatabaseIdsBySiteSubscription(this.m_subscriptionId);
			}
			if (list.Count != 0)
			{
				foreach (Guid guid in list)
				{
					SPContentDatabase spcontentDatabase = (SPContentDatabase)SPFarm.Local.GetObject(guid);
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSubscriptionName(new Guid?(this.m_subscriptionId), this.m_name))
					{
						spcontentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						int returnValue = spsqlCommand.ReturnValue;
						if (returnValue != 0)
						{
							throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_SetSubscriptionName", spsqlCommand.ReturnValue }));
						}
					}
				}
				ispsiteLookupProviderSiteSubscription.SetSubscriptionName(this.m_subscriptionId, this.m_name);
			}
		}

		// Token: 0x040092E5 RID: 37605
		private string m_oldName;

		// Token: 0x040092E6 RID: 37606
		private string m_name;

		// Token: 0x040092E7 RID: 37607
		private Guid m_subscriptionId;

		// Token: 0x040092E8 RID: 37608
		private SPSubscriptionSettingsServiceApplicationProxy m_proxy;

		// Token: 0x040092E9 RID: 37609
		private bool m_exists;

		// Token: 0x040092EA RID: 37610
		private bool m_UseTenantStore;

		// Token: 0x040092EB RID: 37611
		private bool m_IsReadOnlyModeDueToFallBack;

		// Token: 0x040092EC RID: 37612
		private bool m_IsFundamentalSiteMissing;

		// Token: 0x040092ED RID: 37613
		private bool m_BypassSubscriptionSettingsServiceOnWrite;

		// Token: 0x040092EE RID: 37614
		private bool m_ShouldReadFromTenantStore;
	}
}
