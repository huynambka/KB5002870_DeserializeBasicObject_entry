using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301C RID: 12316
	internal class SPUserCodePropertyPersistence
	{
		// Token: 0x0601DD0E RID: 122126 RVA: 0x00A4DC2C File Offset: 0x00A4BE2C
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
			if (requiresDesignerPermission != null)
			{
				b |= 32;
				if (requiresDesignerPermission.Value)
				{
					b |= 16;
				}
			}
			pair.First = b;
			pair.Second = propValue;
			return pair;
		}

		// Token: 0x0601DD0F RID: 122127 RVA: 0x00A4DC94 File Offset: 0x00A4BE94
		internal static Pair ConvertToPersisted(Pair persistedData, string propValue)
		{
			Pair pair = SPUserCodePropertyPersistence.Clone(persistedData);
			pair.Second = propValue;
			return pair;
		}

		// Token: 0x0601DD10 RID: 122128 RVA: 0x00A4DCB0 File Offset: 0x00A4BEB0
		private static Pair Clone(Pair persistedData)
		{
			return new Pair
			{
				First = persistedData.First,
				Second = persistedData.Second
			};
		}

		// Token: 0x0601DD11 RID: 122129 RVA: 0x00A4DCDC File Offset: 0x00A4BEDC
		internal static void ConvertFromPersisted(Pair peristedData, out string propValue, out bool validated, out bool isSensitive, out bool managdLinkFixup, out bool managedLinkConvertServerLinksToRelative, out bool? requiresDeisngerPermission)
		{
			byte b = (byte)peristedData.First;
			propValue = peristedData.Second as string;
			validated = (b & 1) == 1;
			isSensitive = (b & 2) == 2;
			managdLinkFixup = (b & 4) == 4;
			managedLinkConvertServerLinksToRelative = (b & 8) == 8;
			requiresDeisngerPermission = null;
			if ((b & 32) == 32)
			{
				requiresDeisngerPermission = new bool?((b & 16) == 16);
			}
		}

		// Token: 0x0601DD12 RID: 122130 RVA: 0x00A4DD48 File Offset: 0x00A4BF48
		internal static string GetPopertyValueFromPersisted(Pair peristedData)
		{
			return peristedData.Second as string;
		}

		// Token: 0x04018F8A RID: 102282
		private const byte SPUserCodePropertyPersistenceFlags_None = 0;

		// Token: 0x04018F8B RID: 102283
		private const byte SPUserCodePropertyPersistenceFlags_Validated = 1;

		// Token: 0x04018F8C RID: 102284
		private const byte SPUserCodePropertyPersistenceFlags_IsSensitive = 2;

		// Token: 0x04018F8D RID: 102285
		private const byte SPUserCodePropertyPersistenceFlags_ManagedLinkFixup = 4;

		// Token: 0x04018F8E RID: 102286
		private const byte SPUserCodePropertyPersistenceFlags_ManagedLinkConvertServerLinksToRelative = 8;

		// Token: 0x04018F8F RID: 102287
		private const byte SPUserCodePropertyPersistenceFlags_RequiresDesignerPermission = 16;

		// Token: 0x04018F90 RID: 102288
		private const byte SPUserCodePropertyPersistenceFlags_RequiresDesignerPermissionHasValue = 32;
	}
}
