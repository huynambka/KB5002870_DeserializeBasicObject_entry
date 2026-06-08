using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class MappedLinearLayer : LinearLayer
{
	internal delegate double ActivationFunction(double a);

	protected double[] mActivation;

	protected double[] mDelta;

	protected ActivationFunction mMap;

	protected ActivationFunction mGradMap;

	internal ActivationFunction ActFunc => mMap;

	public override double[] Grad_xE
	{
		get
		{
			int numInputs = base.NumInputs;
			int numOutputs = base.NumOutputs;
			for (int i = 0; i < numInputs; i++)
			{
				grad_xE[i] = 0.0;
				for (int j = 0; j < numOutputs; j++)
				{
					grad_xE[i] += mDelta[j] * base.Weights[j][i];
				}
				if (i < mInputs.Count && mInputs[i].NeedsNormalization)
				{
					grad_xE[i] *= mInputs[i].NormalizingGradient;
				}
			}
			return grad_xE;
		}
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		mActivation = new double[base.NumOutputs];
		mDelta = new double[base.NumOutputs];
	}

	public override void FProp()
	{
		base.FProp();
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			mActivation[i] = y[i];
			y[i] = mMap(mActivation[i]);
		}
	}

	protected override void BProp(double[] dEdY)
	{
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			mDelta[i] = dEdY[i] * mGradMap(mActivation[i]);
		}
		for (int j = 0; j < numOutputs; j++)
		{
			for (int k = 0; k < numInputs; k++)
			{
				if (!mInputPinned[k])
				{
					mGradWeights[j][k] += mDelta[j] * x[k];
					mGradWeights[j][k] -= mInputPrecisions[k] * mWeights[j][k];
				}
			}
		}
	}
}
