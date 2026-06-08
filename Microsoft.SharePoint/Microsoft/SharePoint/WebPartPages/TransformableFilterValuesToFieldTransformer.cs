using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FF8 RID: 12280
	[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IWebPartField))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TransformableFilterValuesToFieldTransformer : WebPartTransformer, IWebPartField
	{
		// Token: 0x170098F4 RID: 39156
		// (get) Token: 0x0601DBE4 RID: 121828 RVA: 0x00A47224 File Offset: 0x00A45424
		PropertyDescriptor IWebPartField.Schema
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				PropertyDescriptor propertyDescriptor = null;
				if (this.providerFilter != null)
				{
					propertyDescriptor = new FilterValuesStringPropertyDescriptor(this.providerFilter);
				}
				return propertyDescriptor;
			}
		}

		// Token: 0x0601DBE5 RID: 121829 RVA: 0x00A47248 File Offset: 0x00A45448
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartField.GetFieldValue(FieldCallback callback)
		{
			PropertyDescriptor schema = ((IWebPartField)this).Schema;
			if (this.providerFilter != null && schema != null)
			{
				callback(schema.GetValue(this.providerFilter));
			}
		}

		// Token: 0x0601DBE6 RID: 121830 RVA: 0x00A47279 File Offset: 0x00A45479
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object Transform(object providerData)
		{
			this.providerFilter = (ITransformableFilterValues)providerData;
			return this;
		}

		// Token: 0x04018EC5 RID: 102085
		private ITransformableFilterValues providerFilter;
	}
}
