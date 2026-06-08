using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class VstaApplicationManifest
{
	private EntryPointsCollection entryPointsCollection;

	private AddInUpdateConfiguration updateConfiguration;

	private PostActionCollection postActionCollection;

	private OfficeApplicationCollection customizations;

	public EntryPointsCollection EntryPointsCollection
	{
		get
		{
			if (entryPointsCollection == null)
			{
				entryPointsCollection = new EntryPointsCollection();
			}
			return entryPointsCollection;
		}
		set
		{
			entryPointsCollection = value;
		}
	}

	public AddInUpdateConfiguration UpdateConfiguration
	{
		get
		{
			if (updateConfiguration == null)
			{
				return new AddInUpdateConfiguration(enabled: false, 7, IntervalUnit.days);
			}
			return updateConfiguration;
		}
		set
		{
			updateConfiguration = value;
		}
	}

	public PostActionCollection PostActions
	{
		get
		{
			if (postActionCollection == null)
			{
				postActionCollection = new PostActionCollection();
			}
			return postActionCollection;
		}
		set
		{
			postActionCollection = value;
		}
	}

	public OfficeApplicationCollection Customizations
	{
		get
		{
			if (customizations == null)
			{
				customizations = new OfficeApplicationCollection();
			}
			return customizations;
		}
		set
		{
			customizations = value;
		}
	}

	public VstaApplicationManifest()
	{
		Clear();
	}

	private static XmlWriter CreateCustomXmlWriter(StringWriter stringWriter)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Indent = true;
		xmlWriterSettings.IndentChars = "  ";
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Auto;
		return XmlWriter.Create(stringWriter, xmlWriterSettings);
	}

	private void Clear()
	{
		entryPointsCollection = new EntryPointsCollection();
		postActionCollection = new PostActionCollection();
		customizations = new OfficeApplicationCollection();
	}

	public string ToXml()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = CreateCustomXmlWriter(stringWriter);
		Save(xmlWriter);
		xmlWriter.Flush();
		return stringWriter.ToString();
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("vstav3", "entryPointsCollection", "urn:schemas-microsoft-com:vsta.v3");
		EntryPointsEnumerator enumerator = entryPointsCollection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			EntryPoints current = enumerator.Current;
			writer.WriteStartElement("vstav3", "entryPoints", "urn:schemas-microsoft-com:vsta.v3");
			if (current.Id != null)
			{
				writer.WriteAttributeString("id", current.Id);
			}
			EntryPointEnumerator enumerator2 = current.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				EntryPoint current2 = enumerator2.Current;
				current2.Save(writer);
			}
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		UpdateConfiguration.Save(writer);
		if (postActionCollection != null && postActionCollection.Count > 0)
		{
			writer.WriteStartElement("vstav3", "postActions", "urn:schemas-microsoft-com:vsta.v3");
			PostActionEnumerator enumerator3 = postActionCollection.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				PostAction current3 = enumerator3.Current;
				current3.Save(writer);
			}
			writer.WriteEndElement();
		}
		if (customizations != null && customizations.Count > 0)
		{
			writer.WriteStartElement("vstav3", "application", "urn:schemas-microsoft-com:vsta.v3");
			writer.WriteStartElement("vstov4", "customizations", "urn:schemas-microsoft-com:vsto.v4");
			OfficeApplicationManifestEnumerator enumerator4 = customizations.GetEnumerator();
			while (enumerator4.MoveNext())
			{
				OfficeApplicationManifest current4 = enumerator4.Current;
				current4.Save(writer);
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}
}
