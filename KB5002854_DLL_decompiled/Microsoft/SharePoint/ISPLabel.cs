namespace Microsoft.SharePoint;

internal interface ISPLabel
{
	string ID { get; }

	string Name { get; }

	string Title { get; }

	string Description { get; }

	string RMSTemplateId { get; }
}
