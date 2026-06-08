using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IWebPartField))]
public sealed class TransformableFilterValuesToFieldTransformer : WebPartTransformer, IWebPartField
{
	private ITransformableFilterValues providerFilter;

	PropertyDescriptor IWebPartField.Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			PropertyDescriptor result = null;
			if (providerFilter != null)
			{
				result = new FilterValuesStringPropertyDescriptor(providerFilter);
			}
			return result;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartField.GetFieldValue(FieldCallback callback)
	{
		PropertyDescriptor schema = ((IWebPartField)this).Schema;
		if (providerFilter != null && schema != null)
		{
			callback(schema.GetValue(providerFilter));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object Transform(object providerData)
	{
		providerFilter = (ITransformableFilterValues)providerData;
		return this;
	}
}
