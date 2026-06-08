using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonNewRecord : Button
{
	internal ButtonNewRecord(EnhancedBinaryReader reader)
		: base(reader)
	{
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonNewRecord;
	}

	internal ButtonNewRecord(string id)
		: base(id)
	{
	}

	internal override void Click(Document document, XPathNavigator container)
	{
		ReloadSeedData(document);
	}

	private static void ReloadSeedData(Document document)
	{
		List<XPathNavigator> list = new List<XPathNavigator>();
		SafeXmlDocument safeXmlDocument;
		using (Stream inStream = document.Solution.Files.TemplateFile.ReadFile())
		{
			safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, document);
			safeXmlDocument.SafeLoad(inStream);
		}
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator();
		IEnumerator enumerator = xPathNavigator.SelectChildren(XPathNodeType.Element).GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				XPathNavigator other = (XPathNavigator)enumerator.Current;
				xPathNavigator.MoveTo(other);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		XPathNavigator xPathNavigator2 = document.MainXml.CreateNavigator();
		IEnumerator enumerator2 = xPathNavigator2.SelectChildren(XPathNodeType.Element).GetEnumerator();
		try
		{
			if (enumerator2.MoveNext())
			{
				XPathNavigator other2 = (XPathNavigator)enumerator2.Current;
				xPathNavigator2.MoveTo(other2);
			}
		}
		finally
		{
			IDisposable disposable2 = enumerator2 as IDisposable;
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
		}
		XPathNavigator xPathNavigator3 = xPathNavigator2.CreateNavigator();
		foreach (KeyValuePair<string, SignedDataDefinition> signatureDefinition in document.Solution.SignatureDefinitions)
		{
			SignedDataDefinition value = signatureDefinition.Value;
			XPathNavigator xPathNavigator4 = xPathNavigator3.SelectSingleNode(value.SignatureLocation);
			if (xPathNavigator4 != null)
			{
				list.Add(xPathNavigator4);
			}
		}
		XPathNavigator xPathNavigator5 = xPathNavigator3.Clone();
		if (!xPathNavigator5.MoveToFirstChild())
		{
			return;
		}
		XPathNavigator xPathNavigator6 = null;
		bool flag = false;
		bool flag2 = document.Solution.DataAdapters.MainSubmitAdapter != null && document.Solution.DataAdapters.MainSubmitAdapter.GetType().Equals(typeof(DataAdapterBdcSubmit));
		document.RulesDBMode = true;
		do
		{
			xPathNavigator6 = xPathNavigator5.Clone();
			flag = xPathNavigator6.MoveToNext();
			if (XPathNodeType.Element == xPathNavigator5.NodeType)
			{
				string localName = xPathNavigator5.LocalName;
				if (flag2 || !localName.Equals("queryFields"))
				{
					bool flag3 = false;
					foreach (XPathNavigator item in list)
					{
						if (item.IsSamePosition(xPathNavigator5) || xPathNavigator5.IsDescendant(item))
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						XPathNavigator xPathNavigator7 = xPathNavigator.SelectSingleNode("*[local-name(.)='" + localName + "']");
						xPathNavigator3.MoveTo(xPathNavigator5);
						if (xPathNavigator7 == null)
						{
							xPathNavigator3.DeleteSelf();
						}
						else
						{
							xPathNavigator3.ReplaceSelf(xPathNavigator7);
						}
					}
				}
			}
			xPathNavigator5 = xPathNavigator6;
		}
		while (flag);
		document.RulesDBMode = false;
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonNewRecord;
		return true;
	}
}
