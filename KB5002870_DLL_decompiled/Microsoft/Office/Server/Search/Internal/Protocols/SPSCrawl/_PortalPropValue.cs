using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/")]
public class _PortalPropValue
{
	private string uRIField;

	private string valueField;

	private string typeField;

	private int countField;

	private bool useLCIDField;

	private uint lCIDField;

	public string URI
	{
		get
		{
			return uRIField;
		}
		set
		{
			uRIField = value;
		}
	}

	public string Value
	{
		get
		{
			return valueField;
		}
		set
		{
			valueField = value;
		}
	}

	public string Type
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

	public int Count
	{
		get
		{
			return countField;
		}
		set
		{
			countField = value;
		}
	}

	public bool UseLCID
	{
		get
		{
			return useLCIDField;
		}
		set
		{
			useLCIDField = value;
		}
	}

	public uint LCID
	{
		get
		{
			return lCIDField;
		}
		set
		{
			lCIDField = value;
		}
	}
}
