using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;

namespace Microsoft.SharePoint.WebControls;

internal class SyncMergedDataSource : MergedDataSource
{
	public SyncMergedDataSource(MergeType mergeType)
	{
		_mergeType = mergeType;
	}

	public override XPathNavigator GetXPathNavigator()
	{
		if (base.DataSourceCount <= 1)
		{
			IDataSourceConsumer.ThrowGenericException();
		}
		for (int i = 0; i < base.DataSourceCount; i++)
		{
			base.AggregateNavigator.AddNavigator(GetDataSource(i).GetXPathNavigator());
		}
		return base.AggregateNavigator;
	}

	protected override XmlDocument GetNthXmlDocument(int nIndex, ResultContentType eQueryType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetDataSource(nIndex).GetXMLDom(eQueryType);
	}

	public override XmlDocument GetXMLDom(ResultContentType eQueryType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (base.DataSourceCount <= 1)
		{
			throw new Exception();
		}
		return MergeXmlDocument(eQueryType);
	}
}
