using System;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class TaxonomyPickerIInfoPathSupportImpl : InfoPathSupportImpl
{
	private const string partnerControlPrefix = "pc";

	private const string termsNode = "pc:Terms";

	private const string termInfoNode = "pc:TermInfo";

	private const string termNameNode = "pc:TermName";

	private const string termIdNode = "pc:TermId";

	private const string JavaScriptFunctionStartString = "if(typeof(ExternalCustomControlCallback)=='function') { ExternalCustomControlCallback('";

	private const string JavaScriptFunctionEndString = "');}";

	public override bool DoesDataNeedValidation => true;

	public override InfoPathBindDataType GetBindType => InfoPathBindDataType.BindAsXmlDocument;

	public override bool UpdatesDomDirectly => true;

	public override string XmlToEdit => "<pc:Terms><pc:TermInfo><pc:TermName /><pc:TermId /></pc:TermInfo></pc:Terms>";

	public override char[] GroupDelimiters => new char[2]
	{
		TaxonomyField.TaxonomyGuidLabelDelimiter,
		TaxonomyField.TaxonomyMultipleTermDelimiter
	};

	public override char[] FieldDelimiters => new char[1] { '#' };

	internal TaxonomyPickerIInfoPathSupportImpl()
	{
	}

	internal TaxonomyPickerIInfoPathSupportImpl(WebControl taxonomyWebTaggingControl)
		: base(taxonomyWebTaggingControl)
	{
	}

	public override void ShowCannotBeBlankError(bool showError, string errorMessage)
	{
		if (showError && base.PartnerControl is TaxonomyWebTaggingControl taxonomyWebTaggingControl)
		{
			taxonomyWebTaggingControl.SetCannotBeBlankErrorMessage(errorMessage);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.PartnerControl is TaxonomyWebTaggingControl taxonomyWebTaggingControl)
		{
			taxonomyWebTaggingControl.CallJavascriptOnValidation("if(typeof(ExternalCustomControlCallback)=='function') { ExternalCustomControlCallback('" + taxonomyWebTaggingControl.ClientID + "');}");
		}
	}

	public override void Bind(object navigator)
	{
	}

	public override void Bind(object navigator, XmlDocument mainDom)
	{
		if (!(base.PartnerControl is TaxonomyWebTaggingControl taxonomyWebTaggingControl))
		{
			return;
		}
		InitializeControl();
		if (!(navigator is XPathNavigator xPathNavigator))
		{
			return;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003");
		xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		xmlNamespaceManager.AddNamespace("my", "http://schemas.microsoft.com/office/infopath/2003");
		string xpath = "pc:Terms/pc:TermInfo";
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(xpath, xmlNamespaceManager);
		if (xPathNodeIterator == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		while (xPathNodeIterator.MoveNext())
		{
			XPathNavigator xPathNavigator2 = xPathNodeIterator.Current.SelectSingleNode("pc:TermName", xmlNamespaceManager);
			XPathNavigator xPathNavigator3 = xPathNodeIterator.Current.SelectSingleNode("pc:TermId", xmlNamespaceManager);
			if (xPathNavigator2 != null && xPathNavigator3 != null && !string.IsNullOrEmpty(xPathNavigator2.Value) && !string.IsNullOrEmpty(xPathNavigator3.Value))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(TaxonomyField.TaxonomyMultipleTermDelimiter);
				}
				stringBuilder.Append(xPathNavigator2.Value);
				stringBuilder.Append(TaxonomyField.TaxonomyGuidLabelDelimiter);
				stringBuilder.Append(xPathNavigator3.Value);
			}
		}
		taxonomyWebTaggingControl.Text = stringBuilder.ToString();
	}

	public override string[] ValidateData(string name)
	{
		if (base.PartnerControl is TaxonomyWebTaggingControl taxonomyWebTaggingControl)
		{
			InitializeControl();
			taxonomyWebTaggingControl.Text = name;
			if (taxonomyWebTaggingControl.Validate(out var _))
			{
				if (string.IsNullOrEmpty(taxonomyWebTaggingControl.Text))
				{
					return new string[0];
				}
				string[] array = taxonomyWebTaggingControl.Text.Split(TaxonomyField.TaxonomyMultipleTermDelimiter);
				string[] array2 = new string[array.Length * 2];
				int num = 0;
				string[] array3 = array;
				foreach (string text in array3)
				{
					string[] array4 = text.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
					if (array4.Length != 2)
					{
						ULS.SendTraceTag(1831892838u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Taxonomy data is not valid.");
						throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
					}
					array2[num * 2] = array4[0];
					array2[num * 2 + 1] = array4[1];
					num++;
				}
				return array2;
			}
		}
		ULS.SendTraceTag(1831892839u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "WebTagging Control does not exist.");
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	public override XPathNavigator UpdateDom(XPathNavigator editableNode, XmlDocument mainDom, string[] groupsToBind)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<");
		stringBuilder.Append("pc:Terms");
		stringBuilder.Append(">");
		for (int i = 0; i < groupsToBind.Length / 2; i++)
		{
			stringBuilder.Append("<");
			stringBuilder.Append("pc:TermInfo");
			stringBuilder.Append(">");
			stringBuilder.Append("<");
			stringBuilder.Append("pc:TermName");
			stringBuilder.Append(">");
			stringBuilder.Append(groupsToBind[2 * i]);
			stringBuilder.Append("</");
			stringBuilder.Append("pc:TermName");
			stringBuilder.Append(">");
			stringBuilder.Append("<");
			stringBuilder.Append("pc:TermId");
			stringBuilder.Append(">");
			stringBuilder.Append(groupsToBind[2 * i + 1]);
			stringBuilder.Append("</");
			stringBuilder.Append("pc:TermId");
			stringBuilder.Append(">");
			stringBuilder.Append("</");
			stringBuilder.Append("pc:TermInfo");
			stringBuilder.Append(">");
		}
		stringBuilder.Append("</");
		stringBuilder.Append("pc:Terms");
		stringBuilder.Append(">");
		editableNode.InnerXml = stringBuilder.ToString();
		return editableNode;
	}

	private void InitializeControl()
	{
		if (!(base.PartnerControl is TaxonomyWebTaggingControl taxonomyWebTaggingControl))
		{
			return;
		}
		taxonomyWebTaggingControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		if (base.ControlProperties.ContainsKey("SspId"))
		{
			taxonomyWebTaggingControl.SSPList = base.ControlProperties["SspId"];
		}
		if (base.ControlProperties.ContainsKey("TermSetId"))
		{
			taxonomyWebTaggingControl.TermSetList = base.ControlProperties["TermSetId"];
		}
		if (base.ControlProperties.ContainsKey("AnchorId") && !string.IsNullOrEmpty(base.ControlProperties["AnchorId"]))
		{
			taxonomyWebTaggingControl.AnchorId = new Guid(base.ControlProperties["AnchorId"]);
		}
		if (base.ControlProperties.ContainsKey("IsMulti"))
		{
			taxonomyWebTaggingControl.IsMulti = string.Equals(base.ControlProperties["IsMulti"], "1");
		}
		if (base.ControlProperties.ContainsKey("Open"))
		{
			taxonomyWebTaggingControl.AllowFillIn = string.Equals(base.ControlProperties["Open"], "1");
		}
		if (base.ControlProperties.ContainsKey("IsKeyword"))
		{
			taxonomyWebTaggingControl.IsDisplayPickerButton = !string.Equals(base.ControlProperties["IsKeyword"], "1");
			taxonomyWebTaggingControl.IsSpanTermSets = string.Equals(base.ControlProperties["IsKeyword"], "1");
			taxonomyWebTaggingControl.IsSpanTermStores = string.Equals(base.ControlProperties["IsKeyword"], "1");
			taxonomyWebTaggingControl.IsUseCommaAsDelimiter = string.Equals(base.ControlProperties["IsKeyword"], "1");
			taxonomyWebTaggingControl.IsAddTerms = string.Equals(base.ControlProperties["IsKeyword"], "1") && taxonomyWebTaggingControl.AllowFillIn;
		}
		if (base.ControlProperties.ContainsKey("FieldName"))
		{
			taxonomyWebTaggingControl.FieldName = base.ControlProperties["FieldName"];
		}
		if (base.ControlProperties.ContainsKey("FieldId"))
		{
			taxonomyWebTaggingControl.FieldId = base.ControlProperties["FieldId"];
		}
		TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
		if (taxonomyWebTaggingControl.IsSpanTermStores || taxonomyWebTaggingControl.SspId == null || taxonomyWebTaggingControl.SspId.Count <= 0)
		{
			return;
		}
		try
		{
			TermStore termStore = taxonomySession.TermStores[taxonomyWebTaggingControl.SspId[0]];
			if (termStore != null && taxonomyWebTaggingControl.TermSetId != null && taxonomyWebTaggingControl.TermSetId.Count > 0)
			{
				TermSet termSet = termStore.GetTermSet(taxonomyWebTaggingControl.TermSetId[0]);
				if (termSet != null)
				{
					if (taxonomyWebTaggingControl.AnchorId != Guid.Empty)
					{
						Term term = termSet.GetTerm(taxonomyWebTaggingControl.AnchorId);
						if (term == null)
						{
							taxonomyWebTaggingControl.Enabled = false;
						}
					}
				}
				else
				{
					taxonomyWebTaggingControl.Enabled = false;
				}
			}
			else
			{
				taxonomyWebTaggingControl.Enabled = false;
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			taxonomyWebTaggingControl.Enabled = false;
		}
	}
}
