using System;
using System.Data.SqlTypes;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class InternalAppAsset : IAppAsset
{
	internal Guid ProductId { get; private set; }

	internal Guid WebApplicationId { get; private set; }

	internal Guid SubscriptionId { get; private set; }

	internal InternalAppAsset(Guid productId, Guid webApplicationId, Guid subscriptionId)
	{
		ProductId = productId;
		WebApplicationId = webApplicationId;
		SubscriptionId = subscriptionId;
	}

	public int CompareTo(IAppAsset value)
	{
		InternalAppAsset internalAppAsset = value as InternalAppAsset;
		if (internalAppAsset == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1975770u, ULSCat.msoulscat_WSS_AppDeployment, "value", typeof(ArgumentException));
		}
		int num = CompareSubscriptionId(SubscriptionId, internalAppAsset.SubscriptionId);
		if (num == 0)
		{
			if (SubscriptionId == Guid.Empty)
			{
				int num2 = WebApplicationId.CompareTo(internalAppAsset.WebApplicationId);
				if (num2 == 0)
				{
					return CompareProductId(ProductId, internalAppAsset.ProductId);
				}
				return num2;
			}
			return CompareProductId(ProductId, internalAppAsset.ProductId);
		}
		return num;
	}

	internal static int CompareSubscriptionId(Guid subscriptionId1, Guid subscriptionId2)
	{
		byte[] array = subscriptionId1.ToByteArray();
		byte[] array2 = subscriptionId2.ToByteArray();
		int num = array.Length;
		int result = 0;
		for (int i = 0; i < num; i++)
		{
			int num2 = array[i].CompareTo(array2[i]);
			if (num2 != 0)
			{
				result = num2;
				break;
			}
		}
		return result;
	}

	private static int CompareProductId(Guid productId1, Guid productId2)
	{
		SqlGuid sqlGuid = new SqlGuid(productId1);
		SqlGuid value = new SqlGuid(productId2);
		return sqlGuid.CompareTo(value);
	}
}
