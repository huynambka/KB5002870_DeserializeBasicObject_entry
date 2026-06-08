using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType("DeploymentObject")]
public sealed class SPExportObject : SPDeploymentObject
{
	private string m_Url;

	private bool m_excludeChildren;

	private SPIncludeDescendants m_includeDescendants = SPIncludeDescendants.Content;

	private SPChangeToken m_exportChangeToken;

	[XmlAttribute(AttributeName = "Url")]
	public string Url
	{
		get
		{
			return m_Url;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (value.StartsWith("http"))
				{
					value = SPUtilityInternal.GetServerRelUrlFromFullUrl(value);
				}
				if (!SPUtility.StsStartsWith(value, "/"))
				{
					value = "/" + value;
				}
			}
			m_Url = value;
		}
	}

	[XmlAttribute(AttributeName = "ExcludeChildren")]
	public bool ExcludeChildren
	{
		get
		{
			return m_excludeChildren;
		}
		set
		{
			m_excludeChildren = value;
			m_includeDescendants = (m_excludeChildren ? SPIncludeDescendants.Content : SPIncludeDescendants.All);
		}
	}

	[XmlAttribute(AttributeName = "IncludeDescendants")]
	public SPIncludeDescendants IncludeDescendants
	{
		get
		{
			return m_includeDescendants;
		}
		set
		{
			if (value < SPIncludeDescendants.None || value > SPIncludeDescendants.All)
			{
				throw new InvalidEnumArgumentException();
			}
			m_includeDescendants = value;
		}
	}

	[XmlAttribute(AttributeName = "ExportChangeToken")]
	public string ExportChangeToken
	{
		get
		{
			if (!(m_exportChangeToken == null))
			{
				return m_exportChangeToken.ToString();
			}
			return null;
		}
		set
		{
			m_exportChangeToken = ((value != null) ? new SPChangeToken(value) : null);
		}
	}

	public SPExportObject()
	{
	}

	public SPExportObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId, bool excludeChildren)
		: base(objId, objType, parentObjId)
	{
		ExcludeChildren = excludeChildren;
	}

	public SPExportObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId, SPIncludeDescendants includeDescendants)
		: base(objId, objType, parentObjId)
	{
		IncludeDescendants = includeDescendants;
	}

	internal void Validate()
	{
		if (base.Id == Guid.Empty && string.IsNullOrEmpty(Url))
		{
			throw new SPException(SPResource.GetString("InvalidExportObjectUrl"));
		}
	}
}
