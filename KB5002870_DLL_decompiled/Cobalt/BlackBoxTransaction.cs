using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxTransaction : IDiagnosticDumpable
{
	public FormattedString DiagnosticDumpName
	{
		get
		{
			if (First != null)
			{
				return $"Transaction #{First.TransactionNumber} ({Size})";
			}
			return "Transaction #<unknown> (Incomplete, no start record)";
		}
	}

	public BlackBoxTransactionStartRecord First { get; private set; }

	public IList<BlackBoxRecord> Records { get; private set; }

	public bool Incomplete { get; private set; }

	public ByteSize Size { get; private set; }

	public static IList<BlackBoxTransaction> GetTransactions(IEnumerable<BlackBoxRecord> records)
	{
		List<BlackBoxTransaction> list = new List<BlackBoxTransaction>();
		IEnumerator<BlackBoxRecord> enumerator = records.GetEnumerator();
		while (enumerator.MoveNext())
		{
			List<BlackBoxRecord> list2 = new List<BlackBoxRecord>();
			list2.Add(enumerator.Current);
			List<BlackBoxRecord> list3 = list2;
			while (enumerator.MoveNext())
			{
				list3.Add(enumerator.Current);
				if (enumerator.Current is BlackBoxTransactionEndRecord)
				{
					break;
				}
			}
			list.Add(new BlackBoxTransaction(list3));
		}
		return list;
	}

	public BlackBoxTransaction(IList<BlackBoxRecord> records)
	{
		First = records.FirstOrDefault() as BlackBoxTransactionStartRecord;
		Records = records;
		Incomplete = First == null || records.Any((BlackBoxRecord x) => x is BlackBoxTransactionEndRecord);
		ulong size = Records.Aggregate(0uL, (ulong current, BlackBoxRecord record) => checked(current + CobaltSerializable.GetSerializedSize(record)));
		Size = new ByteSize(size);
	}

	public object ToDiagnosticDump()
	{
		return Records;
	}
}
