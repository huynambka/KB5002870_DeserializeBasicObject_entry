using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class LinearLayer : Layer
{
	protected double[][] mWeights;

	protected double[][] mInitWeights;

	protected double[][] mGradWeights;

	protected double[] mInputPrecisions;

	protected bool[] mInputPinned;

	internal override int NumInputsSlow => base.NumInputsSlow + (NeedBiasColumn() ? 1 : 0);

	internal double[][] Weights
	{
		get
		{
			return mWeights;
		}
		set
		{
			mWeights = value;
		}
	}

	internal double[][] GradWeights
	{
		get
		{
			return mGradWeights;
		}
		set
		{
			mGradWeights = value;
		}
	}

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
					grad_xE[i] += grad_yE[j] * Weights[j][i];
				}
				if (i < mInputs.Count && mInputs[i].NeedsNormalization)
				{
					grad_xE[i] *= mInputs[i].NormalizingGradient;
				}
			}
			return grad_xE;
		}
	}

	internal LinearLayer()
	{
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		mName = xe.Attribute("name").Value;
		InitInputs(xe.Element("Inputs"), layersByName, cfd);
		InitOutputs(xe.Element("Outputs"));
		UpdateNumInputs();
		mWeights = new double[base.NumOutputs][];
		mInitWeights = new double[base.NumOutputs][];
		mGradWeights = new double[base.NumOutputs][];
		for (int i = 0; i < base.NumOutputs; i++)
		{
			mWeights[i] = new double[base.NumInputs];
			mInitWeights[i] = new double[base.NumInputs];
			mGradWeights[i] = new double[base.NumInputs];
		}
		string text = xe.Element("Parameters").Value.Trim();
		if (text.Length > 0)
		{
			StringReader stringReader = new StringReader(text);
			for (int j = 0; j < base.NumOutputs; j++)
			{
				string text2 = stringReader.ReadLine();
				string[] array = text2.Split('\t');
				for (int k = 0; k < base.NumInputs; k++)
				{
					mInitWeights[j][k] = (mWeights[j][k] = double.Parse(array[k]));
				}
			}
		}
		grad_xE = new double[base.NumInputs];
	}

	protected override void UpdateNumInputs()
	{
		base.UpdateNumInputs();
		if (NeedBiasColumn())
		{
			List<double> list = new List<double>();
			list.AddRange(mInputPrecisions);
			list.Add(0.0);
			mInputPrecisions = list.ToArray();
			List<bool> list2 = new List<bool>();
			bool flag = true;
			for (int i = 0; i < mInputPinned.Length; i++)
			{
				list2.Add(mInputPinned[i]);
				flag = flag && mInputPinned[i];
			}
			list2.Add(flag);
			mInputPinned = list2.ToArray();
		}
	}

	protected override void InitInputs(XElement xInputs, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		List<double> list = new List<double>();
		List<bool> list2 = new List<bool>();
		foreach (XElement item in xInputs.Elements("Input"))
		{
			Input input = Input.FromXml(item, layersByName, cfd);
			list.Add(XmlUtils.GetFromAttribute(item, "prec", 0.0));
			if (!input.Observed)
			{
				ILayer layer = layersByName[input.Name];
				layer.AddSink(input.ID, this, mInputs.Count);
			}
			mInputs.Add(input);
			list2.Add(Layer.ElementToBePinned(item, !RankerTuningConstants.DefaultTrainAll));
		}
		mInputPrecisions = list.ToArray();
		mInputPinned = list2.ToArray();
		UpdateNumInputs();
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		int num = 0;
		foreach (XElement item in xElement.Element("Inputs").Elements("Input"))
		{
			item.Add(new XAttribute("pinned", mInputPinned[num]));
			num++;
		}
		XElement xElement2 = new XElement("Parameters", new XAttribute("mean", mHyperMean), new XAttribute("prec", mHyperPrec));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < base.NumOutputs; i++)
		{
			for (int j = 0; j < base.NumInputs - 1; j++)
			{
				stringBuilder.AppendFormat("{0}\t", mWeights[i][j]);
			}
			stringBuilder.AppendFormat("{0}", mWeights[i][base.NumInputs - 1]);
			stringBuilder.AppendLine();
		}
		xElement2.Value = stringBuilder.ToString();
		xElement.Add(xElement2);
		return xElement;
	}

	protected bool NeedBiasColumn()
	{
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			if (mOutputs[i].HasBias)
			{
				return true;
			}
		}
		return false;
	}

	public override void ResetParameters(Uniform u)
	{
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numInputs; i++)
		{
			if (!mInputPinned[i])
			{
				for (int j = 0; j < numOutputs; j++)
				{
					mWeights[j][i] = mInitWeights[j][i] + u.Sample();
				}
			}
		}
	}

	protected override void ConstructX()
	{
		base.ConstructX();
		if (NeedBiasColumn())
		{
			x[x.Length - 1] = 1.0;
		}
	}

	public override void FProp()
	{
		ConstructX();
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			y[i] = 0.0;
			for (int j = 0; j < numInputs; j++)
			{
				y[i] += mWeights[i][j] * x[j];
			}
		}
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numInputs; i++)
		{
			xe.Element("Inputs").Add(new XElement("InpVal", x[i]));
		}
		for (int j = 0; j < numOutputs; j++)
		{
			xe.Element("Outputs").Add(new XElement("OutVal", y[j]));
		}
	}

	protected override void BProp(double[] dEdY)
	{
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			for (int j = 0; j < numInputs; j++)
			{
				if (!mInputPinned[j])
				{
					mGradWeights[i][j] += dEdY[i] * x[j];
					mGradWeights[i][j] -= mInputPrecisions[j] * mWeights[i][j];
				}
			}
		}
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			for (int j = 0; j < numInputs; j++)
			{
				mWeights[i][j] += mGradWeights[i][j] * stepSize;
				mGradWeights[i][j] = 0.0;
			}
		}
	}

	public override void SetParameter(CoffinLiteData cfd, string paramName, double val)
	{
		string[] array = paramName.Split(',');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		mWeights[num][num2] = val;
	}

	public override string PrintParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Layer:{0}  ", mName);
		for (int i = 0; i < base.NumOutputs; i++)
		{
			for (int j = 0; j < base.NumInputs; j++)
			{
				stringBuilder.AppendFormat("{0:E4}\t", mWeights[i][j]);
			}
		}
		return stringBuilder.ToString();
	}

	public override void MoveParams(double dw)
	{
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			for (int j = 0; j < numInputs; j++)
			{
				mWeights[i][j] += dw;
			}
		}
	}

	public override double DeltaEFromGradient(double dw)
	{
		double num = 0.0;
		int numInputs = base.NumInputs;
		int numOutputs = base.NumOutputs;
		for (int i = 0; i < numOutputs; i++)
		{
			for (int j = 0; j < numInputs; j++)
			{
				num += mGradWeights[i][j] * dw;
			}
		}
		return num;
	}
}
