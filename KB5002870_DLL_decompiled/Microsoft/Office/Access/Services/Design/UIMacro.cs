using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.UIMacros;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

public class UIMacro : AccessStorageObject
{
	protected override string Folder
	{
		get
		{
			if (!base.IsEmbedded)
			{
				return "Macros";
			}
			return "Forms";
		}
	}

	protected override string FileExtension => ".js";

	internal override string ContentType => "application/x-javascript";

	internal override byte[] Contents
	{
		get
		{
			if (base.ProcessedContents == null && base.ProcessedDefinition != null)
			{
				string text = string.Empty;
				if (base.IsEmbedded)
				{
					XmlNodeList childNodes = base.DefinitionNode.ChildNodes;
					for (int i = 0; i < childNodes.Count; i++)
					{
						XmlNode xmlNode = childNodes[i];
						if (xmlNode.Name != "UserInterfaceMacro")
						{
							throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidAxl, "");
						}
						ExtractControlAndEvent(xmlNode, out var controlName, out var eventName);
						string functionName = UIMacroSerializer.GenerateEmbeddedMacroFunctionName(base.Name, controlName, eventName);
						if (i == 0)
						{
							text += SharedHelper.GetNamespaceInitStringFromFunctionName(functionName);
						}
						text = text + SerializeUIMacro(xmlNode.OuterXml, functionName) + "\n";
					}
				}
				else
				{
					string functionName2 = UIMacroSerializer.GenerateNamedMacroFunctionName(base.Name, base.ID);
					text = SerializeUIMacro(base.ProcessedDefinition, functionName2);
				}
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				base.ProcessedContents = uTF8Encoding.GetBytes(text);
			}
			return base.ProcessedContents;
		}
		set
		{
			base.ProcessedContents = value;
		}
	}

	public UIMacro()
		: base(InternalType.UIMacro)
	{
	}

	internal void UpdateObjectDefinition(ApplicationCommandScope commandScope, SqlTransaction transaction, string newDefinition)
	{
		ULS.SendTraceTag(2482381u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Updating storage object {0} of type {1}.", base.Name, base.ObjectType);
		Definition = newDefinition;
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.Transaction = transaction;
			secureSqlCommand.Parameters.Clear();
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageUpdate");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			InitializeStorageUpdateParameters(secureSqlCommand);
			secureSqlCommand.ExecuteNonQueryLogged(commandScope);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2482382u, ULSCat.msoulscat_ACCSRV_Design, ex);
			throw;
		}
	}

	protected string SerializeUIMacro(string macroAxl, string functionName)
	{
		Application application = ContextScope.Current.Application;
		using UIMacroSerializer uIMacroSerializer = new UIMacroSerializer(application);
		string text = uIMacroSerializer.SerializeMacro(base.Name, macroAxl, functionName, !base.IsEmbedded);
		return text + string.Format(CultureInfo.InvariantCulture, "Access.ScriptLoader.get_instance().registerUIMacroScriptLoaded('{0}');", new object[1] { StringUtilities.EncodeForHttpHeader(base.Name, encodeUnicode: true) });
	}

	private void ExtractControlAndEvent(XmlNode macroNode, out string controlName, out string eventName)
	{
		if (macroNode.Attributes["For"] == null)
		{
			controlName = base.Name;
		}
		else
		{
			controlName = macroNode.Attributes["For"].Value;
		}
		XmlAttribute xmlAttribute = macroNode.Attributes["Event"];
		if (xmlAttribute == null)
		{
			throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidEventName, "");
		}
		eventName = xmlAttribute.Value;
		if (string.IsNullOrEmpty(eventName))
		{
			ULS.SendTraceTag(299280u, ULSCat.msoulscat_ACCSRV_UI, ULSTraceLevel.Unexpected, "Macro element found with invalid Event attribute.");
			throw new MacroException(AccessServerMessageId.MacroCompilationException_InvalidEventName, eventName);
		}
	}
}
