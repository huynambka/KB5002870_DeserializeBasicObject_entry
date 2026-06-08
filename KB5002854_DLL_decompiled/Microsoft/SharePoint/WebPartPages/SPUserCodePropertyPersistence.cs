using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserCodePropertyPersistence
{
	private const byte SPUserCodePropertyPersistenceFlags_None = 0;

	private const byte SPUserCodePropertyPersistenceFlags_Validated = 1;

	private const byte SPUserCodePropertyPersistenceFlags_IsSensitive = 2;

	private const byte SPUserCodePropertyPersistenceFlags_ManagedLinkFixup = 4;

	private const byte SPUserCodePropertyPersistenceFlags_ManagedLinkConvertServerLinksToRelative = 8;

	private const byte SPUserCodePropertyPersistenceFlags_RequiresDesignerPermission = 16;

	private const byte SPUserCodePropertyPersistenceFlags_RequiresDesignerPermissionHasValue = 32;

	internal static Pair ConvertToPersisted(string propValue, bool validated, bool isSensitive, bool managdLinkFixup, bool managedLinkConvertServerLinksToRelative, bool? requiresDesignerPermission)
	{
		Pair pair = new Pair();
		byte b = 0;
		if (validated)
		{
			b |= 1;
		}
		if (isSensitive)
		{
			b |= 2;
		}
		if (managdLinkFixup)
		{
			b |= 4;
		}
		if (managedLinkConvertServerLinksToRelative)
		{
			b |= 8;
		}
		if (requiresDesignerPermission.HasValue)
		{
			b |= 0x20;
			if (requiresDesignerPermission.Value)
			{
				b |= 0x10;
			}
		}
		pair.First = b;
		pair.Second = propValue;
		return pair;
	}

	internal static Pair ConvertToPersisted(Pair persistedData, string propValue)
	{
		Pair pair = Clone(persistedData);
		pair.Second = propValue;
		return pair;
	}

	private static Pair Clone(Pair persistedData)
	{
		Pair pair = new Pair();
		pair.First = persistedData.First;
		pair.Second = persistedData.Second;
		return pair;
	}

	internal static void ConvertFromPersisted(Pair peristedData, out string propValue, out bool validated, out bool isSensitive, out bool managdLinkFixup, out bool managedLinkConvertServerLinksToRelative, out bool? requiresDeisngerPermission)
	{
		byte b = (byte)peristedData.First;
		propValue = peristedData.Second as string;
		validated = (b & 1) == 1;
		isSensitive = (b & 2) == 2;
		managdLinkFixup = (b & 4) == 4;
		managedLinkConvertServerLinksToRelative = (b & 8) == 8;
		requiresDeisngerPermission = null;
		if ((b & 0x20) == 32)
		{
			requiresDeisngerPermission = (b & 0x10) == 16;
		}
	}

	internal static string GetPopertyValueFromPersisted(Pair peristedData)
	{
		return peristedData.Second as string;
	}
}
