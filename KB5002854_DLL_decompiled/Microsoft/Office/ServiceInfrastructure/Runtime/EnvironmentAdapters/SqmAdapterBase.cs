using System;
using System.Text;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class SqmAdapterBase : ISqmAdapter
{
	protected bool ThrowNotImplementedException { get; set; }

	public SqmAdapterBase()
		: this(throwNotImplementedException: true)
	{
	}

	protected SqmAdapterBase(bool throwNotImplementedException)
	{
		ThrowNotImplementedException = throwNotImplementedException;
	}

	public virtual void SetDatapointValue(Sqm.Datapoint datapoint, uint value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void SetDatapointBool(Sqm.Datapoint datapoint, bool value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void SetDatapointBitsOr(Sqm.Datapoint datapoint, uint bitsOrValue)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void SetDatapointIfMax(Sqm.Datapoint datapoint, uint value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void SetDatapointIfMin(Sqm.Datapoint datapoint, uint value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void IncrementDatapointBy(Sqm.Datapoint datapoint, uint incrementByValue)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void IncrementDatapointByOne(Sqm.Datapoint datapoint)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void AddToAverageDatapoint(Sqm.Datapoint datapoint, uint value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool SetStreamParameters(Sqm.Datapoint datapoint, uint maxElements, bool preAllocateMax, ushort width, Sqm.StreamType streamType)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual void AddTo1WideStream(Sqm.Datapoint datapoint, uint value)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void AddTo2WideStream(Sqm.Datapoint datapoint, uint value1, uint value2)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void AddTo3WideStream(Sqm.Datapoint datapoint, uint value1, uint value2, uint value3)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void AddToStream(Sqm.Datapoint datapoint, ref uint[] values)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void DisableSqmThisSession()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool GetCvrFile(StringBuilder cvrFilename)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual bool AreThereFilesToUpload()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual void UploadAllFiles()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual void DeleteSqmDatafiles()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool IsSqmEnabled()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual bool IsSqmThrottled(uint officeAppId, int userSampleId)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return false;
	}

	public virtual uint GetStudyId()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return 0u;
	}

	public virtual uint GetInstalledAppBitfield()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return 0u;
	}

	public virtual int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile)
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return 0;
	}

	public virtual string GetSqmLogLocation()
	{
		if (ThrowNotImplementedException)
		{
			throw new NotImplementedException();
		}
		return null;
	}
}
