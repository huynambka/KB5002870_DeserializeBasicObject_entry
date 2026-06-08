using System;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001301 RID: 4865
	internal class SPSiteSubscriptionAuditContext
	{
		// Token: 0x170039AC RID: 14764
		// (get) Token: 0x0600C0D0 RID: 49360 RVA: 0x004DDCD5 File Offset: 0x004DBED5
		// (set) Token: 0x0600C0D1 RID: 49361 RVA: 0x004DDCDD File Offset: 0x004DBEDD
		public SharePointAuditOperation AuditEvent { get; private set; }

		// Token: 0x170039AD RID: 14765
		// (get) Token: 0x0600C0D2 RID: 49362 RVA: 0x004DDCE6 File Offset: 0x004DBEE6
		// (set) Token: 0x0600C0D3 RID: 49363 RVA: 0x004DDCEE File Offset: 0x004DBEEE
		public SPAuditPolicy ImpactedPolicy { get; private set; }

		// Token: 0x170039AE RID: 14766
		// (get) Token: 0x0600C0D4 RID: 49364 RVA: 0x004DDCF7 File Offset: 0x004DBEF7
		// (set) Token: 0x0600C0D5 RID: 49365 RVA: 0x004DDCFF File Offset: 0x004DBEFF
		public string PropertyName { get; private set; }

		// Token: 0x170039AF RID: 14767
		// (get) Token: 0x0600C0D6 RID: 49366 RVA: 0x004DDD08 File Offset: 0x004DBF08
		// (set) Token: 0x0600C0D7 RID: 49367 RVA: 0x004DDD10 File Offset: 0x004DBF10
		public string DefaultValue { get; private set; }

		// Token: 0x170039B0 RID: 14768
		// (get) Token: 0x0600C0D8 RID: 49368 RVA: 0x004DDD19 File Offset: 0x004DBF19
		// (set) Token: 0x0600C0D9 RID: 49369 RVA: 0x004DDD21 File Offset: 0x004DBF21
		public bool CustomAuditEvent { get; private set; }

		// Token: 0x170039B1 RID: 14769
		// (get) Token: 0x0600C0DA RID: 49370 RVA: 0x004DDD2A File Offset: 0x004DBF2A
		// (set) Token: 0x0600C0DB RID: 49371 RVA: 0x004DDD32 File Offset: 0x004DBF32
		public Func<string, string> ValueDecorator { get; private set; }

		// Token: 0x0600C0DC RID: 49372 RVA: 0x004DDD3C File Offset: 0x004DBF3C
		public SPSiteSubscriptionAuditContext(SharePointAuditOperation auditEvent, SPAuditPolicy impactedPolicy, string propertyName, string defaultValue, bool customEvent = false, Func<string, string> decorator = null)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			this.AuditEvent = auditEvent;
			this.ImpactedPolicy = impactedPolicy;
			this.PropertyName = propertyName;
			this.DefaultValue = defaultValue ?? "N/A";
			this.CustomAuditEvent = customEvent;
			this.ValueDecorator = decorator;
		}

		// Token: 0x0600C0DD RID: 49373 RVA: 0x004DDD98 File Offset: 0x004DBF98
		public string GetCurrentValue(SPSiteSubscriptionPropertyCollection propertyCollection)
		{
			string text = this.DefaultValue;
			if (propertyCollection != null)
			{
				try
				{
					if (propertyCollection.ContainsKey(this.PropertyName))
					{
						object obj = propertyCollection.Entries[this.PropertyName];
						if (obj != null)
						{
							text = obj.ToString();
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17647747U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetCurrentValue: Failed to read current value for property: '{0}'. Exception: '{1}.'", new object[]
					{
						this.PropertyName,
						ex.ToString()
					});
				}
			}
			return text;
		}

		// Token: 0x0600C0DE RID: 49374 RVA: 0x004DDE20 File Offset: 0x004DC020
		internal void WriteAuditEvent(string oldValue, string newValue)
		{
			ULS.SendTraceTag(18112673U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPSiteSubscriptionAuditContext.WriteAuditEvent: Begin. CustomEvent: '{0}'. Property: '{1}'. OldValue: '{2}'. NewValue: '{3}'.", new object[] { this.CustomAuditEvent, this.PropertyName, oldValue, newValue });
			if (string.Compare(oldValue, newValue, StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(18952910U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPSiteSubscriptionAuditContext.WriteAuditEvent: Skip auditing since no setting change. Property: '{0}'. OldValue: '{1}'. NewValue: '{2}'.", new object[] { this.PropertyName, oldValue, newValue });
				return;
			}
			if (this.CustomAuditEvent)
			{
				this.HandleSpecialAuditEvents(oldValue, newValue);
				return;
			}
			oldValue = oldValue ?? this.DefaultValue;
			newValue = newValue ?? string.Empty;
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.ModifiedProperties.Add(this.ImpactedPolicy, oldValue, newValue, this.ValueDecorator);
			spauditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteTenantItem(this.AuditEvent, spauditContext);
		}

		// Token: 0x0600C0DF RID: 49375 RVA: 0x004DDEFF File Offset: 0x004DC0FF
		private void HandleSpecialAuditEvents(string oldValue, string newValue)
		{
			if (this.ImpactedPolicy == SPAuditPolicy.ExternalSharing)
			{
				SPSiteSubscriptionAuditHelper.AuditTenantCollaborationType(oldValue, newValue);
			}
		}
	}
}
