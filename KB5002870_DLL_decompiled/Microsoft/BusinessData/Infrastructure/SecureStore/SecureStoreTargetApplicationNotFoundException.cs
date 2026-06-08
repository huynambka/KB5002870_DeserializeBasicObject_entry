using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Serializable]
public class SecureStoreTargetApplicationNotFoundException : SecureStoreException
{
	private string targetApplicationId;

	public string TargetApplicationId => targetApplicationId;

	public SecureStoreTargetApplicationNotFoundException()
	{
	}

	public SecureStoreTargetApplicationNotFoundException(string message)
		: base(message)
	{
	}

	public SecureStoreTargetApplicationNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public SecureStoreTargetApplicationNotFoundException(string message, string targetAppId)
		: base(message)
	{
		if (targetAppId == null)
		{
			throw new ArgumentNullException("targetAppId");
		}
		targetApplicationId = targetAppId;
	}

	protected SecureStoreTargetApplicationNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			targetApplicationId = info.GetString("targetApplicationId");
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("targetApplicationId", targetApplicationId);
	}
}
