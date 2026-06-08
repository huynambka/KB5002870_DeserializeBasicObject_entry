using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Word.Server.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Word.Server.Conversions;

public class SyncConverter : Microsoft.Office.ConversionServices.Conversions.SyncConverter
{
	public Guid? SubscriptionId
	{
		get
		{
			return m_subscriptionId;
		}
		set
		{
			m_subscriptionId = value;
		}
	}

	public ConversionJobSettings Settings => m_settings;

	public SPUserToken UserToken
	{
		get
		{
			return m_userToken;
		}
		set
		{
			m_userToken = value;
		}
	}

	public SyncConverter(string name)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true))
	{
	}

	public SyncConverter(WordServiceApplicationProxy serviceApplicationProxy)
		: this(serviceApplicationProxy, new ConversionJobSettings())
	{
	}

	public SyncConverter(Guid id)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true))
	{
	}

	public SyncConverter(string name, ConversionJobSettings settings)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(name, throwIfNotFound: true), settings)
	{
	}

	public SyncConverter(WordServiceApplicationProxy serviceApplicationProxy, ConversionJobSettings settings)
		: base(serviceApplicationProxy, settings)
	{
	}

	public SyncConverter(Guid id, ConversionJobSettings settings)
		: this(WordServiceProxy.FindServiceProxy(SPFarm.Local, throwIfNotFound: true).FindProxy(id, throwIfNotFound: true), settings)
	{
	}

	public new ConversionItemInfo Convert(string inputFileName, string outputFileName)
	{
		ConversionItemInfo conversionItemInfo = new ConversionItemInfo();
		conversionItemInfo.InputFile = inputFileName;
		conversionItemInfo.OutputFile = outputFileName;
		conversionItemInfo.StartTime = DateTime.Now;
		Result? result = base.Convert(inputFileName, outputFileName);
		if (result.HasValue)
		{
			conversionItemInfo.ErrorCode = (int)result.Value;
			if (result.Value == Result.SyncConversionNotAllowed || result.Value == Result.ItemExceededMaxSyncConversion)
			{
				conversionItemInfo.Canceled = true;
			}
		}
		conversionItemInfo.CompleteTime = DateTime.Now;
		return conversionItemInfo;
	}

	public ConversionItemInfo Convert(byte[] inputStreamInBytes, out byte[] outputStreamInBytes)
	{
		if (inputStreamInBytes == null)
		{
			throw new ArgumentNullException("inputStreamInBytes");
		}
		CheckSettings();
		List<byte[]> list = StreamUtil.LoadByteArrayIntoByteChunks(inputStreamInBytes);
		if (list == null)
		{
			throw new ArgumentException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, "inputStreamInBytes"));
		}
		return Convert(list, out outputStreamInBytes);
	}

	public ConversionItemInfo Convert(Stream inputStream, Stream outputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		if (outputStream == null)
		{
			throw new ArgumentNullException("outputStream");
		}
		CheckSettings();
		List<byte[]> list = StreamUtil.LoadStreamIntoByteChunks(inputStream);
		if (list == null)
		{
			throw new ArgumentException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, "inputStream"));
		}
		byte[] outputStreamInBytes;
		ConversionItemInfo conversionItemInfo = Convert(list, out outputStreamInBytes);
		if (conversionItemInfo.Succeeded)
		{
			outputStream.Write(outputStreamInBytes, 0, outputStreamInBytes.Length);
		}
		return conversionItemInfo;
	}

	private new ConversionItemInfo Convert(List<byte[]> inputStream, out byte[] outputStreamInBytes)
	{
		CheckSettings();
		ConversionItemInfo conversionItemInfo = new ConversionItemInfo();
		conversionItemInfo.StartTime = DateTime.Now;
		Result? result = base.Convert(inputStream, out outputStreamInBytes);
		if (result.HasValue)
		{
			conversionItemInfo.ErrorCode = (int)result.Value;
			if (result.Value == Result.SyncConversionNotAllowed || result.Value == Result.ItemExceededMaxSyncConversion)
			{
				conversionItemInfo.Canceled = true;
			}
		}
		conversionItemInfo.CompleteTime = DateTime.Now;
		return conversionItemInfo;
	}

	private void CheckSettings()
	{
		if (Settings.OutputFormat == SaveFormat.Automatic)
		{
			throw new InvalidOperationException(ResourceHelper.GetString(LocStringId.OmStartSyncJobSaveFormatAutomatic));
		}
	}
}
