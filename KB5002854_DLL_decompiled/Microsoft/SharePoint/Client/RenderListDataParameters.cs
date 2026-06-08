using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.RenderListDataParameters", ValueObject = true, ServerTypeId = "{ae2d69b3-12fa-4ecb-ba76-bba24d51e83d}")]
public class RenderListDataParameters : ClientValueObject
{
	private bool m_addRequiredFields;

	private bool m_allowMultipleValueFilterForTaxonomyFields;

	private bool m_datesInUtc;

	private bool m_expandGroups;

	private bool m_firstGroupOnly;

	private string m_folderServerRelativeUrl;

	private string m_imageFieldsToTryRewriteToCdnUrls;

	private string m_overrideViewXml;

	private string m_paging;

	private RenderListDataOptions m_renderOptions;

	private bool m_replaceGroup;

	private bool m_showStubFiles;

	private string m_viewXml;

	[Remote]
	public bool AddRequiredFields
	{
		get
		{
			return m_addRequiredFields;
		}
		set
		{
			m_addRequiredFields = value;
		}
	}

	[Remote]
	public bool AllowMultipleValueFilterForTaxonomyFields
	{
		get
		{
			return m_allowMultipleValueFilterForTaxonomyFields;
		}
		set
		{
			m_allowMultipleValueFilterForTaxonomyFields = value;
		}
	}

	[Remote]
	public bool DatesInUtc
	{
		get
		{
			return m_datesInUtc;
		}
		set
		{
			m_datesInUtc = value;
		}
	}

	[Remote]
	public bool ExpandGroups
	{
		get
		{
			return m_expandGroups;
		}
		set
		{
			m_expandGroups = value;
		}
	}

	[Remote]
	public bool FirstGroupOnly
	{
		get
		{
			return m_firstGroupOnly;
		}
		set
		{
			m_firstGroupOnly = value;
		}
	}

	[Remote]
	public string FolderServerRelativeUrl
	{
		get
		{
			return m_folderServerRelativeUrl;
		}
		set
		{
			m_folderServerRelativeUrl = value;
		}
	}

	[Remote]
	public string ImageFieldsToTryRewriteToCdnUrls
	{
		get
		{
			return m_imageFieldsToTryRewriteToCdnUrls;
		}
		set
		{
			m_imageFieldsToTryRewriteToCdnUrls = value;
		}
	}

	[Remote]
	public string OverrideViewXml
	{
		get
		{
			return m_overrideViewXml;
		}
		set
		{
			m_overrideViewXml = value;
		}
	}

	[Remote]
	public string Paging
	{
		get
		{
			return m_paging;
		}
		set
		{
			m_paging = value;
		}
	}

	[Remote]
	public RenderListDataOptions RenderOptions
	{
		get
		{
			return m_renderOptions;
		}
		set
		{
			m_renderOptions = value;
		}
	}

	[Remote]
	public bool ReplaceGroup
	{
		get
		{
			return m_replaceGroup;
		}
		set
		{
			m_replaceGroup = value;
		}
	}

	[Remote]
	public bool ShowStubFiles
	{
		get
		{
			return m_showStubFiles;
		}
		set
		{
			m_showStubFiles = value;
		}
	}

	[Remote]
	public string ViewXml
	{
		get
		{
			return m_viewXml;
		}
		set
		{
			m_viewXml = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{ae2d69b3-12fa-4ecb-ba76-bba24d51e83d}";

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AddRequiredFields");
		DataConvert.WriteValueToXmlElement(writer, (object)AddRequiredFields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AllowMultipleValueFilterForTaxonomyFields");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowMultipleValueFilterForTaxonomyFields, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DatesInUtc");
		DataConvert.WriteValueToXmlElement(writer, (object)DatesInUtc, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ExpandGroups");
		DataConvert.WriteValueToXmlElement(writer, (object)ExpandGroups, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FirstGroupOnly");
		DataConvert.WriteValueToXmlElement(writer, (object)FirstGroupOnly, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FolderServerRelativeUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)FolderServerRelativeUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ImageFieldsToTryRewriteToCdnUrls");
		DataConvert.WriteValueToXmlElement(writer, (object)ImageFieldsToTryRewriteToCdnUrls, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OverrideViewXml");
		DataConvert.WriteValueToXmlElement(writer, (object)OverrideViewXml, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Paging");
		DataConvert.WriteValueToXmlElement(writer, (object)Paging, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RenderOptions");
		DataConvert.WriteValueToXmlElement(writer, (object)RenderOptions, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ReplaceGroup");
		DataConvert.WriteValueToXmlElement(writer, (object)ReplaceGroup, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ShowStubFiles");
		DataConvert.WriteValueToXmlElement(writer, (object)ShowStubFiles, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewXml");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewXml, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AddRequiredFields":
			flag = true;
			reader.ReadName();
			m_addRequiredFields = reader.ReadBoolean();
			break;
		case "AllowMultipleValueFilterForTaxonomyFields":
			flag = true;
			reader.ReadName();
			m_allowMultipleValueFilterForTaxonomyFields = reader.ReadBoolean();
			break;
		case "DatesInUtc":
			flag = true;
			reader.ReadName();
			m_datesInUtc = reader.ReadBoolean();
			break;
		case "ExpandGroups":
			flag = true;
			reader.ReadName();
			m_expandGroups = reader.ReadBoolean();
			break;
		case "FirstGroupOnly":
			flag = true;
			reader.ReadName();
			m_firstGroupOnly = reader.ReadBoolean();
			break;
		case "FolderServerRelativeUrl":
			flag = true;
			reader.ReadName();
			m_folderServerRelativeUrl = reader.ReadString();
			break;
		case "ImageFieldsToTryRewriteToCdnUrls":
			flag = true;
			reader.ReadName();
			m_imageFieldsToTryRewriteToCdnUrls = reader.ReadString();
			break;
		case "OverrideViewXml":
			flag = true;
			reader.ReadName();
			m_overrideViewXml = reader.ReadString();
			break;
		case "Paging":
			flag = true;
			reader.ReadName();
			m_paging = reader.ReadString();
			break;
		case "RenderOptions":
			flag = true;
			reader.ReadName();
			m_renderOptions = reader.ReadEnum<RenderListDataOptions>();
			break;
		case "ReplaceGroup":
			flag = true;
			reader.ReadName();
			m_replaceGroup = reader.ReadBoolean();
			break;
		case "ShowStubFiles":
			flag = true;
			reader.ReadName();
			m_showStubFiles = reader.ReadBoolean();
			break;
		case "ViewXml":
			flag = true;
			reader.ReadName();
			m_viewXml = reader.ReadString();
			break;
		}
		return flag;
	}
}
