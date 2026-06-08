using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDeploymentObject
{
	private Guid m_Id;

	private SPDeploymentObjectType m_type;

	private Guid m_parentId;

	[XmlAttribute(AttributeName = "Id")]
	public Guid Id
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	[XmlAttribute(AttributeName = "Type")]
	public SPDeploymentObjectType Type
	{
		get
		{
			return m_type;
		}
		set
		{
			if (value < SPDeploymentObjectType.Site || value > SPDeploymentObjectType.SharedWithObject)
			{
				throw new InvalidEnumArgumentException();
			}
			m_type = value;
		}
	}

	[XmlAttribute(AttributeName = "ParentId")]
	public Guid ParentId
	{
		get
		{
			return m_parentId;
		}
		set
		{
			m_parentId = value;
		}
	}

	internal SPDeploymentObject()
	{
	}

	internal SPDeploymentObject(Guid objId, SPDeploymentObjectType objType, Guid parentObjId)
	{
		Id = objId;
		Type = objType;
		ParentId = parentObjId;
	}
}
