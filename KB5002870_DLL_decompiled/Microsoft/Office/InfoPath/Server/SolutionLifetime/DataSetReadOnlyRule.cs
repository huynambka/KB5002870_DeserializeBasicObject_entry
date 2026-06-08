using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataSetReadOnlyRule : DataSetRule
{
	internal DataSetReadOnlyRule(XmlSchemaElement schemaElement, Solution solution, XmlNamespaceManager namespaceManager)
		: base(schemaElement, solution, namespaceManager)
	{
	}

	internal DataSetReadOnlyRule(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	internal new void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		base.Deserialize(reader, solution);
		RegisterChangeHandler(solution);
	}

	internal void ChangingEventHandler(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 4 && (!(xmlEventArgs is IXmlEventArgsInternal xmlEventArgsInternal) || !xmlEventArgsInternal.Document.IsFieldReadOnlyExclusion(XPathNavigatorHost.UnWrap(xmlEventArgs.Site))))
		{
			ThrowReadOnlyException();
		}
	}

	internal void RegisterChangeHandler(Solution solution)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		solution.DataObjects[string.Empty].InternalXmlEventsManagerBefore[_nodeXPath.Token].ChangingInternal += new XmlChangedEventHandler(ChangingEventHandler);
	}

	internal static void ThrowReadOnlyException()
	{
		string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetReadOnlyError);
		throw new CustomValidationException(message);
	}
}
