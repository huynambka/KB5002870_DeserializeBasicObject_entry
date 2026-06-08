using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0A RID: 11530
	internal class SyncMergedDataSource : MergedDataSource
	{
		// Token: 0x0601BE2F RID: 114223 RVA: 0x00979CA3 File Offset: 0x00977EA3
		public SyncMergedDataSource(MergeType mergeType)
		{
			this._mergeType = mergeType;
		}

		// Token: 0x0601BE30 RID: 114224 RVA: 0x00979CB4 File Offset: 0x00977EB4
		public override XPathNavigator GetXPathNavigator()
		{
			if (base.DataSourceCount <= 1)
			{
				IDataSourceConsumer.ThrowGenericException();
			}
			for (int i = 0; i < base.DataSourceCount; i++)
			{
				base.AggregateNavigator.AddNavigator(base.GetDataSource(i).GetXPathNavigator());
			}
			return base.AggregateNavigator;
		}

		// Token: 0x0601BE31 RID: 114225 RVA: 0x00979CFD File Offset: 0x00977EFD
		protected override XmlDocument GetNthXmlDocument(int nIndex, ResultContentType eQueryType)
		{
			return base.GetDataSource(nIndex).GetXMLDom(eQueryType);
		}

		// Token: 0x0601BE32 RID: 114226 RVA: 0x00979D0C File Offset: 0x00977F0C
		public override XmlDocument GetXMLDom(ResultContentType eQueryType)
		{
			if (base.DataSourceCount <= 1)
			{
				throw new Exception();
			}
			return base.MergeXmlDocument(eQueryType);
		}
	}
}
