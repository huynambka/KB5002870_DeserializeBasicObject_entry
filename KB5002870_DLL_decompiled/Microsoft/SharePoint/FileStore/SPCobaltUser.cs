using System;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileStore;

public class SPCobaltUser : CobaltUser
{
	private SPWeb _spWeb;

	private SPUser _spUser;

	private bool _spUserIsLoaded;

	private string _sipAddress;

	private bool _sipAddressIsLoaded;

	public override string Department => null;

	public override string Title => null;

	public override string SamAccountName => null;

	public override string DisplayName
	{
		get
		{
			TryLoadSpUser();
			if (_spUser == null)
			{
				return BasicCobaltUser.Anonymous.DisplayName;
			}
			return _spUser.Name;
		}
	}

	public override string Email
	{
		get
		{
			TryLoadSpUser();
			if (_spUser == null)
			{
				return BasicCobaltUser.Anonymous.Email;
			}
			return _spUser.Email;
		}
	}

	public override string Login
	{
		get
		{
			TryLoadSpUser();
			if (_spUser == null)
			{
				return BasicCobaltUser.Anonymous.Login;
			}
			return _spUser.LoginName;
		}
	}

	public override string SipAddress
	{
		get
		{
			if (!_sipAddressIsLoaded)
			{
				LoadSipAddress();
			}
			return _sipAddress;
		}
	}

	public static SPCobaltUser CreateFromUser(SPUser spUser)
	{
		if (spUser == null)
		{
			throw new ArgumentNullException("spUser");
		}
		return new SPCobaltUser(null, spUser);
	}

	public static SPCobaltUser CreateFromWeb(SPWeb spWeb)
	{
		if (spWeb == null)
		{
			throw new ArgumentNullException("spWeb");
		}
		return new SPCobaltUser(spWeb, null);
	}

	public static SPCobaltUser CreateFromContext()
	{
		return new SPCobaltUser(null, null);
	}

	private SPCobaltUser(SPWeb spWeb, SPUser spUser)
	{
		_spWeb = spWeb;
		_spUser = spUser;
		_spUserIsLoaded = spUser != null;
		_sipAddressIsLoaded = false;
	}

	private void LoadSipAddress()
	{
		try
		{
			TryLoadSpUser();
			_sipAddress = ((_spUser != null) ? _spUser.SipAddress : BasicCobaltUser.Anonymous.SipAddress);
			_sipAddressIsLoaded = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22061968u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Verbose, "Exception ignored getting SIP address in SPCobaltUser.LoadSipAddress: {0}", ex.Message);
		}
	}

	private void TryLoadSpUser()
	{
		if (_spUserIsLoaded)
		{
			return;
		}
		_spUserIsLoaded = true;
		using (ComponentTracer.Create(ComponentId.SharePoint, Log.Level.Verbose, "TryLoadSpUser", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Cobalt\\SPCobaltUser.cs", 145))
		{
			if (_spWeb == null)
			{
				if (SPContext.Current == null)
				{
					throw new InvalidOperationException("No SPContext is available");
				}
				_spWeb = SPContext.Current.Web;
			}
			_spUser = _spWeb.CurrentUser;
		}
	}
}
