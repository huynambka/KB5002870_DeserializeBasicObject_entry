using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Ceres.SearchCore.GraphModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public static class GraphRankingUtils
{
	public static GraphRankingModelData ParseJsonToGraphRankingModel(string jsonStr)
	{
		try
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(GraphRankingModelData));
			using MemoryStream memoryStream = new MemoryStream();
			using StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write(jsonStr);
			streamWriter.Flush();
			memoryStream.Position = 0L;
			return dataContractJsonSerializer.ReadObject((Stream)memoryStream) as GraphRankingModelData;
		}
		catch (ThreadAbortException)
		{
			throw;
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			throw new InvalidDataException("Failed to parse the Json string : " + jsonStr + " Exception " + ex3.StackTrace);
		}
	}

	public static void ParseFunction(string function, out string functionName, out double arg)
	{
		arg = 0.0;
		if (!function.Contains("("))
		{
			functionName = function;
			return;
		}
		Regex regex = new Regex("^\\s*(\\w+)\\s*\\((.*)\\)");
		Match match = regex.Match(function);
		if (!match.Success)
		{
			throw new InvalidDataException("Could not parse function [ " + function + " ] successfully");
		}
		functionName = match.Groups[1].Value.Trim();
		if (match.Groups.Count <= 2)
		{
			return;
		}
		string text = match.Groups[2].Value.Trim();
		if (text.Equals(string.Empty))
		{
			return;
		}
		try
		{
			arg = Parse<double>(text);
		}
		catch (ArgumentException ex)
		{
			string message = "Failed to parse the argument of function " + functionName + " ' which had parameter '" + text + "'. Exception was : '" + ex.StackTrace + "'";
			throw new ArgumentException(message);
		}
	}

	public static T Parse<T>(string str)
	{
		try
		{
			return (T)Convert.ChangeType(str, typeof(T));
		}
		catch (FormatException)
		{
			throw new ArgumentException($"GraphRankingModel. '{str}' is not of type '{typeof(T)}'.");
		}
		catch (OverflowException)
		{
			throw new ArgumentException($"GraphRankingModel. '{str}' cannot fit in an '{typeof(T)}'.");
		}
	}

	public static bool IsJson(string str)
	{
		str = str.Trim();
		if (!str.StartsWith("{") || !str.EndsWith("}"))
		{
			if (str.StartsWith("["))
			{
				return str.EndsWith("]");
			}
			return false;
		}
		return true;
	}

	public static void AssignCombinationModeFunction(string functionName, ref Func<List<double>, double> function)
	{
		if (functionName.Equals("min", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.Min;
			return;
		}
		if (functionName.Equals("max", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.Max;
			return;
		}
		if (functionName.Equals("sum", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.Sum;
			return;
		}
		if (functionName.Equals("average", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.Average;
			return;
		}
		throw new ArgumentException($"GraphRankingModel. CombinationModeFunction : No valid func for '{functionName}'.");
	}

	public static void AssignFunction(string functionName, ref Func<Edge, double> function, double arg)
	{
		if (functionName.Equals("edgeweight", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.EdgeWeight;
			return;
		}
		if (functionName.Equals("edgetime", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.EdgeTime;
			return;
		}
		if (functionName.Equals("one", StringComparison.OrdinalIgnoreCase))
		{
			function = GraphRankingFunction.One;
			return;
		}
		if (functionName.Equals("timedecay", StringComparison.OrdinalIgnoreCase))
		{
			function = (Edge _1) => GraphRankingFunction.TimeDecay(arg, _1);
			return;
		}
		throw new ArgumentException($"GraphRankingModel. Function : No valid func for '{functionName}'.");
	}

	public static IGraphRankingModel GetGraphRankingModel(string graphRankingModelString)
	{
		if (!string.IsNullOrEmpty(graphRankingModelString) && IsJson(graphRankingModelString))
		{
			return new GraphRankingModelJson(graphRankingModelString);
		}
		return new GraphRankingModel(graphRankingModelString);
	}
}
