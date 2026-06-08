using System;
using System.Reflection;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003018 RID: 12312
	internal sealed class SPPropertyInfoPropertyEntry : SPPersonalizablePropertyEntry
	{
		// Token: 0x0601DCE9 RID: 122089 RVA: 0x00A4D467 File Offset: 0x00A4B667
		internal SPPropertyInfoPropertyEntry(PropertyInfo pi, PersonalizableAttribute pa, bool isWebPartBaseProperty, bool isVersion1Property)
		{
			this.m_propertyInfo = pi;
			this.m_personalizableAttribute = pa;
			this.m_isWebPartBaseProperty = isWebPartBaseProperty;
			this.m_isVersion1Property = isVersion1Property;
			this.m_initializedManagedLinkAttribute = false;
			this.m_initializedMultilingualAttribute = false;
			this.m_initializedRequiresDesignerPermissionAttribute = false;
		}

		// Token: 0x17009931 RID: 39217
		// (get) Token: 0x0601DCEA RID: 122090 RVA: 0x00A4D4A1 File Offset: 0x00A4B6A1
		internal PropertyInfo PropertyInfo
		{
			get
			{
				return this.m_propertyInfo;
			}
		}

		// Token: 0x17009932 RID: 39218
		// (get) Token: 0x0601DCEB RID: 122091 RVA: 0x00A4D4A9 File Offset: 0x00A4B6A9
		internal Type PropertyType
		{
			get
			{
				return this.m_propertyInfo.PropertyType;
			}
		}

		// Token: 0x17009933 RID: 39219
		// (get) Token: 0x0601DCEC RID: 122092 RVA: 0x00A4D4B6 File Offset: 0x00A4B6B6
		internal bool IsVersion1Property
		{
			get
			{
				return this.m_isVersion1Property;
			}
		}

		// Token: 0x17009934 RID: 39220
		// (get) Token: 0x0601DCED RID: 122093 RVA: 0x00A4D4BE File Offset: 0x00A4B6BE
		internal override bool IsWebPartBaseProperty
		{
			get
			{
				return this.m_isWebPartBaseProperty;
			}
		}

		// Token: 0x0601DCEE RID: 122094 RVA: 0x00A4D4C6 File Offset: 0x00A4B6C6
		internal override object GetValue(object control)
		{
			return this.m_propertyInfo.GetValue(control, null);
		}

		// Token: 0x0601DCEF RID: 122095 RVA: 0x00A4D4D5 File Offset: 0x00A4B6D5
		internal override void SetValue(object control, object value)
		{
			this.m_propertyInfo.SetValue(control, value, null);
		}

		// Token: 0x0601DCF0 RID: 122096 RVA: 0x00A4D4E5 File Offset: 0x00A4B6E5
		internal override object GetPropertyExportValue(object control)
		{
			return this.GetValue(control);
		}

		// Token: 0x0601DCF1 RID: 122097 RVA: 0x00A4D4EE File Offset: 0x00A4B6EE
		internal override void SetPropertyImportValue(object control, object value)
		{
			this.SetValue(control, value);
		}

		// Token: 0x0601DCF2 RID: 122098 RVA: 0x00A4D4F8 File Offset: 0x00A4B6F8
		internal override Type GetTypeForExport(object control)
		{
			return this.m_propertyInfo.PropertyType;
		}

		// Token: 0x0601DCF3 RID: 122099 RVA: 0x00A4D505 File Offset: 0x00A4B705
		internal override ManagedLinkAttribute GetManagedLinkAttribute()
		{
			if (!this.m_initializedManagedLinkAttribute)
			{
				this.m_initializedManagedLinkAttribute = true;
				if (this.m_isVersion1Property)
				{
					this.m_managedLinkAttribute = null;
				}
				else
				{
					this.m_managedLinkAttribute = SPWebPartReflectionHelper.GetManagedLinkAttribute(this.m_propertyInfo);
				}
			}
			return this.m_managedLinkAttribute;
		}

		// Token: 0x0601DCF4 RID: 122100 RVA: 0x00A4D53E File Offset: 0x00A4B73E
		internal override MultilingualAttribute GetMultilingualAttribute()
		{
			if (!this.m_initializedMultilingualAttribute)
			{
				this.m_initializedMultilingualAttribute = true;
				this.m_multilingualAttribute = SPWebPartReflectionHelper.GetMultilingualAttribute(this.m_propertyInfo);
			}
			return this.m_multilingualAttribute;
		}

		// Token: 0x0601DCF5 RID: 122101 RVA: 0x00A4D566 File Offset: 0x00A4B766
		internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
		{
			if (!this.m_initializedRequiresDesignerPermissionAttribute)
			{
				this.m_initializedRequiresDesignerPermissionAttribute = true;
				this.m_requiresDesignerPermissionAttribute = SPWebPartReflectionHelper.GetRequiresDesignerPermissionAttribute(this.m_propertyInfo);
			}
			return this.m_requiresDesignerPermissionAttribute;
		}

		// Token: 0x17009935 RID: 39221
		// (get) Token: 0x0601DCF6 RID: 122102 RVA: 0x00A4D58E File Offset: 0x00A4B78E
		internal override string Name
		{
			get
			{
				return this.m_propertyInfo.Name;
			}
		}

		// Token: 0x17009936 RID: 39222
		// (get) Token: 0x0601DCF7 RID: 122103 RVA: 0x00A4D59B File Offset: 0x00A4B79B
		internal override bool IsSensitive
		{
			get
			{
				return this.m_personalizableAttribute.IsSensitive;
			}
		}

		// Token: 0x17009937 RID: 39223
		// (get) Token: 0x0601DCF8 RID: 122104 RVA: 0x00A4D5A8 File Offset: 0x00A4B7A8
		internal override PersonalizationScope Scope
		{
			get
			{
				return this.m_personalizableAttribute.Scope;
			}
		}

		// Token: 0x04018F79 RID: 102265
		private PropertyInfo m_propertyInfo;

		// Token: 0x04018F7A RID: 102266
		private PersonalizableAttribute m_personalizableAttribute;

		// Token: 0x04018F7B RID: 102267
		private bool m_isWebPartBaseProperty;

		// Token: 0x04018F7C RID: 102268
		private bool m_isVersion1Property;

		// Token: 0x04018F7D RID: 102269
		private ManagedLinkAttribute m_managedLinkAttribute;

		// Token: 0x04018F7E RID: 102270
		private bool m_initializedManagedLinkAttribute;

		// Token: 0x04018F7F RID: 102271
		private MultilingualAttribute m_multilingualAttribute;

		// Token: 0x04018F80 RID: 102272
		private bool m_initializedMultilingualAttribute;

		// Token: 0x04018F81 RID: 102273
		private RequiresDesignerPermissionAttribute m_requiresDesignerPermissionAttribute;

		// Token: 0x04018F82 RID: 102274
		private bool m_initializedRequiresDesignerPermissionAttribute;
	}
}
