using System.Globalization;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal interface IMetadataLoader
{
	int MetadataItemsCount { get; }

	void LoadFromFile(string fileName);

	MetadataItemBase GetMetadataItem(int index);

	bool IsMetadataItemActive(int index);

	void ActivateMetadataItem(int index, bool activateDependentsToo);

	void DeactivateMetadataItem(int index);

	void PushAttributeToDependents(MetadataItemBase sourceItem, CultureInfo ci);

	int FindMetadataItemIndex(MetadataItemBase item);

	int FindMetadataItemIndexById(string itemId);
}
