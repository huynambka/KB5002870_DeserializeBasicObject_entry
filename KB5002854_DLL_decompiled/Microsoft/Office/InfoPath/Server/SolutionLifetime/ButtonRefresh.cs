using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ButtonRefresh : Button
{
	private string _dataObjectName;

	internal string DataObjectName => _dataObjectName;

	internal ButtonRefresh(EnhancedBinaryReader reader)
		: base(reader)
	{
		_dataObjectName = reader.ReadString();
	}

	internal sealed override KnownButtonTypes GetButtonType()
	{
		return KnownButtonTypes.ButtonRefresh;
	}

	internal ButtonRefresh(string id, XslElement element)
		: base(id)
	{
		_dataObjectName = "";
		XslAttribute attribute = element.GetAttribute("auxDom", "http://schemas.microsoft.com/office/infopath/2003");
		if (attribute != null)
		{
			_dataObjectName = attribute.GetValue();
		}
	}

	internal override void Click(Document document, XPathNavigator container)
	{
		if (!string.IsNullOrEmpty(_dataObjectName))
		{
			Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter dataAdapter = null;
			try
			{
				dataAdapter = document.DataObjects[_dataObjectName].QueryAdapter;
			}
			catch (KeyNotFoundException)
			{
			}
			if (dataAdapter != null)
			{
				dataAdapter.Execute();
				return;
			}
			DataAdapterException ex2 = new DataAdapterExceptionNoInfo(DataAdapterExceptionType.Internal, _dataObjectName, DataAdapterKind.Query, InfoPathResourceManager.Ids.DataAdapterQueryAdapterNotDefined, _dataObjectName);
			throw ex2;
		}
		foreach (Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject in document.DataObjects)
		{
			if (!string.IsNullOrEmpty(dataObject.Name))
			{
				dataObject.QueryAdapter?.Execute();
			}
		}
	}

	internal override bool RequiresRoundTrip(Solution solution, out PostbackReason buttonPostbackReason)
	{
		buttonPostbackReason = PostbackReason.ButtonRefresh;
		return true;
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_dataObjectName);
	}
}
