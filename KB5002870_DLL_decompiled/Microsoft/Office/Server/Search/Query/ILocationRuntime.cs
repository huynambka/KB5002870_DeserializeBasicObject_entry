using System;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

public interface ILocationRuntime : IDisposable
{
	bool SupportsAsync { get; }

	LocationConfiguration Config { set; }

	Location Location { get; set; }

	XmlDocument SendRequest(string queryURL);

	IAsyncResult SendRequest(string queryURL, ResultCallback callback);

	Exception GetException();

	string EncodeForLocationQueryFormat(string str);

	string DecodeForLocationQueryFormat(string str);

	void Close();
}
