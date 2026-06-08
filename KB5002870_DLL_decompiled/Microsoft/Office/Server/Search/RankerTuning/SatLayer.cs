using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class SatLayer : Layer
{
	protected double xz;

	protected double xzPlus1Squared;

	protected double mParam;

	protected double mInitParam;

	protected double mGradParam;

	protected bool mParamPinned;

	public override double[] Grad_xE
	{
		get
		{
			throw new NotImplementedException("See InvSatLayer");
		}
	}

	internal SatLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
		mParam += dw;
	}

	public override double DeltaEFromGradient(double dw)
	{
		return mGradParam * dw;
	}

	public override void ResetParameters(Uniform u)
	{
		if (!mParamPinned)
		{
			mParam = mInitParam + u.Sample();
		}
	}

	public override void FProp()
	{
		ConstructX();
		y[0] = x[0] / (Math.Exp(mParam) + x[0]);
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		xe.Element("Inputs").Add(new XElement("InpVal", x[0]));
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
		if (!mParamPinned)
		{
			double num = Math.Exp(mParam);
			double num2 = num + x[0];
			double num3 = (0.0 - num * x[0]) / (num2 * num2);
			mGradParam += dEdY[0] * num3;
			mGradParam -= mHyperPrec * (mParam - mHyperMean);
		}
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		mParam += mGradParam * stepSize;
		mGradParam = 0.0;
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}  {mParam:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		mHyperMean = XmlUtils.GetFromAttribute(xElement, "mean", 0.0);
		mHyperPrec = XmlUtils.GetFromAttribute(xElement, "prec", 0.0);
		mParamPinned = Layer.ElementToBePinned(xElement, !RankerTuningConstants.DefaultTrainAll);
		XElement xElement2 = xElement.Element("Parameter");
		if (xElement2 != null)
		{
			mInitParam = (mParam = XmlUtils.GetFromAttribute(xElement2, "mean", 0.0));
			mParamPinned = Layer.ElementToBePinned(xElement2, mParamPinned);
		}
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters", new XAttribute("mean", mHyperMean), new XAttribute("prec", mHyperPrec), new XAttribute("pinned", mParamPinned));
		xElement2.Add(new XElement("Parameter", new XAttribute("mean", mParam), new XAttribute("pinned", mParamPinned)));
		xElement.Add(xElement2);
		return xElement;
	}
}
