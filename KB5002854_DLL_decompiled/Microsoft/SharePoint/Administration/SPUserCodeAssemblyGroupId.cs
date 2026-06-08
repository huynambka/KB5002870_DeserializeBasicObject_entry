using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeAssemblyGroupId : ISerializable, IMonitorableAssemblyGroup
{
	private const string SerializedGroupIdKey = "GroupId";

	private string groupId;

	public string GroupId
	{
		get
		{
			return groupId;
		}
		set
		{
			Verify.ArgumentNotEmptyTag(1717909092u, ULSCat.msoulscat_WSS_UserCode, value, "value");
			groupId = value;
		}
	}

	public SPUserCodeAssemblyGroupId()
	{
	}

	private SPUserCodeAssemblyGroupId(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		groupId = info.GetString("GroupId");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("GroupId", GroupId);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object otherObject)
	{
		if (otherObject == null)
		{
			return false;
		}
		if (!(otherObject is SPUserCodeAssemblyGroupId sPUserCodeAssemblyGroupId))
		{
			return false;
		}
		if (sPUserCodeAssemblyGroupId.ToString() == ToString())
		{
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, ", GroupId = \"{0}\"", new object[1] { GroupId });
	}
}
