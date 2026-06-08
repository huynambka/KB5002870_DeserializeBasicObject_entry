using System;
using System.Collections.Generic;
using System.Net;
using System.Security;

namespace Microsoft.Office.Server.Search.Query;

public class FormsCredentials : CookieCredentials
{
	private Uri _formsPage;

	private Dictionary<string, string> _pairs;

	private Dictionary<string, SecureString> _securepairs;

	private string _method;

	public Uri FormsPage
	{
		get
		{
			return _formsPage;
		}
		set
		{
			_formsPage = value;
		}
	}

	public Dictionary<string, string> Pairs
	{
		get
		{
			return _pairs;
		}
		set
		{
			_pairs = value;
		}
	}

	public Dictionary<string, SecureString> SecurePairs
	{
		get
		{
			return _securepairs;
		}
		set
		{
			_securepairs = value;
		}
	}

	public string Method
	{
		get
		{
			return _method;
		}
		set
		{
			_method = value;
		}
	}

	private FormsCredentials()
	{
	}

	public FormsCredentials(string formsPage, Dictionary<string, string> pairs)
	{
		_formsPage = new Uri(formsPage);
		_pairs = pairs;
	}

	public FormsCredentials(string formsPage, string errorPage, Dictionary<string, string> pairs, string method, CookieCollection cookies)
	{
		_formsPage = new Uri(formsPage);
		base.ErrorPage = new Uri(errorPage);
		_pairs = pairs;
		_securepairs = null;
		_method = method;
		base.Cookies = cookies;
	}

	public FormsCredentials(string formsPage, string errorPage, Dictionary<string, string> pairs, Dictionary<string, SecureString> securepairs, string method, CookieCollection cookies)
	{
		_formsPage = new Uri(formsPage);
		base.ErrorPage = new Uri(errorPage);
		_pairs = pairs;
		_securepairs = securepairs;
		_method = method;
		base.Cookies = cookies;
	}
}
