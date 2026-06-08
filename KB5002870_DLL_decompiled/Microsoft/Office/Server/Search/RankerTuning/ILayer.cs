using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal interface ILayer
{
	string Name { get; }

	double[] Y { get; }

	double[] Grad_xE { get; }

	void AddSink(int outputID, ILayer sinkLayer, int sinkLayerInputID);

	void CheckForDanglingOutputs();

	void SetObservablesFromCoffin(QueryData q, QueryDocData d);

	void StartNormalizingInputs();

	void PushRawInputValue();

	void EndNormalizingInputs();

	int GetOutputIDByName(string name);

	string GetOutputNameByID(int id);

	void FProp();

	void DecoratingFProp(XElement xe);

	List<int> GetObservedOutputs();

	void BProp();

	void SetGrad_yE(double dEdyi, int index);

	void FlushGradientAccumulators(double stepSize);

	void ResetParameters(Uniform u);

	string PrintParameters();

	void SetParameter(CoffinLiteData cd, string paramName, double val);

	double DitherTest(QueryDataFeatures qd, double dw);

	double DitherTest(QueryDataFeatures qd, QueryDocData qdd, double dw);

	void MoveParams(double dw);

	double DeltaEFromGradient(double dw);
}
