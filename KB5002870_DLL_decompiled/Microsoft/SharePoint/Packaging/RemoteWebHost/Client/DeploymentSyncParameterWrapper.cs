using System;
using System.Reflection;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class DeploymentSyncParameterWrapper
{
	private static Type _type;

	private static Type _wellKnownTagType;

	private static Type Type
	{
		get
		{
			if (_type == null)
			{
				_type = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentSyncParameter");
			}
			return _type;
		}
	}

	private static Type WellKnownTagType
	{
		get
		{
			if (_wellKnownTagType == null)
			{
				_wellKnownTagType = WebDeploymentWrapper.WebDeployAssembly.GetType(WebDeploymentWrapper.WebDeployAssemblyName + ".DeploymentWellKnownTag");
			}
			return _wellKnownTagType;
		}
	}

	public static bool HasWellKnownTag(object item, string flagName)
	{
		PropertyInfo property = Type.GetProperty("WellKnownTags");
		long num = (long)property.GetValue(item, null);
		long deploymentWellKnownTagValue = GetDeploymentWellKnownTagValue(flagName);
		return (num & deploymentWellKnownTagValue) == deploymentWellKnownTagValue;
	}

	public static void SetValue(object item, string value)
	{
		Type.GetProperty("Value", BindingFlags.Instance | BindingFlags.Public).SetValue(item, value, null);
	}

	private static long GetDeploymentWellKnownTagValue(string enumName)
	{
		FieldInfo field = WellKnownTagType.GetField(enumName);
		return (long)field.GetRawConstantValue();
	}
}
