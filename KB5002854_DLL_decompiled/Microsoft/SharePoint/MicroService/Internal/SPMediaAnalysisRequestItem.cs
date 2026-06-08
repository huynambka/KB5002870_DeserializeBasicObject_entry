using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.MicroService.Internal;

internal class SPMediaAnalysisRequestItem
{
	private List<SPMediaAnalysisDataContract> _dataContractList;

	public SPMediaAnalysisDataContract[] DataContractSet => _dataContractList.AsReadOnly().ToArray();

	public ICredentials RequestCredential { get; private set; }

	public SPMediaAnalysisRequestItem(List<SPMediaAnalysisDataContract> dataSet, ICredentials credential)
	{
		_dataContractList = new List<SPMediaAnalysisDataContract>(dataSet);
		RequestCredential = credential;
		ValidateParams();
	}

	public SPMediaAnalysisRequestItem(SPMediaAnalysisDataContract data, ICredentials credential)
	{
		_dataContractList = new List<SPMediaAnalysisDataContract> { data };
		RequestCredential = credential;
		ValidateParams();
	}

	public WebRequest CreateMediaAnalysisWebRequest(bool isTimerJob = false)
	{
		string mediaBatchAnalysisUrl = MediaTAUrlGenerator.GetMediaBatchAnalysisUrl();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		SPMediaAnalysisDataContract[] dataContractSet = DataContractSet;
		foreach (SPMediaAnalysisDataContract sPMediaAnalysisDataContract in dataContractSet)
		{
			sPMediaAnalysisDataContract.CorrelationId = ULS.CorrelationGetVisibleID();
		}
		string s = javaScriptSerializer.Serialize(DataContractSet);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		WebRequest webRequest = null;
		try
		{
			return MicroServiceUtilities.CreateWebRequestToMicroservice(mediaBatchAnalysisUrl, MicroServiceUtilities.RequestType.PUT, bytes, RequestCredential, 10000, "application/json;odata=verbose", isTimerJob);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20714708u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPMediaAnalysisRequestItem_CreateMediaAnalysisRequest failed: {0}", ex.ToString());
			throw;
		}
	}

	private void ValidateParams()
	{
		if (RequestCredential == null)
		{
			throw new ArgumentNullException("RequestCredential");
		}
		if (_dataContractList.Count == 0)
		{
			throw new ArgumentException("Empty MediaAnalysisDataContractList");
		}
		if (_dataContractList.Count > 100)
		{
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Maximum docs per request is {0}; the current number of docs is {1}", new object[2] { 100, _dataContractList.Count }));
		}
		foreach (SPMediaAnalysisDataContract dataContract in _dataContractList)
		{
			if (dataContract == null)
			{
				throw new ArgumentNullException("MediaAnalysisDataContract");
			}
		}
	}
}
