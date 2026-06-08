using System;
using System.Runtime.Serialization;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

[Serializable]
internal class MySiteProvisioningContext : Microsoft.Office.Server.SiteProvisioning.SiteProvisioningContext, ISerializable
{
	internal Microsoft.Office.Server.UserProfiles.MySiteInstantiationManager.SQMResult SQMResult;

	internal UserProfile Profile
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal override string UniquePayloadId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MySiteProvisioningContext(SPSite rootSite, SPContentDatabase contentDatabase, int retryCount, int lcid, UserProfile profile)
	{
	}

	public MySiteProvisioningContext(UserProfile profile)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public MySiteProvisioningContext(SerializationInfo info, StreamingContext context)
	{
	}
}
