using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FEB RID: 12267
	internal class CustomWebPartProperty
	{
		// Token: 0x04018E9B RID: 102043
		public string PropertyName;

		// Token: 0x04018E9C RID: 102044
		public string PropertyDescription;

		// Token: 0x04018E9D RID: 102045
		public string Catetory;

		// Token: 0x04018E9E RID: 102046
		public bool RequiresDesignerPermission;

		// Token: 0x04018E9F RID: 102047
		public SPClientWebPartElement.ClientWebPartPropertyType propertyType = SPClientWebPartElement.ClientWebPartPropertyType.Boolean;

		// Token: 0x04018EA0 RID: 102048
		public bool IsCSROnly;

		// Token: 0x04018EA1 RID: 102049
		public bool V14Hidden;

		// Token: 0x04018EA2 RID: 102050
		public CustomEnumType customEnum;
	}
}
