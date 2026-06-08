using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Publishing.Internal;

internal class RcaContentTypeConvertersEnableState
{
	internal const string RcaContentTypeConverterEnableNamespaceUri = "http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers";

	internal const string TransformerDisabledNodeName = "ExcludedTransformers";

	internal const string TransformerGuidNodeName = "Transformer";

	internal const string TransformerGuidAttributeName = "Guid";

	private Dictionary<Guid, bool> disabledTransformers = new Dictionary<Guid, bool>();

	private SPContentType currentContentType;

	public RcaContentTypeConvertersEnableState(SPContentType ct)
	{
		string text = null;
		currentContentType = ct;
		text = ct.XmlDocuments["http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers"];
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text))
		{
			DtdProcessing = DtdProcessing.Prohibit
		};
		if (!xmlTextReader.Read() || string.Compare(xmlTextReader.LocalName, "ExcludedTransformers", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return;
		}
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.LocalName == "Transformer")
			{
				string attribute = xmlTextReader.GetAttribute("Guid");
				try
				{
					Guid key = new Guid(attribute);
					disabledTransformers.Add(key, value: true);
				}
				catch (FormatException)
				{
				}
			}
		}
	}

	public bool IsTransformerEnabled(Guid transformerId)
	{
		if (disabledTransformers.ContainsKey(transformerId))
		{
			return !disabledTransformers[transformerId];
		}
		return true;
	}

	public void EnableTransformer(Guid transformerId)
	{
		disabledTransformers[transformerId] = false;
	}

	public void DisableTransformer(Guid transformerId)
	{
		disabledTransformers[transformerId] = true;
	}

	public void Update()
	{
		int num = 0;
		string text = null;
		if (disabledTransformers.Count != 0)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("ExcludedTransformers");
			xmlTextWriter.WriteAttributeString("xmlns", null, null, "http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers");
			Dictionary<Guid, bool>.Enumerator enumerator = disabledTransformers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Value)
				{
					xmlTextWriter.WriteStartElement("Transformer");
					xmlTextWriter.WriteAttributeString("Guid", enumerator.Current.Key.ToString());
					xmlTextWriter.WriteEndElement();
					num = checked(num + 1);
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Flush();
			text = stringWriter.ToString();
		}
		currentContentType.XmlDocuments.Delete("http://schemas.microsoft.com/sharepoint/v3/contenttype/transformers");
		if (num != 0 && !string.IsNullOrEmpty(text))
		{
			StringReader input = new StringReader(text);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			currentContentType.XmlDocuments.Add(xmlDocument);
		}
		currentContentType.Update();
	}
}
