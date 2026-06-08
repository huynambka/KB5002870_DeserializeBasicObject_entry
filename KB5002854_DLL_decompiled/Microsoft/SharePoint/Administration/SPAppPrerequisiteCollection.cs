using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal class SPAppPrerequisiteCollection
{
	private List<SPAppPrerequisite> allPrerequisites = new List<SPAppPrerequisite>();

	internal SPAppPrerequisiteCollection(string prerequisiteXml)
		: this(prerequisiteXml, shouldLog: false)
	{
	}

	internal SPAppPrerequisiteCollection(string prerequisiteXml, bool shouldLog)
	{
		if (string.IsNullOrWhiteSpace(prerequisiteXml))
		{
			throw new ArgumentNullException("prerequisiteXml");
		}
		string s = string.Format(CultureInfo.InvariantCulture, "<App xmlns=\"http://schemas.microsoft.com/sharepoint/2012/app/manifest\" ProductID=\"{{af7895ca-b63d-407d-bfef-445bfb3da193}}\" Version=\"1.0.0.0\" SharePointMinVersion=\"15.0.0.0\" Name=\"Sample\">\r\n<Properties>\r\n    <StartPage>http://sample.com</StartPage>\r\n    <Title>Sample</Title>\r\n</Properties>\r\n{0}\r\n</App>\r\n", new object[1] { "<AppPrincipal><Internal /></AppPrincipal>" + prerequisiteXml });
		using XmlReader schemaDocument = XmlReader.Create(new StringReader(SPAppManifest.XsdContent));
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", schemaDocument);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		using XmlReader reader = XmlReader.Create(new StringReader(s), xmlReaderSettings);
		XDocument xDocument = XDocument.Load(reader);
		XElement xElement = xDocument.Root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisites");
		allPrerequisites = new List<SPAppPrerequisite>();
		foreach (XElement item2 in xElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisite"))
		{
			SPAppPrerequisite item = new SPAppPrerequisite(item2, shouldLog);
			allPrerequisites.Add(item);
		}
	}

	internal SPAppPrerequisiteCollection(IEnumerable<string> capabilityIds, AppPrerequisiteType type)
		: this(capabilityIds, type, shouldLog: false)
	{
	}

	internal SPAppPrerequisiteCollection(IEnumerable<string> capabilityIds, AppPrerequisiteType type, bool shouldLog)
	{
		allPrerequisites = new List<SPAppPrerequisite>();
		foreach (string capabilityId in capabilityIds)
		{
			allPrerequisites.Add(new SPAppPrerequisite(capabilityId, null, type, shouldLog));
		}
	}

	internal SPAppPrerequisiteCollection()
	{
	}

	internal List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
	{
		List<SPCapability> list = new List<SPCapability>();
		if (allPrerequisites != null)
		{
			foreach (SPAppPrerequisite allPrerequisite in allPrerequisites)
			{
				List<SPCapability> list2 = allPrerequisite.CheckMissingCapabilities(prerequisitesCheckingContext);
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
		}
		return list;
	}

	internal bool Exists(Predicate<SPAppPrerequisite> match)
	{
		if (match == null)
		{
			throw new ArgumentNullException("match");
		}
		return allPrerequisites.Exists(match);
	}

	internal void Add(SPAppPrerequisite appPrerequisite)
	{
		allPrerequisites.Add(appPrerequisite);
	}
}
