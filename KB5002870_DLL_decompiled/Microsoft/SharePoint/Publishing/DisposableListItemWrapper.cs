using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DisposableListItemWrapper : ListItemWrapper, IDisposable
{
	private bool isDisposed;

	~DisposableListItemWrapper()
	{
		dispose(isDisposing: false);
	}

	public void Dispose()
	{
		dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void dispose(bool isDisposing)
	{
		if (!isDisposed)
		{
			if (isDisposing)
			{
				ListItem.Web.Close();
				ListItem.Web.Site.Close();
			}
			isDisposed = true;
		}
	}
}
