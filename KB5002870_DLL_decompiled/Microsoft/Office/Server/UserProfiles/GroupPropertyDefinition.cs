using System;

namespace Microsoft.Office.Server.UserProfiles;

internal class GroupPropertyDefinition
{
	internal byte blobType;

	internal string dataType;

	internal int dataTypeId;

	internal int displayOrder;

	internal bool donotUseTaxonomy;

	internal bool isAdminEditOnly;

	internal bool isAlias;

	internal bool isAuxiliary;

	internal bool isEditable;

	internal bool isEventLog;

	internal bool isExpand;

	internal bool isImport;

	internal bool isMultiValued;

	internal bool isReplicable;

	internal bool isSearchable;

	internal bool isSection;

	internal bool isSystem;

	internal bool isUpgrade;

	internal bool isUpgradePrivate;

	internal bool isVisible;

	internal bool isVisibleOnViewer;

	internal int length;

	internal long propertyId;

	internal string propertyName;

	internal byte separator;

	internal Guid? termSetId;

	internal string uri;

	internal GroupPropertyDefinition(long propertyId, string propertyName, string uri, int dataTypeId, string dataType, Guid? termSetId, int length, byte blobType, bool isSection, bool isMultiValued, bool isAlias, bool isAuxiliary, bool isUpgrade, bool isUpgradePrivate, bool isSearchable, byte separator, bool isExpand, bool isEventLog, bool isSystem, bool isVisible, bool isVisibleOnViewer, bool isReplicable, int displayOrder, bool isEditable, bool isAdminEditOnly, bool isImport, bool donotUseTaxonomy)
	{
	}
}
