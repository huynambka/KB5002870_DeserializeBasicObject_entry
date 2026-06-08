using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FED RID: 8173
	internal static class EnumUtilities
	{
		// Token: 0x0601427D RID: 82557 RVA: 0x007CE558 File Offset: 0x007CC758
		internal static bool IsValidEnumType<TType>(TType value)
		{
			foreach (object obj in Enum.GetValues(typeof(TType)))
			{
				TType ttype = (TType)((object)obj);
				if (value.Equals(ttype))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601427E RID: 82558 RVA: 0x007CE5D0 File Offset: 0x007CC7D0
		internal static TType EnsureValueIsValid<TType>(TType value)
		{
			if (EnumUtilities.IsValidEnumType<TType>(value))
			{
				return value;
			}
			return default(TType);
		}
	}
}
