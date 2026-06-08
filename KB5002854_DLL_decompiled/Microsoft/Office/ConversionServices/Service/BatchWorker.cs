using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.ConversionServices.Service.Messages;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class BatchWorker
{
	private Guid m_id;

	private int m_openPositions;

	private Uri m_uri;

	private OnBatchWorkerInitComplete m_onInitCompleteCallback;

	internal Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	internal Uri Uri => m_uri;

	internal int OpenPositions
	{
		get
		{
			return m_openPositions;
		}
		set
		{
			m_openPositions = value;
		}
	}

	internal BatchWorker(Uri uri, int maxPositionCount)
	{
		m_uri = uri;
		m_openPositions = maxPositionCount;
	}

	internal void Initialize(OnBatchWorkerInitComplete callback)
	{
		try
		{
			m_onInitCompleteCallback = callback;
			IChannel channel = ConversionServiceApplicationProxy.GetChannel(m_uri);
			m_onInitCompleteCallback = callback;
			GetIdRequest request = new GetIdRequest();
			try
			{
				((IConversionServiceApplication)channel).BeginGetId(request, OnGetIdComplete, channel);
			}
			catch (Exception)
			{
				channel.AbortAndLog();
				throw;
			}
		}
		catch (Exception ex2)
		{
			Log.TraceTag(2143105u, Log.Category.TimerJob, Log.Level.Error, "Exception contacting worker at {0}: {1}", m_uri, ex2);
		}
	}

	internal void OnGetIdComplete(IAsyncResult asyncResult)
	{
		IChannel channel = (IChannel)asyncResult.AsyncState;
		try
		{
			Log.TraceTag(1832021553u, Log.Category.TimerJob, Log.Level.Verbose, "GetId operation completed for worker at {0}", m_uri);
			GetIdResponse getIdResponse = ((IConversionServiceApplication)channel).EndGetId(asyncResult);
			channel.CloseAndLog();
			m_id = getIdResponse.Id;
			m_openPositions = Math.Max(m_openPositions - getIdResponse.AssignedItemCount, 0);
			Log.TraceTag(1832021554u, Log.Category.TimerJob, Log.Level.Info, "Worker server ready: id = {0}; open positions = {1}; url = {2}", m_id, m_openPositions, m_uri);
			if (m_onInitCompleteCallback != null)
			{
				m_onInitCompleteCallback(this);
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(2143106u, Log.Category.TimerJob, Log.Level.Error, "Exception handling GetId response for worker at {0}: {1}", m_uri, ex);
		}
		finally
		{
			if (channel.State != CommunicationState.Closed)
			{
				channel.AbortAndLog();
			}
		}
	}
}
