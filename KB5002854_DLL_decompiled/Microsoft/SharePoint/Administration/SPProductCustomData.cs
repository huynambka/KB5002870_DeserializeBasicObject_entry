using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("AA4FD927-A0B9-42E9-A8C9-F6A88DBCF022")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPProductCustomData : SPAutoSerializingObject
{
	[Persisted]
	private string m_PatchDisplayName;

	internal string PatchDisplayName
	{
		get
		{
			return m_PatchDisplayName;
		}
		set
		{
			m_PatchDisplayName = value;
		}
	}

	internal SPProductCustomData()
	{
	}

	internal static SPProductCustomData FromString(string customData)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.InnerXml = customData;
		SPProductCustomData sPProductCustomData = new SPProductCustomData();
		sPProductCustomData.SetStateXml(xmlDocument);
		return sPProductCustomData;
	}
}
