using System;
using System.Threading;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0C RID: 11532
	internal class ASyncMergedDataSource : MergedDataSource
	{
		// Token: 0x0601BE35 RID: 114229 RVA: 0x00979D76 File Offset: 0x00977F76
		public ASyncMergedDataSource(MergeType mergeType)
		{
			this._mergeType = mergeType;
		}

		// Token: 0x0601BE36 RID: 114230 RVA: 0x00979D88 File Offset: 0x00977F88
		private static void GetNavigatorData(object state)
		{
			DataSourceState dataSourceState = (DataSourceState)state;
			try
			{
				dataSourceState._aggregateNavigators[dataSourceState._index] = dataSourceState._dataSource.GetXPathNavigator();
			}
			finally
			{
				dataSourceState._manualEvent.Set();
			}
		}

		// Token: 0x1700916A RID: 37226
		// (get) Token: 0x0601BE37 RID: 114231 RVA: 0x00979DD4 File Offset: 0x00977FD4
		protected XmlDocument[] XmlDocuments
		{
			get
			{
				if (this._xmlDocuments == null)
				{
					this._xmlDocuments = new XmlDocument[base.DataSourceCount];
				}
				return this._xmlDocuments;
			}
		}

		// Token: 0x0601BE38 RID: 114232 RVA: 0x00979DF5 File Offset: 0x00977FF5
		protected override XmlDocument GetNthXmlDocument(int nIndex, ResultContentType eQueryType)
		{
			return this.XmlDocuments[nIndex];
		}

		// Token: 0x0601BE39 RID: 114233 RVA: 0x00979E00 File Offset: 0x00978000
		private static void GetXmlData(object state)
		{
			DataSourceState dataSourceState = (DataSourceState)state;
			try
			{
				dataSourceState._xmlDocuments[dataSourceState._index] = dataSourceState._dataSource.GetXMLDom(dataSourceState._eQueryType);
			}
			finally
			{
				dataSourceState._manualEvent.Set();
			}
		}

		// Token: 0x0601BE3A RID: 114234 RVA: 0x00979E54 File Offset: 0x00978054
		public override XPathNavigator GetXPathNavigator()
		{
			if (base.DataSourceCount <= 1)
			{
				IDataSourceConsumer.ThrowGenericException();
			}
			ManualResetEvent[] array = new ManualResetEvent[this._dataSources.Count];
			XPathNavigator[] array2 = new XPathNavigator[base.DataSourceCount];
			for (int i = 0; i < this._dataSources.Count; i++)
			{
				array[i] = new ManualResetEvent(false);
				DataSourceState dataSourceState = new DataSourceState(base.GetDataSource(i), array[i], i, array2);
				SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(ASyncMergedDataSource.GetNavigatorData), dataSourceState);
			}
			WaitHandle.WaitAll(array);
			for (int j = 0; j < this._dataSources.Count; j++)
			{
				base.AggregateNavigator.AddNavigator(array2[j]);
			}
			return base.AggregateNavigator;
		}

		// Token: 0x0601BE3B RID: 114235 RVA: 0x00979F08 File Offset: 0x00978108
		public override XmlDocument GetXMLDom(ResultContentType eQueryType)
		{
			if (base.DataSourceCount <= 1)
			{
				throw new Exception();
			}
			if (eQueryType != ResultContentType.DataOnly)
			{
				ManualResetEvent[] array = new ManualResetEvent[this._dataSources.Count];
				for (int i = 0; i < this._dataSources.Count; i++)
				{
					array[i] = new ManualResetEvent(false);
					DataSourceState dataSourceState = new DataSourceState(base.GetDataSource(i), array[i], i, eQueryType, this.XmlDocuments);
					SPThreadPool.QueueUserWorkItemWithImpersonation(new WaitCallback(ASyncMergedDataSource.GetXmlData), dataSourceState);
				}
				WaitHandle.WaitAll(array);
			}
			return base.MergeXmlDocument(eQueryType);
		}

		// Token: 0x0401756A RID: 95594
		private XmlDocument[] _xmlDocuments;
	}
}
