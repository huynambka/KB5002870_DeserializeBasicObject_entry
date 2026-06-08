using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Server.Search.REST;

internal static class ResultValidator
{
	internal static Dictionary<string, Type> ExpectedRefinementColumns = new Dictionary<string, Type>(5)
	{
		{
			"RefinerName",
			typeof(string)
		},
		{
			"RefinementName",
			typeof(string)
		},
		{
			"RefinementValue",
			typeof(string)
		},
		{
			"RefinementToken",
			typeof(string)
		}
	};

	internal static Dictionary<string, Type> ExpectedSpecialTermsColumns = new Dictionary<string, Type>(6)
	{
		{
			"Title",
			typeof(string)
		},
		{
			"Url",
			typeof(string)
		},
		{
			"Description",
			typeof(string)
		},
		{
			"IsVisualBestBet",
			typeof(bool)
		},
		{
			"RenderTemplateId",
			typeof(string)
		}
	};

	internal static void ValidateRefinementDataTableSchema(DataTable table)
	{
		foreach (KeyValuePair<string, Type> expectedRefinementColumn in ExpectedRefinementColumns)
		{
			if (!table.Columns.Contains(expectedRefinementColumn.Key))
			{
				throw new ResultMapperException($"Invalid Refinement schema. Expected column \"{expectedRefinementColumn.Key}\" does not exist in datatable.");
			}
			if (!table.Columns[expectedRefinementColumn.Key].DataType.Equals(expectedRefinementColumn.Value))
			{
				throw new ResultMapperException($"Invalid Refinement schema. Column \"{expectedRefinementColumn.Key}\" has invalid datatype. Expected \"{expectedRefinementColumn.Value.FullName}\", found \"{table.Columns[expectedRefinementColumn.Key].DataType.FullName}\".");
			}
		}
		if (!table.Columns.Contains("RefinementCount"))
		{
			throw new ResultMapperException(string.Format("Invalid Refinement schema. Expected column \"{0}\" does not exist in datatable.", "RefinementCount"));
		}
		if (!table.Columns["RefinementCount"].DataType.Equals(typeof(long)) && !table.Columns["RefinementCount"].DataType.Equals(typeof(int)))
		{
			throw new ResultMapperException(string.Format("Invalid Refinement schema. Column \"{0}\" has invalid datatype. Expected \"{1}\" or \"{2}\", found \"{3}\".", "RefinementCount", typeof(long).FullName, typeof(int).FullName, table.Columns["RefinementCount"].DataType.FullName));
		}
	}

	internal static void ValidateSpecialTermsDataTableSchema(DataTable table)
	{
		foreach (KeyValuePair<string, Type> expectedSpecialTermsColumn in ExpectedSpecialTermsColumns)
		{
			if (!table.Columns.Contains(expectedSpecialTermsColumn.Key))
			{
				throw new ResultMapperException($"Invalid special terms schema. Expected column \"{expectedSpecialTermsColumn.Key}\" does not exist in datatable.");
			}
			if (!table.Columns[expectedSpecialTermsColumn.Key].DataType.Equals(expectedSpecialTermsColumn.Value))
			{
				throw new ResultMapperException($"Invalid special terms schema. Column \"{expectedSpecialTermsColumn.Key}\" has invalid datatype. Expected \"{expectedSpecialTermsColumn.Value.FullName}\", found \"{table.Columns[expectedSpecialTermsColumn.Key].DataType.FullName}\".");
			}
		}
	}
}
