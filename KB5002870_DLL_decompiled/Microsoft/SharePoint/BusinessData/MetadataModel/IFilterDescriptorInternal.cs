namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal interface IFilterDescriptorInternal
{
	string GetSystemWildcardCharacter();

	string GetSystemWildcardCharacterEscapeFormat();
}
