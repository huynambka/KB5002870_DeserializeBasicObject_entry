using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class GraphRankingModel : IGraphRankingModel
{
	internal class Functions
	{
		public static double Min(List<double> values)
		{
			double num = double.MaxValue;
			foreach (double value in values)
			{
				double val = value;
				num = Math.Min(num, val);
			}
			return num;
		}

		public static double Max(List<double> values)
		{
			double num = double.MinValue;
			foreach (double value in values)
			{
				double val = value;
				num = Math.Max(num, val);
			}
			return num;
		}

		public static double HalfTime(double lambda, Edge edge)
		{
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			double num = 0.0 - lambda;
			EdgeProperties properties = ((Edge)(ref edge)).Properties;
			return Math.Exp(num * (double)((EdgeProperties)(ref properties)).Time.Ticks);
		}

		public static double Time(Edge edge)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			EdgeProperties properties = ((Edge)(ref edge)).Properties;
			return ((EdgeProperties)(ref properties)).Time.Ticks;
		}

		public static double Weight(Edge edge)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			EdgeProperties properties = ((Edge)(ref edge)).Properties;
			return ((EdgeProperties)(ref properties)).Weight;
		}
	}

	public class Feature
	{
		private int action;

		private double weight;

		private Func<Edge, double> edgeFunc;

		private Func<List<double>, double> mergeFunc;

		public int Action => action;

		internal T Parse<T>(string key, string str)
		{
			try
			{
				return (T)Convert.ChangeType(str, typeof(T));
			}
			catch (FormatException)
			{
				throw new ArgumentException($"GraphRankingModel.Feature: '{key}'='{str}' is not of type '{typeof(T)}'.");
			}
			catch (OverflowException)
			{
				throw new ArgumentException($"GraphRankingModel.Feature: '{key}'='{str}' cannot fit in an '{typeof(T)}'.");
			}
		}

		internal T Parse<T>(string key, Dictionary<string, string> properties)
		{
			if (properties.TryGetValue(key, out var value))
			{
				return Parse<T>(key, value);
			}
			throw new ArgumentException($"GraphRankingModel.Feature : No value for '{key}'.");
		}

		internal Func<Edge, double> ParseEdgeFunc(string key, Dictionary<string, string> properties)
		{
			if (properties.TryGetValue(key, out var value))
			{
				string[] parameters = value.Split('/');
				if (parameters[0] == "halfTime")
				{
					if (parameters.Length > 1)
					{
						return (Edge _1) => Functions.HalfTime(Parse<double>(key, parameters[1]), _1);
					}
					throw new ArgumentException($"GraphRankingModel.Feature : Missing parameter for '{key}' for function '{parameters[0]}'.");
				}
				if (parameters[0] == "time")
				{
					return (Edge _1) => Functions.Time(_1);
				}
				if (parameters[0] == "weight")
				{
					return (Edge _1) => Functions.Weight(_1);
				}
				throw new ArgumentException($"GraphRankingModel.Feature : No valid func for '{key}'.");
			}
			throw new ArgumentException($"GraphRankingModel.Feature : No value for '{key}'.");
		}

		internal Func<List<double>, double> ParseMergeFunc(string key, Dictionary<string, string> properties)
		{
			if (properties.TryGetValue(key, out var value))
			{
				string[] array = value.Split('/');
				if (array[0] == "max")
				{
					return (List<double> _1) => Functions.Max(_1);
				}
				if (array[0] == "min")
				{
					return (List<double> _1) => Functions.Min(_1);
				}
				throw new ArgumentException($"GraphRankingModel.Feature : No valid func for '{key}'.");
			}
			throw new ArgumentException($"GraphRankingModel.Feature : No value for '{key}'.");
		}

		public Feature(Dictionary<string, string> properties)
		{
			action = Parse<int>("action", properties);
			weight = Parse<double>("weight", properties);
			edgeFunc = ParseEdgeFunc("edgeFunc", properties);
			mergeFunc = ParseMergeFunc("mergeFunc", properties);
		}

		public Feature(int action, double weight, Func<Edge, double> edgeFunc, Func<List<double>, double> mergeFunc)
		{
			this.action = action;
			this.weight = weight;
			this.edgeFunc = edgeFunc;
			this.mergeFunc = mergeFunc;
		}

		public double evaluate(List<Edge> edges)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			List<double> list = new List<double>();
			foreach (Edge edge in edges)
			{
				Edge current = edge;
				list.Add((double)((Edge)(ref current)).Importance * edgeFunc(current));
			}
			return weight * mergeFunc(list);
		}
	}

	private List<Feature> features;

	public GraphRankingModel(string str)
	{
		features = new List<Feature>();
		if (str == null)
		{
			features.Add(new Feature(0, 1.0, (Edge _1) => Functions.Time(_1), (List<double> _1) => Functions.Max(_1)));
			return;
		}
		string[] array = str.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array3 = text.Split(',');
			string[] array4 = array3;
			foreach (string text2 in array4)
			{
				string[] array5 = text2.Split(':');
				dictionary[array5[0]] = array5[1];
			}
			features.Add(new Feature(dictionary));
		}
	}

	public GraphRankingModel(List<Feature> f)
	{
		features = f;
	}

	private double RankActionEdges(int action, List<Edge> edges)
	{
		List<Feature> list = features.FindAll((Feature x) => x.Action == action);
		double num = 0.0;
		foreach (Feature item in list)
		{
			num += item.evaluate(edges);
		}
		return num;
	}

	private double RankActorEdges(List<Edge> edges)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		List<Edge> list = new List<Edge>();
		double num = 0.0;
		int num2;
		if (edges.Count != 0)
		{
			Edge val = edges[0];
			EdgeProperties properties = ((Edge)(ref val)).Properties;
			num2 = ((EdgeProperties)(ref properties)).Action;
		}
		else
		{
			num2 = -1;
		}
		int num3 = num2;
		for (int i = 0; i < edges.Count; i++)
		{
			Edge val2 = edges[i];
			EdgeProperties properties2 = ((Edge)(ref val2)).Properties;
			int action = ((EdgeProperties)(ref properties2)).Action;
			if (action != num3)
			{
				num += RankActionEdges(num3, list);
				list.Clear();
				num3 = action;
			}
			list.Add(edges[i]);
		}
		if (list.Count != 0)
		{
			num += RankActionEdges(num3, list);
			list.Clear();
		}
		return num;
	}

	public double Rank(List<Edge> edges)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		edges.Sort();
		List<Edge> list = new List<Edge>();
		long num2;
		if (edges.Count != 0)
		{
			Edge val = edges[0];
			num2 = ((Edge)(ref val)).ActorId;
		}
		else
		{
			num2 = -1L;
		}
		long num3 = num2;
		long num4 = 0L;
		long num5 = 0L;
		for (int i = 0; i < edges.Count; i++)
		{
			Edge val2 = edges[i];
			long actorId = ((Edge)(ref val2)).ActorId;
			if (actorId != num3)
			{
				num += RankActorEdges(list);
				list.Clear();
				num4 += num5;
				num5 = 0L;
				num3 = actorId;
			}
			list.Add(edges[i]);
			Edge val3 = edges[i];
			num5 = ((Edge)(ref val3)).Importance;
		}
		if (list.Count != 0)
		{
			num += RankActorEdges(list);
			list.Clear();
			num4 += num5;
		}
		if (num4 != 0)
		{
			num /= (double)num4;
		}
		return num;
	}
}
