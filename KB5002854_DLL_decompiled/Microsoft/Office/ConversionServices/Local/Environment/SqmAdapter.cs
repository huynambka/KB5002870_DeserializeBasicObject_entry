using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class SqmAdapter : IWacSqmAdapter, ISqmAdapter
{
	WacHostId IWacSqmAdapter.WacHostId => WacHostId.Sharepoint;

	internal SqmAdapter()
	{
	}

	void ISqmAdapter.AddTo1WideStream(Sqm.Datapoint datapoint, uint value)
	{
		SQM.AddTo1WideStream((SQMDP)datapoint, value);
	}

	void ISqmAdapter.AddTo2WideStream(Sqm.Datapoint datapoint, uint value1, uint value2)
	{
		SQM.AddTo2WideStream((SQMDP)datapoint, value1, value2);
	}

	void ISqmAdapter.AddTo3WideStream(Sqm.Datapoint datapoint, uint value1, uint value2, uint value3)
	{
		SQM.AddTo3WideStream((SQMDP)datapoint, value1, value2, value3);
	}

	void ISqmAdapter.AddToAverageDatapoint(Sqm.Datapoint datapoint, uint value)
	{
		SQM.AddToAvgDp((SQMDP)datapoint, value);
	}

	void ISqmAdapter.AddToStream(Sqm.Datapoint datapoint, ref uint[] values)
	{
		SQM.AddToStream((SQMDP)datapoint, ref values);
	}

	bool ISqmAdapter.AreThereFilesToUpload()
	{
		return SQM.AreThereFilesToUpload();
	}

	void ISqmAdapter.DeleteSqmDatafiles()
	{
		SQM.DeleteSqmDataFiles();
	}

	void ISqmAdapter.DisableSqmThisSession()
	{
		SQM.DisableSqmThisSession();
	}

	bool ISqmAdapter.GetCvrFile(StringBuilder cvrFilename)
	{
		return SQM.GetCvrFile(cvrFilename);
	}

	uint ISqmAdapter.GetInstalledAppBitfield()
	{
		return SQM.GetInstalledAppBitfield();
	}

	uint ISqmAdapter.GetStudyId()
	{
		return SQM.GetStudyId();
	}

	void ISqmAdapter.IncrementDatapointBy(Sqm.Datapoint datapoint, uint incrementByValue)
	{
		SQM.DpIncrement((SQMDP)datapoint, incrementByValue);
	}

	void ISqmAdapter.IncrementDatapointByOne(Sqm.Datapoint datapoint)
	{
		SQM.DpIncrementOne((SQMDP)datapoint);
	}

	bool ISqmAdapter.IsSqmEnabled()
	{
		return SQM.IsSqmEnabled();
	}

	bool ISqmAdapter.IsSqmThrottled(uint officeAppId, int userSampleId)
	{
		return SQM.IsSqmThrottled(officeAppId, userSampleId);
	}

	void ISqmAdapter.SetDatapointBitsOr(Sqm.Datapoint datapoint, uint bitsOrValue)
	{
		SQM.SetDpBitsOr((SQMDP)datapoint, bitsOrValue);
	}

	void ISqmAdapter.SetDatapointBool(Sqm.Datapoint datapoint, bool value)
	{
		SQM.SetDpBool((SQMDP)datapoint, value);
	}

	void ISqmAdapter.SetDatapointIfMax(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpIfMax((SQMDP)datapoint, value);
	}

	void ISqmAdapter.SetDatapointIfMin(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpIfMin((SQMDP)datapoint, value);
	}

	void ISqmAdapter.SetDatapointValue(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpValue((SQMDP)datapoint, value);
	}

	bool ISqmAdapter.SetStreamParameters(Sqm.Datapoint datapoint, uint maxElements, bool preAllocateMax, ushort width, Sqm.StreamType streamType)
	{
		return SQM.SetStreamParameters((SQMDP)datapoint, maxElements, preAllocateMax, width, (SQM.StreamType)streamType);
	}

	int ISqmAdapter.SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile)
	{
		return SQM.SqmWriteDatafileFromBuffer(pbDatafile, cbDatafile);
	}

	void ISqmAdapter.UploadAllFiles()
	{
		SQM.UploadAllFiles();
	}

	IDictionary<Sqm.Datapoint, uint> IWacSqmAdapter.GetCommonDatapoints()
	{
		return null;
	}

	string ISqmAdapter.GetSqmLogLocation()
	{
		return null;
	}
}
