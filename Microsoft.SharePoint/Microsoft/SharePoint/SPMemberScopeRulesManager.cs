using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012AC RID: 4780
	internal class SPMemberScopeRulesManager : IDisposable
	{
		// Token: 0x1700388B RID: 14475
		// (get) Token: 0x0600BD28 RID: 48424 RVA: 0x004C9613 File Offset: 0x004C7813
		private SPTenantStore TenantStore
		{
			get
			{
				if (this.m_TenantStore == null)
				{
					this.m_TenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.m_SiteSubscriptionId, false);
				}
				return this.m_TenantStore;
			}
		}

		// Token: 0x1700388C RID: 14476
		// (get) Token: 0x0600BD29 RID: 48425 RVA: 0x004C9635 File Offset: 0x004C7835
		private SPList MemberScopeRulesList
		{
			get
			{
				return this.m_MemberScopeRulesList;
			}
		}

		// Token: 0x0600BD2A RID: 48426 RVA: 0x004C9640 File Offset: 0x004C7840
		internal static SPMemberScopeRulesManager GetSPMemberScopeRulesManager(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				ULS.SendTraceTag(7193558U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.GetSPMemberScopeRulesManager: Cannot instantiate instance because siteSubscriptionId is Empty Guid.");
				return null;
			}
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HybridPartnerAccess))
			{
				ULS.SendTraceTag(7193559U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.GetSPMemberScopeRulesManager: Cannot instantiate instance because the feature is not enabled.");
				return null;
			}
			SPMemberScopeRulesManager spmemberScopeRulesManager = new SPMemberScopeRulesManager(siteSubscriptionId);
			if (!spmemberScopeRulesManager.Initialize())
			{
				return null;
			}
			return spmemberScopeRulesManager;
		}

		// Token: 0x0600BD2B RID: 48427 RVA: 0x004C96B4 File Offset: 0x004C78B4
		private SPMemberScopeRulesManager(Guid siteSubscriptionId)
		{
			this.m_SiteSubscriptionId = siteSubscriptionId;
		}

		// Token: 0x0600BD2C RID: 48428 RVA: 0x004C96D0 File Offset: 0x004C78D0
		private bool Initialize()
		{
			if (this.m_MemberScopeRulesList != null)
			{
				return true;
			}
			using (new SPMonitoredScope("SPMemberScopeRulesManager.get_MemberScopeRulesList: Fetching Hybrid B2B Policies List", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				if (this.TenantStore == null)
				{
					ULS.SendTraceTag(7193560U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager: TenantStore could not be instantiated.");
					return false;
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("get_MemberScopeRulesList", TaggingUtilities.ReserveTag(7193561U), TaggingUtilities.ReserveTag(7193562U), TaggingUtilities.ReserveTag(7193563U), SPLogType.Engagement, null))
				{
					this.m_MemberScopeRulesList = this.TenantStore.TryGetList("Hybrid B2B Policies");
					if (this.m_MemberScopeRulesList == null)
					{
						ULS.SendTraceTag(7193564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager: Member Scope rules List not found.");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7193565U), "Member Scope rules List not found.", null);
						return false;
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return true;
		}

		// Token: 0x0600BD2D RID: 48429 RVA: 0x004C97E8 File Offset: 0x004C79E8
		internal SPMemberScopeRule GetRule(Guid siteId)
		{
			SPListItem ruleItem = this.GetRuleItem(siteId);
			if (ruleItem == null)
			{
				return null;
			}
			string textFieldValue = this.GetTextFieldValue(ruleItem, B2BPoliciesListFieldDisplayNames.PolicyDetail);
			return this.DeserializeRuleContent(textFieldValue);
		}

		// Token: 0x0600BD2E RID: 48430 RVA: 0x004C9818 File Offset: 0x004C7A18
		internal bool TryAddOrUpdateRule(Guid siteId, SPMemberScopeRule rule)
		{
			if (!this.CheckRule(rule))
			{
				return false;
			}
			SPListItem ruleItem = this.GetRuleItem(siteId);
			if (ruleItem == null)
			{
				return this.AddRuleNoCheck(siteId, rule);
			}
			return this.UpdateRuleNoCheck(ruleItem, rule);
		}

		// Token: 0x0600BD2F RID: 48431 RVA: 0x004C984C File Offset: 0x004C7A4C
		internal bool TryAddRule(Guid siteId, SPMemberScopeRule rule)
		{
			if (this.GetRuleItem(siteId) != null)
			{
				ULS.SendTraceTag(7193566U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager.TryAddRule: Rule already exists on site '{0}'.", new object[] { siteId });
				return false;
			}
			return this.CheckRule(rule) && this.AddRuleNoCheck(siteId, rule);
		}

		// Token: 0x0600BD30 RID: 48432 RVA: 0x004C98A0 File Offset: 0x004C7AA0
		internal bool TryUpdateRule(Guid siteId, SPMemberScopeRule rule)
		{
			SPListItem ruleItem = this.GetRuleItem(siteId);
			if (ruleItem == null)
			{
				ULS.SendTraceTag(7193567U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMemberScopeRulesManager.TryUpdateRule: Rule does not exist on site '{0}'.", new object[] { siteId });
				return false;
			}
			return this.CheckRule(rule) && this.UpdateRuleNoCheck(ruleItem, rule);
		}

		// Token: 0x0600BD31 RID: 48433 RVA: 0x004C98F4 File Offset: 0x004C7AF4
		internal bool TryDeleteRule(Guid siteId)
		{
			SPListItem ruleItem = this.GetRuleItem(siteId);
			if (ruleItem == null)
			{
				return false;
			}
			bool allowUnsafeUpdates = this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates;
			try
			{
				this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = true;
				ruleItem.Delete();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(7193568U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to delete Member Scope Rule item '{0}': {1}", new object[]
				{
					ruleItem.Url,
					ex.ToString()
				});
				return false;
			}
			finally
			{
				this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return true;
		}

		// Token: 0x0600BD32 RID: 48434 RVA: 0x004C99A4 File Offset: 0x004C7BA4
		private bool AddRuleNoCheck(Guid siteId, SPMemberScopeRule rule)
		{
			SPListItem splistItem = this.MemberScopeRulesList.AddItem();
			splistItem[B2BPoliciesListFieldDisplayNames.PolicyDetail] = this.m_Serializer.Serialize(rule);
			splistItem[B2BPoliciesListFieldDisplayNames.PolicyId] = siteId;
			return this.UpdateListItem(splistItem);
		}

		// Token: 0x0600BD33 RID: 48435 RVA: 0x004C99EC File Offset: 0x004C7BEC
		private bool UpdateRuleNoCheck(SPListItem ruleItem, SPMemberScopeRule rule)
		{
			ruleItem[B2BPoliciesListFieldDisplayNames.PolicyDetail] = this.m_Serializer.Serialize(rule);
			return this.UpdateListItem(ruleItem);
		}

		// Token: 0x0600BD34 RID: 48436 RVA: 0x004C9A0C File Offset: 0x004C7C0C
		private bool CheckRule(SPMemberScopeRule rule)
		{
			if (rule == null)
			{
				ULS.SendTraceTag(7193569U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.CheckRule: Rule cannot be null.");
				return false;
			}
			if (rule.SecurityGroupIds != null && rule.SecurityGroupIds.Count > 5)
			{
				ULS.SendTraceTag(7193570U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMemberScopeRulesManager.CheckRule: Security groups count {0} exceeds limit {1}.", new object[]
				{
					rule.SecurityGroupIds.Count,
					5
				});
				return false;
			}
			return true;
		}

		// Token: 0x0600BD35 RID: 48437 RVA: 0x004C9A88 File Offset: 0x004C7C88
		private string GetTextFieldValue(SPListItem item, string fieldName)
		{
			string text = string.Empty;
			try
			{
				text = item[fieldName] as string;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(7193571U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMemberScopeRulesManager.GetTextFieldValue(): Failed to get field with id = '{0}' due to exception '{1}'.", new object[] { fieldName, ex });
			}
			if (text == null)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0600BD36 RID: 48438 RVA: 0x004C9AF0 File Offset: 0x004C7CF0
		private SPMemberScopeRule DeserializeRuleContent(string ruleContent)
		{
			SPMemberScopeRule spmemberScopeRule = null;
			if (string.IsNullOrEmpty(ruleContent))
			{
				return null;
			}
			try
			{
				spmemberScopeRule = this.m_Serializer.Deserialize<SPMemberScopeRule>(ruleContent);
			}
			catch (SerializationException)
			{
				ULS.SendTraceTag(7193600U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Unexpected, "SPMemberScopeRulesManager: Error deseializing rule data: " + ruleContent);
			}
			return spmemberScopeRule;
		}

		// Token: 0x0600BD37 RID: 48439 RVA: 0x004C9B48 File Offset: 0x004C7D48
		private SPListItem GetRuleItem(Guid siteId)
		{
			SPListItem splistItem = null;
			string text = string.Format(CultureInfo.InvariantCulture, "SPHybridB2BPoliciesManager.GetRuleItem: Featching Member Scope Rule from MemberScopeRulesList: {0}", new object[] { this.MemberScopeRulesList.DefaultViewUrl });
			using (new SPMonitoredScope(text, TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				SPQuery spquery = new SPQuery();
				SPField spfield = this.MemberScopeRulesList.Fields[B2BPoliciesListFieldDisplayNames.PolicyId];
				spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n                        <Where>\r\n                            <Eq>\r\n                                <FieldRef Name='{0}' />\r\n                                <Value Type='Guid'>{1}</Value>\r\n                            </Eq>\r\n                        </Where>\r\n                    ", new object[]
				{
					spfield.InternalName,
					siteId.ToString("B")
				});
				SPListItemCollection items = this.MemberScopeRulesList.GetItems(spquery);
				if (items.Count > 0)
				{
					splistItem = items[0];
				}
			}
			return splistItem;
		}

		// Token: 0x0600BD38 RID: 48440 RVA: 0x004C9C3C File Offset: 0x004C7E3C
		private bool UpdateListItem(SPListItem item)
		{
			bool allowUnsafeUpdates = this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates;
			try
			{
				this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = true;
				item.Update();
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(7193601U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to update Member Scope Rule item '{0}': {1}", new object[]
				{
					item.Url,
					ex.ToString()
				});
				return false;
			}
			finally
			{
				this.MemberScopeRulesList.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return true;
		}

		// Token: 0x0600BD39 RID: 48441 RVA: 0x004C9CDC File Offset: 0x004C7EDC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600BD3A RID: 48442 RVA: 0x004C9CEB File Offset: 0x004C7EEB
		protected void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (disposing && this.m_TenantStore != null)
			{
				this.m_TenantStore.Dispose();
				this.m_TenantStore = null;
			}
			this.disposed = true;
		}

		// Token: 0x04006F6F RID: 28527
		private const int SecurityGroupNumberLimitPerRule = 5;

		// Token: 0x04006F70 RID: 28528
		private Guid m_SiteSubscriptionId;

		// Token: 0x04006F71 RID: 28529
		private SPList m_MemberScopeRulesList;

		// Token: 0x04006F72 RID: 28530
		private SPTenantStore m_TenantStore;

		// Token: 0x04006F73 RID: 28531
		private JavaScriptSerializer m_Serializer = new JavaScriptSerializer();

		// Token: 0x04006F74 RID: 28532
		private bool disposed;
	}
}
