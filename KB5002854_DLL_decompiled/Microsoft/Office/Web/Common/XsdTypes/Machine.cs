using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Web.Common.XsdTypes;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("xsd", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/office/services/ServiceInfo.xsd")]
public class Machine
{
	private MachineService[] servicesField;

	private string nameField;

	private string idField;

	private string sqmMidField;

	private string sqmUidField;

	private string sslCertificateField;

	private string roleField;

	private string datacenterField;

	private string scaleUnitField;

	private bool releaseCandidateStagingHostField;

	private bool releaseCandidateStagingHostFieldSpecified;

	private XmlAttribute[] anyAttrField;

	[XmlArrayItem("Service", IsNullable = false)]
	public MachineService[] Services
	{
		get
		{
			return servicesField;
		}
		set
		{
			servicesField = value;
		}
	}

	[XmlAttribute]
	public string Name
	{
		get
		{
			return nameField;
		}
		set
		{
			nameField = value;
		}
	}

	[XmlAttribute]
	public string Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	[XmlAttribute]
	public string SqmMid
	{
		get
		{
			return sqmMidField;
		}
		set
		{
			sqmMidField = value;
		}
	}

	[XmlAttribute]
	public string SqmUid
	{
		get
		{
			return sqmUidField;
		}
		set
		{
			sqmUidField = value;
		}
	}

	[XmlAttribute]
	public string SslCertificate
	{
		get
		{
			return sslCertificateField;
		}
		set
		{
			sslCertificateField = value;
		}
	}

	[XmlAttribute]
	public string Role
	{
		get
		{
			return roleField;
		}
		set
		{
			roleField = value;
		}
	}

	[XmlAttribute]
	public string Datacenter
	{
		get
		{
			return datacenterField;
		}
		set
		{
			datacenterField = value;
		}
	}

	[XmlAttribute(DataType = "positiveInteger")]
	public string ScaleUnit
	{
		get
		{
			return scaleUnitField;
		}
		set
		{
			scaleUnitField = value;
		}
	}

	[XmlAttribute]
	public bool ReleaseCandidateStagingHost
	{
		get
		{
			return releaseCandidateStagingHostField;
		}
		set
		{
			releaseCandidateStagingHostField = value;
		}
	}

	[XmlIgnore]
	public bool ReleaseCandidateStagingHostSpecified
	{
		get
		{
			return releaseCandidateStagingHostFieldSpecified;
		}
		set
		{
			releaseCandidateStagingHostFieldSpecified = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
