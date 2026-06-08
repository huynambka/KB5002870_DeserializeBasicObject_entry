using System;

namespace Microsoft.Office.Project.Server.Library;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class SecurityFeatureAttribute : Attribute
{
	public SecurityFeatureEnum Feature { get; private set; }

	public string TokenName { get; private set; }

	public SecurityFeatureAttribute(SecurityFeatureEnum feature, string tokenName)
	{
		Feature = feature;
		TokenName = tokenName;
	}
}
