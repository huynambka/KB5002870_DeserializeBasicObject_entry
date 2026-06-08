using System;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[ToolboxData("<{0}:SmtAssetPickerImageTemplate runat=server></{0}:SmtAssetPickerImageTemplate>")]
internal sealed class SmtAssetPickerImageTemplate : ITemplate
{
	void ITemplate.InstantiateIn(Control container)
	{
		Image image = new Image();
		image.DataBinding += Img_BindData;
		container.Controls.Add(image);
	}

	private void Img_BindData(object sender, EventArgs e)
	{
		Image image = (Image)sender;
		image.ImageAlign = ImageAlign.Middle;
		GridViewRow gridViewRow = (GridViewRow)image.NamingContainer;
		ICustomTypeDescriptor customTypeDescriptor = (ICustomTypeDescriptor)gridViewRow.DataItem;
		int num = 0;
		while (customTypeDescriptor != null && num < customTypeDescriptor.GetProperties().Count)
		{
			PropertyDescriptor propertyDescriptor = customTypeDescriptor.GetProperties()[num];
			if (propertyDescriptor.DisplayName.Equals("TypeImage") || propertyDescriptor.Name.Equals("TypeImage") || propertyDescriptor.Name.Equals("DocIcon") || propertyDescriptor.DisplayName.Equals("DocIcon"))
			{
				string text = propertyDescriptor.GetValue(gridViewRow.DataItem) as string;
				if (ObjectSerializer.IsValidContext(text))
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(text);
					image.ImageUrl = objectSerializer.AssetIconUrl;
					image.AlternateText = objectSerializer.AssetIconToolTip;
				}
				break;
			}
			num = checked(num + 1);
		}
	}
}
