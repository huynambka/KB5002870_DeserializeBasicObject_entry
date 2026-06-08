using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class MinSpanLayer : Layer
{
	protected double mMS0;

	protected double mMS0Mean;

	protected double mMS0Prec;

	protected double mGradMS0;

	protected double xz;

	protected double xzPlus1Squared;

	protected double mRawFtr;

	protected double mNumQTerms;

	protected double mNumOccs;

	protected bool mIsExact;

	protected bool mIsDiscounted;

	protected double mMaxx;

	protected bool mParamPinned;

	public override double[] Grad_xE
	{
		get
		{
			throw new NotImplementedException("See InvSatLayer");
		}
	}

	private bool IsExoticVariant => mOptionalKVPs.ContainsKey("proximity");

	private bool IsFirstOcc
	{
		get
		{
			if (!IsExoticVariant)
			{
				return mOptionalKVPs["proximity"] == "firstocc";
			}
			return false;
		}
	}

	internal MinSpanLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
		mMS0 += dw;
	}

	public override double DeltaEFromGradient(double dw)
	{
		return mGradMS0 * dw;
	}

	public override void ResetParameters(Uniform u)
	{
		if (!mParamPinned)
		{
			mMS0 = mMS0Mean + u.Sample();
		}
	}

	public void FProp(double[] inputX)
	{
		mRawFtr = inputX[0];
		mNumQTerms = inputX[1];
		mNumOccs = inputX[2];
		if (!IsExoticVariant)
		{
			if (mNumQTerms != 1.0)
			{
				y[0] = mRawFtr;
			}
			else if (mNumOccs > 0.0)
			{
				y[0] = RankerTuningUtils.Bound01(mMS0);
			}
			else
			{
				y[0] = 0.0;
			}
		}
		else if (IsFirstOcc)
		{
			xz = inputX[0] * Math.Exp(mMS0);
			y[0] = 1.0 / (1.0 + xz);
		}
		else
		{
			y[0] = mRawFtr;
		}
	}

	public override void FProp()
	{
		ConstructX();
		FProp(x);
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		xe.Element("Inputs").Add(new XElement("InpVal", x[0]));
		xe.Element("Inputs").Add(new XElement("InpVal", x[1]));
		xe.Element("Inputs").Add(new XElement("InpVal", x[2]));
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
		if (mParamPinned)
		{
			return;
		}
		if (!IsExoticVariant)
		{
			if (mNumQTerms == 1.0 && mNumOccs > 0.0)
			{
				double num = Math.Exp(0.0 - mMS0);
				double num2 = (1.0 + num) * (1.0 + num);
				mGradMS0 += dEdY[0] * (num / num2);
				mGradMS0 -= mMS0Prec * (mMS0 - mMS0Mean);
			}
		}
		else if (IsFirstOcc)
		{
			double num3 = 1.0 + xz;
			xzPlus1Squared = num3 * num3;
			double num4 = (0.0 - xz) / xzPlus1Squared;
			mGradMS0 += dEdY[0] * num4;
		}
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		mMS0 += mGradMS0 * stepSize;
		mGradMS0 = (mGradMS0 = 0.0);
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}\t{mMS0:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		mParamPinned = Layer.ElementToBePinned(xElement, !RankerTuningConstants.DefaultTrainAll);
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("name").Value == "MS0")
			{
				mMS0 = (mMS0Mean = XmlUtils.GetFromAttribute(item, "mean", mHyperMean));
				mMS0Prec = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				mParamPinned = Layer.ElementToBePinned(item, mParamPinned);
			}
			if (item.Attribute("name").Value == "Maxx")
			{
				mMaxx = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "IsExact")
			{
				mIsExact = XmlUtils.GetFromAttribute(item, "flag", 1.0) == 1.0;
			}
			if (item.Attribute("name").Value == "IsDiscounted")
			{
				mIsDiscounted = XmlUtils.GetFromAttribute(item, "flag", 1.0) == 1.0;
			}
		}
		OverrideParameters();
	}

	private void OverrideParameters()
	{
		if (!IsExoticVariant)
		{
			mMaxx = 1.0;
			xz = 0.0;
			xzPlus1Squared = 0.0;
		}
		else
		{
			mIsExact = false;
			mIsDiscounted = false;
		}
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters", new XAttribute("pinned", mParamPinned));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "MS0"), new XAttribute("mean", mMS0), new XAttribute("prec", mMS0Prec), new XAttribute("pinned", mParamPinned)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", mMaxx)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "IsExact"), new XAttribute("flag", (!IsExoticVariant && mIsExact) ? 1 : 0)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "IsDiscounted"), new XAttribute("flag", (!IsExoticVariant && mIsDiscounted) ? 1 : 0)));
		xElement.Add(xElement2);
		return xElement;
	}
}
