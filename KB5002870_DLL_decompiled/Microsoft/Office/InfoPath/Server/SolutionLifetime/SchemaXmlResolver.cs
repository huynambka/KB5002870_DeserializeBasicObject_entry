using System;
using System.Collections.Generic;
using System.Net;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SchemaXmlResolver : XmlResolver
{
	private Solution _solution;

	private Dictionary<string, string> _namespaceFileNameMap;

	private static Uri _ipfsStoreURI = new Uri("infopath://cabstore/", UriKind.Absolute);

	public override ICredentials Credentials
	{
		set
		{
		}
	}

	public SchemaXmlResolver(Solution solution, Dictionary<string, string> namespaceFileNameMap)
	{
		_solution = solution;
		_namespaceFileNameMap = namespaceFileNameMap;
	}

	public SchemaXmlResolver(Solution solution, string[] schemaFiles)
	{
		_solution = solution;
		_namespaceFileNameMap = CreateFakeNamespacesMap(schemaFiles);
	}

	private static Dictionary<string, string> CreateFakeNamespacesMap(string[] schemaFiles)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string text in schemaFiles)
		{
			dictionary[text] = text;
		}
		return dictionary;
	}

	public override Uri ResolveUri(Uri baseUri, string relativeUri)
	{
		return new Uri(_ipfsStoreURI, relativeUri);
	}

	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
	{
		if (Uri.Compare(_ipfsStoreURI, absoluteUri, UriComponents.SchemeAndServer, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(1831953780u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Improper URL sent to GetEntity: {0}", absoluteUri.ToString());
			return null;
		}
		string components = absoluteUri.GetComponents(UriComponents.Path, UriFormat.SafeUnescaped);
		if (!_solution.Files.ContainsKey(components))
		{
			ULS.SendTraceTag(1831953781u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Schema file to load does not exist in the fileset: {0}", components);
			throw new InfoPathException(components);
		}
		if (_namespaceFileNameMap.ContainsValue(components))
		{
			ULS.SendTraceTag(1831953782u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Schema file was already loaded: {0}", components);
			return null;
		}
		SolutionFile solutionFile = _solution.Files[components];
		return solutionFile.ReadFile();
	}
}
