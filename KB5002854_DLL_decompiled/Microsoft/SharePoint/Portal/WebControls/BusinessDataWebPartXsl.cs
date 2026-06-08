using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BusinessDataWebPartXsl
{
	private BusinessDataWebPartXsl()
	{
	}

	public static string GetListXsl(string oldXsl, View oldView, View newView, IView bdcView)
	{
		if (string.IsNullOrEmpty(oldXsl))
		{
			return CreateNewListXsl(newView, bdcView, isDetail: false);
		}
		return CreateListXsl(oldXsl, oldView, newView, bdcView, isDetail: false);
	}

	public static string GetDetailsXsl(string oldXsl, BusinessDataDetailsWebPart detailsWebPart, IList<string> oldFieldList)
	{
		string result = null;
		try
		{
			IView bdcView = detailsWebPart.GetBdcView();
			View newView = CreateDetailsView(detailsWebPart);
			if (oldXsl == null)
			{
				result = CreateNewListXsl(newView, bdcView, isDetail: true);
			}
			else if (oldFieldList != null)
			{
				View oldView = CreateDetailsViewFromFields(detailsWebPart, oldFieldList);
				result = CreateListXsl(oldXsl, oldView, newView, bdcView, isDetail: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913388853u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPartXsl::GetDetailsXsl " + ex.ToString());
			result = null;
		}
		return result;
	}

	protected static string CreateListXsl(string oldXsl, View oldView, View newView, IView bdcView, bool isDetail)
	{
		if (string.IsNullOrEmpty(oldXsl) || oldView == null)
		{
			return CreateNewListXsl(newView, bdcView, isDetail);
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(oldXsl)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			DDWManager dDWManager = ((!isDetail) ? new DDWBusinessManager(xmlDocument, oldView, bdcView) : new DDWManager(xmlDocument, oldView, bdcView));
			if (dDWManager.IsViewMatchXsl())
			{
				return MergeXsl(CreateNewListXsl(newView, bdcView, isDetail), newView, bdcView, dDWManager);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913388850u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPartXsl::CreateListXsl " + ex.ToString());
		}
		return CreateNewListXsl(newView, bdcView, isDetail);
	}

	protected static string CreateNewListXsl(View newView, IView bdcView, bool isDetail)
	{
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts", SPContext.Current.Site.CompatibilityLevel);
		string url = Path.Combine(versionedGenericSetupPath, "dscviewgen.xsl");
		string inputUri = Path.Combine(versionedGenericSetupPath, "dscviewstyles.xml");
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(url))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XSLViewGen xSLViewGen = new XSLViewGen(xmlDocument, newView, bdcView);
			if (!xSLViewGen.SetXSLFromView(isDetail))
			{
				return null;
			}
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(xmlDocument, XsltSettings.Default, null);
			MemoryStream memoryStream = new MemoryStream();
			xslCompiledTransform.Transform(inputUri, new XsltArgumentList(), memoryStream);
			StreamReader streamReader = new StreamReader(memoryStream, detectEncodingFromByteOrderMarks: true);
			XmlDocument xmlDocument2 = new XmlDocument();
			memoryStream.Position = 0L;
			using XmlTextReader xmlTextReader2 = new XmlTextReader(streamReader);
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument2.Load(xmlTextReader2);
			SetLocalizedTextParameters(xmlDocument2);
			SetLocalizedFieldNames(xmlDocument2, newView, bdcView);
			memoryStream.SetLength(0L);
			xmlDocument2.Save(memoryStream);
			memoryStream.Position = 0L;
			return streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913388852u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPartXsl::CreateNewListXsl " + ex.ToString());
		}
		return null;
	}

	internal static string MergeXsl(string newXslStr, View newView, IView bdcView, DDWManager ddwMgr)
	{
		if (ddwMgr == null)
		{
			throw new ArgumentNullException("ddwMgr");
		}
		if (newXslStr == null)
		{
			throw new ArgumentNullException("newXslStr");
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newXslStr)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			if (ddwMgr.MergeXsl(xmlDocument, newView))
			{
				return xmlDocument.OuterXml;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913388851u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPartXsl::MergeXsl " + ex.ToString());
		}
		return CreateNewListXsl(newView, bdcView, isDetail: false);
	}

	internal static bool UpgradeO12ListXsl(string oldXsl, out string newXsl)
	{
		bool result = false;
		newXsl = null;
		Exception ex = null;
		if (!string.IsNullOrEmpty(oldXsl))
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(oldXsl)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				if (xmlDocument != null && xmlDocument.DocumentElement != null)
				{
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
					xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
					XmlElement xmlElement = (XmlElement)xmlDocument.DocumentElement.SelectSingleNode("xsl:param[@name='jsMenuEntity']", xmlNamespaceManager);
					if (xmlElement != null)
					{
						xmlElement.SetAttribute("name", "jsMenuEntityNamespace");
						XmlElement xmlElement2 = (XmlElement)xmlElement.Clone();
						xmlElement2.SetAttribute("name", "jsMenuEntityName");
						xmlElement.ParentNode.InsertAfter(xmlElement2, xmlElement);
						xmlElement = (XmlElement)xmlDocument.DocumentElement.SelectSingleNode("xsl:template[@name='OpenActionsMenu']/xsl:value-of[@select='$jsMenuEntity']", xmlNamespaceManager);
						if (xmlElement != null)
						{
							xmlElement.SetAttribute("select", "$jsMenuEntityNamespace");
							xmlElement2 = (XmlElement)xmlElement.Clone();
							xmlElement2.SetAttribute("select", "$jsMenuEntityName");
							if (xmlElement.NextSibling != null)
							{
								XmlElement newChild = (XmlElement)xmlElement.NextSibling.Clone();
								newChild = (XmlElement)xmlElement.ParentNode.InsertAfter(newChild, xmlElement);
								newChild.ParentNode.InsertAfter(xmlElement2, newChild);
								result = true;
								newXsl = xmlDocument.OuterXml;
							}
						}
					}
				}
			}
			catch (ArgumentException ex2)
			{
				ex = ex2;
			}
			catch (InvalidOperationException ex3)
			{
				ex = ex3;
			}
			catch (XmlException ex4)
			{
				ex = ex4;
			}
			catch (XPathException ex5)
			{
				ex = ex5;
			}
			if (ex != null)
			{
				ULS.SendTraceTag(1702063409u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception in BusinessDataWebPartXsl::UpgradeO12ListXsl" + ex.ToString());
			}
		}
		return result;
	}

	private static View CreateDetailsView(BusinessDataDetailsWebPart detailsWebPart)
	{
		return CreateDetailsViewFromFields(detailsWebPart, detailsWebPart.Fields);
	}

	private static View CreateDetailsViewFromFields(BusinessDataDetailsWebPart detailsWebPart, IList<string> fieldList)
	{
		View view = new View();
		view.AllowPaging = false;
		for (int i = 0; i < fieldList.Count; i = checked(i + 1))
		{
			view.AddField(fieldList[i]);
		}
		view.DisplayStreamableFields = detailsWebPart.ShouldDisplayStreamData;
		return view;
	}

	private static void SetLocalizedTextParameters(XmlDocument xsl)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xsl.NameTable);
		xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
		SetGlobalParameter(xsl, xmlNamespaceManager, "EditViewText", (LocStringId)6164);
		SetGlobalParameter(xsl, xmlNamespaceManager, "RetrieveDataText", (LocStringId)6130);
		SetGlobalParameter(xsl, xmlNamespaceManager, "ActionsText", (LocStringId)6135);
		SetGlobalParameter(xsl, xmlNamespaceManager, "FilterNameText", (LocStringId)6138);
		SetGlobalParameter(xsl, xmlNamespaceManager, "OperatorText", (LocStringId)6139);
		SetGlobalParameter(xsl, xmlNamespaceManager, "AddText", (LocStringId)6129);
		SetGlobalParameter(xsl, xmlNamespaceManager, "IsRTL", CultureInfo.CurrentCulture.TextInfo.IsRightToLeft ? "true" : "");
		SetGlobalParameter(xsl, xmlNamespaceManager, "CurrentLCID", CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture));
	}

	private static void SetLocalizedFieldNames(XmlDocument xsl, View view, IView bdcView)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xsl.NameTable);
		xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
		Dictionary<string, IField> dictionary = new Dictionary<string, IField>();
		foreach (IField item in (IEnumerable<IField>)bdcView.Fields)
		{
			dictionary[item.Name] = item;
		}
		string text = null;
		IField value = null;
		checked
		{
			int i;
			for (i = 0; i < view.Fields.Count; i++)
			{
				text = view.Fields[i];
				SetGlobalParameter(value: (!dictionary.TryGetValue(text, out value)) ? XmlConvert.EncodeLocalName(text) : BdcUtility.GetLocalizedName(value), xsl: xsl, xmlns: xmlNamespaceManager, name: "ColName_" + i.ToString(CultureInfo.CurrentCulture));
			}
			if (!view.DisplayStreamableFields)
			{
				return;
			}
			foreach (IMethodInstance value2 in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)bdcView.Entity).GetMethodInstances((MethodInstanceType)16)).Values)
			{
				text = ((IMetadataStruct)value2).Name;
				if (((IMetadataObject)value2).ContainsLocalizedDisplayName())
				{
					text = ((IMetadataObject)value2).GetLocalizedDisplayName();
				}
				SetGlobalParameter(xsl, xmlNamespaceManager, "ColName_" + i.ToString(CultureInfo.CurrentCulture), text);
				i++;
			}
		}
	}

	private static void SetGlobalParameter(XmlDocument xsl, XmlNamespaceManager xmlns, string name, LocStringId valueId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SetGlobalParameter(xsl, xmlns, name, StringResourceManager.GetString(valueId));
	}

	private static void SetGlobalParameter(XmlDocument xsl, XmlNamespaceManager xmlns, string name, string value)
	{
		XmlNode xmlNode = xsl.DocumentElement.SelectSingleNode("xsl:param[@name='" + name + "']", xmlns);
		while (xmlNode.HasChildNodes)
		{
			xmlNode.RemoveChild(xmlNode.FirstChild);
		}
		xmlNode.AppendChild(xsl.CreateTextNode(value));
	}
}
