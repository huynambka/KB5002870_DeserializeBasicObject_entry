using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class SqmAdapter : SqmAdapterBase, IWacSqmAdapter, ISqmAdapter
{
	public virtual WacHostId WacHostId => WacHostId.Sharepoint;

	public override void AddTo1WideStream(Sqm.Datapoint datapoint, uint value)
	{
		SQM.AddTo1WideStream((SQMDP)datapoint, value);
	}

	public override void AddTo2WideStream(Sqm.Datapoint datapoint, uint value1, uint value2)
	{
		SQM.AddTo2WideStream((SQMDP)datapoint, value1, value2);
	}

	public override void AddTo3WideStream(Sqm.Datapoint datapoint, uint value1, uint value2, uint value3)
	{
		SQM.AddTo3WideStream((SQMDP)datapoint, value1, value2, value3);
	}

	public override void AddToAverageDatapoint(Sqm.Datapoint datapoint, uint value)
	{
		SQM.AddToAvgDp((SQMDP)datapoint, value);
	}

	public override void AddToStream(Sqm.Datapoint datapoint, ref uint[] values)
	{
		SQM.AddToStream((SQMDP)datapoint, ref values);
	}

	public override bool AreThereFilesToUpload()
	{
		return SQM.AreThereFilesToUpload();
	}

	public override void DeleteSqmDatafiles()
	{
		SQM.DeleteSqmDataFiles();
	}

	public override void DisableSqmThisSession()
	{
		SQM.DisableSqmThisSession();
	}

	public virtual IDictionary<Sqm.Datapoint, uint> GetCommonDatapoints()
	{
		return null;
	}

	public override bool GetCvrFile(StringBuilder cvrFilename)
	{
		return SQM.GetCvrFile(cvrFilename);
	}

	public override uint GetInstalledAppBitfield()
	{
		return SQM.GetInstalledAppBitfield();
	}

	public override string GetSqmLogLocation()
	{
		return null;
	}

	public override uint GetStudyId()
	{
		return SQM.GetStudyId();
	}

	public override void IncrementDatapointBy(Sqm.Datapoint datapoint, uint incrementByValue)
	{
		SQM.DpIncrement((SQMDP)datapoint, incrementByValue);
	}

	public override void IncrementDatapointByOne(Sqm.Datapoint datapoint)
	{
		SQM.DpIncrementOne((SQMDP)datapoint);
	}

	public override bool IsSqmEnabled()
	{
		return SQM.IsSqmEnabled();
	}

	public override bool IsSqmThrottled(uint officeAppId, int userSampleId)
	{
		return SQM.IsSqmThrottled(officeAppId, userSampleId);
	}

	public override void SetDatapointBitsOr(Sqm.Datapoint datapoint, uint bitsOrValue)
	{
		SQM.SetDpBitsOr((SQMDP)datapoint, bitsOrValue);
	}

	public override void SetDatapointBool(Sqm.Datapoint datapoint, bool value)
	{
		SQM.SetDpBool((SQMDP)datapoint, value);
	}

	public override void SetDatapointIfMax(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpIfMax((SQMDP)datapoint, value);
	}

	public override void SetDatapointIfMin(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpIfMin((SQMDP)datapoint, value);
	}

	public override void SetDatapointValue(Sqm.Datapoint datapoint, uint value)
	{
		SQM.SetDpValue((SQMDP)datapoint, value);
	}

	public override bool SetStreamParameters(Sqm.Datapoint datapoint, uint maxElements, bool preAllocateMax, ushort width, Sqm.StreamType streamType)
	{
		return SQM.SetStreamParameters((SQMDP)datapoint, maxElements, preAllocateMax, width, (SQM.StreamType)streamType);
	}

	public override int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile)
	{
		return SQM.SqmWriteDatafileFromBuffer(pbDatafile, cbDatafile);
	}

	public override void UploadAllFiles()
	{
		SQM.UploadAllFiles();
	}
}
