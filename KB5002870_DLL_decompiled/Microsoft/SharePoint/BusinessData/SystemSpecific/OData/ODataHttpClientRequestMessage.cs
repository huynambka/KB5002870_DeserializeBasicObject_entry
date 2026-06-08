using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class ODataHttpClientRequestMessage : IBCSODataRequest, IODataRequestMessage
{
	private HttpWebRequest request;

	private ODataOperation operation;

	public bool PreAuthenticate
	{
		get
		{
			return request.PreAuthenticate;
		}
		set
		{
			request.PreAuthenticate = value;
		}
	}

	public IEnumerable<KeyValuePair<string, string>> Headers
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string Method
	{
		get
		{
			return request.Method switch
			{
				"GET" => "GET", 
				"PUT" => "PUT", 
				"POST" => "POST", 
				"DELETE" => "DELETE", 
				_ => "GET", 
			};
		}
		set
		{
			switch (value)
			{
			case "GET":
				request.Method = "GET";
				break;
			case "DELETE":
				request.Method = "DELETE";
				break;
			case "POST":
				request.Method = "POST";
				break;
			case "PUT":
				request.Method = "PUT";
				break;
			}
		}
	}

	public long ContentLength
	{
		get
		{
			return request.ContentLength;
		}
		set
		{
			request.ContentLength = value;
		}
	}

	public string ContentType
	{
		get
		{
			return request.ContentType;
		}
		set
		{
			request.ContentType = value;
		}
	}

	public Uri Url
	{
		get
		{
			return request.RequestUri;
		}
		set
		{
			throw new ArgumentException("Request Uri cannot be changed");
		}
	}

	public ICredentials Credentials
	{
		get
		{
			return request.Credentials;
		}
		set
		{
			request.Credentials = value;
		}
	}

	public int Timeout
	{
		get
		{
			return request.Timeout;
		}
		set
		{
			request.Timeout = value;
		}
	}

	public IWebProxy Proxy
	{
		get
		{
			return request.Proxy;
		}
		set
		{
			request.Proxy = value;
		}
	}

	public string ConnectionGroupName
	{
		get
		{
			return request.ConnectionGroupName;
		}
		set
		{
			request.ConnectionGroupName = value;
		}
	}

	public HttpWebRequest OriginalRequest => request;

	public ODataHttpClientRequestMessage(string uri, ODataOperation operation)
	{
		request = (HttpWebRequest)WebRequest.Create(new Uri(uri));
		request.AllowAutoRedirect = false;
		this.operation = operation;
	}

	public string GetHeader(string headerName)
	{
		if (string.IsNullOrWhiteSpace(headerName))
		{
			throw new ArgumentNullException("headerName");
		}
		return request.Headers.Get(headerName);
	}

	public Stream GetStream()
	{
		return request.GetRequestStream();
	}

	public IBCSODataResponse GetResponse()
	{
		WebResponse response = request.GetResponse();
		return new ODataHttpClientResponseMessage((HttpWebResponse)response, operation);
	}

	public void SetHeader(string headerName, string headerValue)
	{
		if (string.IsNullOrWhiteSpace(headerName))
		{
			throw new ArgumentNullException("headerName");
		}
		switch (headerName)
		{
		case "Content-Type":
			request.ContentType = headerValue;
			break;
		case "Accept":
			request.Accept = headerValue;
			break;
		case "User-Agent":
			request.UserAgent = headerValue;
			break;
		default:
			request.Headers[headerName] = headerValue;
			break;
		}
	}

	public void AddCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		request.ClientCertificates.Add(certificate);
	}

	public void RemoveCertificate(X509Certificate2 certificate)
	{
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		request.ClientCertificates.Remove(certificate);
	}
}
