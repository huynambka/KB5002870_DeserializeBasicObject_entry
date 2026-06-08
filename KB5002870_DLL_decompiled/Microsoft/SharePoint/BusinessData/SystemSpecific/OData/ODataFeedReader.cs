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

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal sealed class ODataFeedReader : IDynamicTypeEnumerator, IEnumerator<DynamicType>, IDisposable, IEnumerator
{
	private IParameter parameterWithDirectionReturn;

	private IConnectionManager connectionManager;

	private ODataConnection odataConnection;

	private string mimeType;

	private IDictionary<string, string> requestHeaders;

	private bool explicitlyManaged;

	private bool disposed;

	private List<DynamicType> odataEntries = new List<DynamicType>();

	private Uri nextPageLink;

	private int currentIndex = -1;

	private int currentEntityCount;

	private long totalBytesRead;

	private DynamicType current;

	object IEnumerator.Current => current;

	public DynamicType Current => current;

	public ODataFeedReader(IParameter returnParam, IConnectionManager manager, ODataConnection connection, IBCSODataResponse odataResponseMsg, string mimeType, IDictionary<string, string> headers, bool connectionExplicitlyManaged)
	{
		parameterWithDirectionReturn = returnParam;
		odataConnection = connection;
		connectionManager = manager;
		this.mimeType = mimeType;
		requestHeaders = headers;
		explicitlyManaged = connectionExplicitlyManaged;
		ReadODataResponse(odataResponseMsg);
	}

	public bool MoveNext()
	{
		currentIndex++;
		if (currentIndex >= currentEntityCount)
		{
			if (nextPageLink != null)
			{
				FetchNextPage();
				if (currentEntityCount > 0)
				{
					currentIndex = 0;
					current = odataEntries[currentIndex];
					return true;
				}
			}
			current = null;
			return false;
		}
		current = odataEntries[currentIndex];
		return true;
	}

	public void Reset()
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	~ODataFeedReader()
	{
		Dispose(disposing: false);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing && !explicitlyManaged)
			{
				connectionManager.CloseConnection((object)odataConnection);
			}
			disposed = true;
		}
	}

	private void FetchNextPage()
	{
		string originalString = nextPageLink.OriginalString;
		using (new SPMonitoredScope(true, "ODataFeedReader.FetchNextPage - Getting Next Page from Feed for Url : " + originalString, TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			using IBCSODataResponse iBCSODataResponse = odataConnection.ExecuteODataServiceRequest(originalString, "GET", mimeType, requestHeaders);
			ReadODataResponse(iBCSODataResponse);
			ValidateBytesRead(iBCSODataResponse.MaxResponseSize);
		}
	}

	private void ReadODataResponse(IBCSODataResponse odataResponseMsg)
	{
		odataEntries.Clear();
		nextPageLink = null;
		odataEntries = ODataLibHelper.ReadFeed(odataResponseMsg, parameterWithDirectionReturn, odataConnection.ODataMetadata, out nextPageLink);
		currentEntityCount = odataEntries.Count;
		totalBytesRead += odataResponseMsg.ContentLength;
	}

	private void ValidateBytesRead(long maxResponseSize)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (maxResponseSize != -1 && totalBytesRead > maxResponseSize)
		{
			ULS.SendTraceTag(2433360u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData service response throttled. Maximum amount of data that can be read through OData Service system utility is '{0}' bytes. Response from OData Service contains data more than '{0}' bytes.", maxResponseSize);
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ThrottlingODataResponse"), new object[1] { maxResponseSize });
			throw new ExceededLimitException(text);
		}
	}
}
