using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001247 RID: 4679
	internal sealed class SPCachedItemProperties
	{
		// Token: 0x0600B98F RID: 47503 RVA: 0x004B581B File Offset: 0x004B3A1B
		internal SPCachedItemProperties(SPCachedItemProperties.GetFieldValueCallback getCallback, SPCachedItemProperties.SetFieldValueCallback setCallback)
		{
			this.getCallback = getCallback;
			this.setCallback = setCallback;
		}

		// Token: 0x17003793 RID: 14227
		internal object this[Guid fieldId]
		{
			get
			{
				return this.getCallback(fieldId);
			}
			set
			{
				this.setCallback(fieldId, value);
			}
		}

		// Token: 0x04006DAF RID: 28079
		private SPCachedItemProperties.GetFieldValueCallback getCallback;

		// Token: 0x04006DB0 RID: 28080
		private SPCachedItemProperties.SetFieldValueCallback setCallback;

		// Token: 0x02001248 RID: 4680
		// (Invoke) Token: 0x0600B993 RID: 47507
		internal delegate object GetFieldValueCallback(Guid fieldId);

		// Token: 0x02001249 RID: 4681
		// (Invoke) Token: 0x0600B997 RID: 47511
		internal delegate void SetFieldValueCallback(Guid fieldId, object value);
	}
}
