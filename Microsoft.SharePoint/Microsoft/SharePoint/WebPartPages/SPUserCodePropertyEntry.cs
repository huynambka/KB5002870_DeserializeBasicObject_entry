using System;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301B RID: 12315
	internal class SPUserCodePropertyEntry : SPPersonalizablePropertyEntry
	{
		// Token: 0x0601DCFE RID: 122110 RVA: 0x00A4D9D1 File Offset: 0x00A4BBD1
		public SPUserCodePropertyEntry(SPUserCodeProperty spUserCodeProperty, PersonalizationScope scope)
		{
			this._spUserCodeProperty = spUserCodeProperty;
			this._scope = scope;
		}

		// Token: 0x17009938 RID: 39224
		// (get) Token: 0x0601DCFF RID: 122111 RVA: 0x00A4D9E7 File Offset: 0x00A4BBE7
		internal override bool IsWebPartBaseProperty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601DD00 RID: 122112 RVA: 0x00A4D9EA File Offset: 0x00A4BBEA
		internal override object GetPropertyExportValue(object control)
		{
			return this.GetValue(control, false);
		}

		// Token: 0x0601DD01 RID: 122113 RVA: 0x00A4D9F4 File Offset: 0x00A4BBF4
		internal override object GetValue(object control)
		{
			return this.GetValue(control, true);
		}

		// Token: 0x0601DD02 RID: 122114 RVA: 0x00A4DA00 File Offset: 0x00A4BC00
		private object GetValue(object control, bool convertToPersisted)
		{
			SPUserCodeWebPart spuserCodeWebPart = control as SPUserCodeWebPart;
			SPUserCodeProperty spuserCodeProperty = null;
			if (spuserCodeWebPart != null)
			{
				spuserCodeProperty = spuserCodeWebPart.Properties[this.Name];
			}
			string text = null;
			if (spuserCodeProperty != null)
			{
				text = spuserCodeProperty.Value;
			}
			object obj;
			if (convertToPersisted)
			{
				obj = this.ConvertToPersisted(text);
			}
			else
			{
				obj = text;
			}
			return obj;
		}

		// Token: 0x0601DD03 RID: 122115 RVA: 0x00A4DA48 File Offset: 0x00A4BC48
		internal Pair ConvertToPersisted(object value)
		{
			return SPUserCodePropertyPersistence.ConvertToPersisted(value as string, this._spUserCodeProperty.Validated, this._spUserCodeProperty.IsSensitive, this._spUserCodeProperty.ManagedLinkFixup, this._spUserCodeProperty.ManagedLinkConvertServerLinksToRelative, this._spUserCodeProperty.RequiresDesignerPermissionAttribute);
		}

		// Token: 0x0601DD04 RID: 122116 RVA: 0x00A4DA9C File Offset: 0x00A4BC9C
		internal override void SetValue(object control, object value)
		{
			SPUserCodeWebPart spuserCodeWebPart = control as SPUserCodeWebPart;
			if (spuserCodeWebPart != null)
			{
				SPUserCodePropertyEntry.SetValue(spuserCodeWebPart, this.Scope, this.Name, value);
			}
		}

		// Token: 0x0601DD05 RID: 122117 RVA: 0x00A4DAC8 File Offset: 0x00A4BCC8
		internal static void SetValue(SPUserCodeWebPart control, PersonalizationScope scope, string name, object value)
		{
			if (value is Pair)
			{
				Pair pair = value as Pair;
				string text;
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				bool? flag5;
				SPUserCodePropertyPersistence.ConvertFromPersisted(pair, out text, out flag, out flag2, out flag3, out flag4, out flag5);
				PersonalizableAttribute personalizableAttribute = new PersonalizableAttribute(scope, flag2);
				SPUserCodeProperty spuserCodeProperty = new SPUserCodeProperty(name, text, flag, personalizableAttribute, flag3, flag4, flag5);
				control.Properties.AddOrUpdateInternal(spuserCodeProperty);
			}
		}

		// Token: 0x0601DD06 RID: 122118 RVA: 0x00A4DB20 File Offset: 0x00A4BD20
		internal override void SetPropertyImportValue(object control, object value)
		{
			SPUserCodeWebPart spuserCodeWebPart = control as SPUserCodeWebPart;
			if (spuserCodeWebPart != null)
			{
				SPUserCodeProperty spuserCodeProperty = spuserCodeWebPart.Properties[this.Name];
				if (spuserCodeProperty == null)
				{
					spuserCodeProperty = new SPUserCodeProperty();
					spuserCodeProperty.Name = this.Name;
					spuserCodeWebPart.Properties.Add(spuserCodeProperty);
				}
				spuserCodeProperty.Value = value as string;
			}
		}

		// Token: 0x0601DD07 RID: 122119 RVA: 0x00A4DB76 File Offset: 0x00A4BD76
		internal override Type GetTypeForExport(object control)
		{
			return typeof(string);
		}

		// Token: 0x0601DD08 RID: 122120 RVA: 0x00A4DB84 File Offset: 0x00A4BD84
		internal override ManagedLinkAttribute GetManagedLinkAttribute()
		{
			ManagedLinkAttribute managedLinkAttribute = null;
			if (this._spUserCodeProperty.ManagedLinkFixup)
			{
				managedLinkAttribute = new ManagedLinkAttribute();
				managedLinkAttribute.Fixup = this._spUserCodeProperty.ManagedLinkFixup;
				managedLinkAttribute.ConvertServerLinksToRelative = this._spUserCodeProperty.ManagedLinkConvertServerLinksToRelative;
			}
			return managedLinkAttribute;
		}

		// Token: 0x0601DD09 RID: 122121 RVA: 0x00A4DBC9 File Offset: 0x00A4BDC9
		internal override MultilingualAttribute GetMultilingualAttribute()
		{
			return null;
		}

		// Token: 0x0601DD0A RID: 122122 RVA: 0x00A4DBCC File Offset: 0x00A4BDCC
		internal override RequiresDesignerPermissionAttribute GetRequiresDesignerPermissionAttribute()
		{
			RequiresDesignerPermissionAttribute requiresDesignerPermissionAttribute = null;
			if (this._spUserCodeProperty.RequiresDesignerPermissionAttribute != null)
			{
				requiresDesignerPermissionAttribute = new RequiresDesignerPermissionAttribute(this._spUserCodeProperty.RequiresDesignerPermissionAttribute.Value);
			}
			return requiresDesignerPermissionAttribute;
		}

		// Token: 0x17009939 RID: 39225
		// (get) Token: 0x0601DD0B RID: 122123 RVA: 0x00A4DC0A File Offset: 0x00A4BE0A
		internal override string Name
		{
			get
			{
				return this._spUserCodeProperty.Name;
			}
		}

		// Token: 0x1700993A RID: 39226
		// (get) Token: 0x0601DD0C RID: 122124 RVA: 0x00A4DC17 File Offset: 0x00A4BE17
		internal override bool IsSensitive
		{
			get
			{
				return this._spUserCodeProperty.IsSensitive;
			}
		}

		// Token: 0x1700993B RID: 39227
		// (get) Token: 0x0601DD0D RID: 122125 RVA: 0x00A4DC24 File Offset: 0x00A4BE24
		internal override PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x04018F88 RID: 102280
		private SPUserCodeProperty _spUserCodeProperty;

		// Token: 0x04018F89 RID: 102281
		private PersonalizationScope _scope;
	}
}
