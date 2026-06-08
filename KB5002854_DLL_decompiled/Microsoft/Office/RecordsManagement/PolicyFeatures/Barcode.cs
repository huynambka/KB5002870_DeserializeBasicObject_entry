using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Barcode : IPolicyFeature
{
	internal const string strFieldValueInternalName = "_dlc_BarcodeValue";

	private const string strFieldImageInternalName = "_dlc_BarcodeImage";

	private const string strFieldPreviewInternalName = "_dlc_BarcodePreview";

	private const string strImageFieldRootNode = "base64";

	private const string strNamespace = "Microsoft.Office.RecordsManagement.PolicyFeatures";

	private const string strHandlerName = "Policy Barcode Generator";

	internal static Guid s_guidBarcodeValueField = new Guid("{907875F9-9E9B-420A-981F-2F40B97AC6A7}");

	internal static Guid s_guidBarcodeImageField = new Guid("{9CD98F47-7541-4072-83BC-2AB5E1D265D8}");

	internal static Guid s_guidBarcodePreviewField = new Guid("{07E3A53F-4881-438e-BB21-886AAB30324B}");

	public static string XmlRootNode => "barcode";

	public static string XmlEventNode => "event";

	public static string XmlEventTypeAttr => "type";

	public static string XmlEventTypeSave => "save";

	public static string XmlEventTypePrint => "print";

	public static string XmlGeneratorNode => "generator";

	public static string XmlGeneratorIdAttr => "id";

	public static string PolicyId => "Microsoft.Office.RecordsManagement.PolicyFeatures.Barcode";

	public static string GeneratorPolicyTypeId => "Microsoft.Office.RecordsManagement.PolicyFeatures.Barcode.Generator";

	public static string DefaultGeneratorPolicyId => "Microsoft.Office.RecordsManagement.PolicyFeatures.DefaultGenerator";

	public void OnGlobalCustomDataChange(PolicyFeature feature)
	{
	}

	public void OnCustomDataChange(PolicyItem policyItem, SPContentType ct)
	{
	}

	public bool ProcessListItem(SPSite site, PolicyItem policyItem, SPListItem listItem)
	{
		if (policyItem == null)
		{
			throw new ArgumentNullException("policyItem");
		}
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		try
		{
			if (!string.IsNullOrEmpty(policyItem.CustomData))
			{
				ProvisionBarcode(listItem, fOverwrite: false, out var _, out var _);
			}
		}
		catch (ItemAlreadyHasBarcodeException)
		{
		}
		return true;
	}

	public bool ProcessListItemOnRemove(SPSite site, SPListItem listItem)
	{
		return false;
	}

	public void Register(SPContentType ct)
	{
		CommonUtility.AddEventHandler(ct, "Policy Barcode Generator", typeof(BarcodeHandler), (SPEventReceiverType)10001, 1000, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Barcode Generator", typeof(BarcodeHandler), (SPEventReceiverType)10002, 1001, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Barcode Generator", typeof(BarcodeHandler), (SPEventReceiverType)10004, 1002, (SPEventReceiverSynchronization)1);
		CommonUtility.AddEventHandler(ct, "Policy Barcode Generator", typeof(BarcodeHandler), (SPEventReceiverType)10006, 1003, (SPEventReceiverSynchronization)1);
		CommonUtility.EnsureSetupListField(ct, "$Resources:dlccore,Barcode_ColumnName_Value;", "_dlc_BarcodeValue", s_guidBarcodeValueField, "$Resources:dlccore,Barcode_ColumnDescription_Value;", (SPFieldType)2, fRequired: false, fReadOnly: true, fSealed: true);
		CommonUtility.EnsureSetupListField(ct, Utility.GetResourceString(PolicyResourceManager.Ids.Barcode_ColumnName_Image), "_dlc_BarcodeImage", s_guidBarcodeImageField, Utility.GetResourceString(PolicyResourceManager.Ids.Barcode_ColumnDescription_Image), (SPFieldType)3, fRequired: false, fReadOnly: false, fSealed: true, fHidden: true, fClientHidden: false, "UnlimitedLengthInDocumentLibrary=\"TRUE\"");
		CommonUtility.EnsureSetupListField(ct, "$Resources:dlccore,Barcode_ColumnName_Preview;", "_dlc_BarcodePreview", s_guidBarcodePreviewField, "$Resources:dlccore,Barcode_ColumnDescription_Preview;", (SPFieldType)11, fRequired: false, fReadOnly: true, fSealed: true, fHidden: false, fClientHidden: true, "ShowInDisplayForm=\"TRUE\" Format=\"Image\" Sortable=\"FALSE\"");
	}

	public void UnRegister(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		CommonUtility.RemoveEventHandler(ct, "Policy Barcode Generator", (SPEventReceiverType)10001);
		CommonUtility.RemoveEventHandler(ct, "Policy Barcode Generator", (SPEventReceiverType)10002);
		CommonUtility.RemoveEventHandler(ct, "Policy Barcode Generator", (SPEventReceiverType)10004);
		CommonUtility.RemoveEventHandler(ct, "Policy Barcode Generator", (SPEventReceiverType)10006);
	}

	private static void ProvisionBarcodeCore(SPListItem spListItem, bool fOverwrite, out string strValue, out Image imBarcode)
	{
		strValue = null;
		imBarcode = null;
		string strGeneratorAssembly = null;
		string strGeneratorClass = null;
		if (FGetGeneratorAssemblyAndClassFromItem(spListItem, out strGeneratorAssembly, out strGeneratorClass))
		{
			if (!fOverwrite)
			{
				strValue = GetBarcodeValue(spListItem);
				imBarcode = GetBarcodeImage(spListItem);
				if (!string.IsNullOrEmpty(strValue) || imBarcode != null)
				{
					throw new ItemAlreadyHasBarcodeException(strValue);
				}
			}
			if (fOverwrite || string.IsNullOrEmpty(strValue) || imBarcode == null)
			{
				IBarcodeGenerator barcodeGenerator = null;
				try
				{
					barcodeGenerator = Utility.CreateInstanceOfType<IBarcodeGenerator>(strGeneratorAssembly, strGeneratorClass, fThrowOnError: true, fCacheInstances: true);
				}
				catch (Exception inner)
				{
					throw new InvalidBarcodeGeneratorException(strGeneratorAssembly + ", " + strGeneratorClass, inner);
				}
				barcodeGenerator.GetBarcodeValueAndImage(spListItem, out strValue, out imBarcode);
			}
			return;
		}
		throw new InvalidBarcodeGeneratorException();
	}

	public static void ProvisionBarcode(SPListItem spListItem, bool fOverwrite, out string strValue, out Image imBarcode)
	{
		ULS.SendTraceTag(4208091u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Provisioning barcode for item {0}.", spListItem.Url);
		ProvisionBarcodeCore(spListItem, fOverwrite, out strValue, out imBarcode);
		if (!string.IsNullOrEmpty(strValue) && imBarcode != null)
		{
			SetBarcodeValue(spListItem, strValue);
			SetBarcodeImage(spListItem, imBarcode);
			SetBarcodePreview(spListItem, strValue);
			spListItem.SystemUpdate(false);
			ULS.SendTraceTag(4035482u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully provisioned barcode for item {0}.", spListItem.Url);
		}
		else
		{
			if (string.IsNullOrEmpty(strValue))
			{
				throw new InvalidBarcodeValueException();
			}
			if (imBarcode == null)
			{
				throw new InvalidBarcodeImageException();
			}
		}
	}

	public static void ProvisionBarcodeWithValue(SPListItem spListItem, bool fOverwrite, ref string strValue, out Image imBarcode)
	{
		imBarcode = null;
		string strGeneratorAssembly = null;
		string strGeneratorClass = null;
		if (string.IsNullOrEmpty(strValue))
		{
			throw new InvalidBarcodeValueException();
		}
		ULS.SendTraceTag(4208092u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Provisioning barcode with value for item {0}.", spListItem.Url);
		if (FGetGeneratorAssemblyAndClassFromItem(spListItem, out strGeneratorAssembly, out strGeneratorClass))
		{
			if (!fOverwrite)
			{
				string barcodeValue = GetBarcodeValue(spListItem);
				if (!string.IsNullOrEmpty(barcodeValue))
				{
					throw new ItemAlreadyHasBarcodeException(barcodeValue);
				}
			}
			if (fOverwrite || imBarcode == null)
			{
				IBarcodeGenerator barcodeGenerator = null;
				try
				{
					barcodeGenerator = Utility.CreateInstanceOfType<IBarcodeGenerator>(strGeneratorAssembly, strGeneratorClass, fThrowOnError: true, fCacheInstances: true);
				}
				catch (Exception inner)
				{
					throw new InvalidBarcodeGeneratorException(strGeneratorAssembly + ", " + strGeneratorClass, inner);
				}
				imBarcode = barcodeGenerator.GetBarcodeImage(spListItem, ref strValue);
			}
			if (imBarcode == null)
			{
				throw new InvalidBarcodeImageException();
			}
			if (string.IsNullOrEmpty(strValue))
			{
				throw new InvalidBarcodeValueException();
			}
			SetBarcodeValue(spListItem, strValue);
			SetBarcodeImage(spListItem, imBarcode);
			SetBarcodePreview(spListItem, strValue);
			spListItem.SystemUpdate();
			ULS.SendTraceTag(4035483u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully provisioned barcode with value for item {0}.", spListItem.Url);
			return;
		}
		throw new InvalidBarcodeGeneratorException();
	}

	public static void GetBarcodeValueAndImage(SPListItem spListItem, out string strValue, out Image imBarcode)
	{
		strValue = GetBarcodeValue(spListItem);
		imBarcode = GetBarcodeImage(spListItem);
	}

	public static string GetBarcodeValue(SPListItem spListItem)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		string text = null;
		try
		{
			return (string)spListItem[s_guidBarcodeValueField];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	internal static string GetBarcodePreview(SPListItem spListItem)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		string text = null;
		try
		{
			return (string)spListItem[s_guidBarcodePreviewField];
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	public static Image GetBarcodeImage(SPListItem spListItem)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		Image result = null;
		string text = null;
		try
		{
			text = (string)spListItem[s_guidBarcodeImageField];
		}
		catch (ArgumentException)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Length == 255)
			{
				return null;
			}
			text = "<base64>" + text + "</base64>";
			MemoryStream memoryStream = new MemoryStream(5000);
			int num = 100;
			byte[] array = new byte[num];
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.Read();
			if (xmlTextReader.Name == "base64")
			{
				for (int num2 = xmlTextReader.ReadBase64(array, 0, num); num2 != 0; num2 = xmlTextReader.ReadBase64(array, 0, num))
				{
					memoryStream.Write(array, 0, num2);
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				try
				{
					result = new Bitmap(memoryStream);
				}
				catch (Exception ex2)
				{
					throw new InvalidBarcodeImageException(ex2.Message, ex2);
				}
			}
		}
		return result;
	}

	private static void SetBarcodeValue(SPListItem spListItem, string strValue)
	{
		spListItem[s_guidBarcodeValueField] = strValue;
	}

	private static void SetBarcodeImage(SPListItem spListItem, Image imImage)
	{
		spListItem[s_guidBarcodeImageField] = BarcodeImageToStoredString(imImage);
	}

	internal static string SetBarcodePreview(SPListItem spitem, string strValue)
	{
		string text = null;
		text = string.Concat(SPUtility.GetWebLayoutsFolder(spitem.ParentList.ParentWeb), "barcodeimagefromitem.aspx?ID=", ((SPItem)spitem).ID, "&list=", spitem.ParentList.ID, ", ", string.Format(CultureInfo.InvariantCulture, Utility.GetResourceString(PolicyResourceManager.Ids.Barcode_Format_Preview_Alttext), new object[1] { strValue }));
		spitem[s_guidBarcodePreviewField] = text;
		return text;
	}

	public static string SetBarcodePreview(SPListItem spitem)
	{
		if (spitem == null)
		{
			throw new ArgumentNullException("spitem");
		}
		return SetBarcodePreview(spitem, (string)spitem[s_guidBarcodeValueField]);
	}

	private static string BarcodeImageToStoredString(Image imImage)
	{
		StringBuilder stringBuilder = new StringBuilder("<base64>");
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		MemoryStream memoryStream = new MemoryStream(5000);
		imImage.Save(memoryStream, ImageFormat.Png);
		xmlTextWriter.WriteBase64(memoryStream.GetBuffer(), 0, (int)memoryStream.Position);
		memoryStream.Close();
		xmlTextWriter.Close();
		int length = "<base64>".Length;
		return stringBuilder.ToString(length, stringBuilder.Length - length);
	}

	private static bool FGetGeneratorAssemblyAndClassFromItem(SPListItem spListItem, out string strGeneratorAssembly, out string strGeneratorClass)
	{
		if (spListItem == null)
		{
			throw new ArgumentNullException("spListItem");
		}
		bool result = false;
		strGeneratorAssembly = null;
		strGeneratorClass = null;
		PolicyFeature policyFeature = PolicyCatalog.FeatureList?[PolicyId];
		string text = policyFeature?.GlobalCustomData;
		if (!string.IsNullOrEmpty(text))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (FGetGeneratorIdFromPolicyXml(xmlDocument, out var strGeneratorId))
			{
				PolicyResource policyResource = policyFeature.ResourceList?[strGeneratorId];
				if (policyResource != null)
				{
					strGeneratorAssembly = policyResource.AssemblyName;
					strGeneratorClass = policyResource.ClassName;
					if (!string.IsNullOrEmpty(strGeneratorAssembly) && !string.IsNullOrEmpty(strGeneratorClass))
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	private static bool FGetGeneratorIdFromPolicyXml(XmlDocument xmldData, out string strGeneratorId)
	{
		bool result = false;
		strGeneratorId = null;
		XmlNode xmlNode = xmldData.SelectSingleNode(XmlRootNode + "/" + XmlGeneratorNode);
		if (xmlNode != null)
		{
			XmlAttribute xmlAttribute = xmlNode.Attributes[XmlGeneratorIdAttr];
			if (xmlAttribute != null)
			{
				strGeneratorId = xmlAttribute.Value;
				result = true;
			}
		}
		return result;
	}
}
