using System;
using System.Net;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class SafeXmlResolver : XmlUrlResolver
{
	private Solution _solution;

	public override ICredentials Credentials
	{
		set
		{
			base.Credentials = value;
		}
	}

	internal SafeXmlResolver()
	{
	}

	internal SafeXmlResolver(Solution solution)
	{
		_solution = solution;
	}

	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		if (_solution != null && _solution.SecurityManager.IsDomainSafeUrl(absoluteUri.ToString()))
		{
			return base.GetEntity(absoluteUri, role, ofObjectToReturn);
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SecurityAccessDenied);
	}
}
