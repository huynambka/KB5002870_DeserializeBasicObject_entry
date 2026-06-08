using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[XmlRoot("OLAPQuery", Namespace = "http://performancepoint.microsoft.com/OLAPQueryData")]
public class OLAPQueryData : ICloneable, IDiffable
{
	private const string cubeSpecRegex = "FROM\\s+(\\[(?<cubeName>.*?)\\]|(?<cubeName>\\w+))";

	private const RegexOptions regexOptions = RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace;

	private string tokenizedMDX;

	private RepositoryLocation datasourceLocation = new RepositoryLocation();

	private readonly OlapQueryParameters parameters = new OlapQueryParameters();

	private readonly Regex regex;

	public OlapQueryParameters Parameters => parameters;

	public Regex regularExpression => regex;

	private Match cubeNameMatch => FindCubeNameMatch(tokenizedMDX);

	public bool IsSafe
	{
		get
		{
			bool result = true;
			if (string.IsNullOrEmpty(tokenizedMDX))
			{
				result = false;
			}
			else
			{
				if (Regex.IsMatch(tokenizedMDX, "LOOKUPCUBE", RegexOptions.IgnoreCase))
				{
					result = false;
				}
				if (cubeNameMatch.Success && Regex.IsMatch(cubeNameMatch.Groups[1].Value, ","))
				{
					result = false;
				}
			}
			return result;
		}
	}

	public string CubeName
	{
		get
		{
			if (string.IsNullOrEmpty(tokenizedMDX))
			{
				return string.Empty;
			}
			string value = cubeNameMatch.Groups["cubeName"].Value;
			string[] array = value.Split(',');
			string[] array2 = array[0].Split('.');
			return array2[array2.Length - 1];
		}
	}

	[XmlElement]
	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return datasourceLocation;
		}
		set
		{
			datasourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement(ElementName = "MDX")]
	public string TokenizedMDX
	{
		get
		{
			return tokenizedMDX;
		}
		set
		{
			tokenizedMDX = value;
		}
	}

	[XmlIgnore]
	public MatchCollection TokenMatchCollection
	{
		get
		{
			if (string.IsNullOrEmpty(tokenizedMDX))
			{
				return regex.Matches(string.Empty);
			}
			return regex.Matches(tokenizedMDX);
		}
	}

	public OLAPQueryData()
	{
		string text = "<<";
		string text2 = ">>";
		string pattern = text + "([^<>]{1," + Constants.TextLength + "})" + text2;
		regex = new Regex(pattern);
	}

	public void AddMappedValues(ParameterMessage message, ParameterMapping map)
	{
		DataTable values = message.Values;
		string value = string.Empty;
		if (values.Rows.Count <= 0)
		{
			return;
		}
		string[] array = new string[values.Rows.Count];
		int num = 0;
		if (values.Columns.Contains(map.SourceColumnName))
		{
			foreach (DataRow row in values.Rows)
			{
				array[num++] = (string)row[map.SourceColumnName];
			}
			value = ((values.Rows.Count <= 1) ? array[0] : ("{" + string.Join(",", array) + "}"));
		}
		foreach (OlapQueryParameter parameter in Parameters)
		{
			if (parameter.Name == map.EndPointUniqueName)
			{
				parameter.Value = value;
			}
		}
	}

	public void ReplaceCubeName(string newCubeName)
	{
		if (cubeNameMatch.Success && cubeNameMatch.Groups.Count > 1)
		{
			Regex regex = new Regex("FROM\\s+(\\[(?<cubeName>.*?)\\]|(?<cubeName>\\w+))");
			tokenizedMDX = regex.Replace(tokenizedMDX, " FROM [" + newCubeName + "]");
		}
	}

	public void SetDefaultValues(ParameterMessage message, ParameterMapping map)
	{
		DataTable values = message.Values;
		string defaultValue = string.Empty;
		string[] array = new string[values.Rows.Count];
		int num = 0;
		if (values.Columns.Contains(map.SourceColumnName))
		{
			foreach (DataRow row in values.Rows)
			{
				array[num++] = (string)row[map.SourceColumnName];
			}
			if (values.Rows.Count > 1)
			{
				defaultValue = "{" + string.Join(",", array) + "}";
			}
			else if (array.Length > 0)
			{
				defaultValue = array[0];
			}
		}
		foreach (OlapQueryParameter parameter in Parameters)
		{
			if (parameter.Name == map.EndPointUniqueName)
			{
				parameter.DefaultValue = defaultValue;
			}
		}
	}

	public string GenerateMDX()
	{
		return ReplaceTokens();
	}

	private string ReplaceTokens()
	{
		string text = tokenizedMDX;
		foreach (Match match in TokenMatchCollection)
		{
			OlapQueryParameters olapQueryParameters = parameters;
			Predicate<OlapQueryParameter> match2 = (OlapQueryParameter param) => (param.Name == match.Groups[1].Value) ? true : false;
			OlapQueryParameter olapQueryParameter = olapQueryParameters.Find(match2);
			if (olapQueryParameter != null)
			{
				text = text.Replace(match.Groups[0].Value, olapQueryParameter.Value);
			}
		}
		return text;
	}

	protected virtual void CopyFrom(OLAPQueryData element)
	{
		foreach (OlapQueryParameter parameter in element.Parameters)
		{
			parameters.Add((OlapQueryParameter)parameter.Clone());
		}
		DataSourceLocation = element.DataSourceLocation;
		TokenizedMDX = element.TokenizedMDX;
	}

	public virtual object Clone()
	{
		OLAPQueryData oLAPQueryData = new OLAPQueryData();
		oLAPQueryData.CopyFrom(this);
		return oLAPQueryData;
	}

	public override string ToString()
	{
		return TokenizedMDX;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is OLAPQueryData))
		{
			throw new NotSupportedException();
		}
		return new DiffCollection();
	}

	public static string ExtractCubeName(string mdx)
	{
		if (string.IsNullOrEmpty(mdx))
		{
			return string.Empty;
		}
		string value = FindCubeNameMatch(mdx).Groups[1].Value;
		string[] array = value.Split(',');
		string[] array2 = array[0].Split('.');
		return array2[array2.Length - 1];
	}

	private static Match FindCubeNameMatch(string mdx)
	{
		if (string.IsNullOrEmpty(mdx))
		{
			return Regex.Match(string.Empty, "FROM\\s+(\\[(?<cubeName>.*?)\\]|(?<cubeName>\\w+))", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
		}
		MatchCollection matchCollection = Regex.Matches(mdx, "FROM\\s+(\\[(?<cubeName>.*?)\\]|(?<cubeName>\\w+))", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
		if (matchCollection.Count == 1)
		{
			return matchCollection[0];
		}
		return Regex.Match(string.Empty, "FROM\\s+(\\[(?<cubeName>.*?)\\]|(?<cubeName>\\w+))", RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.IgnorePatternWhitespace);
	}
}
