namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class RequirementObject
{
	internal const string RequirementTypeFeature = "FeatureDefinition";

	internal const string ElementName = "Requirement";

	internal const string AttributeType = "Type";

	internal const string AttributeId = "Id";

	internal const string AttributeName = "Name";

	internal const string AttributeData = "Data";

	private string name;

	private string id;

	private string data;

	internal string Name => name;

	internal string Id => id;

	internal string Data => data;

	internal RequirementObject(string id, string name, string data)
	{
		this.id = id;
		this.name = name;
		this.data = data;
	}
}
