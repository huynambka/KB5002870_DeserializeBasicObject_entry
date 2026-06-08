using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BarcodeSettings : CustomSettingsControl
{
	protected CheckBox CheckBoxPromptUsers;

	protected DropDownList DropDownGenerators;

	protected Button ButtonSubmit;

	protected Image ImageBarcodeSample;

	private static Guid s_guidBarcodeValueField = new Guid("{907875F9-9E9B-420A-981F-2F40B97AC6A7}");

	private static Guid s_guidBarcodeImageField = new Guid("{9CD98F47-7541-4072-83BC-2AB5E1D265D8}");

	private SPList list;

	private SPContentType ct;

	private string data;

	public override string CustomData
	{
		get
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, Barcode.XmlRootNode, "");
			xmlDocument.AppendChild(xmlNode);
			if (CheckBoxPromptUsers.Checked)
			{
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, Barcode.XmlEventNode, "");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(Barcode.XmlEventTypeAttr);
				xmlAttribute.Value = Barcode.XmlEventTypeSave;
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode.AppendChild(xmlNode2);
				xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, Barcode.XmlEventNode, "");
				xmlAttribute = xmlDocument.CreateAttribute(Barcode.XmlEventTypeAttr);
				xmlAttribute.Value = Barcode.XmlEventTypePrint;
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode.AppendChild(xmlNode2);
			}
			data = xmlDocument.InnerXml;
			return data;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			data = value;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(data)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode(Barcode.XmlRootNode + "/" + Barcode.XmlEventNode);
			CheckBoxPromptUsers.Checked = xmlNode != null && (xmlNode.Attributes[Barcode.XmlEventTypeAttr].Value == Barcode.XmlEventTypePrint || xmlNode.Attributes[Barcode.XmlEventTypeAttr].Value == Barcode.XmlEventTypeSave);
		}
	}

	public override SPList List
	{
		get
		{
			return list;
		}
		set
		{
			list = value;
		}
	}

	public override SPContentType ContentType
	{
		get
		{
			return ct;
		}
		set
		{
			ct = value;
		}
	}

	public event EventHandler DataChanged;

	public void ValidateBarcodeColumns(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		bool isValid = true;
		if (ct != null)
		{
			isValid = FValidBarcodeList(ct);
		}
		args.IsValid = isValid;
	}

	internal static bool FValidBarcodeList(SPContentType ct)
	{
		bool result = false;
		if (ct != null)
		{
			PolicyItem policyItem = Policy.GetPolicy(ct)?.Items[Barcode.PolicyId];
			result = policyItem != null || ((!FExistsImageColumn(ct) || FIsValidImageColumn(ct)) && (!FExistsValueColumn(ct) || FIsValidValueColumn(ct)));
		}
		return result;
	}

	private static bool FExistsValueColumn(SPContentType ct)
	{
		bool result = false;
		try
		{
			_ = ct.Fields[s_guidBarcodeValueField];
			result = true;
		}
		catch
		{
		}
		return result;
	}

	private static bool FExistsImageColumn(SPContentType ct)
	{
		bool result = false;
		try
		{
			_ = ct.Fields[s_guidBarcodeImageField];
			result = true;
		}
		catch
		{
		}
		return result;
	}

	private static bool FIsValidValueColumn(SPContentType ct)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		bool result = false;
		try
		{
			SPField val = ct.Fields[s_guidBarcodeValueField];
			if ((int)val.Type == 2 && val.ReadOnlyField)
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	private static bool FIsValidImageColumn(SPContentType ct)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		bool result = false;
		try
		{
			SPField val = ct.Fields[s_guidBarcodeImageField];
			if ((int)val.Type == 3 && val.Hidden)
			{
				result = true;
			}
		}
		catch
		{
		}
		return result;
	}

	public override bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		if (string.IsNullOrEmpty(postDataKey))
		{
			throw new ArgumentNullException("postDataKey");
		}
		if (values == null)
		{
			throw new ArgumentNullException("values");
		}
		string customData = CustomData;
		string text = values[postDataKey];
		if (customData != text)
		{
			CustomData = text;
			return true;
		}
		return false;
	}

	public override void RaisePostDataChangedEvent()
	{
		OnDataChanged(EventArgs.Empty);
	}

	protected virtual void OnDataChanged(EventArgs e)
	{
		if (this.DataChanged != null)
		{
			this.DataChanged(this, e);
		}
	}
}
