using System;
using System.Data.SqlTypes;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006A9 RID: 1705
	internal class InternalAppAsset : IAppAsset
	{
		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x06004327 RID: 17191 RVA: 0x00213529 File Offset: 0x00211729
		// (set) Token: 0x06004328 RID: 17192 RVA: 0x00213531 File Offset: 0x00211731
		internal Guid ProductId { get; private set; }

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06004329 RID: 17193 RVA: 0x0021353A File Offset: 0x0021173A
		// (set) Token: 0x0600432A RID: 17194 RVA: 0x00213542 File Offset: 0x00211742
		internal Guid WebApplicationId { get; private set; }

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x0600432B RID: 17195 RVA: 0x0021354B File Offset: 0x0021174B
		// (set) Token: 0x0600432C RID: 17196 RVA: 0x00213553 File Offset: 0x00211753
		internal Guid SubscriptionId { get; private set; }

		// Token: 0x0600432D RID: 17197 RVA: 0x0021355C File Offset: 0x0021175C
		internal InternalAppAsset(Guid productId, Guid webApplicationId, Guid subscriptionId)
		{
			this.ProductId = productId;
			this.WebApplicationId = webApplicationId;
			this.SubscriptionId = subscriptionId;
		}

		// Token: 0x0600432E RID: 17198 RVA: 0x0021357C File Offset: 0x0021177C
		public int CompareTo(IAppAsset value)
		{
			InternalAppAsset internalAppAsset = value as InternalAppAsset;
			if (internalAppAsset == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1975770U, ULSCat.msoulscat_WSS_AppDeployment, "value", typeof(ArgumentException));
			}
			int num = InternalAppAsset.CompareSubscriptionId(this.SubscriptionId, internalAppAsset.SubscriptionId);
			if (num != 0)
			{
				return num;
			}
			if (!(this.SubscriptionId == Guid.Empty))
			{
				return InternalAppAsset.CompareProductId(this.ProductId, internalAppAsset.ProductId);
			}
			int num2 = this.WebApplicationId.CompareTo(internalAppAsset.WebApplicationId);
			if (num2 == 0)
			{
				return InternalAppAsset.CompareProductId(this.ProductId, internalAppAsset.ProductId);
			}
			return num2;
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x00213618 File Offset: 0x00211818
		internal static int CompareSubscriptionId(Guid subscriptionId1, Guid subscriptionId2)
		{
			byte[] array = subscriptionId1.ToByteArray();
			byte[] array2 = subscriptionId2.ToByteArray();
			int num = array.Length;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				int num3 = array[i].CompareTo(array2[i]);
				if (num3 != 0)
				{
					num2 = num3;
					break;
				}
			}
			return num2;
		}

		// Token: 0x06004330 RID: 17200 RVA: 0x00213668 File Offset: 0x00211868
		private static int CompareProductId(Guid productId1, Guid productId2)
		{
			SqlGuid sqlGuid = new SqlGuid(productId1);
			SqlGuid sqlGuid2 = new SqlGuid(productId2);
			return sqlGuid.CompareTo(sqlGuid2);
		}
	}
}
