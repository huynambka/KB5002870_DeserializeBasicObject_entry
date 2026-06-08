using System;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPSiteSubscriptionAuditContext
{
	public SharePointAuditOperation AuditEvent { get; private set; }

	public SPAuditPolicy ImpactedPolicy { get; private set; }

	public string PropertyName { get; private set; }

	public string DefaultValue { get; private set; }

	public bool CustomAuditEvent { get; private set; }

	public Func<string, string> ValueDecorator { get; private set; }

	public SPSiteSubscriptionAuditContext(SharePointAuditOperation auditEvent, SPAuditPolicy impactedPolicy, string propertyName, string defaultValue, bool customEvent = false, Func<string, string> decorator = null)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		AuditEvent = auditEvent;
		ImpactedPolicy = impactedPolicy;
		PropertyName = propertyName;
		DefaultValue = defaultValue ?? "N/A";
		CustomAuditEvent = customEvent;
		ValueDecorator = decorator;
	}

	public string GetCurrentValue(SPSiteSubscriptionPropertyCollection propertyCollection)
	{
		string result = DefaultValue;
		if (propertyCollection != null)
		{
			try
			{
				if (propertyCollection.ContainsKey(PropertyName))
				{
					object obj = propertyCollection.Entries[PropertyName];
					if (obj != null)
					{
						result = obj.ToString();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647747u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "GetCurrentValue: Failed to read current value for property: '{0}'. Exception: '{1}.'", PropertyName, ex.ToString());
			}
		}
		return result;
	}

	internal void WriteAuditEvent(string oldValue, string newValue)
	{
		ULS.SendTraceTag(18112673u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPSiteSubscriptionAuditContext.WriteAuditEvent: Begin. CustomEvent: '{0}'. Property: '{1}'. OldValue: '{2}'. NewValue: '{3}'.", CustomAuditEvent, PropertyName, oldValue, newValue);
		if (string.Compare(oldValue, newValue, StringComparison.OrdinalIgnoreCase) == 0)
		{
			ULS.SendTraceTag(18952910u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPSiteSubscriptionAuditContext.WriteAuditEvent: Skip auditing since no setting change. Property: '{0}'. OldValue: '{1}'. NewValue: '{2}'.", PropertyName, oldValue, newValue);
		}
		else if (CustomAuditEvent)
		{
			HandleSpecialAuditEvents(oldValue, newValue);
		}
		else
		{
			oldValue = oldValue ?? DefaultValue;
			newValue = newValue ?? string.Empty;
			SPAuditContext sPAuditContext = new SPAuditContext();
			sPAuditContext.ModifiedProperties.Add(ImpactedPolicy, oldValue, newValue, ValueDecorator);
			sPAuditContext.SetCurrentUserAsOriginatingUser();
			SharePointAuditRecord.WriteTenantItem(AuditEvent, sPAuditContext);
		}
	}

	private void HandleSpecialAuditEvents(string oldValue, string newValue)
	{
		if (ImpactedPolicy == SPAuditPolicy.ExternalSharing)
		{
			SPSiteSubscriptionAuditHelper.AuditTenantCollaborationType(oldValue, newValue);
		}
	}
}
