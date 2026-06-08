using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.RequestPipe;

[DataContract]
public sealed class BackendStoreItemLocation : CacheItemLocation
{
	[DataMember]
	private string _uri;

	public string ServiceUri => _uri;

	public BackendStoreItemLocation(string serviceUri)
	{
		if (string.IsNullOrEmpty(serviceUri))
		{
			throw new ArgumentNullException();
		}
		_uri = serviceUri;
	}

	public override string ToString()
	{
		return _uri;
	}

	public override bool IsEqual(CacheItemLocation location)
	{
		if (location == null)
		{
			return false;
		}
		if (!(location is BackendStoreItemLocation backendStoreItemLocation))
		{
			return false;
		}
		return string.Equals(_uri, backendStoreItemLocation.ServiceUri);
	}
}
