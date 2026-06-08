using System;
using System.Drawing;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class BarcodeHandler : SPItemEventReceiver
{
	public override void ItemAdded(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		ValidateItem(properties);
	}

	private static void ValidateItem(SPItemEventProperties properties)
	{
		try
		{
			MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("BarcodeHandler.ValidateItem", 1000u, 10, 1);
			EventReceiverUtility.RunAndHandleVersionConflictsEx(monitoredScopeWrapper, disableEventFiring: true, properties, delegate(SPListItem item)
			{
				Policy policy = Policy.GetPolicy(item.ContentType);
				if (policy != null)
				{
					PolicyItem policyItem = policy.Items[Barcode.PolicyId];
					if (policyItem != null && item != null)
					{
						Barcode.GetBarcodeValueAndImage(item, out var strValue, out var imBarcode);
						if (string.IsNullOrEmpty(strValue))
						{
							try
							{
								strValue = properties.BeforeProperties["_dlc_BarcodeValue"] as string;
							}
							catch (ArgumentException)
							{
							}
						}
						string strValue2;
						Image imBarcode2;
						if (string.IsNullOrEmpty(strValue) || imBarcode == null)
						{
							try
							{
								if (string.IsNullOrEmpty(strValue))
								{
									Barcode.ProvisionBarcode(item, fOverwrite: false, out strValue2, out imBarcode2);
								}
								else
								{
									strValue2 = strValue;
									Barcode.ProvisionBarcodeWithValue(item, fOverwrite: true, ref strValue2, out imBarcode2);
								}
								return;
							}
							catch (ItemAlreadyHasBarcodeException)
							{
								Barcode.SetBarcodePreview(item, "");
								item.SystemUpdate(false);
								return;
							}
							catch
							{
								Barcode.ProvisionBarcode(item, fOverwrite: false, out strValue2, out imBarcode2);
								return;
							}
						}
						string barcodePreview = Barcode.GetBarcodePreview(item);
						string text = Barcode.SetBarcodePreview(item, strValue);
						if (barcodePreview != text)
						{
							item.SystemUpdate(false);
						}
					}
				}
			});
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcLblBarcodeUpdateFailed_s.Send(ex.ToString());
		}
	}
}
