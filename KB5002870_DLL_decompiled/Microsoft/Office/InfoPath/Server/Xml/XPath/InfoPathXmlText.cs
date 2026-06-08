using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.Xml.XPath;

internal sealed class InfoPathXmlText : XmlText
{
	private static string FakeBase64Value = "BASE64DAT14+";

	private bool _hasRealData = true;

	internal bool HasRealData
	{
		get
		{
			return _hasRealData;
		}
		set
		{
			_hasRealData = value;
		}
	}

	public override string Value
	{
		get
		{
			if (HasRealData)
			{
				return base.Value;
			}
			if (((InfoPathXmlDocument)OwnerDocument).AllowedReturnFakeBase64Data)
			{
				return FakeBase64Value;
			}
			return ((InfoPathXmlDocument)OwnerDocument).GetAttachmentData(ParentNode);
		}
		set
		{
			HasRealData = true;
			base.Value = value;
		}
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		get
		{
			if (((InfoPathXmlDocument)OwnerDocument).HideSchemaInfo)
			{
				return null;
			}
			return base.SchemaInfo;
		}
	}

	internal InfoPathXmlText(string strData, InfoPathXmlDocument doc)
		: base(strData, doc)
	{
	}

	public override XmlNode CloneNode(bool deep)
	{
		return base.CloneNode(deep);
	}

	public override XmlText SplitText(int offset)
	{
		if (!HasRealData)
		{
			string value = Value;
			Value = value;
		}
		return base.SplitText(offset);
	}

	public override void WriteContentTo(XmlWriter w)
	{
		base.WriteContentTo(w);
	}

	public override void WriteTo(XmlWriter w)
	{
		if (HasRealData)
		{
			base.WriteTo(w);
		}
		else
		{
			w.WriteString(Value);
		}
	}
}
