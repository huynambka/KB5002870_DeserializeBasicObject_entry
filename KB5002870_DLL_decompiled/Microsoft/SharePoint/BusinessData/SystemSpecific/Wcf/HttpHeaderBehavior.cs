using System;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class HttpHeaderBehavior : IDisposable
{
	private bool disposed;

	private string httpHeaderUserName;

	private string httpHeaderPasswordName;

	private SecureString username;

	private SecureString password;

	private bool addHeaders;

	private bool addAcceptLanguageHeader;

	public HttpHeaderBehavior(Binding binding, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
	{
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		if (methodInstance == null)
		{
			throw new ArgumentNullException("methodInstance");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		RetreiveUserNamePassword(binding, methodInstance, lobSystemInstance);
		addAcceptLanguageHeader = WcfSystemPropertyParser.GetBoolean(((IMetadataObject)lobSystemInstance).GetProperties(), "HttpHeaderSetAcceptLanguage", defaultValue: false);
	}

	~HttpHeaderBehavior()
	{
		Dispose(disposing: false);
	}

	public void AddHeaders(WebHeaderCollection headerCollection)
	{
		if (addHeaders)
		{
			AddHeader(headerCollection, httpHeaderUserName, username);
			AddHeader(headerCollection, httpHeaderPasswordName, password);
		}
		if (addAcceptLanguageHeader)
		{
			headerCollection.Set(HttpRequestHeader.AcceptLanguage, CultureInfo.CurrentUICulture.Name);
		}
	}

	private void RetreiveUserNamePassword(Binding binding, IMethodInstance methodInstance, ILobSystemInstance lobSystemInstance)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary properties = ((IMetadataObject)methodInstance.GetMethod()).GetProperties();
		if (properties != null)
		{
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("HttpHeaderUserName"))
			{
				httpHeaderUserName = ((IReadOnlyDictionary<string, object>)(object)properties)["HttpHeaderUserName"] as string;
			}
			if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("HttpHeaderPassword"))
			{
				httpHeaderPasswordName = ((IReadOnlyDictionary<string, object>)(object)properties)["HttpHeaderPassword"] as string;
			}
		}
		if ((string.IsNullOrEmpty(httpHeaderUserName) && !string.IsNullOrEmpty(httpHeaderPasswordName)) || (!string.IsNullOrEmpty(httpHeaderUserName) && string.IsNullOrEmpty(httpHeaderPasswordName)))
		{
			throw new MissingMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfHttpHeader_cs1"), ((IMetadataStruct)methodInstance).Name, ((IMetadataStruct)lobSystemInstance).Name, "HttpHeaderUserName", "HttpHeaderPassword"));
		}
		if (!string.IsNullOrEmpty(httpHeaderUserName) || !string.IsNullOrEmpty(httpHeaderPasswordName))
		{
			VerifyHttpHeaderSupported(binding);
			BdcSoapClientProtocolExtension.GetSecondarySsoApplicationCredentials(((IMetadataObject)lobSystemInstance).GetProperties(), out username, out password);
			addHeaders = true;
		}
	}

	private void AddHeader(WebHeaderCollection headerCollection, string headerName, SecureString secureHeaderValue)
	{
		string text = null;
		IntPtr ptr = IntPtr.Zero;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureHeaderValue);
			text = Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
			ptr = IntPtr.Zero;
		}
		if (text != null)
		{
			headerCollection.Add(headerName, Convert.ToBase64String(Encoding.UTF8.GetBytes(text)));
		}
	}

	private void VerifyHttpHeaderSupported(Binding binding)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (binding is BasicHttpBinding || binding is WSHttpBindingBase)
		{
			return;
		}
		if (binding is CustomBinding customBinding)
		{
			foreach (BindingElement element in customBinding.Elements)
			{
				if (element is HttpTransportBindingElement)
				{
					return;
				}
			}
		}
		throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_WcfHttpHeader_cs2"), new object[2] { "HttpHeaderUserName", "HttpHeaderPassword" }));
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed && disposing)
		{
			if (username != null)
			{
				username.Dispose();
				username = null;
			}
			if (password != null)
			{
				password.Dispose();
				password = null;
			}
		}
	}
}
