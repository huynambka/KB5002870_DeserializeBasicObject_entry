using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JsonUtilities
{
	// Token: 0x02001C01 RID: 7169
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IJsonSerializable
	{
		// Token: 0x06011D10 RID: 72976
		string ToJson(Serializer s);
	}
}
