using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal class SortOperator : BasePipeOperator, IConsumesDataTable, IRestrictionOptimizations
{
	internal class SortSpecification : ICustomSerializable
	{
		private string sortField;

		private bool isAscending;

		public string SortField => sortField;

		public bool IsAscending => isAscending;

		public SortSpecification(string sortField, bool isAscending)
		{
			this.sortField = sortField;
			this.isAscending = isAscending;
		}

		public void Serialize(CustomBinaryWriter writer)
		{
			writer.Write(sortField);
			writer.Write(isAscending);
		}

		public void Deserialize(CustomBinaryReader reader)
		{
			sortField = reader.ReadString();
			isAscending = reader.ReadBoolean();
		}
	}

	private const int DefaultSortEntries = 3;

	private const int DefaultSortFieldSize = 10;

	private const int MaxSortEntries = 10;

	private List<SortSpecification> m_sortEntries;

	public SortOperator(int sortEntryCount)
	{
		if (sortEntryCount > 0)
		{
			if (sortEntryCount > 10)
			{
				throw new ArgumentException("sortEntryCount");
			}
			m_sortEntries = new List<SortSpecification>(sortEntryCount);
		}
	}

	public void AddSortEntry(string field, bool isAscending)
	{
		if (m_sortEntries == null)
		{
			throw new NotSupportedException("Sort operator initialized with no sort count");
		}
		if (m_sortEntries.Count + 1 > 10)
		{
			throw new ArgumentException("sortEntryCount");
		}
		m_sortEntries.Add(new SortSpecification(field, isAscending));
	}

	public override IEnumerable<object[]> GetRows(ExecutionContext executionContext, BranchContext branchContext)
	{
		string text = CreateSortString();
		if (string.IsNullOrEmpty(text))
		{
			return base.ChildOperator.GetRows(executionContext, branchContext);
		}
		return GetRowsCore(executionContext, branchContext, text);
	}

	public override void Serialize(CustomBinaryWriter writer)
	{
		SerializeCore(writer);
		writer.WriteObject(m_sortEntries);
	}

	public override void Deserialize(CustomBinaryReader reader)
	{
		DeserializeCore(reader);
		m_sortEntries = (List<SortSpecification>)reader.ReadObject();
	}

	public override StaticMetrics GetStaticMetrics()
	{
		StaticMetrics staticMetrics = base.ChildOperator.GetStaticMetrics();
		if (m_sortEntries != null)
		{
			staticMetrics.TotalSortColumns += m_sortEntries.Count;
			staticMetrics.NonRemotableQueries = true;
		}
		return staticMetrics;
	}

	protected override FieldDescription[] BuildProvidedFields()
	{
		return base.ChildOperator.ProvidedFields;
	}

	protected override IEnumerable<string> GetRequestedFields(IDictionary<string, QueryObjectParameter> parameters)
	{
		if (m_sortEntries == null)
		{
			yield break;
		}
		foreach (SortSpecification sortSpec in m_sortEntries)
		{
			yield return sortSpec.SortField;
		}
	}

	private IEnumerable<object[]> GetRowsCore(ExecutionContext executionContext, BranchContext branchContext, string sortString)
	{
		using DataTable dataTable = this.PrepareDataTable(executionContext, branchContext, base.ChildOperator);
		DataRow[] dataRows;
		try
		{
			dataRows = dataTable.Select(null, sortString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684240697u, ULSCat.msoulscat_ACCSRV14_Expression, ULSTraceLevel.Verbose, "SortAndRestrictOperator.Method: Exception thrown while performing sort/filter operation: {0}.", ex.Message);
			throw new QueryException(AccessServerMessageId.QueryException_FailedSortOrFilterOperation);
		}
		try
		{
			DataRow[] array = dataRows;
			foreach (DataRow row in array)
			{
				yield return row.ItemArray;
			}
		}
		finally
		{
		}
	}

	private string CreateSortString()
	{
		if (m_sortEntries == null || m_sortEntries.Count == 0)
		{
			return null;
		}
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder(10 * m_sortEntries.Count);
		foreach (SortSpecification sortEntry in m_sortEntries)
		{
			if (!flag)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(StringUtilities.Bracket(sortEntry.SortField));
			if (!sortEntry.IsAscending)
			{
				stringBuilder.Append(" DESC");
			}
			flag = false;
		}
		return stringBuilder.ToString();
	}
}
