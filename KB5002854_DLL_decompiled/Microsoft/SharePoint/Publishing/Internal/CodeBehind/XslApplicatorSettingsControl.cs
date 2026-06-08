using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class XslApplicatorSettingsControl : UserControl, IDocumentConverterControl
{
	private const string ConverterSettingsXmlName = "XslApplicatorConverterSettings";

	public AssetUrlSelector assetSelectedXsl;

	public FileExtensionValidator fileExtensionValidator;

	public DelegateValidationControl selectedXslFileValidator;

	public InputFormSection inputSection;

	private string absoluteXslPath;

	private string AbsoluteXslPath
	{
		get
		{
			if (string.IsNullOrEmpty(absoluteXslPath))
			{
				string assetUrl = assetSelectedXsl.AssetUrl;
				try
				{
					if (assetUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || assetUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
					{
						Uri uri = new Uri(assetUrl);
						if (uri.IsAbsoluteUri)
						{
							absoluteXslPath = assetUrl;
						}
					}
					else if (assetUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						absoluteXslPath = CommonUtilities.ConvertToAbsoluteUrl(assetUrl, SPContext.Current.Site);
					}
				}
				catch (UriFormatException)
				{
				}
			}
			return absoluteXslPath;
		}
	}

	public string ConverterSettings
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder("<", 256);
			stringBuilder.Append("XslApplicatorConverterSettings");
			stringBuilder.Append(" Version=\"1\" >");
			stringBuilder.Append("<");
			stringBuilder.Append("FilePlaceHolder");
			stringBuilder.Append(" ");
			stringBuilder.Append("Url");
			stringBuilder.Append("=\"");
			stringBuilder.Append(AbsoluteXslPath);
			stringBuilder.Append("\">");
			stringBuilder.Append("</");
			stringBuilder.Append("FilePlaceHolder");
			stringBuilder.Append(">");
			stringBuilder.Append("</");
			stringBuilder.Append("XslApplicatorConverterSettings");
			stringBuilder.Append(">");
			return stringBuilder.ToString();
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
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
				assetSelectedXsl.AssetUrl = assetUrl;
			}
		}
	}

	public SPContentType ContentType
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool RequiresConfiguration => true;

	public string SectionDisplayTitle => inputSection.Title;

	private static void SetValidationError(DelegateValidationControl validationControl)
	{
		validationControl.IsValid = false;
		validationControl.ErrorMessage = Resources.GetString("ErrorInfoPathConverterSettingsXsnNotFound");
	}

	private void XslExistsValidationCallback(DelegateValidationControl validationControl)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		SPSite val = null;
		SPWeb val2 = null;
		try
		{
			val = new SPSite(AbsoluteXslPath);
			val2 = val.OpenWeb();
			SPFile file = val2.GetFile(AbsoluteXslPath);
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

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		fileExtensionValidator.ControlToValidate = assetSelectedXsl.ID;
		if (base.IsPostBack && selectedXslFileValidator.Enabled)
		{
			selectedXslFileValidator.ValidationCallback = XslExistsValidationCallback;
		}
	}
}
