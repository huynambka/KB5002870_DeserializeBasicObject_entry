using System;
using System.Collections;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.EvaluatorModeProvisioning;

internal sealed class OfficeServerProducts
{
	internal const int MaximumProductCodeLength = 40;

	internal const string OfficeFamilyShipIdentifier = "0000000FF1CE";

	internal const string OfficeFamilyDebugIdentifier = "1000000FF1CE";

	internal const string OfficeFamilyMajorVersion = "16";

	private static object s_OfficeProductListInitializationLock;

	private static ArrayList s_OfficeProductList;

	private static object OfficeProductListInitializationLock
	{
		get
		{
			if (s_OfficeProductListInitializationLock == null)
			{
				Interlocked.CompareExchange(ref s_OfficeProductListInitializationLock, new object(), null);
			}
			return s_OfficeProductListInitializationLock;
		}
	}

	internal static ArrayList OfficeProductList
	{
		get
		{
			Tracer.Enter("OfficeServerProducts.OfficeProductList");
			if (s_OfficeProductList == null)
			{
				lock (OfficeProductListInitializationLock)
				{
					if (s_OfficeProductList != null)
					{
						return s_OfficeProductList;
					}
					ArrayList arrayList = new ArrayList();
					uint num = 0u;
					while (true)
					{
						StringBuilder stringBuilder = new StringBuilder(40);
						uint num2 = NativeMethods.MsiEnumProducts(num, stringBuilder);
						Tracer.TraceLogInfo("Return code from MsiEnumProducts for index {0} is {1}", num, num2);
						switch (num2)
						{
						case 259u:
							Tracer.TraceLogInfo("Return code from MsiEnumProducts for index {0} is ERROR_NO_MORE_ITEMS", num);
							s_OfficeProductList = arrayList;
							goto end_IL_0041;
						default:
							Tracer.TraceLogError("NativeMethods.MsiEnumProducts failed with error {0}, index {1}", num2, num);
							throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToEnumerateOfficeProdcuts"));
						case 0u:
						{
							string text = stringBuilder.ToString();
							if (!string.IsNullOrEmpty(text))
							{
								Tracer.TraceLogInfo("Product code for index {0} is {1}", num, text);
								string strA = text.Substring(3, 2);
								string strA2 = text.Substring(25, 12);
								if ((string.Compare(strA2, "1000000FF1CE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(strA2, "0000000FF1CE", StringComparison.OrdinalIgnoreCase) == 0) && string.Compare(strA, "16", StringComparison.OrdinalIgnoreCase) == 0)
								{
									Tracer.TraceLogInfo("This product code is considered an office product");
									arrayList.Add(new Guid(text));
								}
								else
								{
									Tracer.TraceLogInfo("This product code is NOT considered an office product");
								}
							}
							else
							{
								Tracer.TraceLogError("Product code for index {0} is null or empty", num);
							}
							num = checked(num + 1);
							break;
						}
						}
						continue;
						end_IL_0041:
						break;
					}
				}
			}
			Tracer.Leave("OfficeServerProducts.OfficeProductList");
			return s_OfficeProductList;
		}
	}

	private OfficeServerProducts()
	{
	}

	internal static bool IsInstalled(OfficeServerProductToProvision product)
	{
		Tracer.Enter("OfficeServerProducts.IsInstalled");
		Tracer.TraceLogInfo("Searching to see if office server product id {0} is installed", product.ProductId);
		foreach (Guid officeProduct in OfficeProductList)
		{
			if (product.IsEqual(officeProduct))
			{
				Tracer.TraceLogInfo("Product id {0} is installed", product.ProductId);
				Tracer.Leave("OfficeServerProducts.IsInstalled");
				return true;
			}
		}
		Tracer.TraceLogInfo("Product id {0} is not installed", product.ProductId);
		Tracer.Leave("OfficeServerProducts.IsInstalled");
		return false;
	}

	internal static ArrayList RetrieveInstalledOfficeServerProductGuids()
	{
		Tracer.Enter("OfficeServerProducts.RetrieveInstalledOfficeServerProductGuids");
		ArrayList arrayList = new ArrayList(10);
		OfficeServerProductToProvision[] array = new OfficeServerProductToProvision[5]
		{
			OfficeServerProductToProvision.OfficeServer,
			OfficeServerProductToProvision.ProjectServer,
			OfficeServerProductToProvision.InfoPathFormsServer,
			OfficeServerProductToProvision.SearchServer,
			OfficeServerProductToProvision.WacServer
		};
		foreach (Guid officeProduct in OfficeProductList)
		{
			OfficeServerProductToProvision[] array2 = array;
			foreach (OfficeServerProductToProvision officeServerProductToProvision in array2)
			{
				if (officeServerProductToProvision.IsEqual(officeProduct))
				{
					Tracer.TraceLogInfo("Product id {0} is installed", officeServerProductToProvision.ProductId);
					arrayList.Add(officeProduct);
				}
			}
		}
		Tracer.Leave("OfficeServerProducts.RetrieveInstalledOfficeServerProductGuids");
		return arrayList;
	}

	internal static OfficeServerProductToProvision RetrieveOfficeServerProduct(Guid productGuid)
	{
		OfficeServerProductToProvision[] array = new OfficeServerProductToProvision[5]
		{
			OfficeServerProductToProvision.OfficeServer,
			OfficeServerProductToProvision.ProjectServer,
			OfficeServerProductToProvision.InfoPathFormsServer,
			OfficeServerProductToProvision.SearchServer,
			OfficeServerProductToProvision.WacServer
		};
		OfficeServerProductToProvision[] array2 = array;
		foreach (OfficeServerProductToProvision officeServerProductToProvision in array2)
		{
			if (officeServerProductToProvision.IsEqual(productGuid))
			{
				return officeServerProductToProvision;
			}
		}
		return null;
	}
}
