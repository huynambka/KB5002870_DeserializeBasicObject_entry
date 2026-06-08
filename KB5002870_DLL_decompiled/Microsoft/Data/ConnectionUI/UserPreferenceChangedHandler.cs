using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Win32;

namespace Microsoft.Data.ConnectionUI;

internal sealed class UserPreferenceChangedHandler : IComponent, IDisposable
{
	private Form _form;

	public ISite Site
	{
		get
		{
			return _form.Site;
		}
		set
		{
		}
	}

	public event EventHandler Disposed;

	public UserPreferenceChangedHandler(Form form)
	{
		SystemEvents.UserPreferenceChanged += HandleUserPreferenceChanged;
		_form = form;
	}

	~UserPreferenceChangedHandler()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void HandleUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
	{
		IUIService iUIService = ((_form.Site != null) ? (_form.Site.GetService(typeof(IUIService)) as IUIService) : null);
		if (iUIService != null && iUIService.Styles["DialogFont"] is Font font)
		{
			_form.Font = font;
		}
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			SystemEvents.UserPreferenceChanged -= HandleUserPreferenceChanged;
			if (this.Disposed != null)
			{
				this.Disposed(this, EventArgs.Empty);
			}
		}
	}
}
