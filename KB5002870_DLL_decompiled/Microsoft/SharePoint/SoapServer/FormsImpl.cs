using System.IO;
using System.Text;
using System.Web.Services;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class FormsImpl : SPBaseImpl, IForms
{
	public FormsImpl(WebService Formservice)
		: base(Formservice)
	{
	}

	private string Type2String(PAGETYPE t)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected I4, but got Unknown
		string text = "Form";
		return (t - 4) switch
		{
			0 => "Display" + text, 
			2 => "Edit" + text, 
			4 => "New" + text, 
			_ => text, 
		};
	}

	public string GetFormCollection(string ListName)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SPList sPList = GetSPList(ListName);
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
		xmlTextWriter.WriteStartElement("Forms");
		foreach (SPForm item in (SPBaseCollection)sPList.Forms)
		{
			SPForm val = item;
			xmlTextWriter.WriteStartElement("Form");
			xmlTextWriter.WriteAttributeString("Url", val.Url);
			xmlTextWriter.WriteAttributeString("Type", Type2String(val.Type));
			xmlTextWriter.WriteEndElement();
		}
		xmlTextWriter.WriteEndElement();
		return stringBuilder.ToString();
	}

	public string GetForm(string ListName, string FormUrl)
	{
		SPList sPList = GetSPList(ListName);
		return GetForm(sPList.Forms[FormUrl]);
	}

	protected string GetForm(SPForm form)
	{
		StringBuilder stringBuilder = new StringBuilder();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
		if (XmlUtil.CopyXmlElement2WriterWithoutEndTag(xmlTextWriter, form.SchemaXml))
		{
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
		}
		return stringBuilder.ToString();
	}
}
