using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C19 RID: 11289
	internal static class ULSPerfmonInstanceManager
	{
		// Token: 0x0601B3CD RID: 111565 RVA: 0x0095BE2C File Offset: 0x0095A02C
		internal static ULSPerfmonInstance GetInstance(POIDBase poid, string name)
		{
			ULSPerfmonInstanceManager.KeyContainer keyContainer = new ULSPerfmonInstanceManager.KeyContainer(poid, name);
			if (!ULSPerfmonInstanceManager.instanceDictionary.ContainsKey(keyContainer))
			{
				lock (ULSPerfmonInstanceManager.instanceDictionary)
				{
					if (!ULSPerfmonInstanceManager.instanceDictionary.ContainsKey(keyContainer))
					{
						ULSPerfmonInstanceManager.instanceDictionary[keyContainer] = new ULSPerfmonInstance(poid, name);
					}
				}
			}
			return ULSPerfmonInstanceManager.instanceDictionary[keyContainer];
		}

		// Token: 0x04011EAD RID: 73389
		private static Dictionary<ULSPerfmonInstanceManager.KeyContainer, ULSPerfmonInstance> instanceDictionary = new Dictionary<ULSPerfmonInstanceManager.KeyContainer, ULSPerfmonInstance>();

		// Token: 0x02002C1A RID: 11290
		private struct KeyContainer
		{
			// Token: 0x0601B3CF RID: 111567 RVA: 0x0095BEB4 File Offset: 0x0095A0B4
			public KeyContainer(POIDBase poid, string name)
			{
				this.Poid = poid;
				this.Name = name;
			}

			// Token: 0x0601B3D0 RID: 111568 RVA: 0x0095BEC4 File Offset: 0x0095A0C4
			public override bool Equals(object o)
			{
				if (!(o is ULSPerfmonInstanceManager.KeyContainer))
				{
					return false;
				}
				ULSPerfmonInstanceManager.KeyContainer keyContainer = (ULSPerfmonInstanceManager.KeyContainer)o;
				return this.Poid == keyContainer.Poid && this.Name == keyContainer.Name;
			}

			// Token: 0x0601B3D1 RID: 111569 RVA: 0x0095BF05 File Offset: 0x0095A105
			public override int GetHashCode()
			{
				return this.Poid.GetHashCode() ^ this.Name.GetHashCode();
			}

			// Token: 0x0601B3D2 RID: 111570 RVA: 0x0095BF1E File Offset: 0x0095A11E
			public static bool operator ==(ULSPerfmonInstanceManager.KeyContainer a, ULSPerfmonInstanceManager.KeyContainer b)
			{
				return a.Equals(b);
			}

			// Token: 0x0601B3D3 RID: 111571 RVA: 0x0095BF33 File Offset: 0x0095A133
			public static bool operator !=(ULSPerfmonInstanceManager.KeyContainer a, ULSPerfmonInstanceManager.KeyContainer b)
			{
				return !a.Equals(b);
			}

			// Token: 0x04011EAE RID: 73390
			public readonly POIDBase Poid;

			// Token: 0x04011EAF RID: 73391
			public readonly string Name;
		}
	}
}
