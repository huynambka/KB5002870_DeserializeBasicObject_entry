using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

internal class SPAuditModifiedProperties
{
	private IDictionary<string, ModifiedProperty> m_Properties;

	private IDictionary<string, ModifiedProperty> Properties
	{
		get
		{
			if (m_Properties == null)
			{
				m_Properties = new Dictionary<string, ModifiedProperty>();
			}
			return m_Properties;
		}
	}

	public List<ModifiedProperty> AuditData
	{
		get
		{
			List<ModifiedProperty> result = null;
			if (Properties == null || !Properties.Any())
			{
				return result;
			}
			return Properties.Values.ToList();
		}
	}

	public void Add(string propertyName, string oldValue, string newValue, Func<string, string> decorator = null)
	{
		AddInternal(propertyName, oldValue, newValue, decorator);
	}

	public void Add(string propertyName, bool? oldValue, bool? newValue, Func<string, string> decorator = null)
	{
		string oldValue2 = (oldValue.HasValue ? oldValue.Value.ToString(CultureInfo.InvariantCulture) : "N/A");
		string newValue2 = (newValue.HasValue ? newValue.Value.ToString(CultureInfo.InvariantCulture) : null);
		AddInternal(propertyName, oldValue2, newValue2, decorator);
	}

	public void Add(string propertyName, bool oldValue, bool newValue, Func<string, string> decorator = null)
	{
		AddInternal(propertyName, oldValue.ToString(CultureInfo.InvariantCulture), newValue.ToString(CultureInfo.InvariantCulture), decorator);
	}

	public void Add<T>(string propertyName, T oldValue, T newValue, Func<string, string> decorator = null)
	{
		string oldValue2 = ((oldValue != null) ? oldValue.ToString() : "N/A");
		string newValue2 = newValue?.ToString();
		AddInternal(propertyName, oldValue2, newValue2, decorator);
	}

	public void Add(SPAuditPolicy policy, string oldValue, string newValue, Func<string, string> decorator = null)
	{
		string propertyName = GetPropertyName(policy);
		Add(propertyName, oldValue, newValue, decorator);
	}

	public void Add(SPAuditPolicy policy, bool? oldValue, bool? newValue, Func<string, string> decorator = null)
	{
		string propertyName = GetPropertyName(policy);
		Add(propertyName, oldValue, newValue, decorator);
	}

	public void Add(SPAuditPolicy policy, bool oldValue, bool newValue, Func<string, string> decorator = null)
	{
		string propertyName = GetPropertyName(policy);
		Add(propertyName, oldValue, newValue, decorator);
	}

	private void AddInternal(string propertyName, string oldValue, string newValue, Func<string, string> decorator = null)
	{
		if (propertyName == null || Properties.ContainsKey(propertyName) || newValue == null)
		{
			ULS.SendTraceTag(17647764u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditModifiedProperties.AddInternal Cannot log property: '{0}' with value: '{1}'.", propertyName, newValue);
			return;
		}
		if (decorator != null)
		{
			try
			{
				oldValue = decorator(oldValue);
				newValue = decorator(newValue);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647765u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditModifiedProperties.AddInternal Exception encountered while calling decorator. Property: '{0}'. Ex: '{1}'.", propertyName, ex.ToString());
			}
		}
		ModifiedProperty modifiedProperty = new ModifiedProperty();
		modifiedProperty.Name = propertyName;
		modifiedProperty.OldValue = oldValue ?? string.Empty;
		modifiedProperty.NewValue = newValue ?? string.Empty;
		ModifiedProperty value = modifiedProperty;
		Properties.Add(propertyName, value);
	}

	private string GetPropertyName(SPAuditPolicy policy)
	{
		return (policy != SPAuditPolicy.None) ? policy.ToString() : "PolicySetting";
	}
}
