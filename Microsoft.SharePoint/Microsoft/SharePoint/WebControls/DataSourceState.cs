using System;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0B RID: 11531
	internal class DataSourceState
	{
		// Token: 0x0601BE33 RID: 114227 RVA: 0x00979D24 File Offset: 0x00977F24
		public DataSourceState(IDataSourceConsumer dataSource, ManualResetEvent manualEvent, int index, XPathNavigator[] aggregateNavigator)
		{
			this._dataSource = dataSource;
			this._manualEvent = manualEvent;
			this._index = index;
			this._aggregateNavigators = aggregateNavigator;
		}

		// Token: 0x0601BE34 RID: 114228 RVA: 0x00979D49 File Offset: 0x00977F49
		public DataSourceState(IDataSourceConsumer dataSource, ManualResetEvent manualEvent, int index, ResultContentType eQueryType, XmlDocument[] xmlDocuments)
		{
			this._dataSource = dataSource;
			this._manualEvent = manualEvent;
			this._index = index;
			this._eQueryType = eQueryType;
			this._xmlDocuments = xmlDocuments;
		}

		// Token: 0x04017564 RID: 95588
		public IDataSourceConsumer _dataSource;

		// Token: 0x04017565 RID: 95589
		public ManualResetEvent _manualEvent;

		// Token: 0x04017566 RID: 95590
		public int _index;

		// Token: 0x04017567 RID: 95591
		public XPathNavigator[] _aggregateNavigators;

		// Token: 0x04017568 RID: 95592
		public XmlDocument[] _xmlDocuments;

		// Token: 0x04017569 RID: 95593
		public ResultContentType _eQueryType;
	}
}
