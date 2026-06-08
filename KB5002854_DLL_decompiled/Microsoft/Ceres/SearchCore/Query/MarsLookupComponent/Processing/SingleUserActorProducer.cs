using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Operators;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.Processing;

internal sealed class SingleUserActorProducer : TransformationBasedProducer<SingleUserActorOperator>
{
	private const string DefaultErrorMessage = "Failed to do evaluation if this is the single user actor query.";

	private readonly LogContext log = SingleUserActorOperator.LogContext;

	private int userIdFiledPos;

	private int actorIdsLitstFiledPos;

	private IUpdateableBooleanField outputField;

	protected override void Initialize(TransformationHandler handler)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		userIdFiledPos = ((RecordProducerBase<SingleUserActorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SingleUserActorOperator>)(object)this).Operator.UserIdFieldName);
		actorIdsLitstFiledPos = ((RecordProducerBase<SingleUserActorOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SingleUserActorOperator>)(object)this).Operator.ActorIdsListFieldName);
		outputField = (IUpdateableBooleanField)handler.GetHolderFor(((RecordProducerBase<SingleUserActorOperator>)(object)this).Operator.OutputFieldName);
	}

	public override void ProcessRecordCore(IRecord record)
	{
		List<long> actorIdsList = GetActorIdsList(record);
		long userId = GetUserId(record);
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		((IUpdateableField)outputField).Value = false;
		if (actorIdsList.Count < 1)
		{
			ULS.SendTraceTag(6919266u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("No available actor ids found in the record.", new object[0]));
			throw new InvalidDataException("Failed to do evaluation if this is the single user actor query.");
		}
		if (actorIdsList.Count == 1 && actorIdsList[0] == userId)
		{
			ULS.SendTraceTag(6919267u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("The only actor in the query is the UserId. UserId : <name>'{0}'</name>. ActorIds found in the Query : <name>'{1}'</name>", new object[2]
			{
				userId,
				string.Join(",", actorIdsList)
			}));
			((IUpdateableField)outputField).Value = true;
		}
		else
		{
			ULS.SendTraceTag(6919296u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Query has multiple actors or a single actor which is not the current user. UserId : <name>'{0}'</name>. ActorIds found in the Query : <name>'{1}'</name>", new object[2]
			{
				userId,
				string.Join(",", actorIdsList)
			}));
			((IUpdateableField)outputField).Value = false;
		}
		stopwatch.Stop();
		ULS.SendTraceTag(6919297u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, log.Format("Operator has taken: {0} ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		base.SetNextRecord();
	}

	private List<long> GetActorIdsList(IRecord record)
	{
		List<long> list = new List<long>();
		if (actorIdsLitstFiledPos > -1 && ((IFieldTuple)record)[actorIdsLitstFiledPos] is IListField<long?> val && ((IField)val).Value is IList<long?> source)
		{
			list.AddRange(from actorId in source
				where actorId.HasValue
				select actorId.Value);
		}
		return list;
	}

	private long GetUserId(IRecord record)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		long result = -1L;
		if (userIdFiledPos > -1)
		{
			result = ((IInt64Field)((IFieldTuple)record)[userIdFiledPos]).Int64Value;
		}
		return result;
	}
}
