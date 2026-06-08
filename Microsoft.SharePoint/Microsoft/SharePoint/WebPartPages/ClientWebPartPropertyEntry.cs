using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003004 RID: 12292
	internal class ClientWebPartPropertyEntry : SPPersonalizablePropertyEntry
	{
		// Token: 0x0601DC4A RID: 121930 RVA: 0x00A4916A File Offset: 0x00A4736A
		public ClientWebPartPropertyEntry(ClientWebPartProperty clientWebPartProperty)
		{
			this.m_clientWebPartProperty = clientWebPartProperty;
		}

		// Token: 0x1700991B RID: 39195
		// (get) Token: 0x0601DC4B RID: 121931 RVA: 0x00A49179 File Offset: 0x00A47379
		internal override bool IsWebPartBaseProperty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700991C RID: 39196
		// (get) Token: 0x0601DC4C RID: 121932 RVA: 0x00A4917C File Offset: 0x00A4737C
		internal override string Name
		{
			get
			{
				return this.m_clientWebPartProperty.Name;
			}
		}

		// Token: 0x1700991D RID: 39197
		// (get) Token: 0x0601DC4D RID: 121933 RVA: 0x00A49189 File Offset: 0x00A47389
		internal override bool IsSensitive
		{
			get
			{
				return this.m_clientWebPartProperty.IsSensitive;
			}
		}

		// Token: 0x1700991E RID: 39198
		// (get) Token: 0x0601DC4E RID: 121934 RVA: 0x00A49196 File Offset: 0x00A47396
		internal override PersonalizationScope Scope
		{
			get
			{
				return this.m_clientWebPartProperty.Scope;
			}
		}

		// Token: 0x0601DC4F RID: 121935 RVA: 0x00A491A3 File Offset: 0x00A473A3
		internal override object GetValue(object control)
		{
			return this.m_clientWebPartProperty.Value;
		}

		// Token: 0x0601DC50 RID: 121936 RVA: 0x00A491B0 File Offset: 0x00A473B0
		internal override void SetValue(object control, object value)
		{
			this.m_clientWebPartProperty.Value = value as string;
		}

		// Token: 0x0601DC51 RID: 121937 RVA: 0x00A491C3 File Offset: 0x00A473C3
		internal override object GetPropertyExportValue(object control)
		{
			return this.m_clientWebPartProperty.Value;
		}

		// Token: 0x0601DC52 RID: 121938 RVA: 0x00A491D0 File Offset: 0x00A473D0
		internal override void SetPropertyImportValue(object control, object value)
		{
			this.SetValue(control, value);
		}

		// Token: 0x0601DC53 RID: 121939 RVA: 0x00A491DA File Offset: 0x00A473DA
		internal override Type GetTypeForExport(object control)
		{
			return typeof(string);
		}

		// Token: 0x0601DC54 RID: 121940 RVA: 0x00A491E8 File Offset: 0x00A473E8
		internal static void SetValue(ClientWebPart control, string name, object value)
		{
			string text = value as string;
			control.SetPropertyFromDeserialize(name, text);
		}

		// Token: 0x0601DC55 RID: 121941 RVA: 0x00A49204 File Offset: 0x00A47404
		internal override ManagedLinkAttribute GetManagedLinkAttribute()
		{
			ManagedLinkAttribute managedLinkAttribute = null;
			if (this.m_clientWebPartProperty.ManagedLinkFixup)
			{
				managedLinkAttribute = new ManagedLinkAttribute();
				managedLinkAttribute.Fixup = this.m_clientWebPartProperty.ManagedLinkFixup;
				managedLinkAttribute.ConvertServerLinksToRelative = this.m_clientWebPartProperty.ManagedLinkConvertServerLinksToRelative;
			}
			return managedLinkAttribute;
		}

		// Token: 0x0601DC56 RID: 121942 RVA: 0x00A4924C File Offset: 0x00A4744C
		internal override MultilingualAttribute GetMultilingualAttribute()
		{
			MultilingualAttribute multilingualAttribute = null;
			if (this.m_clientWebPartProperty.Multilingual)
			{
				multilingualAttribute = new MultilingualAttribute();
				multilingualAttribute.Multilingual = this.m_clientWebPartProperty.Multilingual;
			}
			return multilingualAttribute;
		}

		// Token: 0x0601DC57 RID: 121943 RVA: 0x00A49280 File Offset: 0x00A47480
		internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
		{
			RequiresDesignerPermissionAttribute requiresDesignerPermissionAttribute = null;
			if (this.m_clientWebPartProperty.RequiresDesignerPermission)
			{
				requiresDesignerPermissionAttribute = new RequiresDesignerPermissionAttribute(this.m_clientWebPartProperty.RequiresDesignerPermission);
			}
			return requiresDesignerPermissionAttribute;
		}

		// Token: 0x1700991F RID: 39199
		// (get) Token: 0x0601DC58 RID: 121944 RVA: 0x00A492AE File Offset: 0x00A474AE
		internal bool DoesPropertValueMatchDefaultValue
		{
			get
			{
				return string.Compare(this.m_clientWebPartProperty.Value, this.m_clientWebPartProperty.DefaultValue, StringComparison.Ordinal) == 0;
			}
		}

		// Token: 0x04018F04 RID: 102148
		private ClientWebPartProperty m_clientWebPartProperty;
	}
}
