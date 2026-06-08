using System;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;

namespace Cobalt;

public class AnyCellGraphNew : CellGraphNew
{
	public sealed class AnyCellNode : CellGraphCellNode
	{
		public AnyCellNode(CellId cellId, bool isLoading)
			: base(cellId, isLoading)
		{
		}

		public override CellGraphObjectNode LoadObject(CellId cellId, CellObject cellObject)
		{
			return new AnyObjectNode(cellId, cellObject);
		}
	}

	public sealed class AnyObjectNode : CellGraphObjectNode
	{
		public long Size => LoadData(PartitionId.Default).Length;

		public AnyObjectNode(CellId cellId, CellObject cellObject)
			: base(cellId, cellObject)
		{
		}

		protected override Atom SaveData()
		{
			throw new NotSupportedException();
		}

		protected override NodeContents GetContents2()
		{
			throw new NotSupportedException();
		}
	}

	public AnyCellGraphNew(CellDataElementGraph graph, ArrayGuid? requiredSchema = null, Error schemaError = null, Config config = null)
		: base(graph, requiredSchema, schemaError, config)
	{
	}

	protected override CellGraphCellNode OnLoadCell(CellId cellId)
	{
		return new AnyCellNode(cellId, isLoading: true);
	}
}
