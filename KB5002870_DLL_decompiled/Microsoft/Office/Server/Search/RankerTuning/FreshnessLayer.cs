using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class FreshnessLayer : Layer
{
	protected double mRawFtr;

	protected double mFutureValue;

	protected double mConstant;

	public override double[] Grad_xE
	{
		get
		{
			throw new NotImplementedException("See InvSatLayer");
		}
	}

	internal FreshnessLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
	}

	public override double DeltaEFromGradient(double dw)
	{
		return 0.0;
	}

	public override void ResetParameters(Uniform u)
	{
	}

	public void FProp(double[] inputX)
	{
		mRawFtr = inputX[0];
		double num = (0.0 - mRawFtr) / 864000000000.0;
		if (mRawFtr <= 0.0)
		{
			y[0] = mFutureValue;
		}
		else
		{
			y[0] = 1.0 / (1.0 + mConstant * num);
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
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}\t{mConstant:E4}\t{mFutureValue:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("name").Value == "constant")
			{
				mConstant = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "futureValue")
			{
				mFutureValue = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
		}
	}

	private void OverrideParameters()
	{
		mConstant = 0.2;
		mFutureValue = 0.0;
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters");
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "constant"), new XAttribute("mean", mConstant)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "futureValue"), new XAttribute("mean", mFutureValue)));
		xElement.Add(xElement2);
		return xElement;
	}
}
