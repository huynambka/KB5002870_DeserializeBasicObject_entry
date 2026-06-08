using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200377C RID: 14204
	internal sealed class ODataFeedReader : IDynamicTypeEnumerator, IEnumerator<DynamicType>, IDisposable, IEnumerator
	{
		// Token: 0x06020E80 RID: 134784 RVA: 0x00B654DC File Offset: 0x00B636DC
		public ODataFeedReader(IParameter returnParam, IConnectionManager manager, ODataConnection connection, IBCSODataResponse odataResponseMsg, string mimeType, IDictionary<string, string> headers, bool connectionExplicitlyManaged)
		{
			this.parameterWithDirectionReturn = returnParam;
			this.odataConnection = connection;
			this.connectionManager = manager;
			this.mimeType = mimeType;
			this.requestHeaders = headers;
			this.explicitlyManaged = connectionExplicitlyManaged;
			this.ReadODataResponse(odataResponseMsg);
		}

		// Token: 0x06020E81 RID: 134785 RVA: 0x00B65538 File Offset: 0x00B63738
		public bool MoveNext()
		{
			this.currentIndex++;
			if (this.currentIndex >= this.currentEntityCount)
			{
				if (this.nextPageLink != null)
				{
					this.FetchNextPage();
					if (this.currentEntityCount > 0)
					{
						this.currentIndex = 0;
						this.current = this.odataEntries[this.currentIndex];
						return true;
					}
				}
				this.current = null;
				return false;
			}
			this.current = this.odataEntries[this.currentIndex];
			return true;
		}

		// Token: 0x1700A762 RID: 42850
		// (get) Token: 0x06020E82 RID: 134786 RVA: 0x00B655BF File Offset: 0x00B637BF
		object IEnumerator.Current
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x1700A763 RID: 42851
		// (get) Token: 0x06020E83 RID: 134787 RVA: 0x00B655C7 File Offset: 0x00B637C7
		public DynamicType Current
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x06020E84 RID: 134788 RVA: 0x00B655CF File Offset: 0x00B637CF
		public void Reset()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06020E85 RID: 134789 RVA: 0x00B655D6 File Offset: 0x00B637D6
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06020E86 RID: 134790 RVA: 0x00B655E8 File Offset: 0x00B637E8
		~ODataFeedReader()
		{
			this.Dispose(false);
		}

		// Token: 0x06020E87 RID: 134791 RVA: 0x00B65618 File Offset: 0x00B63818
		private void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (disposing && !this.explicitlyManaged)
				{
					this.connectionManager.CloseConnection(this.odataConnection);
				}
				this.disposed = true;
			}
		}

		// Token: 0x06020E88 RID: 134792 RVA: 0x00B65648 File Offset: 0x00B63848
		private void FetchNextPage()
		{
			string originalString = this.nextPageLink.OriginalString;
			using (new SPMonitoredScope(true, "ODataFeedReader.FetchNextPage - Getting Next Page from Feed for Url : " + originalString, TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				using (IBCSODataResponse ibcsodataResponse = this.odataConnection.ExecuteODataServiceRequest(originalString, "GET", this.mimeType, this.requestHeaders, false, null))
				{
					this.ReadODataResponse(ibcsodataResponse);
					this.ValidateBytesRead((long)ibcsodataResponse.MaxResponseSize);
				}
			}
		}

		// Token: 0x06020E89 RID: 134793 RVA: 0x00B656F4 File Offset: 0x00B638F4
		private void ReadODataResponse(IBCSODataResponse odataResponseMsg)
		{
			this.odataEntries.Clear();
			this.nextPageLink = null;
			this.odataEntries = ODataLibHelper.ReadFeed(odataResponseMsg, this.parameterWithDirectionReturn, this.odataConnection.ODataMetadata, out this.nextPageLink);
			this.currentEntityCount = this.odataEntries.Count;
			this.totalBytesRead += odataResponseMsg.ContentLength;
		}

		// Token: 0x06020E8A RID: 134794 RVA: 0x00B6575C File Offset: 0x00B6395C
		private void ValidateBytesRead(long maxResponseSize)
		{
			if (maxResponseSize != -1L && this.totalBytesRead > maxResponseSize)
			{
				ULS.SendTraceTag(2433360U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData service response throttled. Maximum amount of data that can be read through OData Service system utility is '{0}' bytes. Response from OData Service contains data more than '{0}' bytes.", new object[] { maxResponseSize });
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingODataResponse"), new object[] { maxResponseSize });
				throw new ExceededLimitException(text);
			}
		}

		// Token: 0x0401AB5E RID: 109406
		private IParameter parameterWithDirectionReturn;

		// Token: 0x0401AB5F RID: 109407
		private IConnectionManager connectionManager;

		// Token: 0x0401AB60 RID: 109408
		private ODataConnection odataConnection;

		// Token: 0x0401AB61 RID: 109409
		private string mimeType;

		// Token: 0x0401AB62 RID: 109410
		private IDictionary<string, string> requestHeaders;

		// Token: 0x0401AB63 RID: 109411
		private bool explicitlyManaged;

		// Token: 0x0401AB64 RID: 109412
		private bool disposed;

		// Token: 0x0401AB65 RID: 109413
		private List<DynamicType> odataEntries = new List<DynamicType>();

		// Token: 0x0401AB66 RID: 109414
		private Uri nextPageLink;

		// Token: 0x0401AB67 RID: 109415
		private int currentIndex = -1;

		// Token: 0x0401AB68 RID: 109416
		private int currentEntityCount;

		// Token: 0x0401AB69 RID: 109417
		private long totalBytesRead;

		// Token: 0x0401AB6A RID: 109418
		private DynamicType current;
	}
}
