using System.Globalization;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal static class FolderProperties
{
	public const string FOLDER_PROP_PROJGUID = "FE23BDB6-5BDD-4404-8A9F-D2A3E947D367";

	public const string FOLDER_PROP_SITEGUID = "ED0C4B17-1B86-4146-90C2-D1E3318E7A08";

	private static PathToExtendedFieldType _projGuidFieldPath;

	public static PathToExtendedFieldType ProjGuidFieldPath
	{
		get
		{
			if (_projGuidFieldPath == null)
			{
				_projGuidFieldPath = new PathToExtendedFieldType();
				_projGuidFieldPath.PropertySetId = "FE23BDB6-5BDD-4404-8A9F-D2A3E947D367";
				_projGuidFieldPath.PropertyName = "ProjUID";
				_projGuidFieldPath.PropertyType = MapiPropertyTypeType.String;
			}
			return _projGuidFieldPath;
		}
	}

	public static FolderType InitProjectFolder(ExchangeSyncDataSet.ProjectsRow row)
	{
		FolderType folderType = new FolderType();
		folderType.DisplayName = row.PROJ_NAME;
		folderType.FolderClass = "IPF.Task";
		ExtendedPropertyType extendedPropertyType = new ExtendedPropertyType();
		extendedPropertyType.ExtendedFieldURI = ProjGuidFieldPath;
		extendedPropertyType.Item = row.PROJ_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
		folderType.ExtendedProperty = new ExtendedPropertyType[1] { extendedPropertyType };
		return folderType;
	}
}
