using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFB RID: 12027
	internal sealed class SPEditorPartNumericProperty : SPEditorPartProperty
	{
		// Token: 0x0601D1B0 RID: 119216 RVA: 0x009F7748 File Offset: 0x009F5948
		public SPEditorPartNumericProperty(string name, string displayName, bool requiresDesignerPermission, Type propertyType)
			: base(name, displayName, requiresDesignerPermission)
		{
			if (!ExtendedPropertyInfo.IsNumericType(propertyType))
			{
				string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[] { "propertyType" });
				throw new ArgumentException(text, "propertyType");
			}
			this.m_propertyType = propertyType;
		}

		// Token: 0x17009661 RID: 38497
		// (get) Token: 0x0601D1B1 RID: 119217 RVA: 0x009F77A6 File Offset: 0x009F59A6
		public Type PropertyType
		{
			get
			{
				return this.m_propertyType;
			}
		}

		// Token: 0x0601D1B2 RID: 119218 RVA: 0x009F77AE File Offset: 0x009F59AE
		internal override SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs()
		{
			return new SPEditorPartNumericPropertySyncChangesEventArgs();
		}

		// Token: 0x04018773 RID: 100211
		private Type m_propertyType;
	}
}
