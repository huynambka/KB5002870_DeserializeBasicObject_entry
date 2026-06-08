using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint.Packaging;

[DataContract]
internal class SPAppDeploymentGroupTaskData : ITaskData
{
	[DataMember]
	private Dictionary<Uri, string> appParts;

	internal IDictionary<Uri, string> AppParts
	{
		get
		{
			if (appParts == null)
			{
				appParts = new Dictionary<Uri, string>(4);
			}
			return appParts;
		}
	}
}
