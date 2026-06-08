using System;
using System.Runtime.Remoting.Contexts;

namespace Microsoft.SharePoint.Administration.Claims;

internal class SPGuestUserContextProperty : IContextProperty
{
	public const string SPGuestUserContextPropertyName = "SPGuestUserContextProperty";

	private SPGuestUserContext _guestUserContext;

	public string Name => "SPGuestUserContextProperty";

	public SPGuestUserContext GuestUserContext
	{
		get
		{
			return _guestUserContext;
		}
		private set
		{
			_guestUserContext = value;
		}
	}

	public SPGuestUserContextProperty()
	{
	}

	public SPGuestUserContextProperty(SPGuestUserContext guestUserContext)
	{
		if (guestUserContext == null)
		{
			throw new ArgumentNullException("guestUserContext");
		}
		GuestUserContext = guestUserContext;
	}

	public void Freeze(Context newContext)
	{
	}

	public bool IsNewContextOK(Context newCtx)
	{
		return false;
	}
}
