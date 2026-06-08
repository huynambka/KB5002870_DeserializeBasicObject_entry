using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x0200029E RID: 670
	internal class SPAuditModifiedProperties
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x001DA247 File Offset: 0x001D8447
		private IDictionary<string, ModifiedProperty> Properties
		{
			get
			{
				if (this.m_Properties == null)
				{
					this.m_Properties = new Dictionary<string, ModifiedProperty>();
				}
				return this.m_Properties;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x001DA264 File Offset: 0x001D8464
		public List<ModifiedProperty> AuditData
		{
			get
			{
				List<ModifiedProperty> list = null;
				if (this.Properties == null || !this.Properties.Any<KeyValuePair<string, ModifiedProperty>>())
				{
					return list;
				}
				return this.Properties.Values.ToList<ModifiedProperty>();
			}
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x001DA2A4 File Offset: 0x001D84A4
		public void Add(string propertyName, string oldValue, string newValue, Func<string, string> decorator = null)
		{
			this.AddInternal(propertyName, oldValue, newValue, decorator);
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x001DA2B4 File Offset: 0x001D84B4
		public void Add(string propertyName, bool? oldValue, bool? newValue, Func<string, string> decorator = null)
		{
			string text = ((oldValue != null) ? oldValue.Value.ToString(CultureInfo.InvariantCulture) : "N/A");
			string text2 = ((newValue != null) ? newValue.Value.ToString(CultureInfo.InvariantCulture) : null);
			this.AddInternal(propertyName, text, text2, decorator);
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x001DA312 File Offset: 0x001D8512
		public void Add(string propertyName, bool oldValue, bool newValue, Func<string, string> decorator = null)
		{
			this.AddInternal(propertyName, oldValue.ToString(CultureInfo.InvariantCulture), newValue.ToString(CultureInfo.InvariantCulture), decorator);
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x001DA338 File Offset: 0x001D8538
		public void Add<T>(string propertyName, T oldValue, T newValue, Func<string, string> decorator = null)
		{
			string text = ((oldValue != null) ? oldValue.ToString() : "N/A");
			string text2 = ((newValue != null) ? newValue.ToString() : null);
			this.AddInternal(propertyName, text, text2, decorator);
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x001DA388 File Offset: 0x001D8588
		public void Add(SPAuditPolicy policy, string oldValue, string newValue, Func<string, string> decorator = null)
		{
			string propertyName = this.GetPropertyName(policy);
			this.Add(propertyName, oldValue, newValue, decorator);
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x001DA3A8 File Offset: 0x001D85A8
		public void Add(SPAuditPolicy policy, bool? oldValue, bool? newValue, Func<string, string> decorator = null)
		{
			string propertyName = this.GetPropertyName(policy);
			this.Add(propertyName, oldValue, newValue, decorator);
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x001DA3C8 File Offset: 0x001D85C8
		public void Add(SPAuditPolicy policy, bool oldValue, bool newValue, Func<string, string> decorator = null)
		{
			string propertyName = this.GetPropertyName(policy);
			this.Add(propertyName, oldValue, newValue, decorator);
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x001DA3E8 File Offset: 0x001D85E8
		private void AddInternal(string propertyName, string oldValue, string newValue, Func<string, string> decorator = null)
		{
			if (propertyName == null || this.Properties.ContainsKey(propertyName) || newValue == null)
			{
				ULS.SendTraceTag(17647764U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditModifiedProperties.AddInternal Cannot log property: '{0}' with value: '{1}'.", new object[] { propertyName, newValue });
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
					ULS.SendTraceTag(17647765U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPAuditModifiedProperties.AddInternal Exception encountered while calling decorator. Property: '{0}'. Ex: '{1}'.", new object[]
					{
						propertyName,
						ex.ToString()
					});
				}
			}
			ModifiedProperty modifiedProperty = new ModifiedProperty
			{
				Name = propertyName,
				OldValue = (oldValue ?? string.Empty),
				NewValue = (newValue ?? string.Empty)
			};
			this.Properties.Add(propertyName, modifiedProperty);
		}

		// Token: 0x06002156 RID: 8534 RVA: 0x001DA4C8 File Offset: 0x001D86C8
		private string GetPropertyName(SPAuditPolicy policy)
		{
			return (policy != SPAuditPolicy.None) ? policy.ToString() : "PolicySetting";
		}

		// Token: 0x040016B1 RID: 5809
		private IDictionary<string, ModifiedProperty> m_Properties;
	}
}
