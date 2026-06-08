using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class FormObjectHandler : SystemTableHandler
{
	public FormObjectHandler(SPWeb web, CompilerManager manager)
		: base(web, manager)
	{
	}

	public override UniqueList<Dependency> GetSupportingObjects(MSysAsoItem item)
	{
		UniqueList<Dependency> uniqueList = new UniqueList<Dependency>();
		using XmlReader xmlReader = Axl.CreateAxlReader(item.ServerObject, validate: true);
		while (xmlReader.Read())
		{
			if (xmlReader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			if (xmlReader.LocalName == "UserInterfaceMacros" && xmlReader.NamespaceURI == "http://schemas.microsoft.com/office/accessservices/2009/11/application")
			{
				string markup = xmlReader.ReadOuterXml();
				using (XmlReader reader = Axl.CreateAxlReader(markup, validate: true))
				{
					MacroObjectHandler.AddSupportingMacros(item.Name, isUIMacro: true, reader, uniqueList);
				}
				using XmlReader xmlReader2 = Axl.CreateAxlReader(markup, validate: true);
				while (xmlReader2.ReadToFollowing("MacroReference", "http://schemas.microsoft.com/office/accessservices/2009/11/application"))
				{
					string macroName = xmlReader2.ReadString().Trim();
					MacroObjectHandler.AddSupportingMacro(item.Name, macroName, uniqueList);
				}
			}
			if (xmlReader.LocalName == "Data" && xmlReader.NamespaceURI == "http://schemas.microsoft.com/office/accessservices/2009/11/application")
			{
				while (xmlReader.Read() && xmlReader.Depth > 1)
				{
					string text = null;
					if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "RecordSource")
					{
						text = xmlReader.ReadString().Trim();
					}
					else if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "Reference")
					{
						text = xmlReader.GetAttribute("Source");
					}
					if (!string.IsNullOrEmpty(text))
					{
						Dependency dependency = new Dependency(text, AccessServerObjectType.Query);
						if (!uniqueList.Contains(dependency))
						{
							uniqueList.Add(dependency);
						}
					}
				}
			}
			if (!(xmlReader.LocalName == "ComboBox") && !(xmlReader.LocalName == "ListBox"))
			{
				continue;
			}
			string attribute = xmlReader.GetAttribute("RowSourceType");
			if (!string.IsNullOrEmpty(attribute) && !attribute.Equals("Table/Query", StringComparison.Ordinal))
			{
				continue;
			}
			int depth = xmlReader.Depth;
			while (xmlReader.Read() && xmlReader.Depth >= depth)
			{
				if (xmlReader.NodeType != XmlNodeType.Element || (!(xmlReader.LocalName == "ComboBox.RowSource") && !(xmlReader.LocalName == "ListBox.RowSource")))
				{
					continue;
				}
				xmlReader.Read();
				if (xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == "Query")
				{
					string markup2 = xmlReader.ReadOuterXml();
					using (XmlReader xmlReader3 = Axl.CreateAxlReader(markup2, validate: false))
					{
						UniqueList<Dependency> uniqueList2 = QueryManager.GenerateQueryAxlDependencies(xmlReader3);
						foreach (Dependency item2 in uniqueList2)
						{
							if (!uniqueList.Contains(item2))
							{
								uniqueList.Add(item2);
							}
						}
					}
					break;
				}
				string value = xmlReader.Value;
				if (!string.IsNullOrEmpty(value))
				{
					Dependency dependency2 = new Dependency(value, AccessServerObjectType.Query);
					if (!uniqueList.Contains(dependency2))
					{
						uniqueList.Add(dependency2);
					}
				}
				break;
			}
		}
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
			DeleteForm(folder, name);
		}
	}

	public override void CompileItem(MSysAsoItem item)
	{
		string name = item.Name;
		if (name == null)
		{
			return;
		}
		try
		{
			string serverObject = item.ServerObject;
			if (!string.IsNullOrEmpty(serverObject))
			{
				SPFolder folder = GetFolder();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(Axl.CreateAxlReader(serverObject, validate: true));
				using (FormPageWriter formPageWriter = new FormPageWriter(base.Web, xmlDocument, item, folder.ParentFolder))
				{
					formPageWriter.GenerateQueries(this);
					SystemTableHandler.SaveFile(folder, name + ".aspx", ConvertFormToDfwp(formPageWriter));
					SystemTableHandler.SaveFile(folder, name + ".js", GenerateFormCode(formPageWriter));
					formPageWriter.WriteCss();
					formPageWriter.Flush();
					item.ServerObjectProperties = formPageWriter.ToString();
				}
				base.Manager.RecompileCss = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1701276209u, ULSCat.msoulscat_ACCSRV14_UI, ULSTraceLevel.Verbose, "FormObjectHandler.CompileItem: Form '{0}' failed to compile. We need to create an error page. {1}", name, ex);
			SPFolder folder2 = GetFolder();
			UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
			string compilationFailureHtml = FormPageWriter.GetCompilationFailureHtml(base.Web.Language, StringManager.StringId.FormCompilationFailure);
			SystemTableHandler.SaveFile(folder2, name + ".aspx", uTF8Encoding.GetBytes(uTF8Encoding.GetString(uTF8Encoding.GetPreamble()) + compilationFailureHtml));
			throw;
		}
	}

	internal static void GetObjectNameAndType(ref string objectName, ref AccessServerObjectType type)
	{
		if (objectName.StartsWith("Form.", StringComparison.OrdinalIgnoreCase))
		{
			objectName = objectName.Substring("Form.".Length);
			type = AccessServerObjectType.Form;
		}
		else if (objectName.StartsWith("Report.", StringComparison.OrdinalIgnoreCase))
		{
			objectName = objectName.Substring("Report.".Length);
			type = AccessServerObjectType.Report;
		}
	}

	internal static string GetGeneratedQueryName(string formName, int queryCount, bool isComboBox)
	{
		string text = (isComboBox ? "_sq_c" : "_sq_f") + formName + '_' + queryCount.ToString(CultureInfo.InvariantCulture);
		if (!QueryUtilities.ValidObjectName(text))
		{
			throw new ArgumentException("Form name too long.", "formName");
		}
		return text;
	}

	internal string GenerateSystemQuery(string selectCommand, string formName, ICollection<string> boundFields, ref int queryCount, bool isComboBox)
	{
		string generatedQueryName = GetGeneratedQueryName(formName, ++queryCount, isComboBox);
		string text = null;
		if (!QueryUtilities.ValidObjectName(selectCommand))
		{
			text = GetGeneratedQueryName(formName, ++queryCount, isComboBox);
			DeleteQueryObject(text);
			AddQueryObject(text, selectCommand);
			selectCommand = text;
		}
		try
		{
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				SystemTableHandler.BuildShimQuery(stringWriter, selectCommand, boundFields);
				stringWriter.Flush();
				stringWriter.Close();
				selectCommand = stringWriter.ToString();
			}
			DeleteQueryObject(generatedQueryName);
			AddQueryObject(generatedQueryName, selectCommand);
			return generatedQueryName;
		}
		catch
		{
			if (text != null)
			{
				DeleteQueryObject(text);
			}
			throw;
		}
	}

	protected override SPFolder GetFolder()
	{
		return base.GetFolder().SubFolders["Forms"];
	}

	private static byte[] ConvertFormToDfwp(FormPageWriter writer)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		writer.WriteAspx();
		writer.Flush();
		return uTF8Encoding.GetBytes(uTF8Encoding.GetString(uTF8Encoding.GetPreamble()) + writer.ToString());
	}

	private static byte[] GenerateFormCode(FormPageWriter writer)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		writer.WriteJscript();
		writer.Flush();
		return uTF8Encoding.GetBytes(uTF8Encoding.GetString(uTF8Encoding.GetPreamble()) + writer.ToString());
	}

	private void DeleteForm(SPFolder folder, string formName)
	{
		DeleteFile(folder, formName + ".aspx");
		DeleteFile(folder, formName + ".js");
		DeleteSystemQueries(formName, AccessServerObjectType.Form);
	}
}
