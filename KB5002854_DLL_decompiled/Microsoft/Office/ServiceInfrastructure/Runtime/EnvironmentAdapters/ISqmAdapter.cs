using System.Text;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public interface ISqmAdapter
{
	void SetDatapointValue(Sqm.Datapoint datapoint, uint value);

	void SetDatapointBool(Sqm.Datapoint datapoint, bool value);

	void SetDatapointBitsOr(Sqm.Datapoint datapoint, uint bitsOrValue);

	void SetDatapointIfMax(Sqm.Datapoint datapoint, uint value);

	void SetDatapointIfMin(Sqm.Datapoint datapoint, uint value);

	void IncrementDatapointBy(Sqm.Datapoint datapoint, uint incrementByValue);

	void IncrementDatapointByOne(Sqm.Datapoint datapoint);

	void AddToAverageDatapoint(Sqm.Datapoint datapoint, uint value);

	bool SetStreamParameters(Sqm.Datapoint datapoint, uint maxElements, bool preAllocateMax, ushort width, Sqm.StreamType streamType);

	void AddTo1WideStream(Sqm.Datapoint datapoint, uint value);

	void AddTo2WideStream(Sqm.Datapoint datapoint, uint value1, uint value2);

	void AddTo3WideStream(Sqm.Datapoint datapoint, uint value1, uint value2, uint value3);

	void AddToStream(Sqm.Datapoint datapoint, ref uint[] values);

	void DisableSqmThisSession();

	bool GetCvrFile(StringBuilder cvrFilename);

	bool AreThereFilesToUpload();

	void UploadAllFiles();

	void DeleteSqmDatafiles();

	bool IsSqmEnabled();

	bool IsSqmThrottled(uint officeAppId, int userSampleId);

	uint GetStudyId();

	uint GetInstalledAppBitfield();

	int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile);

	string GetSqmLogLocation();
}
