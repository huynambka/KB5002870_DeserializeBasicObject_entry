using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ParameterNameValueHashtable
{
	private Hashtable _coll;

	public Hashtable Collection
	{
		get
		{
			if (_coll == null)
			{
				_coll = new Hashtable();
			}
			return _coll;
		}
	}

	public void Set(string key, string value)
	{
		Collection[key] = value;
	}

	public string GetAt(string key)
	{
		object obj = Collection[key];
		if (obj == null)
		{
			return null;
		}
		return (string)obj;
	}
}
