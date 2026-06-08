using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class LinearTransLayer : Layer
{
	protected double mA0;

	protected double mA0Mean;

	protected double mA0Prec;

	protected double mGradA0;

	protected double mB0;

	protected double mB0Mean;

	protected double mB0Prec;

	protected double mGradB0;

	protected double mMaxX;

	protected bool mParamsPinned;

	public override double[] Grad_xE
	{
		get
		{
			grad_xE[0] = grad_yE[0] * mA0;
			grad_xE[1] = 0.0;
			return grad_xE;
		}
	}

	internal LinearTransLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
		mA0 += dw;
		mB0 += dw;
	}

	public override double DeltaEFromGradient(double dw)
	{
		return mGradA0 * dw + mGradB0 * dw;
	}

	public override void ResetParameters(Uniform u)
	{
		if (!mParamsPinned)
		{
			mA0 = mA0Mean + u.Sample();
			mB0 = mB0Mean + u.Sample();
		}
	}

	public override void FProp()
	{
		ConstructX();
		y[0] = mA0 * x[0] + mB0;
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		xe.Element("Inputs").Add(new XElement("InpVal", x[0]));
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
		if (!mParamsPinned)
		{
			mGradA0 += dEdY[0] * x[0];
			mGradB0 += dEdY[0];
		}
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		mA0 -= mGradA0 * stepSize;
		mGradA0 = 0.0;
		mB0 -= mGradB0 * stepSize;
		mGradB0 = 0.0;
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}  {mA0:E4}  {mB0:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		bool flag2;
		bool flag = (flag2 = Layer.ElementToBePinned(xElement, !RankerTuningConstants.DefaultTrainAll));
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("name").Value == "A0")
			{
				mA0 = (mA0Mean = XmlUtils.GetFromAttribute(item, "mean", mHyperMean));
				mA0Prec = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				flag = Layer.ElementToBePinned(item, flag);
			}
			if (item.Attribute("name").Value == "B0")
			{
				mB0 = (mA0Mean = XmlUtils.GetFromAttribute(item, "mean", mHyperMean));
				mB0Prec = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				flag2 = Layer.ElementToBePinned(item, flag2);
			}
			if (item.Attribute("name").Value == "Maxx")
			{
				mMaxX = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
		}
		mParamsPinned = flag || flag2;
		grad_xE = new double[2];
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters", new XAttribute("mean", mHyperMean), new XAttribute("prec", mHyperPrec), new XAttribute("pinned", mParamsPinned));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "A0"), new XAttribute("mean", mA0), new XAttribute("pinned", mParamsPinned)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "B0"), new XAttribute("mean", mB0), new XAttribute("pinned", mParamsPinned)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", mMaxX)));
		xElement.Add(xElement2);
		return xElement;
	}
}
