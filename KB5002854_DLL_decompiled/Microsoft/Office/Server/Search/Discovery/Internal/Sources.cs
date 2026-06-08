using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

[DataContract]
internal class Sources
{
	private SourceTypes sourceType;

	private List<SourceInfo> sourceList;

	private string sourceFederationId;

	private bool searchEverything;

	[DataMember]
	public SourceTypes SourceType
	{
		get
		{
			return sourceType;
		}
		set
		{
			if (value == SourceTypes.SharePoint || value == SourceTypes.Exchange)
			{
				sourceType = value;
				return;
			}
			throw new KeyNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3360), new object[1] { value }));
		}
	}

	[DataMember]
	public List<SourceInfo> SourceList
	{
		get
		{
			return sourceList;
		}
		set
		{
			sourceList = value;
		}
	}

	[DataMember]
	public string SourceFederationId
	{
		get
		{
			return sourceFederationId;
		}
		set
		{
			sourceFederationId = value;
		}
	}

	[DataMember]
	public bool SearchEverything
	{
		get
		{
			return searchEverything;
		}
		set
		{
			searchEverything = value;
		}
	}

	public Sources()
	{
		sourceList = new List<SourceInfo>();
	}

	public Sources(string XmlString)
		: this()
	{
		LoadFromXml(XmlString);
	}

	public void AddSource(SourceInfo source)
	{
		sourceList.Add(source);
	}

	public string ToXml()
	{
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Sources));
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		dataContractSerializer.WriteObject(xmlTextWriter, this);
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	private void LoadFromXml(string xmlString)
	{
		if (!string.IsNullOrEmpty(xmlString))
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(Sources));
			XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString.ToString()));
			Sources sources = (Sources)dataContractSerializer.ReadObject(xmlReader, verifyObjectName: true);
			SourceType = sources.SourceType;
			sourceList = sources.sourceList;
			SourceFederationId = sources.SourceFederationId;
			SearchEverything = sources.SearchEverything;
			xmlReader.Close();
		}
	}
}
