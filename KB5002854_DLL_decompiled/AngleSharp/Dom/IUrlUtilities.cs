using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("URLUtils")]
[DomNoInterfaceObject]
public interface IUrlUtilities
{
	[DomName("href")]
	string Href { get; set; }

	[DomName("protocol")]
	string Protocol { get; set; }

	[DomName("host")]
	string Host { get; set; }

	[DomName("hostname")]
	string HostName { get; set; }

	[DomName("port")]
	string Port { get; set; }

	[DomName("pathname")]
	string PathName { get; set; }

	[DomName("search")]
	string Search { get; set; }

	[DomName("hash")]
	string Hash { get; set; }

	[DomName("username")]
	string UserName { get; set; }

	[DomName("password")]
	string Password { get; set; }

	[DomName("origin")]
	string Origin { get; }
}
