using System.Workflow.ComponentModel;
using System.Xml;
using Microsoft.Office.Access.Server.Macro.Runtime;

namespace Microsoft.Office.Access.Server.Macro.Compiler;

internal class CreateRecordFragmentCompiler : AxlFragmentCompiler
{
	public override Activity CompileXmlChunk(AxlMacroCompilationContext context, XmlReader axlReader)
	{
		InsertRecordActivity insertRecordActivity = AxlFragmentCompiler.CreateSequenceActivity<InsertRecordActivity>(context);
		XmlReader xmlReader = null;
		try
		{
			string alias = null;
			string listName = null;
			xmlReader = axlReader.ReadSubtree();
			xmlReader.ReadStartElement();
			if (xmlReader.Name == "Data")
			{
				alias = xmlReader.GetAttribute("Alias");
				xmlReader.ReadStartElement();
				xmlReader.Read();
				listName = xmlReader.Value;
				xmlReader.Read();
				xmlReader.ReadEndElement();
				xmlReader.Read();
			}
			string name = xmlReader.Name;
			insertRecordActivity.ListName = listName;
			insertRecordActivity.Alias = alias;
			Activity item = AxlFragmentCompiler.GetFragmentCompiler(name).CompileXmlChunk(context, xmlReader);
			insertRecordActivity.Activities.Add(item);
			xmlReader.Read();
		}
		finally
		{
			xmlReader?.Close();
		}
		axlReader.ReadEndElement();
		return insertRecordActivity;
	}
}
