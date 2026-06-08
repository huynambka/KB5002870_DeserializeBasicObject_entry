using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

internal class JaXmlSerializer
{
	private static readonly XmlWriterSettings WriterSettings;

	private XmlAttributeOverrides attributesOverrides;

	private DesignXmlSerializerOptions options;

	private Type rootType;

	private IDesignerSerializationManager serializationManager;

	private object userSerializationOptions;

	public IDesignerSerializationManager SerializationManager
	{
		get
		{
			return serializationManager;
		}
		set
		{
			serializationManager = value;
		}
	}

	public object UserSerializationOptions
	{
		get
		{
			return userSerializationOptions;
		}
		set
		{
			userSerializationOptions = value;
		}
	}

	private bool DontForceSiteName => (options & DesignXmlSerializerOptions.DontForceSiteName) == DesignXmlSerializerOptions.DontForceSiteName;

	static JaXmlSerializer()
	{
		WriterSettings = new XmlWriterSettings();
		WriterSettings.Encoding = Encoding.UTF8;
		WriterSettings.Indent = true;
		WriterSettings.IndentChars = "  ";
		WriterSettings.OmitXmlDeclaration = true;
	}

	public JaXmlSerializer(Type rootType, XmlAttributeOverrides overrides_, DesignXmlSerializerOptions options)
	{
		this.rootType = rootType;
		this.options = options;
		attributesOverrides = overrides_;
		if (attributesOverrides == null)
		{
			attributesOverrides = new XmlAttributeOverrides();
		}
		XmlAttributes attributes = new XmlAttributes
		{
			XmlIgnore = true
		};
		XmlAttributes xmlAttributes = attributesOverrides[typeof(Component), "Site"];
		if (xmlAttributes == null)
		{
			attributesOverrides.Add(typeof(Component), "Site", attributes);
		}
		else
		{
			xmlAttributes.XmlIgnore = true;
		}
		xmlAttributes = attributesOverrides[typeof(Component), "Container"];
		if (xmlAttributes == null)
		{
			attributesOverrides.Add(typeof(Component), "Container", attributes);
		}
		else
		{
			xmlAttributes.XmlIgnore = true;
		}
		try
		{
			Type type = Type.GetType("Microsoft.VisualStudio.Configuration.ManagedPropertiesService, Microsoft.VisualStudio, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false);
			if (type != null)
			{
				attributesOverrides.Add(type, "DynamicProperties", attributes);
			}
			Type type2 = Type.GetType("Microsoft.VisualStudio.Designer.Host.DesignerHost+HostExtenderProvider, Microsoft.VisualStudio, PublicKeyToken=b03f5f7f11d50a3a", throwOnError: false);
			if (type2 != null)
			{
				attributesOverrides.Add(type2, "Name", attributes);
			}
		}
		catch
		{
		}
	}

	public void Serialize(XmlWriter writer, object root)
	{
		DesignXmlWriter designXmlWriter = new DesignXmlWriter(attributesOverrides, options, userSerializationOptions);
		designXmlWriter.SerializeComponent(writer, rootType, root);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public JaXmlSerializer()
		: this(null, null, DesignXmlSerializerOptions.Default)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public JaXmlSerializer(DesignXmlSerializerOptions options)
		: this(null, null, options)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public JaXmlSerializer(XmlAttributeOverrides xmlAttributeOverrides, DesignXmlSerializerOptions serializerOptions)
		: this(null, xmlAttributeOverrides, serializerOptions)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public IComponent DeserializeComponent(IDesignerSerializationManager manager, XmlReader reader, Type root)
	{
		DesignXmlReader designXmlReader = new DesignXmlReader(attributesOverrides, options, DontForceSiteName);
		return (IComponent)designXmlReader.DeserializeComponent(manager, reader, root);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void SerializeComponent(XmlWriter writer, Type rootType, IComponent root)
	{
		DesignXmlWriter designXmlWriter = new DesignXmlWriter(attributesOverrides, options, userSerializationOptions);
		designXmlWriter.SerializeComponent(writer, rootType, root);
	}
}
