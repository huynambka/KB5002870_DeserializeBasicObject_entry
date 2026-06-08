using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

public class EmbeddedExpression : AccessStorageObject
{
	protected override string Folder => "Forms";

	protected override string FileExtension => ".html";

	internal override string ContentType => "application/x-javascript";

	internal override byte[] Contents
	{
		get
		{
			if (base.ProcessedContents == null && base.ProcessedDefinition != null)
			{
				string text = "";
				XmlNodeList childNodes = base.DefinitionNode.ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					XmlNode xmlNode = childNodes[i];
					if (xmlNode.Name != "Expression")
					{
						throw new AccessArgumentException(xmlNode.Name);
					}
					string originalExpression = null;
					XElement xElement = XElement.Parse(xmlNode.OuterXml);
					string embeddedExpressionFunctionName = SharedHelper.GetEmbeddedExpressionFunctionName(base.Name, ExpressionAxlReader.GetName(xElement));
					if (i == 0)
					{
						text += SharedHelper.GetNamespaceInitStringFromFunctionName(embeddedExpressionFunctionName);
					}
					text = text + ExpressionSerializer.SerializeExpression(xElement, embeddedExpressionFunctionName, out originalExpression) + "\n";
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

	public EmbeddedExpression()
		: base(InternalType.EmbeddedExpression)
	{
	}

	internal void UpdateObjectDefinition(ApplicationCommandScope commandScope, SqlTransaction transaction, string newDefinition)
	{
		ULS.SendTraceTag(2487565u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Updating storage object {0} of type {1}.", base.Name, base.ObjectType);
		Definition = newDefinition;
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.Transaction = transaction;
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageUpdate");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			InitializeStorageUpdateParameters(secureSqlCommand);
			secureSqlCommand.ExecuteNonQueryLogged(commandScope);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2487566u, ULSCat.msoulscat_ACCSRV_Design, ex);
			throw;
		}
	}
}
