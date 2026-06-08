using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Protocols;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.SystemSpecific;

public class BdcSoapHttpClientProtocol : SoapHttpClientProtocol
{
	private IBdcSoapHttpClientProtocolExtension extension;

	private ILobSystemInstance lobSystemInstance;

	private Dictionary<string, SecureString> customHeaderCollection;

	private static Type extensionType;

	private static Type throttledWebResponseType;

	private static object syncRoot = new object();

	public ILobSystemInstance LobSystemInstance
	{
		get
		{
			return lobSystemInstance;
		}
		set
		{
			lobSystemInstance = value;
		}
	}

	public static Type ExtensionType
	{
		get
		{
			return extensionType;
		}
		set
		{
			if (!(extensionType == null))
			{
				return;
			}
			lock (syncRoot)
			{
				if (value == null || !typeof(IBdcSoapHttpClientProtocolExtension).IsAssignableFrom(value))
				{
					throw new InvalidOperationException();
				}
				if (extensionType == null)
				{
					extensionType = value;
				}
			}
		}
	}

	public static Type ThrottledWebResponseType
	{
		get
		{
			return throttledWebResponseType;
		}
		set
		{
			if (!(throttledWebResponseType == null))
			{
				return;
			}
			lock (syncRoot)
			{
				if (value == null || !value.IsSubclassOf(typeof(WebResponse)))
				{
					throw new InvalidOperationException();
				}
				if (throttledWebResponseType == null)
				{
					throttledWebResponseType = value;
				}
			}
		}
	}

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

	internal IBdcSoapHttpClientProtocolExtension Extension
	{
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true, RestrictedMemberAccess = true)]
		[SecurityPermission(SecurityAction.Assert, ControlEvidence = true, ControlPolicy = true, UnmanagedCode = true)]
		get
		{
			if (extension == null)
			{
				lock (syncRoot)
				{
					extension = (IBdcSoapHttpClientProtocolExtension)Activator.CreateInstance(extensionType, this);
				}
			}
			return extension;
		}
	}

	protected new object[] Invoke(string methodName, object[] parameters)
	{
		if (methodName == null)
		{
			throw new ArgumentNullException("methodName");
		}
		VerifyExtensionIsAvailable();
		return extension.Invoke(methodName, parameters);
	}

	protected new IAsyncResult BeginInvoke(string methodName, object[] parameters, AsyncCallback callback, object asyncState)
	{
		if (methodName == null)
		{
			throw new ArgumentNullException("methodName");
		}
		VerifyExtensionIsAvailable();
		return extension.BeginInvoke(methodName, parameters, callback, asyncState);
	}

	protected new object[] EndInvoke(IAsyncResult asyncResult)
	{
		VerifyExtensionIsAvailable();
		return extension.EndInvoke(asyncResult);
	}

	protected new void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback)
	{
		if (methodName == null)
		{
			throw new ArgumentNullException("methodName");
		}
		VerifyExtensionIsAvailable();
		extension.InvokeAsync(methodName, parameters, callback);
	}

	protected new void InvokeAsync(string methodName, object[] parameters, SendOrPostCallback callback, object userState)
	{
		if (methodName == null)
		{
			throw new ArgumentNullException("methodName");
		}
		VerifyExtensionIsAvailable();
		extension.InvokeAsync(methodName, parameters, callback, userState);
	}

	protected override WebResponse GetWebResponse(WebRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		return Activator.CreateInstance(ThrottledWebResponseType, base.GetWebResponse(request), lobSystemInstance) as WebResponse;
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

	private void VerifyExtensionIsAvailable()
	{
		if (Extension == null)
		{
			throw new NotSupportedException();
		}
	}
}
