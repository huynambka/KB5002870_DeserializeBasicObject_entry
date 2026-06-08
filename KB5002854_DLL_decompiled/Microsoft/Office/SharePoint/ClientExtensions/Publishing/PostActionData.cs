using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal class PostActionData
{
	private string solutionId;

	private bool isSimpleSolution;

	private bool isSolution;

	private Collection<string> addInUrls;

	private SolutionUpdateConfiguration updateConfiguration;

	public string SolutionId
	{
		get
		{
			return solutionId;
		}
		set
		{
			solutionId = value;
		}
	}

	public bool IsSimpleSolution
	{
		get
		{
			return isSimpleSolution;
		}
		set
		{
			isSimpleSolution = value;
		}
	}

	public bool IsSolution
	{
		get
		{
			return isSolution;
		}
		set
		{
			isSolution = value;
		}
	}

	public Collection<string> AddInUrls
	{
		get
		{
			if (addInUrls == null)
			{
				addInUrls = new Collection<string>();
			}
			return addInUrls;
		}
		set
		{
			addInUrls = value;
		}
	}

	public SolutionUpdateConfiguration UpdateConfiguration
	{
		get
		{
			if (updateConfiguration == null)
			{
				return new SolutionUpdateConfiguration(enabled: true, 7, IntervalUnit.days);
			}
			return updateConfiguration;
		}
		set
		{
			updateConfiguration = value;
		}
	}

	public PostActionData(string solutionId)
	{
		if (string.IsNullOrEmpty(solutionId))
		{
			throw new ArgumentException("solutionId");
		}
		this.solutionId = solutionId;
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
		writer.WriteStartElement("vstav3", "postActionData", "urn:schemas-microsoft-com:vsta.v3");
		writer.WriteStartElement("obav1", "solution", "urn:schemas-microsoft-com:oba.v1");
		writer.WriteAttributeString("solutionId", SolutionId);
		writer.WriteAttributeString("isSimpleSolution", IsSimpleSolution.ToString());
		writer.WriteAttributeString("isSolution", IsSolution.ToString());
		writer.WriteStartElement("obav1", "addins", "urn:schemas-microsoft-com:oba.v1");
		foreach (string addInUrl in AddInUrls)
		{
			writer.WriteStartElement("obav1", "addin", "urn:schemas-microsoft-com:oba.v1");
			writer.WriteAttributeString("url", null, addInUrl);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		if (UpdateConfiguration != null)
		{
			UpdateConfiguration.Save(writer);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}
}
