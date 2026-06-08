using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

internal sealed class LinkSectionHyperlinkedImageTemplate : ITemplate, IDisposable
{
	private Image _Image;

	private HyperLink _Link;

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

	public HyperLink Link
	{
		get
		{
			return _Link;
		}
		set
		{
			_Link = value;
		}
	}

	public LinkSectionHyperlinkedImageTemplate()
	{
		_Image = new Image();
		_Link = new HyperLink();
	}

	public void InstantiateIn(Control container)
	{
		if (container != null && container.Controls != null && _Link != null && _Link.Controls != null && _Image != null)
		{
			_Link.Controls.Add(_Image);
			container.Controls.Add(_Link);
		}
	}

	public void Dispose()
	{
		_Image.Dispose();
		_Link.Dispose();
	}
}
