using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

[ClientCallableType(ValueObject = true, ServerTypeId = "33d7a6a8-1b61-42ea-92b7-33f5c069d7c0")]
[Serializable]
public class EngagementSaveConflictException : Exception
{
	public Guid EngagementId { get; set; }

	public ResourceEngagements.UpdateError Error { get; set; }

	public EngagementSaveConflictException(Guid engagementUid, ResourceEngagements.UpdateError error)
		: base(string.Format(CultureInfo.InvariantCulture, "Engagement {0} encountered conflict {1}", new object[2]
		{
			engagementUid,
			error.ToString()
		}))
	{
		EngagementId = engagementUid;
		Error = error;
	}

	protected EngagementSaveConflictException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
		EngagementId = (Guid)serializationInfo.GetValue("Id", typeof(Guid));
		Error = (ResourceEngagements.UpdateError)serializationInfo.GetValue("Error", typeof(ResourceEngagements.UpdateError));
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("Id", EngagementId, typeof(Guid));
		info.AddValue("Error", Error, typeof(ResourceEngagements.UpdateError));
		base.GetObjectData(info, context);
	}
}
