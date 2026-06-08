using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.ClickPredict;

[Serializable]
public class FeatureNotAvailableException : CompileFeaturesException
{
	public string Feature { get; private set; }

	public FeatureNotAvailableException()
	{
		Feature = "";
	}

	public FeatureNotAvailableException(string message)
		: base(message)
	{
		Feature = "";
	}

	public FeatureNotAvailableException(string message, string featureName)
		: base(message)
	{
		Feature = featureName;
	}

	public FeatureNotAvailableException(string message, Exception innerException)
		: base(message, innerException)
	{
		Feature = "";
	}

	public FeatureNotAvailableException(string message, Exception innerException, string featureName)
		: base(message, innerException)
	{
		Feature = featureName;
	}

	protected FeatureNotAvailableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Feature = info.GetString("Feature");
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("Feature", Feature);
		base.GetObjectData(info, context);
	}
}
