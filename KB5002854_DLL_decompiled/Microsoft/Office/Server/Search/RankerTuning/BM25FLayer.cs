using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class BM25FLayer : Layer
{
	protected Dictionary<int, double> y_t;

	protected Dictionary<int, double[]> mParamMeansByField;

	protected Dictionary<int, double[]> mParamPrecsByField;

	protected Dictionary<int, double[]> mInitParamMeansByField;

	protected Dictionary<int, double[]> mGradParamsByField;

	protected Dictionary<int, int> mPIDByField;

	protected Dictionary<int, bool> mParamPinnedByField;

	internal BM25FLayer()
	{
	}

	public override void MoveParams(double dw)
	{
		foreach (int key2 in mParamMeansByField.Keys)
		{
			short key = (short)key2;
			mParamMeansByField[key][0] += dw;
			mParamMeansByField[key][1] += dw;
		}
	}

	public override void ResetParameters(Uniform u)
	{
		foreach (int key2 in mParamMeansByField.Keys)
		{
			short key = (short)key2;
			if (!mParamPinnedByField[key])
			{
				mParamMeansByField[key][0] = mInitParamMeansByField[key][0] + u.Sample();
				mParamMeansByField[key][1] = mInitParamMeansByField[key][1] + u.Sample();
			}
		}
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		mParamMeansByField = new Dictionary<int, double[]>();
		mParamPrecsByField = new Dictionary<int, double[]>();
		mInitParamMeansByField = new Dictionary<int, double[]>();
		mGradParamsByField = new Dictionary<int, double[]>();
		mParamPinnedByField = new Dictionary<int, bool>();
		mPIDByField = new Dictionary<int, int>();
		int num = 0;
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("field") != null && item.Attribute("name") != null)
			{
				string value = item.Attribute("name").Value;
				int num2 = -1;
				num2 = value switch
				{
					"w" => 0, 
					"b" => 1, 
					_ => throw new CrankException("Unknown parameter for BM25F field"), 
				};
				string value2 = item.Attribute("field").Value;
				int iD = cfd.Fields.ByName(value2).ID;
				if (!mParamMeansByField.ContainsKey(iD))
				{
					mInitParamMeansByField.Add(iD, new double[2]);
					mParamMeansByField.Add(iD, new double[2]);
					mParamPrecsByField.Add(iD, new double[2]);
					mGradParamsByField.Add(iD, new double[2]);
				}
				mParamMeansByField[iD][num2] = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
				mInitParamMeansByField[iD][num2] = mParamMeansByField[iD][num2];
				mParamPrecsByField[iD][num2] = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				int value3 = int.Parse(item.Attribute("pid").Value);
				if (!mPIDByField.ContainsKey(iD))
				{
					mPIDByField.Add(iD, value3);
				}
				bool flag = Layer.ElementToBePinned(item, !RankerTuningConstants.DefaultTrainAll);
				if (!mParamPinnedByField.ContainsKey(iD))
				{
					mParamPinnedByField.Add(iD, flag);
				}
				else
				{
					mParamPinnedByField[iD] = flag || mParamPinnedByField[iD];
				}
				num++;
			}
		}
		foreach (int key in mParamMeansByField.Keys)
		{
			if (!mParamPinnedByField.ContainsKey(key))
			{
				mParamPinnedByField.Add(key, !RankerTuningConstants.DefaultTrainAll);
			}
		}
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters", new XAttribute("mean", mHyperMean), new XAttribute("prec", mHyperPrec));
		foreach (int key in mParamMeansByField.Keys)
		{
			short num = (short)key;
			xElement2.Add(new XElement("Parameter", new XAttribute("name", "w"), new XAttribute("pid", mPIDByField[num]), new XAttribute("field", cfd.Fields.ByID(num).Name), new XAttribute("mean", mParamMeansByField[num][0]), new XAttribute("pinned", mParamPinnedByField[num])));
			xElement2.Add(new XElement("Parameter", new XAttribute("name", "b"), new XAttribute("pid", mPIDByField[num]), new XAttribute("field", cfd.Fields.ByID(num).Name), new XAttribute("mean", mParamMeansByField[num][1]), new XAttribute("pinned", mParamPinnedByField[num])));
		}
		xElement.Add(xElement2);
		return xElement;
	}

	protected bool TryGetBoundedWB(int fid, out double w, out double b)
	{
		if (mParamMeansByField.TryGetValue(fid, out var value))
		{
			w = Math.Exp(value[0]);
			b = RankerTuningUtils.Bound01(value[1]);
			return true;
		}
		w = 0.0;
		b = 0.0;
		return false;
	}

	protected override void ConnectToCoffinExternalFeatures(Features coffinFeatures)
	{
	}

	public override void FProp()
	{
		Fields fields = mQData.CoffinData.Fields;
		QueryDocDataWithCounts queryDocDataWithCounts = (QueryDocDataWithCounts)mQDocData;
		double num = 0.0;
		long numDocs = mQData.CoffinData.Corpus.NumDocs;
		if (y_t == null)
		{
			y_t = new Dictionary<int, double>();
		}
		else
		{
			y_t.Clear();
		}
		int count = fields.Count;
		foreach (KeyValuePair<int, CorpusTerm> docCount in queryDocDataWithCounts.DocCounts)
		{
			int key = docCount.Key;
			if (!queryDocDataWithCounts.Counts.ContainsKey(key))
			{
				continue;
			}
			double num2 = 0.0;
			CorpusTerm value = docCount.Value;
			double num3 = CalcIdf(numDocs, value.DocCount, simple: true);
			for (int i = 0; i < count; i++)
			{
				Field field = fields[i];
				int fieldID = field.FieldID;
				if (queryDocDataWithCounts.Counts[key].TryGetValue(fieldID, out var value2) && value2 > 0.0 && mQDocData.FieldLengths[fieldID] > 0 && TryGetBoundedWB(fieldID, out var w, out var b))
				{
					double num4 = 1.0 - b + b * (double)mQDocData.FieldLengths[fieldID] / field.AvgLength;
					num2 += w * value2 / num4;
				}
			}
			num += num3 * num2 / (1.0 + num2);
			y_t.Add(key, num2);
		}
		y[0] = num;
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		Fields fields = mQData.CoffinData.Fields;
		QueryDocDataWithCounts queryDocDataWithCounts = (QueryDocDataWithCounts)mQDocData;
		long numDocs = mQData.CoffinData.Corpus.NumDocs;
		int count = fields.Count;
		Dictionary<int, Dictionary<int, double>> dictionary = new Dictionary<int, Dictionary<int, double>>();
		Dictionary<int, double> dictionary2 = new Dictionary<int, double>();
		foreach (KeyValuePair<int, CorpusTerm> docCount in queryDocDataWithCounts.DocCounts)
		{
			int key = docCount.Key;
			if (!queryDocDataWithCounts.Counts.ContainsKey(key))
			{
				continue;
			}
			CorpusTerm value = docCount.Value;
			double num = CalcIdf(numDocs, value.DocCount, simple: true);
			if (!dictionary2.ContainsKey(key))
			{
				dictionary2.Add(key, num);
			}
			else
			{
				dictionary2[key] = Math.Max(num, dictionary2[key]);
			}
			for (int i = 0; i < count; i++)
			{
				Field field = fields[i];
				int fieldID = field.FieldID;
				if (queryDocDataWithCounts.Counts[key].TryGetValue(fieldID, out var value2) && TryGetBoundedWB(fieldID, out var _, out var _))
				{
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new Dictionary<int, double>());
					}
					if (!dictionary[key].ContainsKey(i))
					{
						dictionary[key].Add(i, value2);
					}
					else
					{
						dictionary[key][i] = Math.Max(dictionary[key][i], value2);
					}
				}
			}
		}
		foreach (KeyValuePair<int, Dictionary<int, double>> item in dictionary)
		{
			XElement xElement = new XElement("InpVal", new XAttribute("idf", dictionary2[item.Key]), new XAttribute("wTF", y_t[item.Key]));
			foreach (KeyValuePair<int, double> item2 in item.Value)
			{
				Field field2 = fields[item2.Key];
				xElement.Add(new XElement("Field", new XAttribute("name", field2.Name), new XAttribute("tf", item2.Value), new XAttribute("length", mQDocData.FieldLengths[field2.FieldID]), new XAttribute("avdl", field2.AvgLength)));
			}
			xe.Element("Inputs").Add(xElement);
		}
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	internal static double CalcIdf(long N, long df, bool simple)
	{
		if (df == 0)
		{
			df = 1L;
		}
		double num;
		if (simple)
		{
			num = (double)N / (double)df;
		}
		else
		{
			num = ((double)(N - df) + 0.5) / ((double)df + 0.5);
			if (num <= 1.0)
			{
				return 0.0;
			}
		}
		return RankerTuningUtils.SafeLog(num);
	}

	protected override void BProp(double[] dEdy)
	{
		QueryDocDataWithCounts queryDocDataWithCounts = (QueryDocDataWithCounts)mQDocData;
		Fields fields = mQData.CoffinData.Fields;
		long numDocs = mQData.CoffinData.Corpus.NumDocs;
		int count = fields.Count;
		foreach (KeyValuePair<int, CorpusTerm> docCount in queryDocDataWithCounts.DocCounts)
		{
			int key = docCount.Key;
			if (!queryDocDataWithCounts.Counts.ContainsKey(key))
			{
				continue;
			}
			CorpusTerm value = docCount.Value;
			_ = value.DocCount;
			double num = CalcIdf(numDocs, value.DocCount, simple: true);
			for (int i = 0; i < count; i++)
			{
				Field field = fields[i];
				int fieldID = field.FieldID;
				if (!mParamPinnedByField[fieldID] && queryDocDataWithCounts.Counts[key].TryGetValue(fieldID, out var value2) && TryGetBoundedWB(fieldID, out var w, out var b))
				{
					double num2 = 1.0 - b + b * (double)mQDocData.FieldLengths[fieldID] / field.AvgLength;
					double num3 = (1.0 + y_t[key]) * (1.0 + y_t[key]);
					double num4 = (double)mQDocData.FieldLengths[fieldID] / field.AvgLength;
					mGradParamsByField[fieldID][0] += dEdy[0] * num * value2 * w / (num2 * num3);
					double num5 = b * b * Math.Exp(0.0 - mParamMeansByField[fieldID][1]);
					mGradParamsByField[fieldID][1] += dEdy[0] * num * value2 * w * (1.0 - num4) * num5 / (num2 * num2 * num3);
					mGradParamsByField[fieldID][0] -= mParamPrecsByField[fieldID][0] * (mParamMeansByField[fieldID][0] - mInitParamMeansByField[fieldID][0]);
					mGradParamsByField[fieldID][1] -= mParamPrecsByField[fieldID][1] * (mParamMeansByField[fieldID][1] - mInitParamMeansByField[fieldID][1]);
				}
			}
		}
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		foreach (int key2 in mParamMeansByField.Keys)
		{
			short key = (short)key2;
			mParamMeansByField[key][0] += mGradParamsByField[key][0] * stepSize;
			mGradParamsByField[key][0] = 0.0;
			mParamMeansByField[key][1] += mGradParamsByField[key][1] * stepSize;
			mGradParamsByField[key][1] = 0.0;
		}
	}

	public override double DeltaEFromGradient(double dw)
	{
		double num = 0.0;
		foreach (int key2 in mParamMeansByField.Keys)
		{
			short key = (short)key2;
			num += mGradParamsByField[key][0] * dw;
			num += mGradParamsByField[key][1] * dw;
		}
		return num;
	}

	public override string PrintParameters()
	{
		Fields fields = mQData.CoffinData.Fields;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("Layer:{0}\t", mName);
		foreach (int key in mParamMeansByField.Keys)
		{
			short num = (short)key;
			stringBuilder.AppendFormat("{0}({1})\t{2:F4}\t{3:F4}\t", num, fields[num].Name, mParamMeansByField[num][0], mParamMeansByField[num][1]);
		}
		return stringBuilder.ToString();
	}

	public override void SetParameter(CoffinLiteData cfd, string paramName, double val)
	{
		string[] array = paramName.Split('.');
		Fields fields = cfd.Fields;
		int iD = fields.ByName(array[1]).ID;
		if (array[0] == "w")
		{
			mParamMeansByField[iD][0] = val;
		}
		else if (array[0] == "b")
		{
			mParamMeansByField[iD][1] = val;
		}
	}
}
