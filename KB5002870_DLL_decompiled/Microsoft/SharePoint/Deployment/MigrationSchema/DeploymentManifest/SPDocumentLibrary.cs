using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.Deployment.MigrationSchema.DeploymentManifest;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.6.81.0")]
[Serializable]
[XmlInclude(typeof(SPPictureLibrary))]
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPDocumentLibrary : SPList
{
	private string documentTemplateUrlField;

	private bool isCatalogField;

	private bool isCatalogFieldSpecified;

	private int thumbnailSizeField;

	private bool thumbnailSizeFieldSpecified;

	private int webImageHeightField;

	private bool webImageHeightFieldSpecified;

	private int webImageWidthField;

	private bool webImageWidthFieldSpecified;

	[XmlAttribute]
	public string DocumentTemplateUrl
	{
		get
		{
			return documentTemplateUrlField;
		}
		set
		{
			documentTemplateUrlField = value;
		}
	}

	[XmlAttribute]
	public bool IsCatalog
	{
		get
		{
			return isCatalogField;
		}
		set
		{
			isCatalogField = value;
		}
	}

	[XmlIgnore]
	public bool IsCatalogSpecified
	{
		get
		{
			return isCatalogFieldSpecified;
		}
		set
		{
			isCatalogFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int ThumbnailSize
	{
		get
		{
			return thumbnailSizeField;
		}
		set
		{
			thumbnailSizeField = value;
		}
	}

	[XmlIgnore]
	public bool ThumbnailSizeSpecified
	{
		get
		{
			return thumbnailSizeFieldSpecified;
		}
		set
		{
			thumbnailSizeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int WebImageHeight
	{
		get
		{
			return webImageHeightField;
		}
		set
		{
			webImageHeightField = value;
		}
	}

	[XmlIgnore]
	public bool WebImageHeightSpecified
	{
		get
		{
			return webImageHeightFieldSpecified;
		}
		set
		{
			webImageHeightFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int WebImageWidth
	{
		get
		{
			return webImageWidthField;
		}
		set
		{
			webImageWidthField = value;
		}
	}

	[XmlIgnore]
	public bool WebImageWidthSpecified
	{
		get
		{
			return webImageWidthFieldSpecified;
		}
		set
		{
			webImageWidthFieldSpecified = value;
		}
	}
}
