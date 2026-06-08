using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SignatureDetailsPage : Page
{
	private Document _document;

	private XmlNode _signatureNode;

	private XmlNamespaceManager _nsmgr;

	private NameValueCollection _queryParams;

	private string _eventLogText;

	private bool _usingViewState;

	private bool _eventLogFromUrl;

	protected override void OnLoad(EventArgs e)
	{
		using (new GlobalStorageSingleContext())
		{
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
			FormServer.InitializeStaticObjects(initalizeUls: true);
			_queryParams = base.Request.Params;
			_eventLogText = base.Request.Form["__EventLog"];
			if (string.IsNullOrEmpty(_eventLogText))
			{
				_eventLogText = _queryParams["EventLog"];
				_eventLogFromUrl = true;
			}
			if (!string.IsNullOrEmpty(_eventLogText))
			{
				EventLogStart eventLogStart = EventLogStart.ParseStartEventLogEntry(_eventLogText);
				if (_eventLogFromUrl)
				{
					eventLogStart.SessionState = null;
				}
				_usingViewState = !string.IsNullOrEmpty(eventLogStart.SessionState) && eventLogStart.SessionState != "0";
				SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
				Solution solutionById = SolutionCache.GetSolutionById(val, eventLogStart.SolutionId);
				if (solutionById != null)
				{
					_document = Document.LoadFromSession(Context, val, eventLogStart, solutionById);
				}
			}
			if (_document != null)
			{
			}
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		base.OnUnload(e);
		if (_document != null)
		{
			using (new GlobalStorageSingleContext())
			{
				_document.ShutdownGlobalState();
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		foreach (Control control in Controls)
		{
			switch (control.ID)
			{
			case "idPNGFrameDiv":
				control.Visible = _usingViewState;
				break;
			case "idPNGDiv":
				control.Visible = !_usingViewState;
				break;
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		using (new GlobalStorageSingleContext())
		{
			if (_document == null)
			{
				return;
			}
			string key = _queryParams["datadefinition"];
			SignedDataDefinition signedDataDefinition = _document.Solution.SignatureDefinitions[key];
			if (int.TryParse(_queryParams["index"], out var result))
			{
				GetSignatureNode(_document, signedDataDefinition, result);
				Signature signature = _document.Signatures.SignatureItems[signedDataDefinition.Name][result];
				if (_queryParams.Count > 1 && _queryParams["PNG"] == "true")
				{
					RenderPNGImage();
					return;
				}
				UpdateControls(signature);
				RenderChildren(writer);
			}
		}
	}

	private void UpdateControls(Signature signature)
	{
		string text = SPHttpUtility.HtmlEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NotAvailable));
		foreach (Control control in Controls)
		{
			string imageUrl;
			string imageAltText;
			string displayMessage;
			if (control is Image { ID: "idVerifyIcon" } image)
			{
				Signature.GetSignatureDisplayData(signature, details: true, out imageUrl, out imageAltText, out displayMessage);
				image.ImageUrl = imageUrl;
				image.AlternateText = HttpEncodingUtility.HtmlAttributeEncode(imageAltText);
			}
			if (control is Label label)
			{
				switch (control.ID)
				{
				case "idSignedDate":
					if (signature.Status == SignatureStatus.Valid)
					{
						label.Text = SPHttpUtility.HtmlEncode(Signature.FormatXmlSignatureDateTime(signature.SignedDate));
					}
					break;
				case "idSignedBy":
					Signature.GetSignatureDisplayData(signature, details: true, out imageUrl, out imageAltText, out displayMessage);
					label.Text = SPHttpUtility.HtmlEncode(displayMessage);
					if (signature.Status != SignatureStatus.Valid)
					{
						label.Style[HtmlTextWriterStyle.Color] = "red";
					}
					break;
				case "idComment":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:Comment", _nsmgr);
					if (xmlNode != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode.InnerText);
					}
					break;
				}
				case "idSignedAs":
				case "idIssuedTo":
					label.Text = (string.IsNullOrEmpty(signature.SignedBy) ? text : SPHttpUtility.HtmlEncode(signature.SignedBy));
					break;
				case "idIssuedBy1":
				case "idIssuedBy2":
					if (signature.X509Certificate != null)
					{
						string issuer = signature.X509Certificate.Issuer;
						int num = issuer.IndexOf(',');
						if (num < 0)
						{
							num = issuer.Length;
						}
						label.Text = SPHttpUtility.HtmlEncode(issuer.Substring("CN=".Length, num - "CN=".Length));
					}
					if (string.IsNullOrEmpty(label.Text))
					{
						label.Text = text;
					}
					break;
				case "idValidFrom":
					if (signature.X509Certificate != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(signature.X509Certificate.GetEffectiveDateString());
					}
					if (string.IsNullOrEmpty(label.Text))
					{
						label.Text = text;
					}
					break;
				case "idValidTo":
					if (signature.X509Certificate != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(signature.X509Certificate.GetExpirationDateString());
					}
					if (string.IsNullOrEmpty(label.Text))
					{
						label.Text = text;
					}
					break;
				case "idSystemDate":
					label.Text = SPHttpUtility.HtmlEncode(Signature.FormatXmlSignatureDateTime(signature.SignedDate));
					break;
				case "idWindowsVer":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:OperatingSystem", _nsmgr);
					if (xmlNode != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode.InnerText);
					}
					break;
				}
				case "idOfficeVersion":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Office", _nsmgr);
					label.Text = ((xmlNode != null) ? SPHttpUtility.HtmlEncode(xmlNode.InnerText) : text);
					break;
				}
				case "idInfoPathVersion":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:InfoPath", _nsmgr);
					label.Text = ((xmlNode != null) ? SPHttpUtility.HtmlEncode(xmlNode.InnerText) : text);
					break;
				}
				case "idServerVersion":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:ServerVersion", _nsmgr);
					label.Text = ((xmlNode != null) ? SPHttpUtility.HtmlEncode(xmlNode.InnerText) : text);
					break;
				}
				case "idBrowser":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Browser", _nsmgr);
					label.Text = ((xmlNode != null) ? SPHttpUtility.HtmlEncode(xmlNode.InnerText) : text);
					break;
				}
				case "idClientControl":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:SigningControl", _nsmgr);
					label.Text = ((xmlNode != null) ? SPHttpUtility.HtmlEncode(xmlNode.InnerText) : text);
					break;
				}
				case "idMonitors":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:NrOfMonitors", _nsmgr);
					if (xmlNode != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode.InnerText);
					}
					break;
				}
				case "idPrimaryMonitor":
				{
					XmlNode xmlNode2 = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Width", _nsmgr);
					XmlNode xmlNode3 = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Height", _nsmgr);
					XmlNode xmlNode4 = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:ColorDepth", _nsmgr);
					if (xmlNode2 != null && xmlNode3 != null && xmlNode4 != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode2.InnerText) + "px x " + SPHttpUtility.HtmlEncode(xmlNode3.InnerText) + "px - " + SPHttpUtility.HtmlEncode(xmlNode4.InnerText) + "bpp";
					}
					break;
				}
				case "idFingerPrint":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:SolutionFingerprint", _nsmgr);
					if (xmlNode != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode.InnerText);
					}
					break;
				}
				case "idCurrentView":
				{
					XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:CurrentView", _nsmgr);
					if (xmlNode != null)
					{
						label.Text = SPHttpUtility.HtmlEncode(xmlNode.InnerText);
					}
					break;
				}
				}
			}
			else
			{
				if (!(control is HtmlGenericControl htmlGenericControl))
				{
					continue;
				}
				switch (control.ID)
				{
				case "idEventLog":
					htmlGenericControl.InnerText = _eventLogText;
					break;
				case "idDataDefinition":
					htmlGenericControl.InnerText = _queryParams["datadefinition"];
					break;
				case "idIndex":
					htmlGenericControl.InnerText = _queryParams["index"];
					if (_document.CurrentView.ViewControl.Direction == Direction.RTL)
					{
						htmlGenericControl.Attributes.Add("rtl", "true");
					}
					break;
				}
			}
		}
	}

	private void RenderPNGImage()
	{
		byte[] array = new byte[1];
		byte[] array2 = array;
		Context.Response.Clear();
		Context.Response.ContentType = "image/png";
		XmlNode xmlNode = _signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenDumpPNG", _nsmgr);
		if (xmlNode != null)
		{
			try
			{
				array2 = Convert.FromBase64String(xmlNode.InnerText);
			}
			catch (FormatException ex)
			{
				ULS.ShipAssertTag(1831875701u, ULSCat.msoulscat_formservices_runtime, false, "Corrupt base64 signature data found: {0}", ex.Message);
			}
		}
		Context.Response.OutputStream.Write(array2, 0, array2.Length);
	}

	private void GetSignatureNode(Document document, SignedDataDefinition dataDefinition, int index)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, document);
		safeXmlDocument.PreserveWhitespace = true;
		safeXmlDocument.SafeLoadXml(document.MainXml.OuterXml);
		_nsmgr = Signature.CreateNamespaceManagerForSignatureTemplate(document);
		XmlNode signatureContainerNode = dataDefinition.GetSignatureContainerNode(safeXmlDocument);
		_signatureNode = signatureContainerNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "sig:Signature[{0}]", new object[1] { index + 1 }), _nsmgr);
	}
}
