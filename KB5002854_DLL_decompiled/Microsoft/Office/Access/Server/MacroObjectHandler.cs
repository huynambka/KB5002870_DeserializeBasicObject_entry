using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Access.Server.Macro.Compiler;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

internal class MacroObjectHandler : SystemTableHandler
{
	public MacroObjectHandler(SPWeb web)
		: base(web, null)
	{
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
		using XmlReader reader = Axl.CreateAxlReader(item.ServerObject, validate: true);
		AddSupportingMacros(item.Name, isUIMacro: true, reader, uniqueList);
		return uniqueList;
	}

	public override void ItemAdding(MSysAsoItem item)
	{
	}

	public override void ItemUpdating(MSysAsoItem oldItem, MSysAsoItem newItem)
	{
	}

	public override void ItemDeleting(MSysAsoItem item)
	{
		string name = item.Name;
		if (name != null)
		{
			SPFolder folder = GetFolder();
			DeleteFile(folder, name + ".js");
		}
	}

	public override void CompileItem(MSysAsoItem item)
	{
		List<string> list = new List<string>();
		using UIMacroSerializer uIMacroSerializer = new UIMacroSerializer(base.Web, base.Web.Locale.LCID, list);
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		string functionName = UIMacroSerializer.GenerateMacroFunctionName(item.Name, item.ID);
		string text = uIMacroSerializer.SerializeStandaloneMacro(item.Name, item.ServerObject, functionName);
		text += string.Format(CultureInfo.InvariantCulture, "Access.ScriptLoader.get_instance().registerScriptLoaded('{0}');", new object[1] { SPHttpUtility.UrlPathEncode("/" + "AccessServices" + "/" + "Macros" + "/" + item.Name + ".js", false, true) });
		SystemTableHandler.SaveFile(GetFolder(), item.Name + ".js", uTF8Encoding.GetBytes(text));
		if (list.Count > 0)
		{
			SerializeReferences(item, list);
		}
	}

	internal static void AddSupportingMacros(string itemName, bool isUIMacro, XmlReader reader, UniqueList<Dependency> supportingObjects)
	{
		while (reader.ReadToFollowing("Action", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
		{
			string attribute = reader.GetAttribute("Name");
			if (!attribute.Equals(isUIMacro ? "RunMacro" : "RunDataMacro") || !reader.ReadToFollowing("Argument", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
			{
				continue;
			}
			string attribute2 = reader.GetAttribute("Name");
			if (attribute2.Equals("MacroName"))
			{
				reader.Read();
				if (reader.NodeType == XmlNodeType.Text)
				{
					string macroName = reader.Value.Trim();
					AddSupportingMacro(itemName, macroName, isUIMacro, supportingObjects);
				}
			}
		}
	}

	internal static void AddSupportingMacro(string itemName, string macroName, UniqueList<Dependency> supportingObjects)
	{
		AddSupportingMacro(itemName, macroName, isUIMacro: true, supportingObjects);
	}

	internal static void AddSupportingMacro(string itemName, string macroName, bool isUIMacro, UniqueList<Dependency> supportingObjects)
	{
		if (!string.IsNullOrEmpty(macroName) && macroName[0] != '=')
		{
			if (!StringUtilities.ParseObjectAndProperty(macroName, out var objectName, out var _))
			{
				objectName = macroName;
			}
			if (!objectName.Equals(itemName))
			{
				Dependency dependency = new Dependency(objectName, isUIMacro ? AccessServerObjectType.Macro : AccessServerObjectType.Entity);
				if (!supportingObjects.Contains(dependency))
				{
					supportingObjects.Add(dependency);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(1701541174u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "MacroObjectHandler.AddSupportingMacro: Not adding supporting macro because name was empty or an expression: '{0}'.", (macroName == null) ? "null" : macroName);
		}
	}

	internal static void SerializeReferences(MSysAsoItem item, List<string> references)
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
		xmlSerializer.Serialize(stringWriter, references);
		item.ServerObjectProperties = stringWriter.ToString();
	}

	internal static List<string> DeserializeReferences(MSysAsoItem item)
	{
		if (!string.IsNullOrEmpty(item.ServerObjectProperties))
		{
			using (StringReader input = new StringReader(item.ServerObjectProperties))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<string>));
				XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
				{
					XmlResolver = null
				});
				return (List<string>)xmlSerializer.Deserialize(xmlReader);
			}
		}
		return null;
	}

	protected override SPFolder GetFolder()
	{
		return base.GetFolder().SubFolders["Macros"];
	}
}
