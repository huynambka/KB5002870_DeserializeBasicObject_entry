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
[XmlType(Namespace = "urn:deployment-manifest-schema")]
public class SPFileVersionEvent
{
	private int idField;

	private bool idFieldSpecified;

	private int uIVersionField;

	private bool uIVersionFieldSpecified;

	private int typeField;

	private bool typeFieldSpecified;

	private DateTime timeField;

	private bool timeFieldSpecified;

	private int userIdField;

	private bool userIdFieldSpecified;

	[XmlAttribute]
	public int Id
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

	[XmlIgnore]
	public bool IdSpecified
	{
		get
		{
			return idFieldSpecified;
		}
		set
		{
			idFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int UIVersion
	{
		get
		{
			return uIVersionField;
		}
		set
		{
			uIVersionField = value;
		}
	}

	[XmlIgnore]
	public bool UIVersionSpecified
	{
		get
		{
			return uIVersionFieldSpecified;
		}
		set
		{
			uIVersionFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int Type
	{
		get
		{
			return typeField;
		}
		set
		{
			typeField = value;
		}
	}

	[XmlIgnore]
	public bool TypeSpecified
	{
		get
		{
			return typeFieldSpecified;
		}
		set
		{
			typeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public DateTime Time
	{
		get
		{
			return timeField;
		}
		set
		{
			timeField = value;
		}
	}

	[XmlIgnore]
	public bool TimeSpecified
	{
		get
		{
			return timeFieldSpecified;
		}
		set
		{
			timeFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public int UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlIgnore]
	public bool UserIdSpecified
	{
		get
		{
			return userIdFieldSpecified;
		}
		set
		{
			userIdFieldSpecified = value;
		}
	}
}
