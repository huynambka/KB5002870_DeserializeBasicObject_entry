using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

internal sealed class LinkSectionImageTemplate : ITemplate, IDisposable
{
	private Image _Image;

	public Image Image
	{
		get
		{
			return _Image;
		}
		set
		{
			_Image = value;
		}
	}

	public LinkSectionImageTemplate()
	{
		_Image = new Image();
	}

	public void InstantiateIn(Control container)
	{
		if (container != null && container.Controls != null && _Image != null)
		{
			container.Controls.Add(_Image);
		}
	}

	public void Dispose()
	{
		_Image.Dispose();
	}
}
