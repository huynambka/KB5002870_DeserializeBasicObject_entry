using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("8D8B6E93-D1E7-449a-A522-C35CBCE1BA63")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPAlertTemplate : SPPersistedObject
{
	[Persisted]
	private string m_xml;

	public string Xml
	{
		get
		{
			return m_xml;
		}
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		set
		{
			m_xml = value;
		}
	}

	public SPAlertTemplate()
	{
	}

	internal SPAlertTemplate(string address, SPPersistedObject obj, Guid id)
		: base(address, obj, id)
	{
	}

	public string GetLocalizedXml(uint lcid)
	{
		return SPUtility.GetLocalizedString(m_xml, null, lcid);
	}
}
