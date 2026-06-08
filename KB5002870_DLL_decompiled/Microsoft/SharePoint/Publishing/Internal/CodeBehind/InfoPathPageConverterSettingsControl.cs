using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class InfoPathPageConverterSettingsControl : UserControl, IDocumentConverterControl
{
	public AssetUrlSelector assetSelectedXsn;

	public InputFormControl inputFormControl;

	public InputFormSection inputFormSection;

	public DropDownList viewsDropDownList;

	public DelegateValidationControl selectedXsnFileValidator;

	private string selectedViewValue;

	private string absoluteXsnPath;

	private XmlNamespaceManager xsfNamespaceManager;

	private SPContentType contentType;

	private string AbsoluteXsnPath
	{
		get
		{
			if (string.IsNullOrEmpty(absoluteXsnPath))
			{
				string assetUrl = assetSelectedXsn.AssetUrl;
				try
				{
					if (assetUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || assetUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						Uri uri = new Uri(assetUrl);
						if (uri.IsAbsoluteUri)
						{
							absoluteXsnPath = assetUrl;
						}
					}
					else if (assetUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						absoluteXsnPath = CommonUtilities.ConvertToAbsoluteUrl(assetUrl, SPContext.Current.Site);
					}
				}
				catch (UriFormatException)
				{
				}
			}
			return absoluteXsnPath;
		}
	}

	private XmlNamespaceManager XsfNamespaceManager
	{
		get
		{
			if (xsfNamespaceManager == null)
			{
				xsfNamespaceManager = new XmlNamespaceManager(new NameTable());
				xsfNamespaceManager.AddNamespace("xsf", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition");
			}
			return xsfNamespaceManager;
		}
	}

	public string ConverterSettings
	{
		get
		{
			string result = string.Empty;
			if (assetSelectedXsn != null && viewsDropDownList != null)
			{
				string selectedValue = viewsDropDownList.SelectedValue;
				if (!string.IsNullOrEmpty(absoluteXsnPath) && !string.IsNullOrEmpty(selectedValue))
				{
					StringBuilder stringBuilder = new StringBuilder("<", 256);
					stringBuilder.Append("InfoPathPageConverterSettings");
					stringBuilder.Append(" Version=\"1\" >");
					stringBuilder.Append("<");
					stringBuilder.Append("FilePlaceHolder");
					stringBuilder.Append(" ");
					stringBuilder.Append("Url");
					stringBuilder.Append("=\"");
					stringBuilder.Append(absoluteXsnPath);
					stringBuilder.Append("\" >");
					stringBuilder.Append("</");
					stringBuilder.Append("FilePlaceHolder");
					stringBuilder.Append(">");
					stringBuilder.Append("<");
					stringBuilder.Append("SelectedView");
					stringBuilder.Append(" ");
					stringBuilder.Append("Name");
					stringBuilder.Append("=\"");
					stringBuilder.Append(selectedValue);
					stringBuilder.Append("\" />");
					stringBuilder.Append("</");
					stringBuilder.Append("InfoPathPageConverterSettings");
					stringBuilder.Append(">");
					result = stringBuilder.ToString();
				}
			}
			else if (contentType.DocumentTemplate.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					MemoryStream cabMemStream = OpenCabinet(contentType.DocumentTemplate);
					XmlDocument xmlDocument = LoadXsf(cabMemStream);
					if (xmlDocument != null)
					{
						XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/xsf:views", XsfNamespaceManager);
						if (xmlNode != null && xmlNode.Attributes["default"] != null)
						{
							StringBuilder stringBuilder2 = new StringBuilder("<", 256);
							stringBuilder2.Append("InfoPathPageConverterSettings");
							stringBuilder2.Append(" Version=\"1\" >");
							stringBuilder2.Append("<");
							stringBuilder2.Append("FilePlaceHolder");
							stringBuilder2.Append(" ");
							stringBuilder2.Append("Url");
							stringBuilder2.Append("=\"");
							stringBuilder2.Append(contentType.DocumentTemplate);
							stringBuilder2.Append("\" >");
							stringBuilder2.Append("</");
							stringBuilder2.Append("FilePlaceHolder");
							stringBuilder2.Append(">");
							stringBuilder2.Append("<");
							stringBuilder2.Append("SelectedView");
							stringBuilder2.Append(" ");
							stringBuilder2.Append("Name");
							stringBuilder2.Append("=\"");
							stringBuilder2.Append(xmlNode.Attributes["default"].Value);
							stringBuilder2.Append("\" />");
							stringBuilder2.Append("</");
							stringBuilder2.Append("InfoPathPageConverterSettings");
							stringBuilder2.Append(">");
							result = stringBuilder2.ToString();
						}
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(913273961u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "InfoPathPageConverterSettings: can't open default XSN file {0}", contentType.DocumentTemplate);
				}
				catch (XmlException ex2)
				{
					ULS.SendTraceTag(913273962u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "InfoPathPageConverterSettings: exception {0} parsing default XSN file {1}", ex2.Message, contentType.DocumentTemplate);
				}
				catch (UriFormatException)
				{
					ULS.SendTraceTag(926248057u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "InfoPathPageConverterSettings: illegal URI formate '{0}'", contentType.DocumentTemplate);
				}
			}
			return result;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(value)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				string text = "FilePlaceHolder";
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//" + text);
				if (xmlNodeList.Count > 0)
				{
					XmlNode xmlNode = xmlNodeList[0];
					XmlAttribute xmlAttribute = xmlNode.Attributes["Url"];
					string assetUrl = string.Empty;
					if (xmlAttribute != null && xmlAttribute.Value != null)
					{
						assetUrl = xmlAttribute.Value;
					}
					assetSelectedXsn.AssetUrl = assetUrl;
				}
				text = "SelectedView";
				XmlNode xmlNode2 = xmlDocument.SelectSingleNode("//" + text);
				if (xmlNode2 != null)
				{
					XmlAttribute xmlAttribute2 = xmlNode2.Attributes["Name"];
					if (xmlAttribute2 != null && xmlAttribute2.Value != null)
					{
						selectedViewValue = xmlAttribute2.Value;
					}
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(913273963u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "InfoPathPageConverterSettings: exception {0} trying to parse the settings string {1}", ex.Message, value);
			}
		}
	}

	public SPContentType ContentType
	{
		get
		{
			return contentType;
		}
		set
		{
			contentType = value;
		}
	}

	public bool RequiresConfiguration => string.IsNullOrEmpty(ConverterSettings);

	public string SectionDisplayTitle => inputFormSection.Title;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		inputFormSection.Title = Resources.GetBrandString("IppConverterSettingsTitle");
		inputFormSection.Description = Resources.GetBrandString("IppConverterSettingsDescription");
		inputFormControl.LabelText = Resources.GetBrandString("IppConverterSettingsAssetPickerLabel");
		viewsDropDownList.ToolTip = inputFormControl.LabelText;
		EnsureChildControls();
		if (base.IsPostBack && selectedXsnFileValidator.Enabled)
		{
			selectedXsnFileValidator.ValidationCallback = XsnExistsValidationCallback;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ParseCurrentXsn();
		if (!base.IsPostBack)
		{
			viewsDropDownList.SelectedValue = selectedViewValue;
		}
		base.OnPreRender(e);
	}

	private static void SetValidationError(DelegateValidationControl validationControl)
	{
		validationControl.IsValid = false;
		validationControl.ErrorMessage = Resources.GetString("ErrorInfoPathConverterSettingsXsnNotFound");
	}

	private static void SetValidationError(DelegateValidationControl validationControl, string msg)
	{
		validationControl.IsValid = false;
		validationControl.ErrorMessage = msg;
	}

	private void XsnExistsValidationCallback(DelegateValidationControl validationControl)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (string.IsNullOrEmpty(AbsoluteXsnPath))
		{
			SetValidationError(validationControl, Resources.GetString("ErrorInfoPathConverterConverterSettingsValidationErrorFieldEmpty"));
			return;
		}
		if (!AbsoluteXsnPath.EndsWith(".xsn", StringComparison.OrdinalIgnoreCase))
		{
			SetValidationError(validationControl, Resources.GetString("ErrorInfoPathConverterConverterSettingsValidationErrorExtensionIncorrect"));
			return;
		}
		SPSite val = null;
		SPWeb val2 = null;
		try
		{
			val = new SPSite(absoluteXsnPath);
			val2 = val.OpenWeb();
			SPFile file = val2.GetFile(absoluteXsnPath);
			if (!file.Exists)
			{
				SetValidationError(validationControl);
			}
		}
		catch (SPException)
		{
			SetValidationError(validationControl);
		}
		catch (UriFormatException)
		{
			SetValidationError(validationControl);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close();
			}
			if (val != null)
			{
				val.Close();
			}
		}
	}

	private static MemoryStream OpenCabinet(string cabUrl)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		SPFile val3 = null;
		byte[] array = null;
		Stream stream = null;
		try
		{
			val = new SPSite(cabUrl);
			val2 = val.OpenWeb();
			val3 = val2.GetFile(cabUrl);
			stream = val3.OpenBinaryStream();
			array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close();
			}
			if (val != null)
			{
				val.Close();
			}
		}
		return new MemoryStream(array, writable: false);
	}

	private static XmlDocument LoadXsf(MemoryStream cabMemStream)
	{
		CabinetExtractor cabinetExtractor = new CabinetExtractor();
		IList<string> files = cabinetExtractor.GetFiles(cabMemStream);
		foreach (string item in files)
		{
			if (item.EndsWith(".xsf", StringComparison.OrdinalIgnoreCase))
			{
				Stream input = cabinetExtractor.Extract(cabMemStream, item);
				XmlDocument xmlDocument = new XmlDocument();
				XmlReader reader = XmlReader.Create(input);
				xmlDocument.Load(reader);
				return xmlDocument;
			}
		}
		return null;
	}

	private void ParseCurrentXsn()
	{
		//IL_01a1: Expected O, but got Unknown
		viewsDropDownList.Items.Clear();
		Page.Validate();
		if (!string.IsNullOrEmpty(AbsoluteXsnPath) && Page.IsValid)
		{
			try
			{
				MemoryStream cabMemStream = OpenCabinet(AbsoluteXsnPath);
				XmlDocument xmlDocument = LoadXsf(cabMemStream);
				if (xmlDocument != null)
				{
					XmlNode xmlNode = xmlDocument.SelectSingleNode("/xsf:xDocumentClass/xsf:views", XsfNamespaceManager);
					string text = string.Empty;
					if (xmlNode != null)
					{
						text = xmlNode.Attributes["default"].Value;
					}
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/xsf:xDocumentClass/xsf:views/xsf:view", XsfNamespaceManager);
					foreach (XmlNode item in xmlNodeList)
					{
						string value = item.Attributes["caption"].Value;
						string value2 = item.Attributes["name"].Value;
						string value3 = string.Empty;
						XmlNode xmlNode3 = item.SelectSingleNode("xsf:mainpane", XsfNamespaceManager);
						if (xmlNode3 != null)
						{
							value3 = xmlNode3.Attributes["transform"].Value;
						}
						ListItem listItem = new ListItem(value, value3);
						listItem.Selected = value2 == text;
						viewsDropDownList.Items.Add(listItem);
					}
				}
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(947467105u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "can't find configured .xsn file {0}", absoluteXsnPath);
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				ULS.SendTraceTag(913273959u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "exception {0} trying to open the .xsn file {1}", ((Exception)(object)ex3).Message, absoluteXsnPath);
			}
			catch (XmlException ex4)
			{
				ULS.SendTraceTag(913273960u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "exception {0} trying to parse the .xsn file {1}", ex4.Message, absoluteXsnPath);
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(926248056u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "URI format exception trying to open the .xsn file {0}", absoluteXsnPath);
			}
		}
		if (viewsDropDownList.Items.Count == 0)
		{
			ListItem listItem2 = new ListItem(Resources.GetString("InfoPathConverterNoViewsFound"), string.Empty);
			listItem2.Selected = true;
			viewsDropDownList.Items.Add(listItem2);
		}
	}
}
