using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.Streaming;

[Serializable]
public sealed class DatabaseNotFoundException : BaseStreamingException, ISerializable
{
	private Guid imageId = Guid.Empty;

	public Guid ImageId => imageId;

	protected override int StreamingHResultCode => 1;

	internal DatabaseNotFoundException()
	{
	}

	internal DatabaseNotFoundException(string message)
		: base(message)
	{
	}

	internal DatabaseNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal DatabaseNotFoundException(Guid imageId)
		: this(GetErrorMessageForImageId(imageId))
	{
		this.imageId = imageId;
	}

	internal DatabaseNotFoundException(Guid imageId, string message)
		: this(message)
	{
		this.imageId = imageId;
	}

	internal DatabaseNotFoundException(Guid imageId, Exception innerException)
		: this(GetErrorMessageForImageId(imageId), innerException)
	{
		this.imageId = imageId;
	}

	internal DatabaseNotFoundException(Guid imageId, string message, Exception innerException)
		: this(message, innerException)
	{
		this.imageId = imageId;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	private DatabaseNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		imageId = (Guid)info.GetValue("iamgeId", typeof(Guid));
	}

	private static string GetErrorMessageForImageId(Guid imageId)
	{
		return string.Format(CultureInfo.InvariantCulture, "Could not find loaded database with ImageId {0}.", new object[1] { imageId });
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("imageId", imageId, typeof(Guid));
	}
}
