using System;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class AssemblyIdentity
{
	private string name;

	private string publicKeyToken;

	private string language;

	private string processorArchitecture;

	private Version version;

	public string Language => language;

	public string ProcessorArchitecture => processorArchitecture;

	public string Name => name;

	public string PublicKeyToken
	{
		get
		{
			return publicKeyToken;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			publicKeyToken = value;
		}
	}

	public Version Version => version;

	public AssemblyIdentity()
	{
		name = string.Empty;
		version = null;
		publicKeyToken = string.Empty;
		language = string.Empty;
		processorArchitecture = string.Empty;
	}

	public AssemblyIdentity(string name, Version version, string publicKeyToken, string language, string processorArchitecture)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name");
		}
		if (version == null)
		{
			throw new ArgumentNullException("version");
		}
		if (string.IsNullOrEmpty(language))
		{
			throw new ArgumentException("language");
		}
		if (string.IsNullOrEmpty(processorArchitecture))
		{
			throw new ArgumentException("processorArchitecture");
		}
		this.name = name;
		this.version = version;
		PublicKeyToken = publicKeyToken;
		this.language = language;
		this.processorArchitecture = processorArchitecture;
	}

	public void Save(XmlWriter writer)
	{
		writer.WriteStartElement("assemblyIdentity");
		writer.WriteAttributeString("name", name);
		writer.WriteAttributeString("version", version.ToString());
		if (publicKeyToken.Length != 0)
		{
			writer.WriteAttributeString("publicKeyToken", publicKeyToken);
		}
		writer.WriteAttributeString("language", language);
		writer.WriteAttributeString("processorArchitecture", processorArchitecture);
		writer.WriteEndElement();
	}
}
