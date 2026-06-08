using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class ServerVersionInfo
{
	private int majorVersionField;

	private bool majorVersionFieldSpecified;

	private int minorVersionField;

	private bool minorVersionFieldSpecified;

	private int majorBuildNumberField;

	private bool majorBuildNumberFieldSpecified;

	private int minorBuildNumberField;

	private bool minorBuildNumberFieldSpecified;

	private string versionField;

	[XmlAttribute]
	public int MajorVersion
	{
		get
		{
			return majorVersionField;
		}
		set
		{
			majorVersionField = value;
		}
	}

	[XmlIgnore]
	public bool MajorVersionSpecified
	{
		get
		{
			return majorVersionFieldSpecified;
		}
		set
		{
			majorVersionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int MinorVersion
	{
		get
		{
			return minorVersionField;
		}
		set
		{
			minorVersionField = value;
		}
	}

	[XmlIgnore]
	public bool MinorVersionSpecified
	{
		get
		{
			return minorVersionFieldSpecified;
		}
		set
		{
			minorVersionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int MajorBuildNumber
	{
		get
		{
			return majorBuildNumberField;
		}
		set
		{
			majorBuildNumberField = value;
		}
	}

	[XmlIgnore]
	public bool MajorBuildNumberSpecified
	{
		get
		{
			return majorBuildNumberFieldSpecified;
		}
		set
		{
			majorBuildNumberFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int MinorBuildNumber
	{
		get
		{
			return minorBuildNumberField;
		}
		set
		{
			minorBuildNumberField = value;
		}
	}

	[XmlIgnore]
	public bool MinorBuildNumberSpecified
	{
		get
		{
			return minorBuildNumberFieldSpecified;
		}
		set
		{
			minorBuildNumberFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public string Version
	{
		get
		{
			return versionField;
		}
		set
		{
			versionField = value;
		}
	}
}
