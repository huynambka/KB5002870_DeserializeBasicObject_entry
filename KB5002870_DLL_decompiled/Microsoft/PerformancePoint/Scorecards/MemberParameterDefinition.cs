using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberParameterDefinition
{
	private static XmlSerializer xmlSerializer;

	private MemberCollection _members;

	private MemberCollection _defaultMembers;

	private Dimension _dimension;

	private string _measureUniqueName;

	public string MeasureUniqueName
	{
		get
		{
			return _measureUniqueName;
		}
		set
		{
			_measureUniqueName = value;
		}
	}

	public Dimension Dimension
	{
		get
		{
			return _dimension;
		}
		set
		{
			_dimension = value;
		}
	}

	[XmlArray]
	public MemberCollection Members
	{
		get
		{
			return _members;
		}
		set
		{
			_members = value;
		}
	}

	[XmlArray]
	public MemberCollection DefaultMembers
	{
		get
		{
			return _defaultMembers;
		}
		set
		{
			_defaultMembers = value;
		}
	}

	public MemberParameterDefinition()
	{
		_members = new MemberCollection();
		_defaultMembers = new MemberCollection();
		_dimension = null;
		_measureUniqueName = string.Empty;
	}

	public static MemberParameterDefinition Deserialize(string xml)
	{
		if (!string.IsNullOrEmpty(xml))
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(MemberParameterDefinition));
			}
			MemberParameterDefinition memberParameterDefinition = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
			return (MemberParameterDefinition)xmlSerializer.Deserialize(xmlReader);
		}
		return null;
	}

	public static string Serialize(MemberParameterDefinition data)
	{
		if (data != null)
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(MemberParameterDefinition));
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.CurrentCulture))
			{
				xmlSerializer.Serialize(textWriter, data);
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
