using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal static class MacroAxlParserHelper
{
	private const int MacroParametersLimit = 255;

	internal static List<Parameter> ParseParameters(XmlReader reader)
	{
		List<Parameter> list = new List<Parameter>();
		reader.ReadStartElement();
		while (reader.NodeType != XmlNodeType.EndElement && reader.Name != "Parameters")
		{
			if (reader.NodeType == XmlNodeType.Element && reader.Name == "Parameter")
			{
				string attribute = reader.GetAttribute("Name");
				string attribute2 = reader.GetAttribute("Value");
				string attribute3 = reader.GetAttribute("Type");
				TypeCode type = TypeCode.String;
				if (attribute3 != null)
				{
					type = (TypeCode)Enum.Parse(typeof(TypeCode), attribute3);
				}
				reader.ReadStartElement();
				if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "Parameter")
				{
					reader.ReadEndElement();
				}
				list.Add(new Parameter(attribute, type, attribute2));
			}
			else
			{
				reader.Read();
			}
		}
		reader.ReadEndElement();
		if (list.Count > 255)
		{
			throw new MacroCompilationException(AccessServerMessageId.MacroCompilationException_MacroParameterLimitExceeded);
		}
		return list;
	}

	internal static List<Parameter> ParseParameters(string parametersXml)
	{
		List<Parameter> list = new List<Parameter>();
		ULS.SendTraceTag(1731228025u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Parsing parameters xml '{0}'.", parametersXml);
		using StringReader input = new StringReader(parametersXml);
		using XmlReader reader = XmlReader.Create(input);
		return ParseParameters(reader);
	}

	internal static string GetParametersAsXml(IEnumerable<Parameter> parameters)
	{
		XElement xElement = new XElement("Parameters");
		foreach (Parameter parameter in parameters)
		{
			XElement xElement2 = new XElement("Parameter");
			if (parameter.DefaultValue != null)
			{
				xElement2.Add(new XAttribute("Value", parameter.DefaultValue));
			}
			xElement2.Add(new XAttribute("Type", parameter.Type.ToString()));
			xElement2.Add(new XAttribute("Name", parameter.Name));
			xElement.AddFirst(xElement2);
		}
		string text = xElement.ToString();
		ULS.SendTraceTag(1731228026u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Retrieved parameters xml as: '{0}'.", text);
		return text;
	}
}
