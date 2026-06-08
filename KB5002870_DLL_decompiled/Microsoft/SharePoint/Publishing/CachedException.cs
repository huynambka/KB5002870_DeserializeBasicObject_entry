using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CachedException : Exception
{
	private Guid originalCorrelationId;

	private DateTime originalUtcTime;

	public DateTime OriginalUtcTime => originalUtcTime;

	public Guid OriginalCorrelationId => originalCorrelationId;

	internal CachedException(CachedExceptionData cachedExceptionData)
		: base(cachedExceptionData.OriginalException.Message, cachedExceptionData.OriginalException)
	{
		originalCorrelationId = cachedExceptionData.OriginalCorrelationId;
		originalUtcTime = cachedExceptionData.OriginalUtcTime;
	}

	private CachedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		originalCorrelationId = (Guid)info.GetValue("OriginalCorrelationId", typeof(Guid));
		originalUtcTime = info.GetDateTime("OriginalUtcTime");
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("OriginalCorrelationId", originalCorrelationId, typeof(Guid));
		info.AddValue("OriginalUtcTime", originalUtcTime);
	}
}
