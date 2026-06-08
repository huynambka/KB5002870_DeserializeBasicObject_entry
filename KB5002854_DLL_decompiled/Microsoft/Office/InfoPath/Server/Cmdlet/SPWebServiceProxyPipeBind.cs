using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

public sealed class SPWebServiceProxyPipeBind : SPCmdletPipeBind<WebServiceProxyObject>
{
	private Uri _uri;

	private Guid _id;

	public SPWebServiceProxyPipeBind(WebServiceProxyObject wspObj)
		: base(wspObj)
	{
	}

	public SPWebServiceProxyPipeBind(string input)
	{
		try
		{
			_id = new Guid(input);
		}
		catch (FormatException)
		{
			if (Uri.IsWellFormedUriString(input, UriKind.Absolute))
			{
				_uri = new Uri(input);
			}
		}
	}

	public SPWebServiceProxyPipeBind(SPWebApplication webApplication)
	{
		if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
		{
			_id = ((SPPersistedObject)webApplication).Id;
		}
	}

	public override WebServiceProxyObject Read()
	{
		WebServiceProxyObject result = null;
		SPWebApplication val = null;
		if (_id != Guid.Empty)
		{
			SPPersistedObject obj = SPFarm.Local.GetObject(_id);
			val = (SPWebApplication)(object)((obj is SPWebApplication) ? obj : null);
		}
		else if (_uri != null)
		{
			val = SPWebApplication.Lookup(_uri);
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			result = new WebServiceProxyObject(val);
		}
		return result;
	}

	protected override void Discover(WebServiceProxyObject instance)
	{
		_id = instance.Id;
	}
}
