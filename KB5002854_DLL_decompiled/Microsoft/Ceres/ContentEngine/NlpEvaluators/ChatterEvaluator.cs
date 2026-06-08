using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class ChatterEvaluator : ProducerEvaluator<ChatterOperator>
{
	internal class ChatterProducer : SingleOutputProducer<ChatterOperator>
	{
		private readonly string label;

		private readonly TextWriter output;

		private readonly List<long> runtimes = new List<long>();

		private readonly int verbosity;

		private Stopwatch sw;

		private Stopwatch total;

		private long numRecords;

		public ChatterProducer(ChatterOperator op, TextWriter output)
		{
			label = ((OperatorBase)(object)op).Label ?? "Chatter";
			this.output = output;
			verbosity = op.Verbosity.Value & 0xFF;
			((RecordProducerBase<ChatterOperator>)(object)this).OutputProperties = ((RecordProducerBase<ChatterOperator>)(object)this).InputProperties;
			sw = new Stopwatch();
		}

		protected override void Initialize()
		{
			((RecordProducerBase<ChatterOperator>)(object)this).Initialize();
			if (((RecordProducerBase<ChatterOperator>)(object)this).Operator.PrintHeader.Value)
			{
				output.WriteLine("{0}: Started at {1}.", label, DateTime.Now);
				output.WriteLine("{0}: Record Schema: {1}", label, ((OperatorBase)(object)((RecordProducerBase<ChatterOperator>)(object)this).Operator).SingleInput.RecordSetType);
			}
			sw.Start();
			total = new Stopwatch();
			total.Start();
		}

		public override void ProcessRecord(IRecord record)
		{
			numRecords++;
			if (verbosity > 0)
			{
				output.Write("{0}: {1} ({2} ms, {3} ticks): Process Record {4}. ", label, total.Elapsed, sw.ElapsedMilliseconds, sw.ElapsedTicks, record.Metadata.SequenceId);
				if (((IFieldTuple)record).Count > 0)
				{
					if (verbosity > 1)
					{
						output.WriteLine("  Record: " + record);
					}
					else
					{
						output.WriteLine("  Field 0: {0}", ((IFieldTuple)record)[0].Value);
					}
				}
				else
				{
					output.WriteLine("  Empty Record.");
				}
			}
			runtimes.Add(sw.ElapsedTicks);
			sw.Reset();
			sw.Start();
			base.SetNextRecord(record);
		}

		public override void Flush()
		{
			base.Flush();
			output.WriteLine("{0}: {1}: Flush signal", label, sw.Elapsed);
		}

		public override bool MoveTo(int prefixLength, IRecord record)
		{
			bool flag = ((RecordProducerBase<ChatterOperator>)(object)this).MoveTo(prefixLength, record);
			if (verbosity >= 2)
			{
				output.WriteLine("{0}: MoveTo({1}, {2}) returned {3}", label, prefixLength, record, flag);
			}
			return flag;
		}

		public override bool MovePast(int prefixLength, IRecord record)
		{
			bool flag = ((RecordProducerBase<ChatterOperator>)(object)this).MovePast(prefixLength, record);
			if (verbosity >= 2)
			{
				output.WriteLine("{0}: MovePast({1}, {2}) returned {3}", label, prefixLength, record, flag);
			}
			return flag;
		}

		protected override void ReleaseManagedResources()
		{
			((RecordProducerBase<ChatterOperator>)(object)this).ReleaseManagedResources();
			if (((RecordProducerBase<ChatterOperator>)(object)this).Operator.PrintFooter.Value)
			{
				output.WriteLine("{0}: {1}: Releasing Managed Resources", label, sw.Elapsed);
			}
			if (runtimes.Any())
			{
				double num = runtimes.Average((long x) => x);
				if (((RecordProducerBase<ChatterOperator>)(object)this).Operator.PrintFooter.Value)
				{
					output.WriteLine("{0}: Average Delta: {1} ticks ({2} ms)", label, (long)num, new TimeSpan((long)num).TotalMilliseconds);
					output.WriteLine("{0}: {1} Records. Total Runtime: {2} ", label, numRecords, total.Elapsed);
				}
			}
			output.Close();
		}
	}

	protected override IRecordProducer GetProducer(ChatterOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		TextWriter textWriter = ((op.OutputFile == "CON") ? Console.Out : new StreamWriter(File.Open(op.OutputFile, FileMode.OpenOrCreate)));
		if ((op.Verbosity.Value & 0x100) != 0)
		{
			DotOperatorGraph(textWriter, op.OutputFile);
		}
		return (IRecordProducer)(object)new ChatterProducer(op, textWriter);
	}

	private void DotOperatorGraph(TextWriter writer, string file)
	{
		if (file != "CON")
		{
			writer = new StreamWriter(file + ".graph.dot", append: true, Encoding.ASCII);
		}
		int num = 0;
		Dictionary<OperatorBase, int> dictionary = new Dictionary<OperatorBase, int>();
		writer.WriteLine("digraph { rankDir=LR;");
		foreach (OperatorBase @operator in ((Evaluator)this).Op.Owner.Operators)
		{
			dictionary[@operator] = num;
			writer.WriteLine("op{0} [ shape=\"ellipsis\" label=\"{1}\" ]", num, @operator.Label ?? (@operator.GetType().Name + " (op" + num + ")"));
			num++;
		}
		IEnumerable<OperatorBase> operators = ((Evaluator)this).Op.Owner.Operators;
		foreach (Edge item in operators.SelectMany((OperatorBase x) => x.Inputs).Union(operators.SelectMany((OperatorBase x) => x.Outputs)))
		{
			string arg = string.Format("<f0> {0}|{1}", item.Mode, string.Join("|", ((IEnumerable<FieldOccurrence>)item.RecordSetType.RecordType).Select((FieldOccurrence x, int j) => string.Format("<f{0}> {1}", j + 1, ((object)x).ToString().Replace("<", "\\<").Replace(">", "\\>"))).ToArray()));
			writer.WriteLine("edge_op{0}_op{1} [ shape=\"record\" label=\"{2}\" ]", dictionary[item.Source], dictionary[item.Target], arg);
			writer.WriteLine("op{0} -> edge_op{0}_op{1}", dictionary[item.Source], dictionary[item.Target]);
			writer.WriteLine("edge_op{0}_op{1} -> op{1}", dictionary[item.Source], dictionary[item.Target]);
		}
		writer.WriteLine("}");
		if (file != "CON")
		{
			writer.Close();
		}
	}
}
