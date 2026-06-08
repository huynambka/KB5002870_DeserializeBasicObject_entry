using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web.Services.Protocols;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BdcSoapHttpClientProtocol : SoapHttpClientProtocol
{
	private Dictionary<string, SecureString> customHeaderCollection;

	public IDictionary<string, SecureString> BdcHttpCustomHeaderCollection
	{
		get
		{
			if (customHeaderCollection == null)
			{
				customHeaderCollection = new Dictionary<string, SecureString>(2);
			}
			return customHeaderCollection;
		}
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		WebRequest webRequest = base.GetWebRequest(uri);
		if (customHeaderCollection != null && webRequest != null)
		{
			foreach (string key in customHeaderCollection.Keys)
			{
				if (string.IsNullOrEmpty(key))
				{
					continue;
				}
				SecureString secureString = customHeaderCollection[key];
				if (secureString != null)
				{
					string text = null;
					IntPtr ptr = IntPtr.Zero;
					try
					{
						ptr = Marshal.SecureStringToBSTR(secureString);
						text = Marshal.PtrToStringBSTR(ptr);
					}
					finally
					{
						Marshal.FreeBSTR(ptr);
					}
					if (text != null)
					{
						webRequest.Headers.Add(key, Convert.ToBase64String(Encoding.UTF8.GetBytes(text)));
					}
				}
			}
		}
		return webRequest;
	}
}
