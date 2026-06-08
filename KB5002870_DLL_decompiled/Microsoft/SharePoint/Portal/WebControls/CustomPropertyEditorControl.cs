using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class CustomPropertyEditorControl<WPType> : CustomPropertyEditorControlBase where WPType : WebPart
{
	protected WPType AssociatedWebPart
	{
		get
		{
			CustomEditorPart customEditorPart = base.EditorPart;
			if (customEditorPart != null)
			{
				return customEditorPart.AssociatedWebPart as WPType;
			}
			return null;
		}
	}

	public CustomPropertyEditorControl()
	{
	}

	public CustomPropertyEditorControl(LocStringId titleId)
	{
		base.Title = StringResourceManager.GetString(titleId);
	}

	public CustomPropertyEditorControl(string title)
	{
		base.Title = title;
	}
}
