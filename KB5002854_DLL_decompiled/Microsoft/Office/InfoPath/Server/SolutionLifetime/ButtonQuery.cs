using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonQuery : Button
{
	internal ButtonQuery(EnhancedBinaryReader reader)
		: base(reader)
	{
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonQuery;
	}

	internal ButtonQuery(string id)
		: base(id)
	{
	}

	internal override void Click(Document document, XPathNavigator container)
	{
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter defaultQueryAdapter = document.GetDefaultQueryAdapter();
		if (defaultQueryAdapter != null)
		{
			document.RulesDBMode = true;
			defaultQueryAdapter.Execute();
			document.RulesDBMode = false;
			return;
		}
		DataAdapterException ex = new DataAdapterExceptionNoInfo(DataAdapterExceptionType.Internal, string.Empty, DataAdapterKind.Query, InfoPathResourceManager.Ids.DataAdapterNoMainQueryAdapter);
		throw ex;
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonQuery;
		return true;
	}
}
