using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class WebPartData
{
	internal Guid StorageKey;

	internal string ZoneId;

	internal int ZoneIndex;

	internal bool IsClosed;

	internal bool IsPageStatic;

	internal byte ChromeState;

	internal string AssemblyFullName;

	internal string TypeFullName;

	internal byte[] AllUsersProperties;

	internal byte[] PerUserProperties;

	internal string[][] UnverifiedProperties;

	internal string WebPartIdProperty;

	internal byte WebPartType;

	internal string NamingContainerID;

	internal string NamingContainerUniqueID;

	internal bool EnablePagePropertiesForWebPart;
}
